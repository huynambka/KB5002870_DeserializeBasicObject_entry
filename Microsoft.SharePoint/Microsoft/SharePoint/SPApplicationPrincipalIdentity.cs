using System;
using System.Security.Principal;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001626 RID: 5670
	internal class SPApplicationPrincipalIdentity : IIdentity
	{
		// Token: 0x0600E713 RID: 59155 RVA: 0x005AA3CC File Offset: 0x005A85CC
		internal SPApplicationPrincipalIdentity(IIdentity applicationPrincipalIdentity, SPUserToken applicationPrincipalUserToken, SPUserToken delegatedUserToken, SPApplicationPrincipalInfoFromUserInfoTable appPrincipalInfo, ClientExternalApplicationRequestToken requestToken)
		{
			if (applicationPrincipalIdentity == null)
			{
				throw new ArgumentNullException("applicationPrincipalIdentity");
			}
			if (applicationPrincipalUserToken == null)
			{
				throw new ArgumentNullException("applicationPrincipalUserToken");
			}
			if (delegatedUserToken == null)
			{
				throw new ArgumentNullException("delegatedUserToken");
			}
			if (appPrincipalInfo == null)
			{
				throw new ArgumentNullException("appPrincipalInfo");
			}
			if (requestToken == null)
			{
				throw new ArgumentNullException("requestToken");
			}
			this.m_identity = applicationPrincipalIdentity;
			this.m_applicationPrincipalUserToken = applicationPrincipalUserToken;
			this.m_delegatedUserToken = delegatedUserToken;
			this.m_appPrincipalInfo = appPrincipalInfo;
			this.m_requestToken = requestToken;
		}

		// Token: 0x17004698 RID: 18072
		// (get) Token: 0x0600E714 RID: 59156 RVA: 0x005AA44C File Offset: 0x005A864C
		public string AuthenticationType
		{
			get
			{
				return this.m_identity.AuthenticationType;
			}
		}

		// Token: 0x17004699 RID: 18073
		// (get) Token: 0x0600E715 RID: 59157 RVA: 0x005AA459 File Offset: 0x005A8659
		public bool IsAuthenticated
		{
			get
			{
				return this.m_identity.IsAuthenticated;
			}
		}

		// Token: 0x1700469A RID: 18074
		// (get) Token: 0x0600E716 RID: 59158 RVA: 0x005AA466 File Offset: 0x005A8666
		public string Name
		{
			get
			{
				return this.m_identity.Name;
			}
		}

		// Token: 0x1700469B RID: 18075
		// (get) Token: 0x0600E717 RID: 59159 RVA: 0x005AA473 File Offset: 0x005A8673
		public string LoginName
		{
			get
			{
				if (this.m_identity is WindowsIdentity)
				{
					return this.m_identity.Name;
				}
				return SPUtility.FormatAccountName(this.m_identity.Name);
			}
		}

		// Token: 0x1700469C RID: 18076
		// (get) Token: 0x0600E718 RID: 59160 RVA: 0x005AA4A0 File Offset: 0x005A86A0
		public byte[] SystemId
		{
			get
			{
				if (this.m_systemId == null)
				{
					if (this.m_identity is WindowsIdentity)
					{
						this.m_systemId = SPSecurity.GetSidFromAccountName(this.m_identity.Name);
					}
					else
					{
						this.m_systemId = SPUtility.GetBinaryUserId(SPUtility.FormatAccountName(this.m_identity.Name));
					}
				}
				return this.m_systemId;
			}
		}

		// Token: 0x1700469D RID: 18077
		// (get) Token: 0x0600E719 RID: 59161 RVA: 0x005AA4FB File Offset: 0x005A86FB
		public SPUserToken DelegatedUserToken
		{
			get
			{
				return this.m_delegatedUserToken;
			}
		}

		// Token: 0x1700469E RID: 18078
		// (get) Token: 0x0600E71A RID: 59162 RVA: 0x005AA503 File Offset: 0x005A8703
		public SPUserToken UserToken
		{
			get
			{
				return this.m_applicationPrincipalUserToken;
			}
		}

		// Token: 0x1700469F RID: 18079
		// (get) Token: 0x0600E71B RID: 59163 RVA: 0x005AA50B File Offset: 0x005A870B
		public ClientExternalApplicationRequestToken RequestToken
		{
			get
			{
				return this.m_requestToken;
			}
		}

		// Token: 0x0600E71C RID: 59164 RVA: 0x005AA514 File Offset: 0x005A8714
		internal ApplicationPrincipalInfo ConvertToUnmanaged()
		{
			return new ApplicationPrincipalInfo
			{
				bAppUserIsActive = (this.m_appPrincipalInfo.IsActive ? 1 : 0),
				bstrAppUserEmail = this.m_appPrincipalInfo.Email,
				bstrAppUserLogin = this.LoginName,
				bstrAppUserTitle = this.m_appPrincipalInfo.Title,
				lAppUserFlags = this.m_appPrincipalInfo.Flags,
				lUserId = this.m_appPrincipalInfo.Id,
				varAppUserStsToken = this.m_appPrincipalInfo.STSToken,
				varAppUserUserToken = this.UserToken.BinaryToken
			};
		}

		// Token: 0x0400914E RID: 37198
		private IIdentity m_identity;

		// Token: 0x0400914F RID: 37199
		private SPUserToken m_delegatedUserToken;

		// Token: 0x04009150 RID: 37200
		private SPUserToken m_applicationPrincipalUserToken;

		// Token: 0x04009151 RID: 37201
		private SPApplicationPrincipalInfoFromUserInfoTable m_appPrincipalInfo;

		// Token: 0x04009152 RID: 37202
		private ClientExternalApplicationRequestToken m_requestToken;

		// Token: 0x04009153 RID: 37203
		private byte[] m_systemId;
	}
}
