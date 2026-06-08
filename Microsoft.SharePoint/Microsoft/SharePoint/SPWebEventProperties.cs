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
	// Token: 0x0200136F RID: 4975
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPWebEventProperties : SPEventPropertiesBase, IDisposable
	{
		// Token: 0x0600C6C2 RID: 50882 RVA: 0x004FE914 File Offset: 0x004FCB14
		internal SPWebEventProperties(byte[] userToken, WebEventReceiverParams webEventParams, bool marshalOnDemand)
			: base(marshalOnDemand)
		{
			this.m_webEventParams = webEventParams;
			base.EventType = (SPEventReceiverType)webEventParams.eventType;
			base.SiteId = webEventParams.guidSiteId;
			this.m_siteSubscriptionId = webEventParams.guidSiteSubscriptionId;
			if (base.EventType == SPEventReceiverType.WebAdding)
			{
				this.m_parentWebId = webEventParams.guidWebId;
				this.m_webId = Guid.Empty;
			}
			else
			{
				this.m_parentWebId = Guid.Empty;
				this.m_webId = webEventParams.guidWebId;
				if (base.EventType == SPEventReceiverType.WebDeleting || base.EventType == SPEventReceiverType.SiteDeleting)
				{
					this.m_CheckComplianceFlags = this.m_webEventParams.bCheckComplianceFlags != 0;
				}
			}
			base.CachedSubSettingFlags = webEventParams.ulCacheFlags;
			base.SetUserTokens(userToken);
			if (!base.MarshalOnDemand)
			{
				this.MarshalWebEventProperties();
			}
		}

		// Token: 0x0600C6C3 RID: 50883 RVA: 0x004FE9F0 File Offset: 0x004FCBF0
		private void MarshalWebEventProperties()
		{
			this.m_userDisplayName = this.m_webEventParams.bstrUserDisplayName;
			this.m_userLoginName = this.m_webEventParams.bstrUserLoginName;
			this.m_fullPath = SPResourcePath.FromDecodedUrl(this.m_webEventParams.bstrFullUrl);
			this.m_serverRelativePath = SPResourcePath.FromDecodedUrl(this.m_webEventParams.bstrServerRelativeUrl);
			this.m_newServerRelativePath = SPResourcePath.FromDecodedUrl(this.m_webEventParams.bstrNewServerRelativeUrl);
			this.m_strUserAgent = this.m_webEventParams.bstrUserAgent;
		}

		// Token: 0x0600C6C4 RID: 50884 RVA: 0x004FEA72 File Offset: 0x004FCC72
		internal override void MarshalData()
		{
			this.MarshalWebEventProperties();
		}

		// Token: 0x17003C20 RID: 15392
		// (get) Token: 0x0600C6C5 RID: 50885 RVA: 0x004FEA7C File Offset: 0x004FCC7C
		public SPWeb Web
		{
			get
			{
				SPResourcePath spresourcePath = ((SPEventReceiverType.WebMoved == base.EventType) ? this.NewServerRelativePath : this.ServerRelativePath);
				if (this.m_web == null && null != spresourcePath && this.Site != null)
				{
					this.m_web = this.Site.OpenWeb(SPResourcePath.GetDecodedUrlOrDefault(spresourcePath));
				}
				return this.m_web;
			}
		}

		// Token: 0x17003C21 RID: 15393
		// (get) Token: 0x0600C6C6 RID: 50886 RVA: 0x004FEADB File Offset: 0x004FCCDB
		public string UserDisplayName
		{
			get
			{
				if (this.m_userDisplayName == null && base.MarshalOnDemand)
				{
					this.m_userDisplayName = this.m_webEventParams.bstrUserDisplayName;
				}
				return this.m_userDisplayName;
			}
		}

		// Token: 0x17003C22 RID: 15394
		// (get) Token: 0x0600C6C7 RID: 50887 RVA: 0x004FEB04 File Offset: 0x004FCD04
		public string UserLoginName
		{
			get
			{
				if (this.m_userLoginName == null && base.MarshalOnDemand)
				{
					this.m_userLoginName = this.m_webEventParams.bstrUserLoginName;
				}
				return this.m_userLoginName;
			}
		}

		// Token: 0x17003C23 RID: 15395
		// (get) Token: 0x0600C6C8 RID: 50888 RVA: 0x004FEB2D File Offset: 0x004FCD2D
		internal string UserAgent
		{
			get
			{
				if (this.m_strUserAgent == null && base.MarshalOnDemand)
				{
					this.m_strUserAgent = this.m_webEventParams.bstrUserAgent;
				}
				return this.m_strUserAgent;
			}
		}

		// Token: 0x17003C24 RID: 15396
		// (get) Token: 0x0600C6C9 RID: 50889 RVA: 0x004FEB56 File Offset: 0x004FCD56
		[PoundPercentUnsafe(Message = "Use FullPath instead", ID = "f6730687-85fc-41bb-a1f9-e289836edf7d")]
		public string FullUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.FullPath);
			}
		}

		// Token: 0x17003C25 RID: 15397
		// (get) Token: 0x0600C6CA RID: 50890 RVA: 0x004FEB63 File Offset: 0x004FCD63
		public SPResourcePath FullPath
		{
			get
			{
				if (null == this.m_fullPath && base.MarshalOnDemand)
				{
					this.m_fullPath = SPResourcePath.FromDecodedUrl(this.m_webEventParams.bstrFullUrl);
				}
				return this.m_fullPath;
			}
		}

		// Token: 0x17003C26 RID: 15398
		// (get) Token: 0x0600C6CB RID: 50891 RVA: 0x004FEB97 File Offset: 0x004FCD97
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "57c07328-b0ce-4c45-910f-6a09e3685dcf")]
		public string ServerRelativeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.ServerRelativePath);
			}
		}

		// Token: 0x17003C27 RID: 15399
		// (get) Token: 0x0600C6CC RID: 50892 RVA: 0x004FEBA4 File Offset: 0x004FCDA4
		public SPResourcePath ServerRelativePath
		{
			get
			{
				if (null == this.m_serverRelativePath && base.MarshalOnDemand)
				{
					this.m_serverRelativePath = SPResourcePath.FromDecodedUrl(this.m_webEventParams.bstrServerRelativeUrl);
				}
				return this.m_serverRelativePath;
			}
		}

		// Token: 0x17003C28 RID: 15400
		// (get) Token: 0x0600C6CD RID: 50893 RVA: 0x004FEBD8 File Offset: 0x004FCDD8
		public Guid ParentWebId
		{
			get
			{
				return this.m_parentWebId;
			}
		}

		// Token: 0x17003C29 RID: 15401
		// (get) Token: 0x0600C6CE RID: 50894 RVA: 0x004FEBE0 File Offset: 0x004FCDE0
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x17003C2A RID: 15402
		// (get) Token: 0x0600C6CF RID: 50895 RVA: 0x004FEBE8 File Offset: 0x004FCDE8
		public Guid SiteSubscriptionId
		{
			get
			{
				return this.m_siteSubscriptionId;
			}
		}

		// Token: 0x17003C2B RID: 15403
		// (get) Token: 0x0600C6D0 RID: 50896 RVA: 0x004FEBF0 File Offset: 0x004FCDF0
		[PoundPercentUnsafe(Message = "Use NewServerRelativePath instead", ID = "ac7a39fd-4591-4a68-bf14-f41e5b88ed51")]
		public string NewServerRelativeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.NewServerRelativePath);
			}
		}

		// Token: 0x17003C2C RID: 15404
		// (get) Token: 0x0600C6D1 RID: 50897 RVA: 0x004FEBFD File Offset: 0x004FCDFD
		public SPResourcePath NewServerRelativePath
		{
			get
			{
				if (null == this.m_newServerRelativePath && base.MarshalOnDemand)
				{
					this.m_newServerRelativePath = SPResourcePath.FromDecodedUrl(this.m_webEventParams.bstrNewServerRelativeUrl);
				}
				return this.m_newServerRelativePath;
			}
		}

		// Token: 0x17003C2D RID: 15405
		// (get) Token: 0x0600C6D2 RID: 50898 RVA: 0x004FEC31 File Offset: 0x004FCE31
		internal bool CheckComplianceFlags
		{
			get
			{
				return this.m_CheckComplianceFlags;
			}
		}

		// Token: 0x17003C2E RID: 15406
		// (get) Token: 0x0600C6D3 RID: 50899 RVA: 0x004FEC39 File Offset: 0x004FCE39
		private SPSite Site
		{
			get
			{
				if (this.m_site == null)
				{
					this.m_site = new SPSite(this.FullPath);
				}
				return this.m_site;
			}
		}

		// Token: 0x0600C6D4 RID: 50900 RVA: 0x004FEC5C File Offset: 0x004FCE5C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			try
			{
				this.InvalidateWeb();
				if (this.m_site != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPWebEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[] { this.m_site.Request.m_AllocationId });
					ULS.SendTraceTag(1593501U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					this.m_site.Dispose();
					this.m_site = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684484721U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
			}
		}

		// Token: 0x0600C6D5 RID: 50901 RVA: 0x004FECF8 File Offset: 0x004FCEF8
		public void InvalidateWeb()
		{
			if (this.m_web != null)
			{
				this.m_web.Dispose();
				this.m_web = null;
			}
		}

		// Token: 0x04008098 RID: 32920
		[NonSerialized]
		private WebEventReceiverParams m_webEventParams;

		// Token: 0x04008099 RID: 32921
		private string m_userDisplayName;

		// Token: 0x0400809A RID: 32922
		private string m_userLoginName;

		// Token: 0x0400809B RID: 32923
		private SPResourcePath m_fullPath;

		// Token: 0x0400809C RID: 32924
		private SPResourcePath m_serverRelativePath;

		// Token: 0x0400809D RID: 32925
		private Guid m_parentWebId;

		// Token: 0x0400809E RID: 32926
		private Guid m_webId;

		// Token: 0x0400809F RID: 32927
		private SPResourcePath m_newServerRelativePath;

		// Token: 0x040080A0 RID: 32928
		private bool m_CheckComplianceFlags = true;

		// Token: 0x040080A1 RID: 32929
		private string m_strUserAgent;

		// Token: 0x040080A2 RID: 32930
		private Guid m_siteSubscriptionId;

		// Token: 0x040080A3 RID: 32931
		[NonSerialized]
		private SPSite m_site;

		// Token: 0x040080A4 RID: 32932
		[NonSerialized]
		private SPWeb m_web;
	}
}
