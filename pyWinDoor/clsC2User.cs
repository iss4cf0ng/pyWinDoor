using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace pyWinDoor
{
    internal class clsC2User : IDisposable
    {
        /// <summary>
        /// Todo: Establish a TLS connection with the C2 server.
        /// </summary>

        private bool _disposed = false;

        private TcpClient? m_tcpClient { get; init; }

        private string m_szC2IPv4 { get; init; }
        private IPAddress m_srvIPv4 { get { return IPAddress.Parse(m_szC2IPv4); } }
        private int m_nSrvPort { get; init; }
        private string? m_szUsername { get; init; }
        private string? m_szPassword { get; init; }

        private SslStream? m_sslStream { get; set; }

        public clsC2User(string szC2IPv4, int nSrvPort, string szUsername, string szPassword)
        {
            m_szC2IPv4 = szC2IPv4;
            m_nSrvPort = nSrvPort;
            m_szUsername = szUsername;
            m_szPassword = szPassword;

            m_tcpClient = new TcpClient(szC2IPv4, nSrvPort);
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

        /// <summary>
        /// Establish TLS channel to the C2 server and initialize objects.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task fnDoConnection()
        {
            if (m_tcpClient == null)
                throw new Exception("Error: TcpClient object (m_tcpClient) is null");

            NetworkStream networkStream = m_tcpClient.GetStream();
            SslStream sslStream = new SslStream(networkStream, leaveInnerStreamOpen: false, userCertificateValidationCallback: (sender, certificate, chain, sslPolicyErrors) =>
            {
                if (sslPolicyErrors == SslPolicyErrors.None)
                    return true;

                var nonRootErrors = sslPolicyErrors & ~SslPolicyErrors.RemoteCertificateChainErrors;
                if (nonRootErrors == SslPolicyErrors.None && chain is not null)
                    return chain.ChainStatus.All(s => s.Status == System.Security.Cryptography.X509Certificates.X509ChainStatusFlags.UntrustedRoot);

                return false;
            });

            var clntOptions = new SslClientAuthenticationOptions
            {
                TargetHost = m_szC2IPv4,
                EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                CertificateRevocationCheckMode = X509RevocationMode.NoCheck
            };

            await sslStream.AuthenticateAsClientAsync(clntOptions);

            byte[] abHello = Encoding.UTF8.GetBytes("Hello");
            await sslStream.WriteAsync(abHello);
            await sslStream.FlushAsync();

            byte[] abResp = new byte[4096];
            int nRead = await sslStream.ReadAsync(abResp);

            m_sslStream = sslStream;

            MessageBox.Show(Encoding.UTF8.GetString(abResp));
        }
    }
}
