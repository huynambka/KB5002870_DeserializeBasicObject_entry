using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001710 RID: 5904
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWebInfo
	{
		// Token: 0x0600F430 RID: 62512 RVA: 0x005FA8E4 File Offset: 0x005F8AE4
		internal SPWebInfo(string title, string url, Guid id, uint language, string description, int templateid, short configid, string lastmodifiedtime, int uiVersion, int flags, string MasterUrl, string CustomMasterUrl, Guid appInstanceId, Guid siteId, Guid parentWebId, DateTime timeCreated, short dayLastAccessed)
			: this(title, url, id, language, description, templateid, configid, lastmodifiedtime, uiVersion, flags, MasterUrl, CustomMasterUrl, appInstanceId, siteId, parentWebId, timeCreated, dayLastAccessed, false, string.Empty, false, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty)
		{
		}

		// Token: 0x0600F431 RID: 62513 RVA: 0x005FA93C File Offset: 0x005F8B3C
		internal SPWebInfo(string title, string url, Guid id, uint language, string description, int templateid, short configid, string lastmodifiedtime, int uiVersion, int flags, string MasterUrl, string CustomMasterUrl, Guid appInstanceId, Guid siteId, Guid parentWebId, DateTime timeCreated, short dayLastAccessed, bool allowMUI, string alternateMUICultures, bool overwriteMUICultures, string themeDefinition, string alternateCssUrl, string customizedCss, string customJavaScriptFileUrl, string alternateHeaderUrl, string siteLogoUrl)
		{
			this.m_strTitle = title;
			this.m_strServerRelUrl = url;
			this.m_id = id;
			this.m_language = language;
			this.m_strDescription = description;
			this.m_WebTemplateId = templateid;
			this.m_ConfigurationId = configid;
			if (!string.IsNullOrEmpty(lastmodifiedtime))
			{
				this.m_LastItemModifiedDate = SPUtility.CreateDateTimeFromSqlString(lastmodifiedtime);
			}
			this.m_UIVersion = uiVersion;
			this.m_flags = flags;
			this.m_masterUrl = MasterUrl;
			this.m_customMasterUrl = CustomMasterUrl;
			this.m_appInstanceId = appInstanceId;
			this.m_siteId = siteId;
			this.m_parentWebId = parentWebId;
			this.m_timeCreated = timeCreated;
			this.m_dayLastAccessed = dayLastAccessed;
			this.m_allowMUI = allowMUI;
			this.m_alternateMUICultures = alternateMUICultures;
			this.m_overwriteMUICultures = overwriteMUICultures;
			this.m_themeDefinition = themeDefinition;
			this.m_alternateCssUrl = alternateCssUrl;
			this.m_customizedCss = customizedCss;
			this.m_customJavaScriptFileUrl = customJavaScriptFileUrl;
			this.m_alternateHeaderUrl = alternateHeaderUrl;
			this.m_siteLogoUrl = siteLogoUrl;
		}

		// Token: 0x17004B22 RID: 19234
		// (get) Token: 0x0600F432 RID: 62514 RVA: 0x005FAA2A File Offset: 0x005F8C2A
		public string Title
		{
			get
			{
				return this.m_strTitle;
			}
		}

		// Token: 0x17004B23 RID: 19235
		// (get) Token: 0x0600F433 RID: 62515 RVA: 0x005FAA32 File Offset: 0x005F8C32
		public string Description
		{
			get
			{
				return this.m_strDescription;
			}
		}

		// Token: 0x17004B24 RID: 19236
		// (get) Token: 0x0600F434 RID: 62516 RVA: 0x005FAA3A File Offset: 0x005F8C3A
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_strServerRelUrl;
			}
		}

		// Token: 0x17004B25 RID: 19237
		// (get) Token: 0x0600F435 RID: 62517 RVA: 0x005FAA42 File Offset: 0x005F8C42
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17004B26 RID: 19238
		// (get) Token: 0x0600F436 RID: 62518 RVA: 0x005FAA4A File Offset: 0x005F8C4A
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x17004B27 RID: 19239
		// (get) Token: 0x0600F437 RID: 62519 RVA: 0x005FAA52 File Offset: 0x005F8C52
		public Guid AppInstanceId
		{
			get
			{
				return this.m_appInstanceId;
			}
		}

		// Token: 0x17004B28 RID: 19240
		// (get) Token: 0x0600F438 RID: 62520 RVA: 0x005FAA5A File Offset: 0x005F8C5A
		public bool IsAppWeb
		{
			get
			{
				return this.m_appInstanceId != Guid.Empty;
			}
		}

		// Token: 0x17004B29 RID: 19241
		// (get) Token: 0x0600F439 RID: 62521 RVA: 0x005FAA6C File Offset: 0x005F8C6C
		public uint Language
		{
			get
			{
				return this.m_language;
			}
		}

		// Token: 0x17004B2A RID: 19242
		// (get) Token: 0x0600F43A RID: 62522 RVA: 0x005FAA74 File Offset: 0x005F8C74
		public int WebTemplateId
		{
			get
			{
				return this.m_WebTemplateId;
			}
		}

		// Token: 0x17004B2B RID: 19243
		// (get) Token: 0x0600F43B RID: 62523 RVA: 0x005FAA7C File Offset: 0x005F8C7C
		public short Configuration
		{
			get
			{
				return this.m_ConfigurationId;
			}
		}

		// Token: 0x17004B2C RID: 19244
		// (get) Token: 0x0600F43C RID: 62524 RVA: 0x005FAA84 File Offset: 0x005F8C84
		public DateTime LastItemModifiedDate
		{
			get
			{
				return this.m_LastItemModifiedDate;
			}
		}

		// Token: 0x17004B2D RID: 19245
		// (get) Token: 0x0600F43D RID: 62525 RVA: 0x005FAA8C File Offset: 0x005F8C8C
		public int UIVersion
		{
			get
			{
				return this.m_UIVersion;
			}
		}

		// Token: 0x17004B2E RID: 19246
		// (get) Token: 0x0600F43E RID: 62526 RVA: 0x005FAA94 File Offset: 0x005F8C94
		public bool UIVersionConfigurationEnabled
		{
			get
			{
				return (this.m_flags & 32768) == 32768;
			}
		}

		// Token: 0x17004B2F RID: 19247
		// (get) Token: 0x0600F43F RID: 62527 RVA: 0x005FAAA9 File Offset: 0x005F8CA9
		public string MasterUrl
		{
			get
			{
				return this.m_masterUrl;
			}
		}

		// Token: 0x17004B30 RID: 19248
		// (get) Token: 0x0600F440 RID: 62528 RVA: 0x005FAAB1 File Offset: 0x005F8CB1
		public string CustomMasterUrl
		{
			get
			{
				return this.m_customMasterUrl;
			}
		}

		// Token: 0x17004B31 RID: 19249
		// (get) Token: 0x0600F441 RID: 62529 RVA: 0x005FAAB9 File Offset: 0x005F8CB9
		public Guid ParentWebId
		{
			get
			{
				return this.m_parentWebId;
			}
		}

		// Token: 0x17004B32 RID: 19250
		// (get) Token: 0x0600F442 RID: 62530 RVA: 0x005FAAC1 File Offset: 0x005F8CC1
		public DateTime TimeCreated
		{
			get
			{
				return this.m_timeCreated;
			}
		}

		// Token: 0x17004B33 RID: 19251
		// (get) Token: 0x0600F443 RID: 62531 RVA: 0x005FAAC9 File Offset: 0x005F8CC9
		public short DayLastAccessed
		{
			get
			{
				return this.m_dayLastAccessed;
			}
		}

		// Token: 0x17004B34 RID: 19252
		// (get) Token: 0x0600F444 RID: 62532 RVA: 0x005FAAD1 File Offset: 0x005F8CD1
		public bool AllowMUI
		{
			get
			{
				return this.m_allowMUI;
			}
		}

		// Token: 0x17004B35 RID: 19253
		// (get) Token: 0x0600F445 RID: 62533 RVA: 0x005FAAD9 File Offset: 0x005F8CD9
		public string AlternateMUICultures
		{
			get
			{
				return this.m_alternateMUICultures;
			}
		}

		// Token: 0x17004B36 RID: 19254
		// (get) Token: 0x0600F446 RID: 62534 RVA: 0x005FAAE1 File Offset: 0x005F8CE1
		public bool OverwriteMUICultures
		{
			get
			{
				return this.m_overwriteMUICultures;
			}
		}

		// Token: 0x17004B37 RID: 19255
		// (get) Token: 0x0600F447 RID: 62535 RVA: 0x005FAAE9 File Offset: 0x005F8CE9
		public string ThemeDefinition
		{
			get
			{
				return this.m_themeDefinition;
			}
		}

		// Token: 0x17004B38 RID: 19256
		// (get) Token: 0x0600F448 RID: 62536 RVA: 0x005FAAF1 File Offset: 0x005F8CF1
		public string AlternateCssUrl
		{
			get
			{
				return this.m_alternateCssUrl;
			}
		}

		// Token: 0x17004B39 RID: 19257
		// (get) Token: 0x0600F449 RID: 62537 RVA: 0x005FAAF9 File Offset: 0x005F8CF9
		public string CustomizedCss
		{
			get
			{
				return this.m_customizedCss;
			}
		}

		// Token: 0x17004B3A RID: 19258
		// (get) Token: 0x0600F44A RID: 62538 RVA: 0x005FAB01 File Offset: 0x005F8D01
		public string CustomJavaScriptFileUrl
		{
			get
			{
				return this.m_customJavaScriptFileUrl;
			}
		}

		// Token: 0x17004B3B RID: 19259
		// (get) Token: 0x0600F44B RID: 62539 RVA: 0x005FAB09 File Offset: 0x005F8D09
		public string AlternateHeaderUrl
		{
			get
			{
				return this.m_alternateHeaderUrl;
			}
		}

		// Token: 0x17004B3C RID: 19260
		// (get) Token: 0x0600F44C RID: 62540 RVA: 0x005FAB11 File Offset: 0x005F8D11
		public string SiteLogoUrl
		{
			get
			{
				return this.m_siteLogoUrl;
			}
		}

		// Token: 0x040097A0 RID: 38816
		private string m_strTitle;

		// Token: 0x040097A1 RID: 38817
		private string m_strDescription;

		// Token: 0x040097A2 RID: 38818
		private string m_strServerRelUrl;

		// Token: 0x040097A3 RID: 38819
		private Guid m_id;

		// Token: 0x040097A4 RID: 38820
		private int m_WebTemplateId;

		// Token: 0x040097A5 RID: 38821
		private short m_ConfigurationId;

		// Token: 0x040097A6 RID: 38822
		private DateTime m_LastItemModifiedDate;

		// Token: 0x040097A7 RID: 38823
		private int m_UIVersion;

		// Token: 0x040097A8 RID: 38824
		private uint m_language;

		// Token: 0x040097A9 RID: 38825
		private int m_flags;

		// Token: 0x040097AA RID: 38826
		private string m_masterUrl;

		// Token: 0x040097AB RID: 38827
		private string m_customMasterUrl;

		// Token: 0x040097AC RID: 38828
		private Guid m_appInstanceId;

		// Token: 0x040097AD RID: 38829
		private Guid m_siteId;

		// Token: 0x040097AE RID: 38830
		private Guid m_parentWebId;

		// Token: 0x040097AF RID: 38831
		private DateTime m_timeCreated;

		// Token: 0x040097B0 RID: 38832
		private short m_dayLastAccessed;

		// Token: 0x040097B1 RID: 38833
		private bool m_allowMUI;

		// Token: 0x040097B2 RID: 38834
		private string m_alternateMUICultures;

		// Token: 0x040097B3 RID: 38835
		private bool m_overwriteMUICultures;

		// Token: 0x040097B4 RID: 38836
		private string m_themeDefinition;

		// Token: 0x040097B5 RID: 38837
		private string m_alternateCssUrl;

		// Token: 0x040097B6 RID: 38838
		private string m_customizedCss;

		// Token: 0x040097B7 RID: 38839
		private string m_customJavaScriptFileUrl;

		// Token: 0x040097B8 RID: 38840
		private string m_alternateHeaderUrl;

		// Token: 0x040097B9 RID: 38841
		private string m_siteLogoUrl;
	}
}
