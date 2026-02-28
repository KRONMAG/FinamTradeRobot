using Microsoft.Extensions.Logging;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Threading;

namespace FinamTradeRobot;

// ReSharper disable once InconsistentNaming
public partial class TXmlConnector : IDisposable
{
    private delegate bool Callback(nint pData);

    private readonly ILogger _logger;
    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly Callback _callback;
    private readonly AsyncLock _syncObject;

    private bool _disposed;

    public event EventHandler<string>? DataReceived;

    public TXmlConnector(ILogger<TXmlConnector> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);

        _logger = logger;
        _callback = HandleData;
        _syncObject = new();

        if (!SetCallback(_callback))
        {
            throw new InvalidOperationException("Failed to set callback.");
        }
    }

    public bool TryInitialize(string path, TXmlConnectorLogLevel logLevel, out string? result)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(path);

        if (!Enum.IsDefined(logLevel))
        {
            throw new ArgumentOutOfRangeException(
                nameof(logLevel),
                logLevel,
                "Log level must represent actual enum value.");
        }

        using (_syncObject.Lock())
        {
            return TryInitializeInternal(path, logLevel, out result);
        }
    }

    public async Task<string?> TryInitializeAsync(
        string path,
        TXmlConnectorLogLevel logLevel,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(path);

        if (!Enum.IsDefined(logLevel))
        {
            throw new ArgumentOutOfRangeException(
                nameof(logLevel),
                logLevel,
                "Log level must represent actual enum value.");
        }

        using (await _syncObject.LockAsync(cancellationToken))
        {
            TryInitializeInternal(path, logLevel, out var result);

            return result;
        }
    }

    public string SendCommand(string command)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(command);

        using (_syncObject.Lock())
        {
            return SendCommandInternal(command);
        }
    }

    public async Task<string> SendCommandAsync(string command, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(command);

        using (await _syncObject.LockAsync(cancellationToken))
        {
            return SendCommandInternal(command);
        }
    }

    public bool TryUnInitialize([NotNullWhen(false)] out string? result)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        using (_syncObject.Lock())
        {
            return TryUnInitializeInternal(out result);
        }
    }

    public async Task<string?> TryUnInitializeAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        using (await _syncObject.LockAsync(cancellationToken))
        {
            TryUnInitializeInternal(out var result);

            return result;
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _syncObject.Dispose();
            _disposed = true;
        }
    }

    private bool HandleData(nint pData)
    {
        try
        {
            var data = Marshal.PtrToStringUTF8(pData);

            if (data != null)
            {
                DataReceived?.Invoke(this, data);
            }

            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while processing callback");

            return false;
        }
        finally
        {
            FreeMemoryIfNeed(pData);
        }
    }

    private static string SendCommandInternal(string command)
    {
        var pData = nint.Zero;
        var pResult = nint.Zero;

        try
        {
            pData = Marshal.StringToHGlobalAnsi(command);
            pResult = SendCommand(pData);

            return Marshal.PtrToStringUTF8(pResult)!;
        }
        finally
        {
            FreeHGlobalIfNeed(pData);
            FreeMemoryIfNeed(pResult);
        }
    }

    private static bool TryInitializeInternal(
        string path,
        TXmlConnectorLogLevel logLevel,
        [NotNullWhen(false)] out string? result)
    {
        var pPath = nint.Zero;
        var pResult = nint.Zero;

        try
        {
#pragma warning disable CS8524
            var libraryLogLevel = logLevel switch
            {
                TXmlConnectorLogLevel.Minimum => 1,
                TXmlConnectorLogLevel.Standard => 2,
                TXmlConnectorLogLevel.Maximum => 3,
            };
#pragma warning restore CS8524

            pPath = Marshal.StringToHGlobalAnsi(path);
            pResult = Initialize(pPath, libraryLogLevel);
            result = Marshal.PtrToStringUTF8(pResult);

            return pResult == 0;
        }
        finally
        {
            FreeHGlobalIfNeed(pPath);
            FreeMemoryIfNeed(pResult);
        }
    }

    private static bool TryUnInitializeInternal([NotNullWhen(false)] out string? result)
    {
        var pResult = nint.Zero;

        try
        {
            pResult = UnInitialize();
            result = Marshal.PtrToStringUTF8(pResult);

            return pResult == 0;
        }
        finally
        {
            FreeMemoryIfNeed(pResult);
        }
    }

    private static void FreeHGlobalIfNeed(nint pointer)
    {
        if (pointer != 0)
        {
            Marshal.FreeHGlobal(pointer);
        }
    }

    private static void FreeMemoryIfNeed(nint pointer)
    {
        if (pointer != 0)
        {
            FreeMemory(pointer);
        }
    }

    [LibraryImport("TXmlConnector.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetCallback(Callback pCallback);

    [LibraryImport("TXmlConnector.dll")]
    private static partial nint SendCommand(nint pData);

    [LibraryImport("TXmlConnector.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool FreeMemory(nint pData);

    [LibraryImport("TXmlConnector.dll")]
    private static partial nint Initialize(nint pPath, int logLevel);

    [LibraryImport("TXmlConnector.dll")]
    private static partial nint UnInitialize();
}