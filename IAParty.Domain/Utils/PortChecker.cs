using System.Net;
using System.Net.NetworkInformation;

namespace IAParty.Domain.Utils
{
    public static class PortChecker
    {
        public static bool IsPortInUse(int? port)
        {
            if (port is null) return false;

            IPGlobalProperties ipGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
            IPEndPoint[] tcpListeners = ipGlobalProperties.GetActiveTcpListeners();
            return tcpListeners.Any(c => c.Port == port);
        }
    }
}
