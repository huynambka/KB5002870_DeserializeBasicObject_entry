using System;
using System.DirectoryServices;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002118 RID: 8472
	[ClientCallableType(Name = "PrincipalInfo", ServerTypeId = "{c88e4d2e-768d-4065-9da4-d2880e08733e}", ValueObject = true)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPrincipalInfo
	{
		// Token: 0x06014C76 RID: 85110 RVA: 0x00802E10 File Offset: 0x00801010
		internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle)
			: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, false)
		{
		}

		// Token: 0x06014C77 RID: 85111 RVA: 0x00802E38 File Offset: 0x00801038
		internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, string sid)
			: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, false, sid)
		{
		}

		// Token: 0x06014C78 RID: 85112 RVA: 0x00802E60 File Offset: 0x00801060
		internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, bool isShareByEmailGuestUser)
			: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, isShareByEmailGuestUser, null)
		{
		}

		// Token: 0x06014C79 RID: 85113 RVA: 0x00802E88 File Offset: 0x00801088
		internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, bool isShareByEmailGuestUser, string sid)
			: this(matchType, principalType, loginName, principalId, email, sip, mobile, displayName, department, jobTitle, isShareByEmailGuestUser, sid, null, null)
		{
		}

		// Token: 0x06014C7A RID: 85114 RVA: 0x00802EB4 File Offset: 0x008010B4
		internal SPPrincipalInfo(MatchType matchType, SPPrincipalType principalType, string loginName, int principalId, string email, string sip, string mobile, string displayName, string department, string jobTitle, bool isShareByEmailGuestUser, string sid, string userPrincipalName, string otherMail = null)
		{
			this.m_matchType = matchType;
			this.m_principalType = principalType;
			this.m_loginName = loginName;
			this.m_principalId = principalId;
			this.m_email = email;
			this.m_sip = sip;
			this.m_mobile = mobile;
			this.m_displayName = displayName;
			this.m_department = department;
			this.m_jobTitle = jobTitle;
			this.m_isShareByEmailGuestUser = isShareByEmailGuestUser;
			this.m_sid = sid;
			this.m_userPrincipalName = userPrincipalName;
			this.m_otherMail = otherMail;
		}

		// Token: 0x170063B8 RID: 25528
		// (get) Token: 0x06014C7B RID: 85115 RVA: 0x00802F34 File Offset: 0x00801134
		// (set) Token: 0x06014C7C RID: 85116 RVA: 0x00802F3C File Offset: 0x0080113C
		internal string SID
		{
			get
			{
				return this.m_sid;
			}
			set
			{
				this.m_sid = value;
			}
		}

		// Token: 0x170063B9 RID: 25529
		// (get) Token: 0x06014C7D RID: 85117 RVA: 0x00802F45 File Offset: 0x00801145
		// (set) Token: 0x06014C7E RID: 85118 RVA: 0x00802F4D File Offset: 0x0080114D
		internal MatchType MatchType
		{
			get
			{
				return this.m_matchType;
			}
			set
			{
				this.m_matchType = value;
			}
		}

		// Token: 0x170063BA RID: 25530
		// (get) Token: 0x06014C7F RID: 85119 RVA: 0x00802F56 File Offset: 0x00801156
		internal string UserPrincipalName
		{
			get
			{
				return this.m_userPrincipalName;
			}
		}

		// Token: 0x170063BB RID: 25531
		// (get) Token: 0x06014C80 RID: 85120 RVA: 0x00802F5E File Offset: 0x0080115E
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT be a combination of more than one member of the PrincipalType enumeration. It MUST NOT be PrincipalType.All.", FixedId = "1")]
		public SPPrincipalType PrincipalType
		{
			get
			{
				return this.m_principalType;
			}
		}

		// Token: 0x170063BC RID: 25532
		// (get) Token: 0x06014C81 RID: 85121 RVA: 0x00802F66 File Offset: 0x00801166
		[ClientCallable]
		public string LoginName
		{
			get
			{
				return this.m_loginName;
			}
		}

		// Token: 0x170063BD RID: 25533
		// (get) Token: 0x06014C82 RID: 85122 RVA: 0x00802F6E File Offset: 0x0080116E
		public bool IsSharePointGroup
		{
			get
			{
				return this.PrincipalType == SPPrincipalType.SharePointGroup;
			}
		}

		// Token: 0x170063BE RID: 25534
		// (get) Token: 0x06014C83 RID: 85123 RVA: 0x00802F79 File Offset: 0x00801179
		[ClientCallable]
		public int PrincipalId
		{
			get
			{
				return this.m_principalId;
			}
		}

		// Token: 0x170063BF RID: 25535
		// (get) Token: 0x06014C84 RID: 85124 RVA: 0x00802F81 File Offset: 0x00801181
		[ClientCallable]
		public string Email
		{
			get
			{
				return this.m_email;
			}
		}

		// Token: 0x170063C0 RID: 25536
		// (get) Token: 0x06014C85 RID: 85125 RVA: 0x00802F89 File Offset: 0x00801189
		[ClientCallable]
		public string SIPAddress
		{
			get
			{
				return this.m_sip;
			}
		}

		// Token: 0x170063C1 RID: 25537
		// (get) Token: 0x06014C86 RID: 85126 RVA: 0x00802F91 File Offset: 0x00801191
		[ClientCallable]
		public string Mobile
		{
			get
			{
				return this.m_mobile;
			}
		}

		// Token: 0x170063C2 RID: 25538
		// (get) Token: 0x06014C87 RID: 85127 RVA: 0x00802F99 File Offset: 0x00801199
		[ClientCallable]
		public string DisplayName
		{
			get
			{
				return this.m_displayName;
			}
		}

		// Token: 0x170063C3 RID: 25539
		// (get) Token: 0x06014C88 RID: 85128 RVA: 0x00802FA1 File Offset: 0x008011A1
		[ClientCallable]
		public string Department
		{
			get
			{
				return this.m_department;
			}
		}

		// Token: 0x170063C4 RID: 25540
		// (get) Token: 0x06014C89 RID: 85129 RVA: 0x00802FA9 File Offset: 0x008011A9
		[ClientCallable]
		public string JobTitle
		{
			get
			{
				return this.m_jobTitle;
			}
		}

		// Token: 0x170063C5 RID: 25541
		// (get) Token: 0x06014C8A RID: 85130 RVA: 0x00802FB1 File Offset: 0x008011B1
		internal bool IsShareByEmailGuestUser
		{
			get
			{
				return this.m_isShareByEmailGuestUser;
			}
		}

		// Token: 0x170063C6 RID: 25542
		// (get) Token: 0x06014C8B RID: 85131 RVA: 0x00802FB9 File Offset: 0x008011B9
		internal string OtherMails
		{
			get
			{
				return this.m_otherMail;
			}
		}

		// Token: 0x06014C8C RID: 85132 RVA: 0x00802FC4 File Offset: 0x008011C4
		internal static SPPrincipalInfo CreateFromMembershipUser(MatchType matchType, string loginName, MembershipUser membershipUser, int principalId)
		{
			return new SPPrincipalInfo(matchType, SPPrincipalType.User, loginName, principalId, membershipUser.Email, string.Empty, string.Empty, membershipUser.UserName, string.Empty, string.Empty);
		}

		// Token: 0x06014C8D RID: 85133 RVA: 0x00802FFC File Offset: 0x008011FC
		internal static SPPrincipalInfo CreateFromAccountName(MatchType matchType, SPPrincipalType principalType, string loginName, SPPrincipal principal)
		{
			return new SPPrincipalInfo(matchType, principalType, loginName, (principal == null) ? (-1) : principal.ID, string.Empty, string.Empty, string.Empty, (principal == null) ? loginName : principal.Name, string.Empty, string.Empty);
		}

		// Token: 0x06014C8E RID: 85134 RVA: 0x00803044 File Offset: 0x00801244
		internal static SPPrincipalInfo CreateFromSPUser(SPUser user)
		{
			return new SPPrincipalInfo(MatchType.AccountName, user.PrincipalType, user.LoginName, user.ID, user.Email, string.Empty, string.Empty, user.Name, string.Empty, string.Empty, user.IsShareByEmailGuestUser);
		}

		// Token: 0x06014C8F RID: 85135 RVA: 0x00803090 File Offset: 0x00801290
		internal static SPPrincipalInfo CreateFromResultPropertyCollection(MatchType matchType, SPPrincipalType principalType, string accountName, ResultPropertyCollection props, SPUser user)
		{
			string stringProp = SPLDAP.GetStringProp(props, "mail");
			string stringProp2 = SPLDAP.GetStringProp(props, "mobile");
			string text = SPLDAP.GetStringProp(props, "displayName");
			if (string.IsNullOrEmpty(text))
			{
				text = accountName;
			}
			byte[] array = SPLDAP.GetObjectProp(props, "objectSID") as byte[];
			return new SPPrincipalInfo(matchType, principalType, accountName, (user == null) ? (-1) : user.ID, stringProp, SPLDAP.GetStringPropInProxyAddress(props, "sip:"), stringProp2, text, SPLDAP.GetStringProp(props, "department"), SPLDAP.GetStringProp(props, "title"), false, (array == null) ? "" : SPGlobal.ConvertSidToStringSid(array), SPLDAP.GetStringProp(props, "userPrincipalName"), null);
		}

		// Token: 0x06014C90 RID: 85136 RVA: 0x00803138 File Offset: 0x00801338
		internal static SPPrincipalInfo CreateFromADResult(MatchType matchType, SPPrincipalType principalType, PeopleEditor.SearchedADResult adResult)
		{
			ResultPropertyCollection adresult = adResult.ADResult;
			string text = SPLDAP.GetStringProp(adresult, "displayName");
			if (string.IsNullOrEmpty(text))
			{
				text = adResult.AccountName;
			}
			byte[] array = SPLDAP.GetObjectProp(adresult, "objectSID") as byte[];
			return new SPPrincipalInfo(matchType, principalType, adResult.AccountName, string.IsNullOrEmpty(adResult.SPUserID) ? (-1) : int.Parse(adResult.SPUserID, CultureInfo.InvariantCulture), SPLDAP.GetStringProp(adresult, "mail"), SPLDAP.GetStringPropInProxyAddress(adresult, "sip:"), SPLDAP.GetStringProp(adresult, "mobile"), text, SPLDAP.GetStringProp(adresult, "department"), SPLDAP.GetStringProp(adresult, "title"), false, (array == null) ? "" : SPGlobal.ConvertSidToStringSid(array), SPLDAP.GetStringProp(adresult, "userPrincipalName"), null);
		}

		// Token: 0x0400D850 RID: 55376
		private MatchType m_matchType;

		// Token: 0x0400D851 RID: 55377
		private SPPrincipalType m_principalType;

		// Token: 0x0400D852 RID: 55378
		private string m_loginName;

		// Token: 0x0400D853 RID: 55379
		private int m_principalId;

		// Token: 0x0400D854 RID: 55380
		private string m_email;

		// Token: 0x0400D855 RID: 55381
		private string m_mobile;

		// Token: 0x0400D856 RID: 55382
		private string m_sip;

		// Token: 0x0400D857 RID: 55383
		private string m_displayName;

		// Token: 0x0400D858 RID: 55384
		private string m_department;

		// Token: 0x0400D859 RID: 55385
		private string m_jobTitle;

		// Token: 0x0400D85A RID: 55386
		private bool m_isShareByEmailGuestUser;

		// Token: 0x0400D85B RID: 55387
		private string m_sid;

		// Token: 0x0400D85C RID: 55388
		private string m_userPrincipalName;

		// Token: 0x0400D85D RID: 55389
		private string m_otherMail;
	}
}
