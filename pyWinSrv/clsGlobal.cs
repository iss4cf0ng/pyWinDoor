using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pyWinSrv
{
    public enum SrvProtocol
    {
        TCP,
        TLS,
        DNS,
        HTTP,
        SMB,
        SMBv2,
    }

    public enum LogsType
    {
        System,
        Error,
    }

    public class clsGlobal
    {

    }

    #region typedef

    public struct tdfListener
    {
        public string szName;
        public int nPort;
        public SrvProtocol srvProtocol;

        public bool bIsNull { get { return string.IsNullOrEmpty(szName); } }
    }

    #endregion
}
