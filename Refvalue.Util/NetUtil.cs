using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Vanara.PInvoke;

namespace Refvalue.Util
{
    /// <summary>
    /// Network utilities.
    /// </summary>
    public static class NetUtil
    {
        /// <summary>
        /// Retrieves the owning process of a UDP port.
        /// </summary>
        /// <param name="port">The port</param>
        /// <returns>The process object if found; otherwise null</returns>
        public static Process? GetUdpPortProcess(int port) => GetUdpPortProcess([port]);

        /// <summary>
        /// Retrieves the owning process of several UDP ports.
        /// </summary>
        /// <param name="ports">The port collection</param>
        /// <returns>The process object if found; otherwise null</returns>
        public static Process? GetUdpPortProcess(IEnumerable<int> ports)
        {
            var portSet = ports.ToHashSet();
            var tableV4 = IpHlpApi.GetExtendedUdpTable<IpHlpApi.MIB_UDPTABLE_OWNER_PID>(IpHlpApi.UDP_TABLE_CLASS.UDP_TABLE_OWNER_PID, Ws2_32.ADDRESS_FAMILY.AF_INET);
            var tableV6 = IpHlpApi.GetExtendedUdpTable<IpHlpApi.MIB_UDP6TABLE_OWNER_PID>(IpHlpApi.UDP_TABLE_CLASS.UDP_TABLE_OWNER_PID, Ws2_32.ADDRESS_FAMILY.AF_INET6);
            var portPidPairs = tableV4
                .Select(a => new { Port = a.dwHostLocalPort, Pid = (int)a.dwOwningPid })
                .Concat(tableV6.Select(a => new { Port = a.dwHostLocalPort, Pid = (int)a.dwOwningPid }));

            return portPidPairs
                .Where(a => portSet.Contains(a.Port))
                .Select(a => Process.GetProcessById(a.Pid))
                .FirstOrDefault();
        }
    }
}
