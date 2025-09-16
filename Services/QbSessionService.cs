using System;
using System.Threading;
using Interop.QBXMLRP2;
using System.Runtime.InteropServices;

namespace MyWebApp.Services
{
    public sealed class QbSdkException : Exception
    {
        public string ErrorCode { get; }
        public QbSdkException(string errorCode, string message, Exception inner)
            : base(message, inner)
        {
            ErrorCode = errorCode;
        }
    }

    public interface IQbSessionService : IDisposable
    {
        string ProcessRequest(string qbxml);
    }

    public sealed class QbSessionService : IQbSessionService
    {
        private readonly object _syncRoot = new object();
        private RequestProcessor2? _rp;
        private string? _ticket;
        private bool _started;
        private bool _disposed;

        private void EnsureStarted()
        {
            if (_started) return;
            lock (_syncRoot)
            {
                if (_started) return;
                try
                {
                    _rp = new RequestProcessor2();
                    _rp.OpenConnection("", "OrdrTakr QuickBooks Desktop Integration");
                    _ticket = _rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);
                    _started = true;
                }
                catch (COMException ex)
                {
                    throw new QbSdkException(
                        "QB_SESSION_OPEN_FAILED",
                        $"Failed to open QuickBooks session. COM {ex.ErrorCode}: {ex.Message}",
                        ex);
                }
                catch (Exception ex)
                {
                    throw new QbSdkException(
                        "QB_SESSION_OPEN_FAILED",
                        $"Failed to open QuickBooks session: {ex.Message}",
                        ex);
                }
            }
        }

        public string ProcessRequest(string qbxml)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(QbSessionService));
            EnsureStarted();
            lock (_syncRoot)
            {
                try
                {
                    if (_rp == null || string.IsNullOrEmpty(_ticket))
                    {
                        throw new QbSdkException("QB_SESSION_NOT_READY", "QuickBooks session not initialized", new InvalidOperationException());
                    }
                    return _rp.ProcessRequest(_ticket, qbxml);
                }
                catch (COMException ex)
                {
                    // Surface a readable error for clients
                    throw new QbSdkException(
                        "QB_REQUEST_FAILED",
                        $"QuickBooks failed to process request. COM {ex.ErrorCode}: {ex.Message}",
                        ex);
                }
                catch (Exception ex)
                {
                    throw new QbSdkException(
                        "QB_REQUEST_FAILED",
                        $"QuickBooks request failed: {ex.Message}",
                        ex);
                }
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            lock (_syncRoot)
            {
                try
                {
                    if (_started)
                    {
                        if (_ticket != null)
                        {
                            _rp.EndSession(_ticket);
                            _ticket = null;
                        }
                        _rp.CloseConnection();
                    }
                }
                catch { }
                finally
                {
                    _started = false;
                    _disposed = true;
                }
            }
        }
    }
}


