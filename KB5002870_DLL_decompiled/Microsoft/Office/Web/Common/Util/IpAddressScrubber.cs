using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace Microsoft.Office.Web.Common.Util;

public class IpAddressScrubber
{
	private static readonly char[] IpAddressDelimiter = new char[1] { ',' };

	public IEnumerable<ScrubbedIpAddressResult> Scrub(string ipString)
	{
		if (string.IsNullOrWhiteSpace(ipString))
		{
			yield return new ScrubbedIpAddressResult(ipString, ParsedIpAddressType.ParseFailed);
			yield break;
		}
		string[] array = ipString.Split(IpAddressDelimiter, StringSplitOptions.None);
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array2[i].Trim();
			int num = text.IndexOf(":", StringComparison.OrdinalIgnoreCase);
			int num2 = text.IndexOf(".", StringComparison.OrdinalIgnoreCase);
			if (num2 > 0 && num > num2)
			{
				text = text.Substring(0, num);
			}
			ParsedIpAddressType ipAddressType = ParsedIpAddressType.ParseFailed;
			byte[] array3 = null;
			if (IPAddress.TryParse(text, out var address))
			{
				if (address.AddressFamily == AddressFamily.InterNetwork)
				{
					array3 = address.GetAddressBytes();
					if (!IsPrivateIPv4Address(array3))
					{
						array3[3] = 0;
					}
					ipAddressType = ParsedIpAddressType.IPv4;
				}
				else if (address.AddressFamily == AddressFamily.InterNetworkV6)
				{
					array3 = address.GetAddressBytes();
					byte[] array4 = array3;
					byte[] array5 = array3;
					byte b = 0;
					array5[15] = 0;
					array4[14] = b;
					ipAddressType = ParsedIpAddressType.IPv6;
				}
				else
				{
					ipAddressType = ParsedIpAddressType.Unknown;
				}
			}
			IPAddress result = ((array3 == null) ? null : new IPAddress(array3));
			yield return new ScrubbedIpAddressResult(text, ipAddressType, result);
		}
	}

	internal bool IsPrivateIPv4Address(byte[] bytes)
	{
		if (bytes.Length != 4)
		{
			return false;
		}
		if (bytes[0] == 10)
		{
			return true;
		}
		if (bytes[0] == 172)
		{
			if (bytes[1] >= 16)
			{
				return bytes[1] <= 31;
			}
			return false;
		}
		if (bytes[0] == 134 && bytes[1] == 170)
		{
			return true;
		}
		if (bytes[0] == 192 && bytes[1] == 168)
		{
			return true;
		}
		return false;
	}
}
