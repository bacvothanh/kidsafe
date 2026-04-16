using System.Diagnostics;
using System.Windows;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;

namespace KidSafe.WPF.Application.Services;

/// <summary>
/// Service for controlling applications (closing, limiting)
/// </summary>
public class AppControlService : IAppControlService
{
    public async Task<bool> CloseApplicationAsync(int processId)
    {
        try
        {
            var process = Process.GetProcessById(processId);
            
            Log.Information("Attempting to gracefully close process {ProcessName} (PID: {ProcessId})", 
                process.ProcessName, processId);

            // Try to close gracefully
            process.CloseMainWindow();
            
            // Wait a bit to see if it closes
            await Task.Delay(2000);
            
            if (!process.HasExited)
            {
                Log.Warning("Process {ProcessId} did not close gracefully", processId);
                return false;
            }

            Log.Information("Successfully closed process {ProcessId}", processId);
            return true;
        }
        catch (ArgumentException)
        {
            // Process already exited
            Log.Debug("Process {ProcessId} already exited", processId);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error closing process {ProcessId}", processId);
            return false;
        }
    }

    public async Task<bool> KillApplicationAsync(int processId)
    {
        try
        {
            var process = Process.GetProcessById(processId);
            
            Log.Warning("Force killing process {ProcessName} (PID: {ProcessId})", 
                process.ProcessName, processId);

            process.Kill();
            await Task.Delay(500);

            Log.Information("Successfully killed process {ProcessId}", processId);
            return true;
        }
        catch (ArgumentException)
        {
            // Process already exited
            Log.Debug("Process {ProcessId} already exited", processId);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error killing process {ProcessId}", processId);
            return false;
        }
    }

    public async Task<bool> CloseApplicationWithGracePeriodAsync(int processId, TimeSpan gracePeriod)
    {
        Log.Information("Attempting to close process {ProcessId} with grace period of {GracePeriod}", 
            processId, gracePeriod);

        // First try graceful close
        var closedGracefully = await CloseApplicationAsync(processId);
        if (closedGracefully)
        {
            return true;
        }

        // Wait for grace period
        Log.Information("Waiting {GracePeriod} before force killing process {ProcessId}", 
            gracePeriod, processId);
        await Task.Delay(gracePeriod);

        // Check if process has exited during grace period
        try
        {
            var process = Process.GetProcessById(processId);
            if (process.HasExited)
            {
                Log.Information("Process {ProcessId} exited during grace period", processId);
                return true;
            }
        }
        catch (ArgumentException)
        {
            // Process exited
            return true;
        }

        // Force kill
        return await KillApplicationAsync(processId);
    }

    public Task ShowWarningAsync(string message, int secondsToClose = 0)
    {
        // This will be shown on UI thread
        System.Windows.Application.Current?.Dispatcher.Invoke(() =>
        {
            var warningMessage = secondsToClose > 0
                ? $"{message}\n\nApplication will close in {secondsToClose} seconds."
                : message;

            MessageBox.Show(
                warningMessage,
                "KidSafe - Usage Warning",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        });

        return Task.CompletedTask;
    }
}
