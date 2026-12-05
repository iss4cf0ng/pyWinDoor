using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace pyWinDoor
{
    internal class clsC2User : IDisposable
    {
        private bool _disposed = false;

        private Socket? m_sktSrv { get; set; }



        public clsC2User()
        {

        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // Dispose managed resource here

            }

            // Free unmanaged resources here (if any)
            _disposed = true;
        }
    }
}
