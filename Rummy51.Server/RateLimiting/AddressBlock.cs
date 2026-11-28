using System.Net;
using System.Net.Sockets;

namespace Rummy51.Server.RateLimiting;

/// <summary>
/// One requester, as far as counting goes. An IPv4 address is one. An IPv6
/// address is a single pick out of the /64 its holder was given, any other
/// of which they can take at will, so the /64 is what is counted - or one
/// machine registers as often as it likes, a fresh address each time.
/// </summary>
internal static class AddressBlock
{
    private const int PrefixBits = 64;

    public static string Of(IPAddress address)
    {
        // A dual-stack socket reports an IPv4 caller as ::ffff:a.b.c.d, which
        // would otherwise be counted apart from the same caller written plainly.
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (address.AddressFamily != AddressFamily.InterNetworkV6)
        {
            return address.ToString();
        }

        var bytes = address.GetAddressBytes();
        Array.Clear(bytes, PrefixBits / 8, bytes.Length - PrefixBits / 8);

        return $"{new IPAddress(bytes)}/{PrefixBits}";
    }
}
