using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001372 RID: 4978
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPSecurityEventProperties : SPEventPropertiesBase, IDisposable
	{
		// Token: 0x0600C6E7 RID: 50919 RVA: 0x004FEDC8 File Offset: 0x004FCFC8
		internal SPSecurityEventProperties(SecurityEventReceiverParams securityEventParams, bool marshalOnDemand)
			: base(marshalOnDemand)
		{
			this.m_securityEventParams = securityEventParams;
			base.EventType = (SPEventReceiverType)securityEventParams.eventType;
			base.SiteId = securityEventParams.guidSiteId;
			this.m_webId = securityEventParams.guidWebId;
			this.m_groupId = securityEventParams.groupId;
			this.m_groupOwnerId = securityEventParams.groupOwnerId;
			this.m_groupNewOwnerId = securityEventParams.groupNewOwnerId;
			this.m_groupUserId = securityEventParams.groupUserId;
			this.m_roleDefinitionPermissions = (SPBasePermissions)securityEventParams.roleDefinitionPermissions;
			this.m_roleDefinitionId = securityEventParams.roleDefinitionId;
			this.m_objectType = (SPObjectType)securityEventParams.objectType;
			this.m_principalId = securityEventParams.principalId;
			if (!base.MarshalOnDemand)
			{
				this.MarshalSecurityEventProperties();
			}
		}

		// Token: 0x0600C6E8 RID: 50920 RVA: 0x004FEE80 File Offset: 0x004FD080
		private void MarshalSecurityEventProperties()
		{
			this.m_userDisplayName = this.m_securityEventParams.bstrUserDisplayName;
			this.m_userLoginName = this.m_securityEventParams.bstrUserLoginName;
			this.m_webFullPath = SPResourcePath.FromDecodedUrl(this.m_securityEventParams.bstrWebFullUrl);
			this.m_groupName = this.m_securityEventParams.bstrGroupName;
			this.m_groupUserLoginName = this.m_securityEventParams.bstrGroupUserLoginName;
			this.m_roleDefinitionName = this.m_securityEventParams.bstrRoleDefinitionName;
			this.m_scopePath = SPResourcePath.FromDecodedUrl(this.m_securityEventParams.bstrScopeUrl);
		}

		// Token: 0x0600C6E9 RID: 50921 RVA: 0x004FEF0E File Offset: 0x004FD10E
		internal override void MarshalData()
		{
			this.MarshalSecurityEventProperties();
		}

		// Token: 0x17003C2F RID: 15407
		// (get) Token: 0x0600C6EA RID: 50922 RVA: 0x004FEF16 File Offset: 0x004FD116
		public string UserDisplayName
		{
			get
			{
				if (this.m_userDisplayName == null && base.MarshalOnDemand)
				{
					this.m_userDisplayName = this.m_securityEventParams.bstrUserDisplayName;
				}
				return this.m_userDisplayName;
			}
		}

		// Token: 0x17003C30 RID: 15408
		// (get) Token: 0x0600C6EB RID: 50923 RVA: 0x004FEF3F File Offset: 0x004FD13F
		public string UserLoginName
		{
			get
			{
				if (this.m_userLoginName == null && base.MarshalOnDemand)
				{
					this.m_userLoginName = this.m_securityEventParams.bstrUserLoginName;
				}
				return this.m_userLoginName;
			}
		}

		// Token: 0x17003C31 RID: 15409
		// (get) Token: 0x0600C6EC RID: 50924 RVA: 0x004FEF68 File Offset: 0x004FD168
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x17003C32 RID: 15410
		// (get) Token: 0x0600C6ED RID: 50925 RVA: 0x004FEF70 File Offset: 0x004FD170
		[PoundPercentUnsafe(Message = "Use WebFullPath instead", ID = "3e23c62e-b393-4a54-bbe2-f25ddb94be80")]
		public string WebFullUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.WebFullPath);
			}
		}

		// Token: 0x17003C33 RID: 15411
		// (get) Token: 0x0600C6EE RID: 50926 RVA: 0x004FEF7D File Offset: 0x004FD17D
		public SPResourcePath WebFullPath
		{
			get
			{
				if (null == this.m_webFullPath && base.MarshalOnDemand)
				{
					this.m_webFullPath = SPResourcePath.FromDecodedUrl(this.m_securityEventParams.bstrWebFullUrl);
				}
				return this.m_webFullPath;
			}
		}

		// Token: 0x17003C34 RID: 15412
		// (get) Token: 0x0600C6EF RID: 50927 RVA: 0x004FEFB1 File Offset: 0x004FD1B1
		public string GroupName
		{
			get
			{
				if (this.m_groupName == null && base.MarshalOnDemand)
				{
					this.m_groupName = this.m_securityEventParams.bstrGroupName;
				}
				return this.m_groupName;
			}
		}

		// Token: 0x17003C35 RID: 15413
		// (get) Token: 0x0600C6F0 RID: 50928 RVA: 0x004FEFDA File Offset: 0x004FD1DA
		public int GroupId
		{
			get
			{
				return this.m_groupId;
			}
		}

		// Token: 0x17003C36 RID: 15414
		// (get) Token: 0x0600C6F1 RID: 50929 RVA: 0x004FEFE2 File Offset: 0x004FD1E2
		public int GroupOwnerId
		{
			get
			{
				return this.m_groupOwnerId;
			}
		}

		// Token: 0x17003C37 RID: 15415
		// (get) Token: 0x0600C6F2 RID: 50930 RVA: 0x004FEFEA File Offset: 0x004FD1EA
		public int GroupNewOwnerId
		{
			get
			{
				return this.m_groupNewOwnerId;
			}
		}

		// Token: 0x17003C38 RID: 15416
		// (get) Token: 0x0600C6F3 RID: 50931 RVA: 0x004FEFF2 File Offset: 0x004FD1F2
		public int GroupUserId
		{
			get
			{
				return this.m_groupUserId;
			}
		}

		// Token: 0x17003C39 RID: 15417
		// (get) Token: 0x0600C6F4 RID: 50932 RVA: 0x004FEFFA File Offset: 0x004FD1FA
		public string GroupUserLoginName
		{
			get
			{
				if (this.m_groupUserLoginName == null && base.MarshalOnDemand)
				{
					this.m_groupUserLoginName = this.m_securityEventParams.bstrGroupUserLoginName;
				}
				return this.m_groupUserLoginName;
			}
		}

		// Token: 0x17003C3A RID: 15418
		// (get) Token: 0x0600C6F5 RID: 50933 RVA: 0x004FF023 File Offset: 0x004FD223
		public string RoleDefinitionName
		{
			get
			{
				if (this.m_roleDefinitionName == null && base.MarshalOnDemand)
				{
					this.m_roleDefinitionName = this.m_securityEventParams.bstrRoleDefinitionName;
				}
				return this.m_roleDefinitionName;
			}
		}

		// Token: 0x17003C3B RID: 15419
		// (get) Token: 0x0600C6F6 RID: 50934 RVA: 0x004FF04C File Offset: 0x004FD24C
		public SPBasePermissions RoleDefinitionPermissions
		{
			get
			{
				return this.m_roleDefinitionPermissions;
			}
		}

		// Token: 0x17003C3C RID: 15420
		// (get) Token: 0x0600C6F7 RID: 50935 RVA: 0x004FF054 File Offset: 0x004FD254
		public int RoleDefinitionId
		{
			get
			{
				return this.m_roleDefinitionId;
			}
		}

		// Token: 0x17003C3D RID: 15421
		// (get) Token: 0x0600C6F8 RID: 50936 RVA: 0x004FF05C File Offset: 0x004FD25C
		[PoundPercentUnsafe(Message = "Use ScopePath instead", ID = "02309bd3-a4fb-47fa-97d4-f325edb85c88")]
		public string ScopeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.ScopePath);
			}
		}

		// Token: 0x17003C3E RID: 15422
		// (get) Token: 0x0600C6F9 RID: 50937 RVA: 0x004FF069 File Offset: 0x004FD269
		public SPResourcePath ScopePath
		{
			get
			{
				if (null == this.m_scopePath && base.MarshalOnDemand)
				{
					this.m_scopePath = SPResourcePath.FromDecodedUrl(this.m_securityEventParams.bstrScopeUrl);
				}
				return this.m_scopePath;
			}
		}

		// Token: 0x17003C3F RID: 15423
		// (get) Token: 0x0600C6FA RID: 50938 RVA: 0x004FF09D File Offset: 0x004FD29D
		public SPObjectType ObjectType
		{
			get
			{
				return this.m_objectType;
			}
		}

		// Token: 0x17003C40 RID: 15424
		// (get) Token: 0x0600C6FB RID: 50939 RVA: 0x004FF0A5 File Offset: 0x004FD2A5
		public int PrincipalId
		{
			get
			{
				return this.m_principalId;
			}
		}

		// Token: 0x17003C41 RID: 15425
		// (get) Token: 0x0600C6FC RID: 50940 RVA: 0x004FF0B0 File Offset: 0x004FD2B0
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null && this.WebId != Guid.Empty)
				{
					SPSite site = this.Site;
					if (site != null)
					{
						this.m_web = site.OpenWeb(this.WebId);
					}
				}
				return this.m_web;
			}
		}

		// Token: 0x17003C42 RID: 15426
		// (get) Token: 0x0600C6FD RID: 50941 RVA: 0x004FF0F9 File Offset: 0x004FD2F9
		private SPSite Site
		{
			get
			{
				if (this.m_site == null && Guid.Empty != base.SiteId)
				{
					this.m_site = new SPSite(base.SiteId);
				}
				return this.m_site;
			}
		}

		// Token: 0x0600C6FE RID: 50942 RVA: 0x004FF12C File Offset: 0x004FD32C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			try
			{
				this.InvalidateWeb();
				if (this.m_site != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPSecurityEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[] { this.m_site.Request.m_AllocationId });
					ULS.SendTraceTag(1593502U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					this.m_site.Dispose();
					this.m_site = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1066200U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
			}
		}

		// Token: 0x0600C6FF RID: 50943 RVA: 0x004FF1C8 File Offset: 0x004FD3C8
		private void InvalidateWeb()
		{
			if (this.m_web != null)
			{
				this.m_web.Dispose();
				this.m_web = null;
			}
		}

		// Token: 0x040080A5 RID: 32933
		[NonSerialized]
		private SecurityEventReceiverParams m_securityEventParams;

		// Token: 0x040080A6 RID: 32934
		private string m_userDisplayName;

		// Token: 0x040080A7 RID: 32935
		private string m_userLoginName;

		// Token: 0x040080A8 RID: 32936
		private Guid m_webId;

		// Token: 0x040080A9 RID: 32937
		private SPResourcePath m_webFullPath;

		// Token: 0x040080AA RID: 32938
		private string m_groupName;

		// Token: 0x040080AB RID: 32939
		private int m_groupId;

		// Token: 0x040080AC RID: 32940
		private int m_groupOwnerId;

		// Token: 0x040080AD RID: 32941
		private int m_groupNewOwnerId;

		// Token: 0x040080AE RID: 32942
		private int m_groupUserId;

		// Token: 0x040080AF RID: 32943
		private string m_groupUserLoginName;

		// Token: 0x040080B0 RID: 32944
		private string m_roleDefinitionName;

		// Token: 0x040080B1 RID: 32945
		private SPBasePermissions m_roleDefinitionPermissions;

		// Token: 0x040080B2 RID: 32946
		private int m_roleDefinitionId;

		// Token: 0x040080B3 RID: 32947
		private SPObjectType m_objectType;

		// Token: 0x040080B4 RID: 32948
		private SPResourcePath m_scopePath;

		// Token: 0x040080B5 RID: 32949
		private int m_principalId;

		// Token: 0x040080B6 RID: 32950
		[NonSerialized]
		private SPSite m_site;

		// Token: 0x040080B7 RID: 32951
		[NonSerialized]
		private SPWeb m_web;
	}
}
