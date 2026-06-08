using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class CommonUtility
{
	private static readonly ULSCatBase Category = ULSCat.msoulscat_WSS_General;

	private static ULSTraceLevel HighLevel = ULSTraceLevel.High;

	private static ULSTraceLevel MediumLevel = ULSTraceLevel.Medium;

	private static ULSTraceLevel UnexpectedLevel = ULSTraceLevel.Unexpected;

	private static ULSTraceLevel VerboseLevel = ULSTraceLevel.Verbose;

	private static void SendTraceTag(uint tag, ULSCatBase category, ULSTraceLevel level, string message, params object[] data)
	{
		ULS.SendTraceTag(tag, category, level, message, data);
	}

	internal static bool IsIntranetAddress(Uri serverUrl)
	{
		IPAddress ipAddress;
		return IsIntranetAddress(serverUrl, out ipAddress);
	}

	internal static bool IsIntranetAddress(Uri serverUrl, out IPAddress ipAddress)
	{
		if (serverUrl == null || string.IsNullOrEmpty(serverUrl.Host))
		{
			SendTraceTag(0u, Category, HighLevel, "Input parameter is invalid. Server name is either null or empty");
			throw new ArgumentNullException("serverUrl");
		}
		if (serverUrl.HostNameType != UriHostNameType.IPv4 && serverUrl.HostNameType != UriHostNameType.IPv6 && serverUrl.HostNameType != UriHostNameType.Dns)
		{
			SendTraceTag(0u, Category, HighLevel, "The HostNameType of the Uri is of unsupported type. This API supports only IPV4, IPV6 and DNS type hostnametype");
			throw new ArgumentOutOfRangeException("serverUrl");
		}
		return IsIntranetAddress(serverUrl.Host, out ipAddress);
	}

	internal static bool IsIntranetAddress(string hostName)
	{
		IPAddress ipAddress;
		return IsIntranetAddress(hostName, out ipAddress);
	}

	internal static bool IsIntranetAddress(string hostName, out IPAddress ipAddress)
	{
		ipAddress = null;
		IPAddress address = null;
		List<IPAddress> list = new List<IPAddress>();
		if (string.IsNullOrEmpty(hostName))
		{
			SendTraceTag(0u, Category, HighLevel, "Input parameter is invalid. Hostname is either null or empty");
			throw new ArgumentNullException("hostName");
		}
		SendTraceTag(0u, Category, VerboseLevel, "Enter:IsIntranetAddress - Trying to find IP address of server name '{0}'.", hostName);
		if (!IPAddress.TryParse(hostName, out address))
		{
			IPAddress[] array = null;
			try
			{
				array = Dns.GetHostAddresses(hostName);
			}
			catch (SocketException ex)
			{
				SendTraceTag(0u, Category, UnexpectedLevel, "Possibly the host name '{0}' is invalid and it's could not be found. The exception is {1}", hostName, ex.ToString());
				throw;
			}
			catch (Exception ex2)
			{
				SendTraceTag(0u, Category, UnexpectedLevel, "Unknown exception has occured while trying to find IP address of server name '{0}. The exception is {1}", hostName, ex2.ToString());
				throw;
			}
			if (array != null)
			{
				bool flag = true;
				IPAddress[] array2 = array;
				foreach (IPAddress iPAddress in array2)
				{
					if (iPAddress.AddressFamily == AddressFamily.InterNetwork || iPAddress.AddressFamily == AddressFamily.InterNetworkV6)
					{
						list.Add(iPAddress);
						if (flag)
						{
							SendTraceTag(558105609u, Category, MediumLevel, "Tracking IpAddress to reuse if its valid.");
							ipAddress = iPAddress;
							break;
						}
					}
				}
			}
			if (list.Count == 0)
			{
				SendTraceTag(0u, Category, HighLevel, "The HostNameType of the Uri is of unsupported type. This API supports only IPV4 and DNS type hostnametype");
				throw new ArgumentOutOfRangeException("hostName");
			}
		}
		else
		{
			if (address.AddressFamily != AddressFamily.InterNetwork && address.AddressFamily != AddressFamily.InterNetworkV6)
			{
				SendTraceTag(0u, Category, HighLevel, "The HostNameType of the Uri is of unsupported type. This API supports only IPV4 and DNS type hostnametype");
				throw new ArgumentOutOfRangeException("hostName");
			}
			list.Add(address);
		}
		bool flag2 = false;
		foreach (IPAddress item in list)
		{
			if (item.AddressFamily == AddressFamily.InterNetwork)
			{
				uint num = CovertIPAdressToInt(item.ToString());
				if (IPAddress.IsLoopback(item))
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is a localhost address");
					flag2 = true;
					break;
				}
				if (num >= 167772160 && num <= 184549375)
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is between 10.0.0.0 - 10.255.255.255");
					flag2 = true;
					break;
				}
				if (num >= 2886729728u && num <= 2887778303u)
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is between 172.16.0.0 - 172.31.255.255");
					flag2 = true;
					break;
				}
				if (num >= 3232235520u && num <= 3232301055u)
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is between 192.168.0.0 - 192.168.255.255");
					flag2 = true;
					break;
				}
				if (num >= 3758096384u && num <= 4026531839u)
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is between 224.0.0.0 - 239.255.255.255");
					flag2 = true;
					break;
				}
			}
			else if (item.AddressFamily == AddressFamily.InterNetworkV6)
			{
				byte[] addressBytes = item.GetAddressBytes();
				if (addressBytes[0] == 252 || addressBytes[0] == 253)
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is a Unique local address and hence an intranet address");
					flag2 = true;
					break;
				}
				if (addressBytes[0] == byte.MaxValue)
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is a multicast address and hence an intranet address");
					flag2 = true;
					break;
				}
				if (IPAddress.IsLoopback(item))
				{
					SendTraceTag(0u, Category, VerboseLevel, "The input address is a loopback address and hence an intranet address");
					flag2 = true;
					break;
				}
			}
		}
		SendTraceTag(0u, Category, VerboseLevel, "Exit:IsIntranetAddress - IP address of server name '{0}' is '{1}'.", hostName, flag2 ? "found" : "not found");
		return flag2;
	}

	private static uint CovertIPAdressToInt(string ipV4AddressStr)
	{
		IPAddress iPAddress = IPAddress.Parse(ipV4AddressStr);
		if (iPAddress.AddressFamily != AddressFamily.InterNetwork)
		{
			throw new ArgumentOutOfRangeException("ipV4AddressStr");
		}
		byte[] addressBytes = iPAddress.GetAddressBytes();
		uint num = (uint)(addressBytes[0] << 24);
		num += (uint)(addressBytes[1] << 16);
		num += (uint)(addressBytes[2] << 8);
		return num + addressBytes[3];
	}
}
