using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Linq;

namespace WinMTRSharp.Network
{
    class MtrAsnPtr
    {
        private struct PtrHostType { public string Ptr; public string Host; }
        private struct AsnHostType { public string Asn; public string Host; }

        private static List<PtrHostType> ptrHosts = new List<PtrHostType>();
        private static List<AsnHostType> asnHosts = new List<AsnHostType>();
        private static readonly object ptrHostsLock = new object();
        private static readonly object asnHostsLock = new object();

        private CustomDnsResolver internalResolver;

        public MtrAsnPtr(CustomDnsResolver resolver)
        {
            internalResolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        public string ParsePtr(string host)
        {
            if (IPAddress.TryParse(host, out IPAddress ip))
            {
                lock (ptrHostsLock)
                {
                    foreach (PtrHostType ptrHost in ptrHosts)
                        if (ptrHost.Host == host) return ptrHost.Ptr;
                }

                string ptrRet = string.Empty;
                try
                {
                    IPHostEntry hostEntry = Dns.GetHostEntry(ip);
                    if (hostEntry != null && hostEntry.HostName != null)
                        ptrRet = hostEntry.HostName.Trim('.');
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"PTR 查询失败 ({host}): {ex.Message}");
                }

                if (!string.IsNullOrEmpty(ptrRet))
                {
                    lock (ptrHostsLock)
                    {
                        foreach (PtrHostType ptrHost in ptrHosts)
                            if (ptrHost.Host == host) return ptrRet;
                        PtrHostType newPtrHost = new PtrHostType { Ptr = ptrRet, Host = host };
                        ptrHosts.Add(newPtrHost);
                    }
                }
                return ptrRet;
            }
            return string.Empty;
        }

        public string ParseAsn(string host)
        {
            if (IPAddress.TryParse(host, out IPAddress ip))
            {
                string asnDomain = GetAsnLookupDomain(ip);
                if (string.IsNullOrEmpty(asnDomain)) return string.Empty;

                lock (asnHostsLock)
                {
                    foreach (AsnHostType asnHost in asnHosts)
                        if (asnHost.Host == host) return asnHost.Asn;
                }

                string asnRet = string.Empty;
                try
                {
                    List<string> txtRecords = internalResolver.QueryTxt(asnDomain);
                    if (txtRecords.Count > 0)
                    {
                        string result = txtRecords[0].Split('|')[0].Trim();
                        if (!string.IsNullOrEmpty(result)) asnRet = "AS" + result;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ASN 查询失败 ({host}): {ex.Message}");
                }

                if (!string.IsNullOrEmpty(asnRet))
                {
                    lock (asnHostsLock)
                    {
                        foreach (AsnHostType asnHost in asnHosts)
                            if (asnHost.Host == host) return asnRet;
                        AsnHostType newAsnHost = new AsnHostType { Asn = asnRet, Host = host };
                        asnHosts.Add(newAsnHost);
                    }
                }
                return asnRet;
            }
            return string.Empty;
        }

        private string GetAsnLookupDomain(IPAddress ip)
        {
            try
            {
                byte[] bytes = ip.GetAddressBytes();
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    Array.Reverse(bytes);
                    return string.Join(".", bytes) + ".origin.asn.cymru.com";
                }
                else if (ip.AddressFamily == AddressFamily.InterNetworkV6)
                {
                    var nibbles = new List<char>();
                    for (int i = bytes.Length - 1; i >= 0; i--)
                    {
                        int high = (bytes[i] >> 4) & 0x0F;
                        int low = bytes[i] & 0x0F;
                        nibbles.Add(high.ToString("x")[0]);
                        nibbles.Add(low.ToString("x")[0]);
                    }
                    return string.Join(".", nibbles) + ".origin6.asn.cymru.com";
                }
            }
            catch { }
            return string.Empty;
        }
    }
}
