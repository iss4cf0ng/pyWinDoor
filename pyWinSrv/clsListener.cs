using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pyWinSrv
{
    internal sealed class clsUserConnectedEventArgs : EventArgs
    {
        public string ListenerName { get; init; } = string.Empty;
        public string RemoteEndPoint { get; init; } = string.Empty;
    }

    internal sealed class clsListenerErrorEventArgs : EventArgs
    {
        public string ListenerName { get; init; } = string.Empty;
        public Exception Exception { get; init; } = default!;
    }

    internal sealed class clsCommandReceivedEventArgs : EventArgs
    {
        public string ListenerName { get; init; } = string.Empty;
        public string RemoteEndPoint { get; init; } = string.Empty;
        public byte Command { get; init; }
        public byte Parameter { get; init; }
        public List<string> Commands = new();
    }

    internal abstract class clsListener
    {
        public string m_szName { get; init; } = string.Empty;
        public int m_nPort { get; init; }
        public SrvProtocol m_srvProtocol { get; set; }
        public string m_szDescription { get; init; } = string.Empty;

        public event EventHandler<clsUserConnectedEventArgs>? UserConnected;
        public event EventHandler<clsListenerErrorEventArgs>? ListenerError;
        public event EventHandler<clsCommandReceivedEventArgs>? ReceivedCommand;

        public abstract void fnStart();

        public abstract void fnStop();

        protected virtual void OnUserConnected(string szRemoteEndPoint)
        {
            UserConnected?.Invoke(this, new clsUserConnectedEventArgs
            {
                ListenerName = m_szName,
                RemoteEndPoint = szRemoteEndPoint,
            });
        }

        protected virtual void OnListenerError(Exception ex)
        {

        }
    }
}
