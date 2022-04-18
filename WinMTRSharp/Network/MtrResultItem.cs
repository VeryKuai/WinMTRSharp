using System;
using System.Collections.Generic;

namespace WinMTRSharp.Network
{
    class MtrResultItem
    {
        // 常量定义
        private const int MAX_STDEV_SAMPLES = 200;  // 标准差采样限制

        public int Hop { set; get; } = 0;
        public string Asn { set; get; } = string.Empty;
        public string Host { set; get; } = string.Empty;
        public string HostPtr { set; get; } = string.Empty;
        public double Loss { set; get; } = 0;
        public int Sent = 0;
        public int Recv = 0;
        public double Best { set; get; } = Double.NegativeInfinity;
        public double Avg { set; get; } = Double.NegativeInfinity;
        public double Wrst { set; get; } = Double.NegativeInfinity;
        public double Last { set; get; } = Double.NegativeInfinity;
        public double StDev { set; get; } = Double.NegativeInfinity;
        public string Geo { set; get; } = string.Empty;
        public int LoCn = 0;
        public List<double> Rtts { set; get; } = new List<double>();
        public readonly object RttsLock = new object();

        // 用于 O(1) 平均值计算的累加字段
        private double totalRtt = 0;

        // 公共方法用于添加 RTT 并更新 totalRtt
        public void AddRtt(double rtt)
        {
            lock (RttsLock)
            {
                if (Rtts.Count < MAX_STDEV_SAMPLES)
                {
                    Rtts.Add(rtt);
                    totalRtt += rtt;
                }
                else
                {
                    totalRtt -= Rtts[0];
                    Rtts.RemoveAt(0);
                    Rtts.Add(rtt);
                    totalRtt += rtt;
                }
            }
        }

        // 公共方法属性用于获取累加的总和
        public double TotalRtt
        {
            get { return totalRtt; }
        }
    }
}
