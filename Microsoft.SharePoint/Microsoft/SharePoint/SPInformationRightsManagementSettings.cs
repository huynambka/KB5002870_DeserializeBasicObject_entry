using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C1 RID: 5313
	[ClientCallableType(Name = "InformationRightsManagementSettings", ServerTypeId = "{DC0556DE-B544-4702-B2DC-9886AC31B25F}", SampleUrl = "{apiroot}/web/lists({listid})/InformationRightsManagementSettings")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPInformationRightsManagementSettings
	{
		// Token: 0x0600D764 RID: 55140 RVA: 0x005501E4 File Offset: 0x0054E3E4
		internal SPInformationRightsManagementSettings(SPList spList)
		{
			this.settingsCommon = new SPInformationRightsManagementSettingsCommon(spList);
		}

		// Token: 0x0600D765 RID: 55141 RVA: 0x005501F8 File Offset: 0x0054E3F8
		private SPInformationRightsManagementSettings()
		{
		}

		// Token: 0x170041E0 RID: 16864
		// (get) Token: 0x0600D766 RID: 55142 RVA: 0x00550200 File Offset: 0x0054E400
		// (set) Token: 0x0600D767 RID: 55143 RVA: 0x0055020D File Offset: 0x0054E40D
		[ClientCallable]
		public string PolicyTitle
		{
			get
			{
				return this.settingsCommon.PolicyTitle;
			}
			set
			{
				this.settingsCommon.PolicyTitle = value;
			}
		}

		// Token: 0x170041E1 RID: 16865
		// (get) Token: 0x0600D768 RID: 55144 RVA: 0x0055021B File Offset: 0x0054E41B
		// (set) Token: 0x0600D769 RID: 55145 RVA: 0x00550228 File Offset: 0x0054E428
		[ClientCallable]
		public string PolicyDescription
		{
			get
			{
				return this.settingsCommon.PolicyDescription;
			}
			set
			{
				this.settingsCommon.PolicyDescription = value;
			}
		}

		// Token: 0x170041E2 RID: 16866
		// (get) Token: 0x0600D76A RID: 55146 RVA: 0x00550236 File Offset: 0x0054E436
		// (set) Token: 0x0600D76B RID: 55147 RVA: 0x00550243 File Offset: 0x0054E443
		[ClientCallable]
		public bool EnableLicenseCacheExpire
		{
			get
			{
				return this.settingsCommon.EnableLicenseCacheExpire;
			}
			set
			{
				this.settingsCommon.EnableLicenseCacheExpire = value;
			}
		}

		// Token: 0x170041E3 RID: 16867
		// (get) Token: 0x0600D76C RID: 55148 RVA: 0x00550251 File Offset: 0x0054E451
		// (set) Token: 0x0600D76D RID: 55149 RVA: 0x0055025E File Offset: 0x0054E45E
		[ClientCallable]
		public int LicenseCacheExpireDays
		{
			get
			{
				return this.settingsCommon.LicenseCacheExpireDays;
			}
			set
			{
				this.settingsCommon.LicenseCacheExpireDays = value;
			}
		}

		// Token: 0x170041E4 RID: 16868
		// (get) Token: 0x0600D76E RID: 55150 RVA: 0x0055026C File Offset: 0x0054E46C
		// (set) Token: 0x0600D76F RID: 55151 RVA: 0x00550279 File Offset: 0x0054E479
		[ClientCallable]
		public bool DisableDocumentBrowserView
		{
			get
			{
				return this.settingsCommon.DisableDocumentBrowserView;
			}
			set
			{
				this.settingsCommon.DisableDocumentBrowserView = value;
			}
		}

		// Token: 0x170041E5 RID: 16869
		// (get) Token: 0x0600D770 RID: 55152 RVA: 0x00550287 File Offset: 0x0054E487
		// (set) Token: 0x0600D771 RID: 55153 RVA: 0x00550294 File Offset: 0x0054E494
		[ClientCallable]
		public bool EnableDocumentBrowserPublishingView
		{
			get
			{
				return this.settingsCommon.EnableDocumentBrowserPublishingView;
			}
			set
			{
				this.settingsCommon.EnableDocumentBrowserPublishingView = value;
			}
		}

		// Token: 0x170041E6 RID: 16870
		// (get) Token: 0x0600D772 RID: 55154 RVA: 0x005502A2 File Offset: 0x0054E4A2
		// (set) Token: 0x0600D773 RID: 55155 RVA: 0x005502AF File Offset: 0x0054E4AF
		[ClientCallable]
		public bool AllowPrint
		{
			get
			{
				return this.settingsCommon.AllowPrint;
			}
			set
			{
				this.settingsCommon.AllowPrint = value;
			}
		}

		// Token: 0x170041E7 RID: 16871
		// (get) Token: 0x0600D774 RID: 55156 RVA: 0x005502BD File Offset: 0x0054E4BD
		// (set) Token: 0x0600D775 RID: 55157 RVA: 0x005502CA File Offset: 0x0054E4CA
		[ClientCallable]
		public bool AllowScript
		{
			get
			{
				return this.settingsCommon.AllowScript;
			}
			set
			{
				this.settingsCommon.AllowScript = value;
			}
		}

		// Token: 0x170041E8 RID: 16872
		// (get) Token: 0x0600D776 RID: 55158 RVA: 0x005502D8 File Offset: 0x0054E4D8
		// (set) Token: 0x0600D777 RID: 55159 RVA: 0x005502E5 File Offset: 0x0054E4E5
		[ClientCallable]
		public bool AllowWriteCopy
		{
			get
			{
				return this.settingsCommon.AllowWriteCopy;
			}
			set
			{
				this.settingsCommon.AllowWriteCopy = value;
			}
		}

		// Token: 0x170041E9 RID: 16873
		// (get) Token: 0x0600D778 RID: 55160 RVA: 0x005502F3 File Offset: 0x0054E4F3
		// (set) Token: 0x0600D779 RID: 55161 RVA: 0x00550300 File Offset: 0x0054E500
		[ClientCallable]
		public bool EnableDocumentAccessExpire
		{
			get
			{
				return this.settingsCommon.EnableDocumentAccessExpire;
			}
			set
			{
				this.settingsCommon.EnableDocumentAccessExpire = value;
			}
		}

		// Token: 0x170041EA RID: 16874
		// (get) Token: 0x0600D77A RID: 55162 RVA: 0x0055030E File Offset: 0x0054E50E
		// (set) Token: 0x0600D77B RID: 55163 RVA: 0x0055031B File Offset: 0x0054E51B
		[ClientCallable]
		public int DocumentAccessExpireDays
		{
			get
			{
				return this.settingsCommon.DocumentAccessExpireDays;
			}
			set
			{
				this.settingsCommon.DocumentAccessExpireDays = value;
			}
		}

		// Token: 0x170041EB RID: 16875
		// (get) Token: 0x0600D77C RID: 55164 RVA: 0x00550329 File Offset: 0x0054E529
		// (set) Token: 0x0600D77D RID: 55165 RVA: 0x00550336 File Offset: 0x0054E536
		[ClientCallable]
		public bool EnableGroupProtection
		{
			get
			{
				return this.settingsCommon.EnableGroupProtection;
			}
			set
			{
				this.settingsCommon.EnableGroupProtection = value;
			}
		}

		// Token: 0x170041EC RID: 16876
		// (get) Token: 0x0600D77E RID: 55166 RVA: 0x00550344 File Offset: 0x0054E544
		// (set) Token: 0x0600D77F RID: 55167 RVA: 0x00550351 File Offset: 0x0054E551
		[ClientCallable]
		public string GroupName
		{
			get
			{
				return this.settingsCommon.GroupName;
			}
			set
			{
				this.settingsCommon.GroupName = value;
			}
		}

		// Token: 0x170041ED RID: 16877
		// (get) Token: 0x0600D780 RID: 55168 RVA: 0x0055035F File Offset: 0x0054E55F
		// (set) Token: 0x0600D781 RID: 55169 RVA: 0x0055036C File Offset: 0x0054E56C
		[ClientCallable(IsBeta = true)]
		public string TemplateId
		{
			get
			{
				return this.settingsCommon.TemplateId;
			}
			set
			{
				this.settingsCommon.TemplateId = value;
			}
		}

		// Token: 0x170041EE RID: 16878
		// (get) Token: 0x0600D782 RID: 55170 RVA: 0x0055037A File Offset: 0x0054E57A
		// (set) Token: 0x0600D783 RID: 55171 RVA: 0x00550387 File Offset: 0x0054E587
		[ClientCallable]
		public DateTime DocumentLibraryProtectionExpireDate
		{
			get
			{
				return this.settingsCommon.DocumentLibraryProtectionExpireDate;
			}
			set
			{
				this.settingsCommon.DocumentLibraryProtectionExpireDate = value;
			}
		}

		// Token: 0x170041EF RID: 16879
		// (get) Token: 0x0600D784 RID: 55172 RVA: 0x00550395 File Offset: 0x0054E595
		internal static string SupportedExtensions
		{
			get
			{
				return SPInformationRightsManagementSettingsCommon.SupportedExtensions;
			}
		}

		// Token: 0x0600D785 RID: 55173 RVA: 0x0055039C File Offset: 0x0054E59C
		[ClientCallableMethod]
		public void Reset()
		{
			this.settingsCommon.Reset();
		}

		// Token: 0x0600D786 RID: 55174 RVA: 0x005503A9 File Offset: 0x0054E5A9
		[ClientCallable]
		public void Update()
		{
			this.settingsCommon.Update();
		}

		// Token: 0x040087E3 RID: 34787
		private SPInformationRightsManagementSettingsCommon settingsCommon;
	}
}
