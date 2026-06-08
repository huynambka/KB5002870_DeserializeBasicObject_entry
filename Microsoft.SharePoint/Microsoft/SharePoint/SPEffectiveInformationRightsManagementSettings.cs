using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C4 RID: 5316
	[ClientCallableType(Name = "EffectiveInformationRightsManagementSettings", ServerTypeId = "{7763BD9A-B98E-491D-82A8-252CBF76C64E}", IsBeta = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPEffectiveInformationRightsManagementSettings
	{
		// Token: 0x0600D7C4 RID: 55236 RVA: 0x00551613 File Offset: 0x0054F813
		internal SPEffectiveInformationRightsManagementSettings(SPList spList)
		{
			this.settingsCommon = new SPInformationRightsManagementSettingsCommon(spList);
		}

		// Token: 0x0600D7C5 RID: 55237 RVA: 0x00551627 File Offset: 0x0054F827
		internal SPEffectiveInformationRightsManagementSettings(SPFile spFile, bool getDlpSettings = false)
		{
			this.settingsCommon = new SPInformationRightsManagementSettingsCommon(spFile, getDlpSettings);
		}

		// Token: 0x0600D7C6 RID: 55238 RVA: 0x0055163C File Offset: 0x0054F83C
		private SPEffectiveInformationRightsManagementSettings()
		{
		}

		// Token: 0x17004204 RID: 16900
		// (get) Token: 0x0600D7C7 RID: 55239 RVA: 0x00551644 File Offset: 0x0054F844
		[ClientCallable(IsBeta = true)]
		public bool IrmEnabled
		{
			get
			{
				return this.settingsCommon.IrmEnabled;
			}
		}

		// Token: 0x17004205 RID: 16901
		// (get) Token: 0x0600D7C8 RID: 55240 RVA: 0x00551651 File Offset: 0x0054F851
		[ClientCallable(IsBeta = true)]
		public SPEffectiveInformationRightsManagementSettingsSource SettingSource
		{
			get
			{
				return this.settingsCommon.SettingSource;
			}
		}

		// Token: 0x17004206 RID: 16902
		// (get) Token: 0x0600D7C9 RID: 55241 RVA: 0x0055165E File Offset: 0x0054F85E
		[ClientCallable(IsBeta = true)]
		public string PolicyTitle
		{
			get
			{
				return this.settingsCommon.PolicyTitle;
			}
		}

		// Token: 0x17004207 RID: 16903
		// (get) Token: 0x0600D7CA RID: 55242 RVA: 0x0055166B File Offset: 0x0054F86B
		[ClientCallable(IsBeta = true)]
		public string PolicyDescription
		{
			get
			{
				return this.settingsCommon.PolicyDescription;
			}
		}

		// Token: 0x17004208 RID: 16904
		// (get) Token: 0x0600D7CB RID: 55243 RVA: 0x00551678 File Offset: 0x0054F878
		[ClientCallable(IsBeta = true)]
		public bool EnableLicenseCacheExpire
		{
			get
			{
				return this.settingsCommon.EnableLicenseCacheExpire;
			}
		}

		// Token: 0x17004209 RID: 16905
		// (get) Token: 0x0600D7CC RID: 55244 RVA: 0x00551685 File Offset: 0x0054F885
		[ClientCallable(IsBeta = true)]
		public int LicenseCacheExpireDays
		{
			get
			{
				return this.settingsCommon.LicenseCacheExpireDays;
			}
		}

		// Token: 0x1700420A RID: 16906
		// (get) Token: 0x0600D7CD RID: 55245 RVA: 0x00551692 File Offset: 0x0054F892
		[ClientCallable(IsBeta = true)]
		public bool DisableDocumentBrowserView
		{
			get
			{
				return this.settingsCommon.DisableDocumentBrowserView;
			}
		}

		// Token: 0x1700420B RID: 16907
		// (get) Token: 0x0600D7CE RID: 55246 RVA: 0x0055169F File Offset: 0x0054F89F
		[ClientCallable(IsBeta = true)]
		public bool EnableDocumentBrowserPublishingView
		{
			get
			{
				return this.settingsCommon.EnableDocumentBrowserPublishingView;
			}
		}

		// Token: 0x1700420C RID: 16908
		// (get) Token: 0x0600D7CF RID: 55247 RVA: 0x005516AC File Offset: 0x0054F8AC
		[ClientCallable(IsBeta = true)]
		public bool AllowPrint
		{
			get
			{
				return this.settingsCommon.AllowPrint;
			}
		}

		// Token: 0x1700420D RID: 16909
		// (get) Token: 0x0600D7D0 RID: 55248 RVA: 0x005516B9 File Offset: 0x0054F8B9
		[ClientCallable(IsBeta = true)]
		public bool AllowScript
		{
			get
			{
				return this.settingsCommon.AllowScript;
			}
		}

		// Token: 0x1700420E RID: 16910
		// (get) Token: 0x0600D7D1 RID: 55249 RVA: 0x005516C6 File Offset: 0x0054F8C6
		[ClientCallable(IsBeta = true)]
		public bool AllowWriteCopy
		{
			get
			{
				return this.settingsCommon.AllowWriteCopy;
			}
		}

		// Token: 0x1700420F RID: 16911
		// (get) Token: 0x0600D7D2 RID: 55250 RVA: 0x005516D3 File Offset: 0x0054F8D3
		[ClientCallable(IsBeta = true)]
		public bool EnableDocumentAccessExpire
		{
			get
			{
				return this.settingsCommon.EnableDocumentAccessExpire;
			}
		}

		// Token: 0x17004210 RID: 16912
		// (get) Token: 0x0600D7D3 RID: 55251 RVA: 0x005516E0 File Offset: 0x0054F8E0
		[ClientCallable(IsBeta = true)]
		public int DocumentAccessExpireDays
		{
			get
			{
				return this.settingsCommon.DocumentAccessExpireDays;
			}
		}

		// Token: 0x17004211 RID: 16913
		// (get) Token: 0x0600D7D4 RID: 55252 RVA: 0x005516ED File Offset: 0x0054F8ED
		[ClientCallable(IsBeta = true)]
		public bool EnableGroupProtection
		{
			get
			{
				return this.settingsCommon.EnableGroupProtection;
			}
		}

		// Token: 0x17004212 RID: 16914
		// (get) Token: 0x0600D7D5 RID: 55253 RVA: 0x005516FA File Offset: 0x0054F8FA
		[ClientCallable(IsBeta = true)]
		public string GroupName
		{
			get
			{
				return this.settingsCommon.GroupName;
			}
		}

		// Token: 0x17004213 RID: 16915
		// (get) Token: 0x0600D7D6 RID: 55254 RVA: 0x00551708 File Offset: 0x0054F908
		[ClientCallable(IsBeta = true)]
		public DateTime DocumentLibraryProtectionExpireDate
		{
			get
			{
				if (this.settingsCommon.SettingSource == SPEffectiveInformationRightsManagementSettingsSource.List)
				{
					return this.settingsCommon.DocumentLibraryProtectionExpireDate;
				}
				return default(DateTime);
			}
		}

		// Token: 0x17004214 RID: 16916
		// (get) Token: 0x0600D7D7 RID: 55255 RVA: 0x00551738 File Offset: 0x0054F938
		[ClientCallable(IsBeta = true)]
		public string TemplateId
		{
			get
			{
				return this.settingsCommon.TemplateId;
			}
		}

		// Token: 0x17004215 RID: 16917
		// (get) Token: 0x0600D7D8 RID: 55256 RVA: 0x00551745 File Offset: 0x0054F945
		internal int PolicySettingsVersion
		{
			get
			{
				return this.settingsCommon.PolicySettingsVersion;
			}
		}

		// Token: 0x04008820 RID: 34848
		private SPInformationRightsManagementSettingsCommon settingsCommon;
	}
}
