using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace pyWinSrv
{
    internal class clsTlsListener : clsListener
    {
        private string m_szCertPath { get; init; }
        private string m_szCertPassword { get; init; }
        private TcpListener? m_tcpListener { get; set; }
        private CancellationTokenSource? m_cts { get; set; }
        private X509Certificate2? m_serverCertificate { get; set; }

        public clsTlsListener(string szName, int nPort, string szDescription, string szCertPath, string szCertPassword)
        {
            m_szName = szName;
            m_nPort = nPort;
            m_srvProtocol = SrvProtocol.TLS;
            m_szDescription = szDescription;

            m_szCertPath = szCertPath;
            m_szCertPassword = szCertPassword;
        }

        public override async void fnStart()
        {
            try
            {
                if (!File.Exists(m_szCertPath))
                    throw new FileNotFoundException("Certificate path does not exist.", m_szCertPath);

                if (string.IsNullOrEmpty(m_szCertPassword))
                    throw new ArgumentException("Password cannot be null or empty.", nameof(m_szCertPassword));

                m_serverCertificate?.Dispose();
                m_serverCertificate = new X509Certificate2(
                    m_szCertPath,
                    m_szCertPassword,
                    X509KeyStorageFlags.EphemeralKeySet
                );

                m_cts?.Dispose();
                m_cts = new CancellationTokenSource();

                m_tcpListener?.Dispose();
                m_tcpListener = new TcpListener(IPAddress.Any, m_nPort);
                m_tcpListener.Start();

                while (!m_cts.Token.IsCancellationRequested)
                {
                    var client = await m_tcpListener.AcceptTcpClientAsync(m_cts.Token);
                    _ = fnHandleClientAsync(client, m_serverCertificate, m_cts.Token);
                }
            }
            catch (OperationCanceledException)
            {

            }
            catch (ObjectDisposedException) when (m_cts?.IsCancellationRequested == true)
            {

            }
            catch (Exception ex)
            {

            }
        }

        public override void fnStop()
        {
            try
            {
                m_cts?.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }

            m_tcpListener?.Dispose();
            m_tcpListener = null;

            m_serverCertificate?.Dispose();
            m_serverCertificate = null;

            m_cts?.Dispose();
            m_cts = null;
        }

        private async Task fnHandleClientAsync(TcpClient client, X509Certificate2 cert, CancellationToken ct)
        {
            using var tcpClient = client;
            await using var networkStream = tcpClient.GetStream();
            await using var sslStream = new SslStream(networkStream, leaveInnerStreamOpen: false);

            var serverOptions = new SslServerAuthenticationOptions
            {
                ServerCertificate = cert,
                ClientCertificateRequired = false,
                EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                CertificateRevocationCheckMode = X509RevocationMode.NoCheck
            };

            try
            {
                await sslStream.AuthenticateAsServerAsync(serverOptions, ct);

                string szEndPoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? string.Empty;
                OnUserConnected(szEndPoint);

                var streamBuffer = new clsProtocolStreamBuffer();
                byte[] abReadBuffer = new byte[4096];

                while (!ct.IsCancellationRequested)
                {
                    int nReadBytes = await sslStream.ReadAsync(abReadBuffer.AsMemory(0, abReadBuffer.Length), ct);
                    if (nReadBytes == 0)
                    {
                        // normal offline

                        break;
                    }

                    streamBuffer.Append(abReadBuffer.AsSpan(0, nReadBytes));

                    while (streamBuffer.TryDequeuePacket(out clsEZProtocol? packet) && packet != null)
                    {
                        await fnProcessCommandAsync(sslStream, packet, ct);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                
            }
        }

        private async Task fnProcessCommandAsync(SslStream sslstream, clsEZProtocol packet, CancellationToken ct)
        {
            switch (packet.Command)
            {
                case 0x00:
                    // connection
                    switch (packet.Parameter)
                    {
                        case 0x00:
                            // todo: off-line
                            break;
                        case 0x01:
                            // todo: heartbleed
                            break;
                    }

                    break;
                case 0x01:
                    // RSA+AES key-exchange handler. This feature is not required for TLS listener
                    break;
                case 0x02:
                    // command

                    switch (packet.Parameter)
                    {
                        case 0x00:
                            // command handler

                            break;
                    }

                    break;
                default:
                    return;
            }
        }
    }
}
