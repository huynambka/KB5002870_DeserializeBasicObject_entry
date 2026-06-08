using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002120 RID: 8480
	internal class SPRoleProviderPrincipalResolver : SPPrincipalResolver
	{
		// Token: 0x06014CBA RID: 85178 RVA: 0x00803DEC File Offset: 0x00801FEC
		public SPRoleProviderPrincipalResolver(string providerName)
		{
			this.m_providerName = providerName;
		}

		// Token: 0x170063D6 RID: 25558
		// (get) Token: 0x06014CBB RID: 85179 RVA: 0x00803DFC File Offset: 0x00801FFC
		public override string Information
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "SPRoleProviderPrincipalResolver, RoleProviderNane: '{0}'", new object[] { this.m_providerName ?? string.Empty });
			}
		}

		// Token: 0x170063D7 RID: 25559
		// (get) Token: 0x06014CBC RID: 85180 RVA: 0x00803E34 File Offset: 0x00802034
		public string ProviderName
		{
			get
			{
				return this.m_providerName;
			}
		}

		// Token: 0x170063D8 RID: 25560
		// (get) Token: 0x06014CBD RID: 85181 RVA: 0x00803E3C File Offset: 0x0080203C
		public RoleProvider Provider
		{
			get
			{
				if (this.m_roleProvider == null)
				{
					this.m_roleProvider = Roles.Providers[this.ProviderName];
					if (this.m_roleProvider == null && HttpContext.Current != null)
					{
						SPUserUtility.ReportMissingProvider(this.ProviderName, true);
					}
				}
				return this.m_roleProvider;
			}
		}

		// Token: 0x06014CBE RID: 85182 RVA: 0x00803E88 File Offset: 0x00802088
		public override bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources)
		{
			return (scopes & SPPrincipalType.SecurityGroup) != SPPrincipalType.None && (sources & SPPrincipalSource.RoleProvider) != SPPrincipalSource.None && Roles.Enabled && this.Provider != null;
		}

		// Token: 0x06014CBF RID: 85183 RVA: 0x00803EA8 File Offset: 0x008020A8
		public override SPPrincipalInfo ResolvePrincipal(string input, bool inputIsEmailOnly, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer)
		{
			if (!this.SupportsPrincipal(scopes, sources))
			{
				return null;
			}
			if (inputIsEmailOnly)
			{
				return null;
			}
			int num = input.IndexOf(':');
			if (num >= 0)
			{
				if (num == input.Length - 1)
				{
					return null;
				}
				if (!SPUtility.StsCompareStrings(input.Substring(0, num), this.ProviderName))
				{
					return null;
				}
				input = input.Substring(num + 1);
				if (input.IndexOf(':') >= 0)
				{
					return null;
				}
			}
			bool flag = false;
			try
			{
				flag = this.Provider.RoleExists(input);
			}
			catch (NotImplementedException)
			{
			}
			catch (NotSupportedException)
			{
			}
			if (flag)
			{
				MatchType matchType = MatchType.AccountName;
				string text = SPUtility.FormatAccountName(this.ProviderName, input);
				SPUser spuser = null;
				if (usersContainer != null)
				{
					spuser = usersContainer.GetByLoginNoThrow(text);
				}
				if (usersContainer == null || spuser != null)
				{
					return new SPPrincipalInfo(matchType, SPPrincipalType.SecurityGroup, text, (spuser == null) ? (-1) : spuser.ID, string.Empty, string.Empty, string.Empty, input, string.Empty, string.Empty, spuser != null && spuser.IsShareByEmailGuestUser);
				}
			}
			return null;
		}

		// Token: 0x06014CC0 RID: 85184 RVA: 0x00803FB0 File Offset: 0x008021B0
		public override List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool bReachMaxCount)
		{
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			bReachMaxCount = false;
			if (!this.SupportsPrincipal(scopes, sources))
			{
				return list;
			}
			SPPrincipalInfo spprincipalInfo = this.ResolvePrincipal(input, false, SPPrincipalType.SecurityGroup, SPPrincipalSource.RoleProvider, usersContainer);
			if (spprincipalInfo != null)
			{
				list.Add(spprincipalInfo);
			}
			return list;
		}

		// Token: 0x0400D874 RID: 55412
		private string m_providerName;

		// Token: 0x0400D875 RID: 55413
		private RoleProvider m_roleProvider;
	}
}
