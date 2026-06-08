using System.Globalization;
using System.Net;

namespace Microsoft.Office.Web.Common.Util;

public class ScrubbedIpAddressResult
{
	private const string Ipv4LogString = "UserIPv4";

	private const string Ipv6LogString = "UserIPv6";

	public string Input { get; private set; }

	public ParsedIpAddressType IpAddressType { get; private set; }

	public IPAddress Result { get; private set; }

	public ScrubbedIpAddressResult(string input, ParsedIpAddressType ipAddressType)
		: this(input, ipAddressType, null)
	{
	}

	public ScrubbedIpAddressResult(string input, ParsedIpAddressType ipAddressType, IPAddress result)
	{
		Input = input;
		IpAddressType = ipAddressType;
		Result = result;
	}

	public override string ToString()
	{
		string text = null;
		string text2 = null;
		switch (IpAddressType)
		{
		case ParsedIpAddressType.IPv4:
			text2 = "UserIPv4";
			break;
		case ParsedIpAddressType.IPv6:
			text2 = "UserIPv6";
			break;
		case ParsedIpAddressType.Unknown:
			text = "User IP Address Unknown Type";
			break;
		case ParsedIpAddressType.ParseFailed:
			text = "User IP failed to parse";
			break;
		default:
			Log.TraceTag(6320967u, (LogCategory)385, Log.Level.Error, "Unknown [ParsedIpAddressType: {0}]", IpAddressType);
			break;
		}
		if (text != null)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { text, Input });
		}
		return string.Format(CultureInfo.InvariantCulture, "User IP Address [{0}:{1}]", new object[2] { text2, Result });
	}

	public string ToShortString()
	{
		string text = null;
		switch (IpAddressType)
		{
		case ParsedIpAddressType.IPv4:
			text = "UserIPv4";
			break;
		case ParsedIpAddressType.IPv6:
			text = "UserIPv6";
			break;
		}
		if (text != null)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { text, Result });
		}
		return "Unknown";
	}
}
