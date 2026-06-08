using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002C4A RID: 11338
	internal static class CommonUtility
	{
		// Token: 0x0601B4B8 RID: 111800 RVA: 0x009616E1 File Offset: 0x0095F8E1
		private static void SendTraceTag(uint tag, ULSCatBase category, ULSTraceLevel level, string message, params object[] data)
		{
			ULS.SendTraceTag(tag, category, level, message, data);
		}

		// Token: 0x0601B4B9 RID: 111801 RVA: 0x009616F0 File Offset: 0x0095F8F0
		internal static bool IsIntranetAddress(Uri serverUrl)
		{
			IPAddress ipaddress;
			return CommonUtility.IsIntranetAddress(serverUrl, out ipaddress);
		}

		// Token: 0x0601B4BA RID: 111802 RVA: 0x00961708 File Offset: 0x0095F908
		internal static bool IsIntranetAddress(Uri serverUrl, out IPAddress ipAddress)
		{
			if (serverUrl == null || string.IsNullOrEmpty(serverUrl.Host))
			{
				CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.HighLevel, "Input parameter is invalid. Server name is either null or empty", new object[0]);
				throw new ArgumentNullException("serverUrl");
			}
			if (serverUrl.HostNameType != UriHostNameType.IPv4 && serverUrl.HostNameType != UriHostNameType.IPv6 && serverUrl.HostNameType != UriHostNameType.Dns)
			{
				CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.HighLevel, "The HostNameType of the Uri is of unsupported type. This API supports only IPV4, IPV6 and DNS type hostnametype", new object[0]);
				throw new ArgumentOutOfRangeException("serverUrl");
			}
			return CommonUtility.IsIntranetAddress(serverUrl.Host, out ipAddress);
		}

		// Token: 0x0601B4BB RID: 111803 RVA: 0x009617A0 File Offset: 0x0095F9A0
		internal static bool IsIntranetAddress(string hostName)
		{
			IPAddress ipaddress;
			return CommonUtility.IsIntranetAddress(hostName, out ipaddress);
		}

		// Token: 0x0601B4BC RID: 111804 RVA: 0x009617B8 File Offset: 0x0095F9B8
		internal static bool IsIntranetAddress(string hostName, out IPAddress ipAddress)
		{
			ipAddress = null;
			IPAddress ipaddress = null;
			List<IPAddress> list = new List<IPAddress>();
			if (string.IsNullOrEmpty(hostName))
			{
				CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.HighLevel, "Input parameter is invalid. Hostname is either null or empty", new object[0]);
				throw new ArgumentNullException("hostName");
			}
			CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "Enter:IsIntranetAddress - Trying to find IP address of server name '{0}'.", new object[] { hostName });
			if (!IPAddress.TryParse(hostName, out ipaddress))
			{
				IPAddress[] array = null;
				try
				{
					array = Dns.GetHostAddresses(hostName);
				}
				catch (SocketException ex)
				{
					CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.UnexpectedLevel, "Possibly the host name '{0}' is invalid and it's could not be found. The exception is {1}", new object[]
					{
						hostName,
						ex.ToString()
					});
					throw;
				}
				catch (Exception ex2)
				{
					CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.UnexpectedLevel, "Unknown exception has occured while trying to find IP address of server name '{0}. The exception is {1}", new object[]
					{
						hostName,
						ex2.ToString()
					});
					throw;
				}
				if (array != null)
				{
					bool flag = true;
					foreach (IPAddress ipaddress2 in array)
					{
						if (ipaddress2.AddressFamily == AddressFamily.InterNetwork || ipaddress2.AddressFamily == AddressFamily.InterNetworkV6)
						{
							list.Add(ipaddress2);
							if (flag)
							{
								CommonUtility.SendTraceTag(558105609U, CommonUtility.Category, CommonUtility.MediumLevel, "Tracking IpAddress to reuse if its valid.", new object[0]);
								ipAddress = ipaddress2;
								break;
							}
						}
					}
				}
				if (list.Count == 0)
				{
					CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.HighLevel, "The HostNameType of the Uri is of unsupported type. This API supports only IPV4 and DNS type hostnametype", new object[0]);
					throw new ArgumentOutOfRangeException("hostName");
				}
			}
			else
			{
				if (ipaddress.AddressFamily != AddressFamily.InterNetwork && ipaddress.AddressFamily != AddressFamily.InterNetworkV6)
				{
					CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.HighLevel, "The HostNameType of the Uri is of unsupported type. This API supports only IPV4 and DNS type hostnametype", new object[0]);
					throw new ArgumentOutOfRangeException("hostName");
				}
				list.Add(ipaddress);
			}
			bool flag2 = false;
			foreach (IPAddress ipaddress3 in list)
			{
				if (ipaddress3.AddressFamily == AddressFamily.InterNetwork)
				{
					uint num = CommonUtility.CovertIPAdressToInt(ipaddress3.ToString());
					if (IPAddress.IsLoopback(ipaddress3))
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is a localhost address", new object[0]);
						flag2 = true;
						break;
					}
					if (num >= 167772160U && num <= 184549375U)
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is between 10.0.0.0 - 10.255.255.255", new object[0]);
						flag2 = true;
						break;
					}
					if (num >= 2886729728U && num <= 2887778303U)
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is between 172.16.0.0 - 172.31.255.255", new object[0]);
						flag2 = true;
						break;
					}
					if (num >= 3232235520U && num <= 3232301055U)
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is between 192.168.0.0 - 192.168.255.255", new object[0]);
						flag2 = true;
						break;
					}
					if (num >= 3758096384U && num <= 4026531839U)
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is between 224.0.0.0 - 239.255.255.255", new object[0]);
						flag2 = true;
						break;
					}
				}
				else if (ipaddress3.AddressFamily == AddressFamily.InterNetworkV6)
				{
					byte[] addressBytes = ipaddress3.GetAddressBytes();
					if (addressBytes[0] == 252 || addressBytes[0] == 253)
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is a Unique local address and hence an intranet address", new object[0]);
						flag2 = true;
						break;
					}
					if (addressBytes[0] == 255)
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is a multicast address and hence an intranet address", new object[0]);
						flag2 = true;
						break;
					}
					if (IPAddress.IsLoopback(ipaddress3))
					{
						CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "The input address is a loopback address and hence an intranet address", new object[0]);
						flag2 = true;
						break;
					}
				}
			}
			CommonUtility.SendTraceTag(0U, CommonUtility.Category, CommonUtility.VerboseLevel, "Exit:IsIntranetAddress - IP address of server name '{0}' is '{1}'.", new object[]
			{
				hostName,
				flag2 ? "found" : "not found"
			});
			return flag2;
		}

		// Token: 0x0601B4BD RID: 111805 RVA: 0x00961BF8 File Offset: 0x0095FDF8
		private static uint CovertIPAdressToInt(string ipV4AddressStr)
		{
			IPAddress ipaddress = IPAddress.Parse(ipV4AddressStr);
			if (ipaddress.AddressFamily != AddressFamily.InterNetwork)
			{
				throw new ArgumentOutOfRangeException("ipV4AddressStr");
			}
			byte[] addressBytes = ipaddress.GetAddressBytes();
			uint num = (uint)((uint)addressBytes[0] << 24);
			num += (uint)((uint)addressBytes[1] << 16);
			num += (uint)((uint)addressBytes[2] << 8);
			return num + (uint)addressBytes[3];
		}

		// Token: 0x04011FAD RID: 73645
		private static readonly ULSCatBase Category = ULSCat.msoulscat_WSS_General;

		// Token: 0x04011FAE RID: 73646
		private static ULSTraceLevel HighLevel = ULSTraceLevel.High;

		// Token: 0x04011FAF RID: 73647
		private static ULSTraceLevel MediumLevel = ULSTraceLevel.Medium;

		// Token: 0x04011FB0 RID: 73648
		private static ULSTraceLevel UnexpectedLevel = ULSTraceLevel.Unexpected;

		// Token: 0x04011FB1 RID: 73649
		private static ULSTraceLevel VerboseLevel = ULSTraceLevel.Verbose;
	}
}
