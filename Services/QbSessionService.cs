using System;
using System.Threading;
using Interop.QBXMLRP2;

namespace MyWebApp.Services
{
    public interface IQbSessionService : IDisposable
    {
        string ProcessRequest(string qbxml);
    }

    public sealed class QbSessionService : IQbSessionService
    {
        private readonly object _syncRoot = new object();
        private RequestProcessor2 _rp;
        private string _ticket;
        private bool _started;
        private bool _disposed;

        private void EnsureStarted()
        {
            if (_started) return;
            lock (_syncRoot)
            {
                if (_started) return;
                _rp = new RequestProcessor2();
                _rp.OpenConnection("", "OrdrTakr QuickBooks Desktop Integration");
                _ticket = _rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);
                _started = true;
            }
        }

        public string ProcessRequest(string qbxml)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(QbSessionService));
            EnsureStarted();
            lock (_syncRoot)
            {
                return _rp.ProcessRequest(_ticket, qbxml);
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


