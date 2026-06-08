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

namespace Microsoft.SharePoint.IPAddressPolicy
{
	// Token: 0x02002063 RID: 8291
	internal class SPIPAddressPolicy
	{
		// Token: 0x170061CA RID: 25034
		// (get) Token: 0x0601462C RID: 83500 RVA: 0x007E292F File Offset: 0x007E0B2F
		internal List<string> IPV4AllowList
		{
			get
			{
				return this.m_IPV4AllowList;
			}
		}

		// Token: 0x170061CB RID: 25035
		// (get) Token: 0x0601462D RID: 83501 RVA: 0x007E2937 File Offset: 0x007E0B37
		internal List<string> IPV6AllowList
		{
			get
			{
				return this.m_IPV6AllowList;
			}
		}

		// Token: 0x0601462E RID: 83502 RVA: 0x007E293F File Offset: 0x007E0B3F
		public SPIPAddressPolicy()
		{
			this.m_IPV4AllowList = new List<string>();
			this.m_IPV6AllowList = new List<string>();
		}

		// Token: 0x0601462F RID: 83503 RVA: 0x007E2968 File Offset: 0x007E0B68
		internal bool TryValidateIPAddresses(string ipAddresses)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(ipAddresses))
			{
				ULS.SendTraceTag(19997343U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "ValidateIPAddresses: null or empty argument");
				return false;
			}
			try
			{
				string[] array = ipAddresses.Split(new char[] { ',', ' ' });
				List<string> list = new List<string>(array);
				this.AddToIPList(list);
				flag = true;
				if (HttpContext.Current != null)
				{
					string text;
					if (SPIPAddressPolicy.GetIPAddress(HttpContext.Current, out text))
					{
						if (this.CheckIfIPAllowedToAccess(text))
						{
							ULS.SendTraceTag(21512342U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Administrator's IP address:'{0}' is in allow list. Letting the config change persist.", new object[] { text });
						}
						else
						{
							ULS.SendTraceTag(21512343U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Administrator's IP address:'{0}' is NOT in allow list. To prevent admin lockout, we'll reject this change.", new object[] { text });
							flag = false;
						}
					}
					else
					{
						ULS.SendTraceTag(21512344U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Unable to get administrator's IP address. Letting the config change persist.");
					}
				}
				else
				{
					ULS.SendTraceTag(21512345U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses: Unable to get HttpContext. Letting the config change persist.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19997344U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TryValidateIPAddresses exception: '{0}'.", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014630 RID: 83504 RVA: 0x007E2AA4 File Offset: 0x007E0CA4
		internal void AddToIPList(List<string> ipList)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483341U), ULSCat.msoulscat_WSS_Auth, "ipList", ipList);
			foreach (string text in ipList)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					SPIPAddressPolicy.IPAddressType ipaddressType = SPIPAddressPolicy.ValidateIP(text);
					if (SPIPAddressPolicy.IPAddressType.Invalid == ipaddressType)
					{
						SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483342U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid", new object[0]), "ipList", text);
					}
					switch (ipaddressType)
					{
					case SPIPAddressPolicy.IPAddressType.IPV4:
						list.Add(text);
						break;
					case SPIPAddressPolicy.IPAddressType.IPV4Range:
						list.Add(text);
						break;
					case SPIPAddressPolicy.IPAddressType.IPV6:
						list2.Add(text);
						break;
					case SPIPAddressPolicy.IPAddressType.IPV6Range:
						list2.Add(text);
						break;
					}
				}
			}
			if (list.Count > 0)
			{
				this.AddToIPV4AllowList(list);
			}
			if (list2.Count > 0)
			{
				this.AddToIPV6AllowList(list2);
			}
		}

		// Token: 0x06014631 RID: 83505 RVA: 0x007E2BB4 File Offset: 0x007E0DB4
		internal void AddToIPV4AllowList(List<string> listOfIPs)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483343U), ULSCat.msoulscat_WSS_Auth, "listOfIPs", listOfIPs);
			if (listOfIPs.Count == 0)
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483344U), ULSCat.msoulscat_WSS_Auth, "ipList is empty", "listOfIPs", listOfIPs);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in listOfIPs)
			{
				SPIPAddressPolicy.IPAddressType ipaddressType = SPIPAddressPolicy.ValidateIP(text);
				if (ipaddressType != SPIPAddressPolicy.IPAddressType.IPV4 && ipaddressType != SPIPAddressPolicy.IPAddressType.IPV4Range)
				{
					SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483345U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid", new object[0]), "ip", text);
				}
				stringBuilder.Append("\t" + text);
			}
			if (this.IsOverlapping(listOfIPs))
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483346U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressListHasOverlaps", new object[0]), "ipList", listOfIPs);
			}
			if (this.IsOverlapping(this.m_IPV4AllowList, listOfIPs))
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483347U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("InputIPAddressListOverlapsExistingList", new object[0]), "ipList", listOfIPs);
			}
			this.m_IPV4AllowList.AddRange(listOfIPs);
			this.m_IPV4AllowList.Sort(this.m_ipComparer);
			ULS.SendTraceTag(18483348U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "IP address access control setting: added following IPs to IPV4AllowList: {0}", new object[] { stringBuilder.ToString() });
		}

		// Token: 0x06014632 RID: 83506 RVA: 0x007E2D40 File Offset: 0x007E0F40
		internal void AddToIPV6AllowList(List<string> listOfIPs)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483349U), ULSCat.msoulscat_WSS_Auth, "ip list", listOfIPs);
			if (listOfIPs.Count == 0)
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483350U), ULSCat.msoulscat_WSS_Auth, "ip list is empty", "listOfIPs", listOfIPs);
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < listOfIPs.Count; i++)
			{
				SPIPAddressPolicy.IPAddressType ipaddressType = SPIPAddressPolicy.ValidateIP(listOfIPs[i]);
				if (ipaddressType != SPIPAddressPolicy.IPAddressType.IPV6 && ipaddressType != SPIPAddressPolicy.IPAddressType.IPV6Range)
				{
					SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483351U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid", new object[0]), "ip item", listOfIPs[i]);
				}
				listOfIPs[i] = listOfIPs[i].ToLowerInvariant();
				stringBuilder.Append("\t" + listOfIPs[i]);
			}
			if (this.IsOverlapping(listOfIPs))
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483352U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressListHasOverlaps", new object[0]), "ipList", listOfIPs);
			}
			if (this.IsOverlapping(this.m_IPV6AllowList, listOfIPs))
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483353U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("InputIPAddressListOverlapsExistingList", new object[0]), "ipList", listOfIPs);
			}
			this.m_IPV6AllowList.AddRange(listOfIPs);
			this.m_IPV6AllowList.Sort(this.m_ipComparer);
			ULS.SendTraceTag(18483354U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "IP addresses added to IPV6AllowList: {0}", new object[] { stringBuilder.ToString() });
		}

		// Token: 0x06014633 RID: 83507 RVA: 0x007E2EC8 File Offset: 0x007E10C8
		internal bool CheckIfIPAllowedToAccess(string ipToCheck)
		{
			bool flag = false;
			IPAddress ipaddress = null;
			if (IPAddress.TryParse(ipToCheck, out ipaddress))
			{
				AddressFamily addressFamily = ipaddress.AddressFamily;
				if (addressFamily != AddressFamily.InterNetwork)
				{
					if (addressFamily == AddressFamily.InterNetworkV6)
					{
						flag = this.CheckIfIPAllowedToAccess(ipToCheck, true);
					}
				}
				else
				{
					flag = this.CheckIfIPAllowedToAccess(ipToCheck, false);
				}
			}
			else
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(18483355U), ULSCat.msoulscat_WSS_Auth, SPResource.GetString("IPAddressOrRangeInvalid", new object[0]), "ipToCheck", ipToCheck);
			}
			return flag;
		}

		// Token: 0x06014634 RID: 83508 RVA: 0x007E2F38 File Offset: 0x007E1138
		internal static bool GetIPAddress(HttpContext context, out string ipAddress)
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(18490779U), ULSCat.msoulscat_WSS_Auth, "context", context);
			ipAddress = string.Empty;
			string text = context.Request.ServerVariables["REMOTE_ADDR"];
			string text2 = context.Request.Headers["X-FD-SOCKETIP"];
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(20289627U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPRequestModule.PostAuthenticateRequestHandler: IPAddressEnforcement: Rejecting the request because REMOTE_ADDR not found.");
				return false;
			}
			if (!SPIPAddressPolicy.IsEdgeRequest(text))
			{
				ipAddress = text;
				ULS.SendTraceTag(20289628U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPRequestModule.PostAuthenticateRequestHandler: IPAddressEnforcement: REMOTE-ADDR:{0} found. And this is a Non-Edge case", new object[] { text });
				return true;
			}
			if (!string.IsNullOrEmpty(text2) && !string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(18483359U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IPAddressEnforcement: X-FD-SOCKETIP:{0}, REMOTE-ADDR:{1} do not match. This is expected.", new object[] { text2, text });
				ipAddress = text2;
				return true;
			}
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(23073824U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IPAddressEnforcement: X-FD-SOCKETIP is empty. REMOTE_ADDR:{0}.", new object[] { text });
				ipAddress = text;
				return true;
			}
			ULS.SendTraceTag(23073825U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: Rejecting the request because request is suspect as it matches REMOTE_ADDR. X-FD-SOCKETIP:'{0}', REMOTE-ADDR:'{1}'.", new object[] { text2, text });
			return false;
		}

		// Token: 0x06014635 RID: 83509 RVA: 0x007E307C File Offset: 0x007E127C
		internal static bool IsEdgeRequest(string ipAddress)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20289630U), ULSCat.msoulscat_WSS_Auth, "ipAddress", ipAddress);
			if (!SPKillSwitch.IsActivated(SPIPAddressPolicy.AFDRangeKillSwitch, "01/11/2017", "SPPOP_AuthPolicyAFDRangeKillSwitch"))
			{
				foreach (string text in SPIPAddressPolicy.AFDPrefixes)
				{
					if (ipAddress.StartsWith(text))
					{
						ULS.SendTraceTag(34869702U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning TRUE for address: '{0}'.", new object[] { ipAddress });
						return true;
					}
				}
				ULS.SendTraceTag(34869703U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning FALSE for address: '{0}'.", new object[] { ipAddress });
				return false;
			}
			if (ipAddress.StartsWith("10."))
			{
				ULS.SendTraceTag(20289631U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning TRUE for address: '{0}'.", new object[] { ipAddress });
				return true;
			}
			ULS.SendTraceTag(20289632U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsEdgeRequest: returning FALSE for address: '{0}'.", new object[] { ipAddress });
			return false;
		}

		// Token: 0x06014636 RID: 83510 RVA: 0x007E3188 File Offset: 0x007E1388
		internal static bool IsInternalRequest(HttpContext context)
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(18490780U), ULSCat.msoulscat_WSS_Auth, "context", context);
			SPOriginalIssuerType sporiginalIssuerType = SPOriginalIssuerType.Unknown;
			bool flag;
			if (!SPIPAddressPolicy.GetIssuerTypeFromHttpContext(context, ref sporiginalIssuerType) && !SPIPAddressPolicy.GetIssuerTypeFromSPContext(ref sporiginalIssuerType))
			{
				ULS.SendTraceTag(22365212U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: GetIssuerType call failed. Therefore default to NOT an internal request");
				flag = false;
			}
			else if (sporiginalIssuerType == SPOriginalIssuerType.Windows)
			{
				ULS.SendTraceTag(22365213U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IPAddressEnforcement: Windows claims user. Therefore an internal request");
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(22365214U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IPAddressEnforcement: Not a Windows claims user. Therefore NOT an internal request. issuerType:'{0}'.", new object[] { sporiginalIssuerType });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014637 RID: 83511 RVA: 0x007E322C File Offset: 0x007E142C
		internal static bool GetIssuerTypeFromSPContext(ref SPOriginalIssuerType issuerType)
		{
			bool flag;
			if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null || SPContext.Current.Web == null)
			{
				ULS.SendTraceTag(22365215U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: Context not initialized or Current/Web is null.");
				issuerType = SPOriginalIssuerType.Unknown;
				flag = false;
			}
			else
			{
				SPUser currentUser = SPContext.Current.Web.CurrentUser;
				string loginName = currentUser.LoginName;
				if (SPClaimProviderManager.IsEncodedClaim(loginName))
				{
					SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(loginName);
					issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(22365216U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: IsEncodedClaim returned false. LoginName:<name>'{0}'</name>.", new object[] { loginName });
					issuerType = SPOriginalIssuerType.Unknown;
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06014638 RID: 83512 RVA: 0x007E32DC File Offset: 0x007E14DC
		internal static bool GetIssuerTypeFromHttpContext(HttpContext context, ref SPOriginalIssuerType issuerType)
		{
			issuerType = SPOriginalIssuerType.Unknown;
			bool flag;
			if (context.User != null && context.User.Identity != null && !string.IsNullOrWhiteSpace(context.User.Identity.Name) && SPClaimUserUtility.IsClaimUserNameSuffix(context.User.Identity.Name))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(context.User.Identity.Name);
				issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
				ULS.SendTraceTag(22365217U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IPAddressEnforcement: GetIssuerTypeFromHttpContext returning success");
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(22365218U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IPAddressEnforcement: One of user/identity/Name is null or not a ClaimsUserNameSuffix.");
				issuerType = SPOriginalIssuerType.Unknown;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014639 RID: 83513 RVA: 0x007E338C File Offset: 0x007E158C
		public static SPIPAddressPolicy.IPAddressType ValidateIP(string ipAddress)
		{
			if (string.IsNullOrEmpty(ipAddress))
			{
				return SPIPAddressPolicy.IPAddressType.Invalid;
			}
			if (ipAddress.Contains("/"))
			{
				return SPIPAddressPolicy.TryParseCIDR(ipAddress);
			}
			IPAddress ipaddress = null;
			return SPIPAddressPolicy.TryParseIP(ipAddress, out ipaddress);
		}

		// Token: 0x0601463A RID: 83514 RVA: 0x007E33C4 File Offset: 0x007E15C4
		private static SPIPAddressPolicy.IPAddressType TryParseCIDR(string ipRange)
		{
			string text = ipRange.Split(new char[] { '/' })[0];
			string text2 = ipRange.Split(new char[] { '/' })[1];
			ushort num = 0;
			if (!ushort.TryParse(text2, out num))
			{
				return SPIPAddressPolicy.IPAddressType.Invalid;
			}
			IPAddress ipaddress = null;
			if (SPIPAddressPolicy.TryParseIP(text, out ipaddress) == SPIPAddressPolicy.IPAddressType.IPV4)
			{
				if (num > 32)
				{
					return SPIPAddressPolicy.IPAddressType.Invalid;
				}
				if (!SPIPAddressPolicy.IsValidCIDR(ipaddress.GetAddressBytes(), (int)num))
				{
					return SPIPAddressPolicy.IPAddressType.Invalid;
				}
				return SPIPAddressPolicy.IPAddressType.IPV4Range;
			}
			else
			{
				if (SPIPAddressPolicy.TryParseIP(text, out ipaddress) != SPIPAddressPolicy.IPAddressType.IPV6)
				{
					return SPIPAddressPolicy.IPAddressType.Invalid;
				}
				if (num > 128)
				{
					return SPIPAddressPolicy.IPAddressType.Invalid;
				}
				if (!SPIPAddressPolicy.IsValidCIDR(ipaddress.GetAddressBytes(), (int)num))
				{
					return SPIPAddressPolicy.IPAddressType.Invalid;
				}
				return SPIPAddressPolicy.IPAddressType.IPV6Range;
			}
		}

		// Token: 0x0601463B RID: 83515 RVA: 0x007E3460 File Offset: 0x007E1660
		private static SPIPAddressPolicy.IPAddressType TryParseIP(string ipAddress, out IPAddress address)
		{
			if (IPAddress.TryParse(ipAddress, out address))
			{
				AddressFamily addressFamily = address.AddressFamily;
				if (addressFamily == AddressFamily.InterNetwork)
				{
					return SPIPAddressPolicy.IPAddressType.IPV4;
				}
				if (addressFamily == AddressFamily.InterNetworkV6)
				{
					return SPIPAddressPolicy.IPAddressType.IPV6;
				}
			}
			return SPIPAddressPolicy.IPAddressType.Invalid;
		}

		// Token: 0x0601463C RID: 83516 RVA: 0x007E3490 File Offset: 0x007E1690
		private static bool IsValidCIDR(byte[] ipAddress, int prefixLength)
		{
			int num = prefixLength / 8;
			int num2 = prefixLength % 8;
			for (int i = num; i < ipAddress.Length; i++)
			{
				if (i == num)
				{
					for (int j = 8 - num2; j > 0; j--)
					{
						if (((int)ipAddress[i] & (1 << j - 1)) != 0)
						{
							return false;
						}
					}
				}
				else
				{
					for (int k = 0; k < 8; k++)
					{
						if (((int)ipAddress[i] & (1 << k)) != 0)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0601463D RID: 83517 RVA: 0x007E34F8 File Offset: 0x007E16F8
		private static string GetIPRangeEnd(string ipRange)
		{
			string text = ipRange.Split(new char[] { '/' })[0];
			int num = (int)Convert.ToInt16(ipRange.Split(new char[] { '/' })[1]);
			byte[] addressBytes = IPAddress.Parse(text).GetAddressBytes();
			int num2 = num / 8;
			int num3 = num % 8;
			for (int i = num2; i < addressBytes.Length; i++)
			{
				if (i == num2)
				{
					for (int j = 8 - num3; j > 0; j--)
					{
						addressBytes[i] = (byte)((int)addressBytes[i] | (1 << j - 1));
					}
				}
				else
				{
					for (int k = 0; k < 8; k++)
					{
						addressBytes[i] = (byte)((int)addressBytes[i] | (1 << k));
					}
				}
			}
			return new IPAddress(addressBytes).ToString();
		}

		// Token: 0x0601463E RID: 83518 RVA: 0x007E35BC File Offset: 0x007E17BC
		private bool IsOverlapping(List<string> ipAllowList, string ipToCheck)
		{
			if (ipToCheck.Contains("/"))
			{
				string text = ipToCheck.Split(new char[] { '/' })[0];
				string iprangeEnd = SPIPAddressPolicy.GetIPRangeEnd(ipToCheck);
				foreach (string text2 in ipAllowList)
				{
					if (!text2.Contains("/"))
					{
						if (this.IsInIPRange(ipToCheck, text2))
						{
							return true;
						}
					}
					else
					{
						string text3 = text2.Split(new char[] { '/' })[0];
						string iprangeEnd2 = SPIPAddressPolicy.GetIPRangeEnd(text2);
						if (this.m_ipComparer.Compare(text, iprangeEnd2) < 0 && this.m_ipComparer.Compare(text3, iprangeEnd) < 0)
						{
							return true;
						}
					}
				}
				return false;
			}
			return this.IsInIPAllowedList(ipAllowList, ipToCheck);
		}

		// Token: 0x0601463F RID: 83519 RVA: 0x007E36A4 File Offset: 0x007E18A4
		private bool IsOverlapping(List<string> ipAllowList)
		{
			int count = ipAllowList.Count;
			if (count < 2)
			{
				return false;
			}
			for (int i = 0; i < count - 1; i++)
			{
				if (this.IsOverlapping(ipAllowList.GetRange(i + 1, count - i - 1), ipAllowList[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06014640 RID: 83520 RVA: 0x007E36EC File Offset: 0x007E18EC
		private bool IsOverlapping(List<string> ipAllowList, List<string> newList)
		{
			foreach (string text in newList)
			{
				if (this.IsOverlapping(ipAllowList, text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06014641 RID: 83521 RVA: 0x007E3744 File Offset: 0x007E1944
		private bool CheckIfIPAllowedToAccess(string ipToCheck, bool isIPV6)
		{
			if (!isIPV6)
			{
				return this.IsInIPAllowedList(this.IPV4AllowList, ipToCheck);
			}
			return this.IsInIPAllowedList(this.IPV6AllowList, ipToCheck);
		}

		// Token: 0x06014642 RID: 83522 RVA: 0x007E3764 File Offset: 0x007E1964
		private bool IsInIPAllowedList(List<string> ipAllowList, string ipToCheck)
		{
			if (ipAllowList == null)
			{
				return false;
			}
			int num = ipAllowList.BinarySearch(ipToCheck, this.m_ipComparer);
			if (num >= 0)
			{
				return true;
			}
			num = ~num - 1;
			return num >= 0 && this.IsInIPRange(ipAllowList[num], ipToCheck);
		}

		// Token: 0x06014643 RID: 83523 RVA: 0x007E37A4 File Offset: 0x007E19A4
		private bool IsInIPRange(string ipRange, string ipToCheck)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18490782U), ULSCat.msoulscat_WSS_Auth, "ipRange", ipRange);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18490783U), ULSCat.msoulscat_WSS_Auth, "ipToCheck", ipToCheck);
			if (!ipRange.Contains("/"))
			{
				return ipRange.Equals(ipToCheck, StringComparison.InvariantCultureIgnoreCase);
			}
			byte[] addressBytes = IPAddress.Parse(ipRange.Split(new char[] { '/' })[0]).GetAddressBytes();
			byte[] addressBytes2 = IPAddress.Parse(ipToCheck).GetAddressBytes();
			int num = 0;
			int i;
			for (i = Convert.ToInt32(ipRange.Split(new char[] { '/' })[1]); i >= 8; i -= 8)
			{
				if (addressBytes2[num] != addressBytes[num])
				{
					return false;
				}
				num++;
			}
			if (i > 0)
			{
				int num2 = (int)((byte)(~(byte)(255 >> i)));
				if (((int)addressBytes2[num] & num2) != ((int)addressBytes[num] & num2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400D54C RID: 54604
		private const string NonRoutableEdgePrefix = "10.";

		// Token: 0x0400D54D RID: 54605
		private static string[] AFDPrefixes = new string[] { "10.", "147.243." };

		// Token: 0x0400D54E RID: 54606
		private static Guid AFDRangeKillSwitch = new Guid("C2521179-8509-4699-9856-2685D23E10CF");

		// Token: 0x0400D54F RID: 54607
		private List<string> m_IPV4AllowList;

		// Token: 0x0400D550 RID: 54608
		private List<string> m_IPV6AllowList;

		// Token: 0x0400D551 RID: 54609
		private IPAddressComparer m_ipComparer = new IPAddressComparer();

		// Token: 0x02002064 RID: 8292
		internal enum IPAddressType
		{
			// Token: 0x0400D553 RID: 54611
			IPV4,
			// Token: 0x0400D554 RID: 54612
			IPV4Range,
			// Token: 0x0400D555 RID: 54613
			IPV6,
			// Token: 0x0400D556 RID: 54614
			IPV6Range,
			// Token: 0x0400D557 RID: 54615
			Invalid
		}
	}
}
