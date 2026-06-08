using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200211F RID: 8479
	internal class SPMembershipProviderPrincipalResolver : SPPrincipalResolver
	{
		// Token: 0x06014CB3 RID: 85171 RVA: 0x0080398B File Offset: 0x00801B8B
		public SPMembershipProviderPrincipalResolver(string providerName)
		{
			this.m_providerName = providerName;
		}

		// Token: 0x170063D3 RID: 25555
		// (get) Token: 0x06014CB4 RID: 85172 RVA: 0x0080399C File Offset: 0x00801B9C
		public override string Information
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "SPMembershipProviderPrincipalResolver, MembershipProviderName: '{0}'", new object[] { this.m_providerName ?? string.Empty });
			}
		}

		// Token: 0x170063D4 RID: 25556
		// (get) Token: 0x06014CB5 RID: 85173 RVA: 0x008039D4 File Offset: 0x00801BD4
		public string ProviderName
		{
			get
			{
				return this.m_providerName;
			}
		}

		// Token: 0x170063D5 RID: 25557
		// (get) Token: 0x06014CB6 RID: 85174 RVA: 0x008039DC File Offset: 0x00801BDC
		public MembershipProvider Provider
		{
			get
			{
				if (this.m_membershipProvider == null)
				{
					this.m_membershipProvider = Membership.Providers[this.ProviderName];
					if (this.m_membershipProvider == null && HttpContext.Current != null)
					{
						SPUserUtility.ReportMissingProvider(this.ProviderName, false);
					}
				}
				return this.m_membershipProvider;
			}
		}

		// Token: 0x06014CB7 RID: 85175 RVA: 0x00803A28 File Offset: 0x00801C28
		public override bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources)
		{
			return (sources & SPPrincipalSource.MembershipProvider) != SPPrincipalSource.None && (scopes & SPPrincipalType.User) != SPPrincipalType.None && this.Provider != null;
		}

		// Token: 0x06014CB8 RID: 85176 RVA: 0x00803A40 File Offset: 0x00801C40
		public override SPPrincipalInfo ResolvePrincipal(string input, bool inputIsEmailOnly, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer)
		{
			if (!this.SupportsPrincipal(scopes, sources))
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
			}
			MembershipUser membershipUser = null;
			MatchType matchType = MatchType.Invalid;
			if (!inputIsEmailOnly)
			{
				try
				{
					membershipUser = this.Provider.GetUser(input, false);
				}
				catch (NotImplementedException)
				{
				}
				catch (NotSupportedException)
				{
				}
				if (membershipUser != null)
				{
					matchType = MatchType.AccountName;
				}
			}
			if (membershipUser == null)
			{
				string text = null;
				try
				{
					text = this.Provider.GetUserNameByEmail(input);
				}
				catch (NotImplementedException)
				{
				}
				catch (NotSupportedException)
				{
				}
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						membershipUser = this.Provider.GetUser(text, false);
					}
					catch (NotImplementedException)
					{
					}
					catch (NotSupportedException)
					{
					}
					if (membershipUser != null)
					{
						matchType = MatchType.EmailAddress;
					}
				}
			}
			if (membershipUser == null)
			{
				try
				{
					int num2;
					MembershipUserCollection membershipUserCollection = this.Provider.FindUsersByEmail(input, 0, 2, out num2);
					int num3 = 0;
					foreach (object obj in membershipUserCollection)
					{
						MembershipUser membershipUser2 = (MembershipUser)obj;
						membershipUser = membershipUser2;
						num3++;
						if (num3 > 1)
						{
							membershipUser = null;
							break;
						}
					}
					if (membershipUser != null)
					{
						matchType = MatchType.EmailAddress;
					}
				}
				catch (NotImplementedException)
				{
				}
				catch (NotSupportedException)
				{
				}
			}
			if (membershipUser != null)
			{
				if (membershipUser.UserName.IndexOf(':') >= 0)
				{
					return null;
				}
				SPUser spuser = null;
				string text2 = SPUtility.FormatAccountName(this.ProviderName, membershipUser.UserName);
				if (usersContainer != null)
				{
					spuser = usersContainer.GetByLoginNoThrow(text2);
				}
				if (usersContainer == null || spuser != null)
				{
					return SPPrincipalInfo.CreateFromMembershipUser(matchType, text2, membershipUser, (spuser == null) ? (-1) : spuser.ID);
				}
			}
			return null;
		}

		// Token: 0x06014CB9 RID: 85177 RVA: 0x00803C30 File Offset: 0x00801E30
		public override List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool bReachMaxCount)
		{
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			bReachMaxCount = false;
			if (!this.SupportsPrincipal(scopes, sources))
			{
				return list;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			SPPrincipalInfo spprincipalInfo = this.ResolvePrincipal(input, false, scopes, sources, usersContainer);
			if (spprincipalInfo != null)
			{
				dictionary.Add(spprincipalInfo.LoginName, null);
				list.Add(spprincipalInfo);
			}
			string membershipProviderWildCard = PeopleEditor.GetMembershipProviderWildCard(this.ProviderName);
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				MembershipUserCollection membershipUserCollection = null;
				try
				{
					switch (i)
					{
					case 0:
					{
						int num2;
						membershipUserCollection = this.Provider.FindUsersByName(input + membershipProviderWildCard, 0, maxCount + 1, out num2);
						break;
					}
					case 1:
					{
						int num2;
						membershipUserCollection = this.Provider.FindUsersByEmail(input + membershipProviderWildCard, 0, maxCount + 1, out num2);
						break;
					}
					}
				}
				catch (NotImplementedException)
				{
				}
				catch (NotSupportedException)
				{
				}
				if (membershipUserCollection != null)
				{
					foreach (object obj in membershipUserCollection)
					{
						MembershipUser membershipUser = (MembershipUser)obj;
						if (membershipUser.UserName.IndexOf(':') < 0)
						{
							string text = SPUtility.FormatAccountName(this.ProviderName, membershipUser.UserName);
							int num3 = -1;
							if (usersContainer != null)
							{
								num3 = usersContainer.TryGetIdByLogin(text);
							}
							if ((usersContainer == null || num3 != -1) && !dictionary.ContainsKey(text))
							{
								SPPrincipalInfo spprincipalInfo2 = SPPrincipalInfo.CreateFromMembershipUser(MatchType.Invalid, text, membershipUser, num3);
								list.Add(spprincipalInfo2);
								dictionary.Add(text, null);
								num++;
								if (num >= maxCount)
								{
									bReachMaxCount = true;
									break;
								}
							}
						}
					}
				}
				if (bReachMaxCount)
				{
					break;
				}
			}
			return list;
		}

		// Token: 0x0400D872 RID: 55410
		private string m_providerName;

		// Token: 0x0400D873 RID: 55411
		private MembershipProvider m_membershipProvider;
	}
}
