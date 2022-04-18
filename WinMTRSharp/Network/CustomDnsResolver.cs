using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace WinMTRSharp.Network
{
    /// <summary>
    /// 自定义DNS解析器
    /// </summary>
    public class CustomDnsResolver
    {
        private const int DnsPort = 53;
        private const int DefaultTimeout = 2000; // 2秒
        private readonly IPAddress _dnsServer;
        private readonly int _timeout;

        /// <summary>
        /// 预设的DNS服务器列表
        /// </summary>
        public static readonly List<IPAddress> DnsServers = new List<IPAddress>
        {
            IPAddress.Parse("114.114.114.114"),
            IPAddress.Parse("223.5.5.5"),
            IPAddress.Parse("119.29.29.29")
        };

        public CustomDnsResolver(IPAddress dnsServer, int timeout = DefaultTimeout)
        {
            _dnsServer = dnsServer ?? throw new ArgumentNullException(nameof(dnsServer));
            _timeout = timeout;
        }

        public CustomDnsResolver(string dnsServer, int timeout = DefaultTimeout)
            : this(IPAddress.Parse(dnsServer), timeout)
        {
        }

        /// <summary>
        /// 获取系统配置的DNS服务器列表（包含预设DNS）
        /// </summary>
        public static List<IPAddress> GetAllDnsServers()
        {
            List<IPAddress> allServers = new List<IPAddress>();

            try
            {
                // 获取系统配置的DNS服务器
                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.OperationalStatus == OperationalStatus.Up)
                    {
                        IPInterfaceProperties ipProps = nic.GetIPProperties();
                        foreach (IPAddress dnsAddr in ipProps.DnsAddresses)
                        {
                            if (!allServers.Contains(dnsAddr))
                            {
                                allServers.Add(dnsAddr);
                            }
                        }
                    }
                }
            }
            catch
            {
                // 获取系统DNS失败，忽略错误
            }

            // 添加预设DNS服务器
            foreach (IPAddress dns in DnsServers)
            {
                if (!allServers.Contains(dns))
                {
                    allServers.Add(dns);
                }
            }

            return allServers;
        }

        /// <summary>
        /// 创建ASN查询使用的DNS解析器（使用第一个可用的DNS服务器）
        /// </summary>
        public static CustomDnsResolver CreateAsnResolver()
        {
            var dnsServers = GetAllDnsServers();
            if (dnsServers.Count > 0)
            {
                return new CustomDnsResolver(dnsServers[0], 2000);
            }
            // 回退到使用第一个预设DNS
            return new CustomDnsResolver("114.114.114.114", 2000);
        }

        /// <summary>
        /// 查询TXT记录
        /// </summary>
        public List<string> QueryTxt(string domain)
        {
            try
            {
                byte[] response = SendDnsQuery(domain, DnsRecordType.TXT);
                if (response == null)
                    return new List<string>();

                return ParseTxtRecords(response);
            }
            catch
            {
                return new List<string>();
            }
        }

        private byte[] SendDnsQuery(string domain, DnsRecordType recordType)
        {
            try
            {
                using (UdpClient udpClient = new UdpClient())
                {
                    udpClient.Client.ReceiveTimeout = _timeout;

                    // 构造DNS查询包
                    byte[] query = BuildDnsQuery(domain, recordType);

                    // 发送查询
                    udpClient.Send(query, query.Length, new IPEndPoint(_dnsServer, DnsPort));

                    // 接收响应
                    IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, DnsPort);
                    byte[] response = udpClient.Receive(ref remoteEndPoint);

                    return response;
                }
            }
            catch
            {
                return null;
            }
        }

        private byte[] BuildDnsQuery(string domain, DnsRecordType recordType)
        {
            List<byte> query = new List<byte>();

            // DNS Header
            // Transaction ID (2 bytes) - 随机值
            Random rand = new Random();
            query.Add((byte)rand.Next(256));
            query.Add((byte)rand.Next(256));

            // Flags (2 bytes) - 标准查询
            query.Add(0x01); // QR=0, Opcode=0, AA=0, TC=0, RD=1
            query.Add(0x00); // RA=0, Z=0, RCODE=0

            // QDCOUNT (2 bytes) - 1个问题
            query.Add(0x00);
            query.Add(0x01);

            // ANCOUNT, NSCOUNT, ARCOUNT (各2 bytes) - 0
            for (int i = 0; i < 6; i++)
                query.Add(0x00);

            // Question Section
            // QNAME - 域名标签编码
            string[] labels = domain.Split('.');
            foreach (string label in labels)
            {
                byte[] labelBytes = Encoding.ASCII.GetBytes(label);
                query.Add((byte)labelBytes.Length);
                query.AddRange(labelBytes);
            }
            query.Add(0x00); // 结束标签

            // QTYPE (2 bytes)
            query.Add(0x00);
            query.Add((byte)recordType);

            // QCLASS (2 bytes) - IN (1)
            query.Add(0x00);
            query.Add(0x01);

            return query.ToArray();
        }

        private List<string> ParseTxtRecords(byte[] response)
        {
            List<string> results = new List<string>();

            try
            {
                // 跳过DNS Header (12 bytes)
                int pos = 12;

                // 跳过Question Section
                pos = SkipLabels(response, pos);
                pos += 4; // QTYPE + QCLASS

                // 检查ANCOUNT
                int anCount = (response[6] << 8) | response[7];

                // 解析Answer Section
                for (int i = 0; i < anCount && pos < response.Length; i++)
                {
                    // 跳过NAME（可能是指针）
                    if ((response[pos] & 0xC0) == 0xC0)
                    {
                        pos += 2;
                    }
                    else
                    {
                        pos = SkipLabels(response, pos);
                    }

                    // 跳过TYPE, CLASS, TTL (8 bytes)
                    pos += 8;

                    // RDLENGTH (2 bytes)
                    int rdLength = (response[pos] << 8) | response[pos + 1];
                    pos += 2;

                    // RDATA - TXT记录
                    if (pos + rdLength <= response.Length)
                    {
                        StringBuilder txtBuilder = new StringBuilder();
                        int txtPos = pos;
                        int txtEnd = pos + rdLength;

                        while (txtPos < txtEnd)
                        {
                            int length = response[txtPos];
                            txtPos++;

                            if (txtPos + length <= txtEnd)
                            {
                                txtBuilder.Append(Encoding.ASCII.GetString(response, txtPos, length));
                                txtPos += length;
                            }
                            else
                            {
                                break;
                            }
                        }

                        results.Add(txtBuilder.ToString());
                    }

                    pos += rdLength;
                }
            }
            catch
            {
                // 解析失败返回空列表
            }

            return results;
        }

        private int SkipLabels(byte[] data, int pos)
        {
            while (pos < data.Length && data[pos] != 0)
            {
                if ((data[pos] & 0xC0) == 0xC0)
                {
                    // 指针，跳过2字节
                    pos += 2;
                    break;
                }
                else
                {
                    // 标签，跳过标签长度+数据
                    int length = data[pos];
                    pos += 1 + length;
                }
            }

            if (pos < data.Length && data[pos] == 0)
                pos++;

            return pos;
        }

        private enum DnsRecordType : byte
        {
            A = 1,
            NS = 2,
            CNAME = 5,
            SOA = 6,
            PTR = 12,
            TXT = 16,
            AAAA = 28
        }
    }
}
