using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C0 RID: 5312
	[ClientCallableType(Name = "InformationRightsManagementFileSettings", ServerTypeId = "{F920FBE4-9C61-4E05-BB11-702126533CB4}", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/InformationRightsManagementSettings", IsBeta = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPInformationRightsManagementFileSettings
	{
		// Token: 0x0600D73D RID: 55101 RVA: 0x0054FE7E File Offset: 0x0054E07E
		public SPInformationRightsManagementFileSettings(SPFile spFile, bool denyUserOverride = false)
		{
			this.settingsCommon = new SPInformationRightsManagementSettingsCommon(spFile, denyUserOverride);
		}

		// Token: 0x0600D73E RID: 55102 RVA: 0x0054FE93 File Offset: 0x0054E093
		private SPInformationRightsManagementFileSettings()
		{
		}

		// Token: 0x170041D0 RID: 16848
		// (get) Token: 0x0600D73F RID: 55103 RVA: 0x0054FE9B File Offset: 0x0054E09B
		// (set) Token: 0x0600D740 RID: 55104 RVA: 0x0054FEA8 File Offset: 0x0054E0A8
		[ClientCallable(IsBeta = true)]
		public bool IrmEnabled
		{
			get
			{
				return this.settingsCommon.IrmEnabled;
			}
			set
			{
				this.settingsCommon.IrmEnabled = value;
			}
		}

		// Token: 0x170041D1 RID: 16849
		// (get) Token: 0x0600D741 RID: 55105 RVA: 0x0054FEB6 File Offset: 0x0054E0B6
		// (set) Token: 0x0600D742 RID: 55106 RVA: 0x0054FEC3 File Offset: 0x0054E0C3
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D2 RID: 16850
		// (get) Token: 0x0600D743 RID: 55107 RVA: 0x0054FED1 File Offset: 0x0054E0D1
		// (set) Token: 0x0600D744 RID: 55108 RVA: 0x0054FEDE File Offset: 0x0054E0DE
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D3 RID: 16851
		// (get) Token: 0x0600D745 RID: 55109 RVA: 0x0054FEEC File Offset: 0x0054E0EC
		// (set) Token: 0x0600D746 RID: 55110 RVA: 0x0054FEF9 File Offset: 0x0054E0F9
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D4 RID: 16852
		// (get) Token: 0x0600D747 RID: 55111 RVA: 0x0054FF07 File Offset: 0x0054E107
		// (set) Token: 0x0600D748 RID: 55112 RVA: 0x0054FF14 File Offset: 0x0054E114
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D5 RID: 16853
		// (get) Token: 0x0600D749 RID: 55113 RVA: 0x0054FF22 File Offset: 0x0054E122
		// (set) Token: 0x0600D74A RID: 55114 RVA: 0x0054FF2F File Offset: 0x0054E12F
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D6 RID: 16854
		// (get) Token: 0x0600D74B RID: 55115 RVA: 0x0054FF3D File Offset: 0x0054E13D
		// (set) Token: 0x0600D74C RID: 55116 RVA: 0x0054FF4A File Offset: 0x0054E14A
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D7 RID: 16855
		// (get) Token: 0x0600D74D RID: 55117 RVA: 0x0054FF58 File Offset: 0x0054E158
		// (set) Token: 0x0600D74E RID: 55118 RVA: 0x0054FF65 File Offset: 0x0054E165
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D8 RID: 16856
		// (get) Token: 0x0600D74F RID: 55119 RVA: 0x0054FF73 File Offset: 0x0054E173
		// (set) Token: 0x0600D750 RID: 55120 RVA: 0x0054FF80 File Offset: 0x0054E180
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041D9 RID: 16857
		// (get) Token: 0x0600D751 RID: 55121 RVA: 0x0054FF8E File Offset: 0x0054E18E
		// (set) Token: 0x0600D752 RID: 55122 RVA: 0x0054FF9B File Offset: 0x0054E19B
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041DA RID: 16858
		// (get) Token: 0x0600D753 RID: 55123 RVA: 0x0054FFA9 File Offset: 0x0054E1A9
		// (set) Token: 0x0600D754 RID: 55124 RVA: 0x0054FFB6 File Offset: 0x0054E1B6
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041DB RID: 16859
		// (get) Token: 0x0600D755 RID: 55125 RVA: 0x0054FFC4 File Offset: 0x0054E1C4
		// (set) Token: 0x0600D756 RID: 55126 RVA: 0x0054FFD1 File Offset: 0x0054E1D1
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041DC RID: 16860
		// (get) Token: 0x0600D757 RID: 55127 RVA: 0x0054FFDF File Offset: 0x0054E1DF
		// (set) Token: 0x0600D758 RID: 55128 RVA: 0x0054FFEC File Offset: 0x0054E1EC
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041DD RID: 16861
		// (get) Token: 0x0600D759 RID: 55129 RVA: 0x0054FFFA File Offset: 0x0054E1FA
		// (set) Token: 0x0600D75A RID: 55130 RVA: 0x00550007 File Offset: 0x0054E207
		[ClientCallable(IsBeta = true)]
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

		// Token: 0x170041DE RID: 16862
		// (get) Token: 0x0600D75B RID: 55131 RVA: 0x00550015 File Offset: 0x0054E215
		// (set) Token: 0x0600D75C RID: 55132 RVA: 0x00550022 File Offset: 0x0054E222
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

		// Token: 0x170041DF RID: 16863
		// (get) Token: 0x0600D75D RID: 55133 RVA: 0x00550030 File Offset: 0x0054E230
		internal static string SupportedExtensions
		{
			get
			{
				return SPInformationRightsManagementSettingsCommon.SupportedExtensions;
			}
		}

		// Token: 0x0600D75E RID: 55134 RVA: 0x00550037 File Offset: 0x0054E237
		[ClientCallableMethod(IsBeta = true)]
		public void Reset()
		{
			this.settingsCommon.Reset();
		}

		// Token: 0x0600D75F RID: 55135 RVA: 0x00550044 File Offset: 0x0054E244
		[ClientCallable(IsBeta = true)]
		public void Update()
		{
			this.settingsCommon.Update();
		}

		// Token: 0x0600D760 RID: 55136 RVA: 0x00550054 File Offset: 0x0054E254
		internal static bool IsFlightingEnabledForUser(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPFileIrmSettings, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8792009U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForUser caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600D761 RID: 55137 RVA: 0x005500B8 File Offset: 0x0054E2B8
		internal static bool IsFlightingEnabledForPolicy(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPDlpIrmSettings, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9027789U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForPolicy caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600D762 RID: 55138 RVA: 0x0055011C File Offset: 0x0054E31C
		internal static bool IsFlightingEnabledForUsingRMSTemplates(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmTemplate, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16848205U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForUsingRMSTemplates caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600D763 RID: 55139 RVA: 0x00550180 File Offset: 0x0054E380
		internal static bool IsFlightingEnabledForGettingRMSTemplates(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmGetRMSTemplates, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16848206U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForGettingRMSTemplates caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x040087E2 RID: 34786
		private SPInformationRightsManagementSettingsCommon settingsCommon;
	}
}
