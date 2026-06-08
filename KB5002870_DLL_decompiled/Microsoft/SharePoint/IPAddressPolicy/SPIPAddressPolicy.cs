using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IPAddressPolicy;

internal class SPIPAddressPolicy
{
	internal enum IPAddressType
	{
		IPV4,
		IPV4Range,
		IPV6,
		IPV6Range,
		Invalid
	}

	private const string NonRoutableEdgePrefix = "10.";

	private static string[] AFDPrefixes = new string[2] { "10.", "147.243." };

	private static Guid AFDRangeKillSwitch = new Guid("C2521179-8509-4699-9856-2685D23E10CF");

	private List<string> m_IPV4AllowList;

	private List<string> m_IPV6AllowList;

	private IPAddressComparer m_ipComparer = new IPAddressComparer();

	internal List<string> IPV4AllowList => m_IPV4AllowList;

	internal List<string> IPV6AllowList => m_IPV6AllowList;

	public SPIPAddressPolicy()
	{
		m_IPV4AllowList = new List<string>();
		m_IPV6AllowList = new List<string>();
	}

	internal bool TryValidateIPAddresses(string ipAddresses)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(ipAddresses))
		{
			ULS.SendTraceTag(19997343u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "ValidateIPAddresses: null or empty argument");
			return false;
		}
		try
		{
			string[] collection = ipAddresses.Split(',', ' ');
			List<string> ipList = new List<string>(collection);
			AddToIPList(ipList);
			flag = true;
			if (HttpContext.Current != null)
			{
				if (GetIPAddress(HttpContext.Current, out var ipAddress))
				{
					if (CheckIfIPAllowedToAccess(ipAddress))
					{
						ULS.SendTraceTag(21512342u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Administrator's IP address:'{0}' is in allow list. Letting the config change persist.", ipAddress);
					}
					else
					{
						ULS.SendTraceTag(21512343u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Administrator's IP address:'{0}' is NOT in allow list. To prevent admin lockout, we'll reject this change.", ipAddress);
						flag = false;
					}
				}
				else
				{
					ULS.SendTraceTag(21512344u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Unable to get administrator's IP address. Letting the config change persist.");
				}
			}
			else
			{
				ULS.SendTraceTag(21512345u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Unable to get HttpContext. Letting the config change persist.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19997344u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses exception: '{0}'.", ex.ToString());
			flag = false;
		}
		return flag;
	}

	internal void AddToIPList(List<string> ipList)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483341u), ULSCat.msoulscat_WSS_Auth, "ipList", ipList);
		foreach (string ip in ipList)
		{
			if (!string.IsNullOrWhiteSpace(ip))
			{
				IPAddressType iPAddressType = ValidateIP(ip);
				if (IPAddressType.Invalid == iPAddressType)
				{
					SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483342u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid"), "ipList", ip);
				}
				switch (iPAddressType)
				{
				case IPAddressType.IPV4:
					list.Add(ip);
					break;
				case IPAddressType.IPV4Range:
					list.Add(ip);
					break;
				case IPAddressType.IPV6:
					list2.Add(ip);
					break;
				case IPAddressType.IPV6Range:
					list2.Add(ip);
					break;
				}
			}
		}
		if (list.Count > 0)
		{
			AddToIPV4AllowList(list);
		}
		if (list2.Count > 0)
		{
			AddToIPV6AllowList(list2);
		}
	}

	internal void AddToIPV4AllowList(List<string> listOfIPs)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483343u), ULSCat.msoulscat_WSS_Auth, "listOfIPs", listOfIPs);
		if (listOfIPs.Count == 0)
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483344u), ULSCat.msoulscat_WSS_Auth, "ipList is empty", "listOfIPs", listOfIPs);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string listOfIP in listOfIPs)
		{
			IPAddressType iPAddressType = ValidateIP(listOfIP);
			if (iPAddressType != IPAddressType.IPV4 && iPAddressType != IPAddressType.IPV4Range)
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483345u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid"), "ip", listOfIP);
			}
			stringBuilder.Append("\t" + listOfIP);
		}
		if (IsOverlapping(listOfIPs))
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483346u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressListHasOverlaps"), "ipList", listOfIPs);
		}
		if (IsOverlapping(m_IPV4AllowList, listOfIPs))
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483347u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("InputIPAddressListOverlapsExistingList"), "ipList", listOfIPs);
		}
		m_IPV4AllowList.AddRange(listOfIPs);
		m_IPV4AllowList.Sort(m_ipComparer);
		ULS.SendTraceTag(18483348u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "IP address access control setting: added following IPs to IPV4AllowList: {0}", stringBuilder.ToString());
	}

	internal void AddToIPV6AllowList(List<string> listOfIPs)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483349u), ULSCat.msoulscat_WSS_Auth, "ip list", listOfIPs);
		if (listOfIPs.Count == 0)
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483350u), ULSCat.msoulscat_WSS_Auth, "ip list is empty", "listOfIPs", listOfIPs);
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < listOfIPs.Count; i++)
		{
			IPAddressType iPAddressType = ValidateIP(listOfIPs[i]);
			if (iPAddressType != IPAddressType.IPV6 && iPAddressType != IPAddressType.IPV6Range)
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483351u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid"), "ip item", listOfIPs[i]);
			}
			listOfIPs[i] = listOfIPs[i].ToLowerInvariant();
			stringBuilder.Append("\t" + listOfIPs[i]);
		}
		if (IsOverlapping(listOfIPs))
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483352u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressListHasOverlaps"), "ipList", listOfIPs);
		}
		if (IsOverlapping(m_IPV6AllowList, listOfIPs))
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483353u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("InputIPAddressListOverlapsExistingList"), "ipList", listOfIPs);
		}
		m_IPV6AllowList.AddRange(listOfIPs);
		m_IPV6AllowList.Sort(m_ipComparer);
		ULS.SendTraceTag(18483354u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "IP addresses added to IPV6AllowList: {0}", stringBuilder.ToString());
	}

	internal bool CheckIfIPAllowedToAccess(string ipToCheck)
	{
		bool result = false;
		IPAddress address = null;
		if (IPAddress.TryParse(ipToCheck, out address))
		{
			switch (address.AddressFamily)
			{
			case AddressFamily.InterNetwork:
				result = CheckIfIPAllowedToAccess(ipToCheck, isIPV6: false);
				break;
			case AddressFamily.InterNetworkV6:
				result = CheckIfIPAllowedToAccess(ipToCheck, isIPV6: true);
				break;
			}
		}
		else
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483355u), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid"), "ipToCheck", ipToCheck);
		}
		return result;
	}

	internal static bool GetIPAddress(HttpContext context, out string ipAddress)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(18490779u), ULSCat.msoulscat_WSS_Auth, "context", context);
		ipAddress = string.Empty;
		string text = context.Request.ServerVariables["REMOTE_ADDR"];
		string text2 = context.Request.Headers["X-FD-SOCKETIP"];
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(20289627u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPRequestModule.PostAuthenticateRequestHandler: IPAddressEnforcement: Rejecting the request because REMOTE_ADDR not found.");
			return false;
		}
		if (!IsEdgeRequest(text))
		{
			ipAddress = text;
			ULS.SendTraceTag(20289628u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPRequestModule.PostAuthenticateRequestHandler: IPAddressEnforcement: REMOTE-ADDR:{0} found. And this is a Non-Edge case", text);
			return true;
		}
		if (!string.IsNullOrEmpty(text2) && !string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(18483359u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IPAddressEnforcement: X-FD-SOCKETIP:{0}, REMOTE-ADDR:{1} do not match. This is expected.", text2, text);
			ipAddress = text2;
			return true;
		}
		if (string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(23073824u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IPAddressEnforcement: X-FD-SOCKETIP is empty. REMOTE_ADDR:{0}.", text);
			ipAddress = text;
			return true;
		}
		ULS.SendTraceTag(23073825u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: Rejecting the request because request is suspect as it matches REMOTE_ADDR. X-FD-SOCKETIP:'{0}', REMOTE-ADDR:'{1}'.", text2, text);
		return false;
	}

	internal static bool IsEdgeRequest(string ipAddress)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20289630u), ULSCat.msoulscat_WSS_Auth, "ipAddress", ipAddress);
		if (SPKillSwitch.IsActivated(AFDRangeKillSwitch, "01/11/2017", "SPPOP_AuthPolicyAFDRangeKillSwitch"))
		{
			if (ipAddress.StartsWith("10."))
			{
				ULS.SendTraceTag(20289631u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning TRUE for address: '{0}'.", ipAddress);
				return true;
			}
			ULS.SendTraceTag(20289632u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning FALSE for address: '{0}'.", ipAddress);
			return false;
		}
		string[] aFDPrefixes = AFDPrefixes;
		foreach (string value in aFDPrefixes)
		{
			if (ipAddress.StartsWith(value))
			{
				ULS.SendTraceTag(34869702u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning TRUE for address: '{0}'.", ipAddress);
				return true;
			}
		}
		ULS.SendTraceTag(34869703u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning FALSE for address: '{0}'.", ipAddress);
		return false;
	}

	internal static bool IsInternalRequest(HttpContext context)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(18490780u), ULSCat.msoulscat_WSS_Auth, "context", context);
		bool flag = false;
		SPOriginalIssuerType issuerType = SPOriginalIssuerType.Unknown;
		if (!GetIssuerTypeFromHttpContext(context, ref issuerType) && !GetIssuerTypeFromSPContext(ref issuerType))
		{
			ULS.SendTraceTag(22365212u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: GetIssuerType call failed. Therefore default to NOT an internal request");
			return false;
		}
		if (issuerType == SPOriginalIssuerType.Windows)
		{
			ULS.SendTraceTag(22365213u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IPAddressEnforcement: Windows claims user. Therefore an internal request");
			return true;
		}
		ULS.SendTraceTag(22365214u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IPAddressEnforcement: Not a Windows claims user. Therefore NOT an internal request. issuerType:'{0}'.", issuerType);
		return false;
	}

	internal static bool GetIssuerTypeFromSPContext(ref SPOriginalIssuerType issuerType)
	{
		bool flag = false;
		if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null || SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(22365215u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: Context not initialized or Current/Web is null.");
			issuerType = SPOriginalIssuerType.Unknown;
			return false;
		}
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		string loginName = currentUser.LoginName;
		if (SPClaimProviderManager.IsEncodedClaim(loginName))
		{
			SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaim(loginName);
			issuerType = SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer);
			return true;
		}
		ULS.SendTraceTag(22365216u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: IsEncodedClaim returned false. LoginName:<name>'{0}'</name>.", loginName);
		issuerType = SPOriginalIssuerType.Unknown;
		return false;
	}

	internal static bool GetIssuerTypeFromHttpContext(HttpContext context, ref SPOriginalIssuerType issuerType)
	{
		bool flag = false;
		issuerType = SPOriginalIssuerType.Unknown;
		if (context.User != null && context.User.Identity != null && !string.IsNullOrWhiteSpace(context.User.Identity.Name) && SPClaimUserUtility.IsClaimUserNameSuffix(context.User.Identity.Name))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(context.User.Identity.Name);
			issuerType = SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer);
			ULS.SendTraceTag(22365217u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IPAddressEnforcement: GetIssuerTypeFromHttpContext returning success");
			return true;
		}
		ULS.SendTraceTag(22365218u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: One of user/identity/Name is null or not a ClaimsUserNameSuffix.");
		issuerType = SPOriginalIssuerType.Unknown;
		return false;
	}

	public static IPAddressType ValidateIP(string ipAddress)
	{
		if (string.IsNullOrEmpty(ipAddress))
		{
			return IPAddressType.Invalid;
		}
		if (ipAddress.Contains("/"))
		{
			return TryParseCIDR(ipAddress);
		}
		IPAddress address = null;
		return TryParseIP(ipAddress, out address);
	}

	private static IPAddressType TryParseCIDR(string ipRange)
	{
		string ipAddress = ipRange.Split('/')[0];
		string s = ipRange.Split('/')[1];
		ushort result = 0;
		if (!ushort.TryParse(s, out result))
		{
			return IPAddressType.Invalid;
		}
		IPAddress address = null;
		if (TryParseIP(ipAddress, out address) == IPAddressType.IPV4)
		{
			if (result > 32)
			{
				return IPAddressType.Invalid;
			}
			if (!IsValidCIDR(address.GetAddressBytes(), result))
			{
				return IPAddressType.Invalid;
			}
			return IPAddressType.IPV4Range;
		}
		if (TryParseIP(ipAddress, out address) == IPAddressType.IPV6)
		{
			if (result > 128)
			{
				return IPAddressType.Invalid;
			}
			if (!IsValidCIDR(address.GetAddressBytes(), result))
			{
				return IPAddressType.Invalid;
			}
			return IPAddressType.IPV6Range;
		}
		return IPAddressType.Invalid;
	}

	private static IPAddressType TryParseIP(string ipAddress, out IPAddress address)
	{
		if (IPAddress.TryParse(ipAddress, out address))
		{
			switch (address.AddressFamily)
			{
			case AddressFamily.InterNetwork:
				return IPAddressType.IPV4;
			case AddressFamily.InterNetworkV6:
				return IPAddressType.IPV6;
			}
		}
		return IPAddressType.Invalid;
	}

	private static bool IsValidCIDR(byte[] ipAddress, int prefixLength)
	{
		int num = prefixLength / 8;
		int num2 = prefixLength % 8;
		for (int i = num; i < ipAddress.Length; i++)
		{
			if (i == num)
			{
				for (int num3 = 8 - num2; num3 > 0; num3--)
				{
					if ((ipAddress[i] & (1 << num3 - 1)) != 0)
					{
						return false;
					}
				}
				continue;
			}
			for (int j = 0; j < 8; j++)
			{
				if ((ipAddress[i] & (1 << j)) != 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static string GetIPRangeEnd(string ipRange)
	{
		string ipString = ipRange.Split('/')[0];
		int num = Convert.ToInt16(ipRange.Split('/')[1]);
		byte[] addressBytes = IPAddress.Parse(ipString).GetAddressBytes();
		int num2 = num / 8;
		int num3 = num % 8;
		for (int i = num2; i < addressBytes.Length; i++)
		{
			if (i == num2)
			{
				for (int num4 = 8 - num3; num4 > 0; num4--)
				{
					addressBytes[i] = (byte)(addressBytes[i] | (1 << num4 - 1));
				}
			}
			else
			{
				for (int j = 0; j < 8; j++)
				{
					addressBytes[i] = (byte)(addressBytes[i] | (1 << j));
				}
			}
		}
		return new IPAddress(addressBytes).ToString();
	}

	private bool IsOverlapping(List<string> ipAllowList, string ipToCheck)
	{
		if (ipToCheck.Contains("/"))
		{
			string x = ipToCheck.Split('/')[0];
			string iPRangeEnd = GetIPRangeEnd(ipToCheck);
			foreach (string ipAllow in ipAllowList)
			{
				if (!ipAllow.Contains("/"))
				{
					if (IsInIPRange(ipToCheck, ipAllow))
					{
						return true;
					}
					continue;
				}
				string x2 = ipAllow.Split('/')[0];
				string iPRangeEnd2 = GetIPRangeEnd(ipAllow);
				if (m_ipComparer.Compare(x, iPRangeEnd2) < 0 && m_ipComparer.Compare(x2, iPRangeEnd) < 0)
				{
					return true;
				}
			}
			return false;
		}
		return IsInIPAllowedList(ipAllowList, ipToCheck);
	}

	private bool IsOverlapping(List<string> ipAllowList)
	{
		int count = ipAllowList.Count;
		if (count < 2)
		{
			return false;
		}
		for (int i = 0; i < count - 1; i++)
		{
			if (IsOverlapping(ipAllowList.GetRange(i + 1, count - i - 1), ipAllowList[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsOverlapping(List<string> ipAllowList, List<string> newList)
	{
		foreach (string @new in newList)
		{
			if (IsOverlapping(ipAllowList, @new))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckIfIPAllowedToAccess(string ipToCheck, bool isIPV6)
	{
		if (!isIPV6)
		{
			return IsInIPAllowedList(IPV4AllowList, ipToCheck);
		}
		return IsInIPAllowedList(IPV6AllowList, ipToCheck);
	}

	private bool IsInIPAllowedList(List<string> ipAllowList, string ipToCheck)
	{
		if (ipAllowList == null)
		{
			return false;
		}
		int num = ipAllowList.BinarySearch(ipToCheck, m_ipComparer);
		if (num >= 0)
		{
			return true;
		}
		num = ~num - 1;
		if (num >= 0)
		{
			return IsInIPRange(ipAllowList[num], ipToCheck);
		}
		return false;
	}

	private bool IsInIPRange(string ipRange, string ipToCheck)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18490782u), ULSCat.msoulscat_WSS_Auth, "ipRange", ipRange);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18490783u), ULSCat.msoulscat_WSS_Auth, "ipToCheck", ipToCheck);
		if (!ipRange.Contains("/"))
		{
			return ipRange.Equals(ipToCheck, StringComparison.InvariantCultureIgnoreCase);
		}
		byte[] addressBytes = IPAddress.Parse(ipRange.Split('/')[0]).GetAddressBytes();
		byte[] addressBytes2 = IPAddress.Parse(ipToCheck).GetAddressBytes();
		int num = 0;
		int num2;
		for (num2 = Convert.ToInt32(ipRange.Split('/')[1]); num2 >= 8; num2 -= 8)
		{
			if (addressBytes2[num] != addressBytes[num])
			{
				return false;
			}
			num++;
		}
		if (num2 > 0)
		{
			int num3 = (byte)(~(255 >> num2));
			if ((addressBytes2[num] & num3) != (addressBytes[num] & num3))
			{
				return false;
			}
		}
		return true;
	}
}
