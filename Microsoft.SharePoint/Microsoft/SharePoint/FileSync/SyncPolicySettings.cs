using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200344C RID: 13388
	[Guid("4E8DB35B-1875-45AA-B4E8-E03DCE5906B9")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SyncPolicySettings : SPPersistedObject
	{
		// Token: 0x1700A0D6 RID: 41174
		// (get) Token: 0x0601F35E RID: 127838 RVA: 0x00ABDFCC File Offset: 0x00ABC1CC
		private SPClientVersionBlockingSettings ClientVersionBlockingSettings
		{
			get
			{
				if (this.m_clientVersionBlockingSettings == null)
				{
					if (this.m_clientVersionUpgradeRules == null)
					{
						this.m_clientVersionUpgradeRules = new List<SyncPolicySettings.SPClientVersionUpgradeRule>();
					}
					this.m_clientVersionBlockingSettings = new SPClientVersionBlockingSettings(this.m_clientVersionUpgradeRules.Select<SyncPolicySettings.SPClientVersionUpgradeRule, SPClientVersionBlockingRule>((SyncPolicySettings.SPClientVersionUpgradeRule entry) => entry.BackingRule).ToList<SPClientVersionBlockingRule>());
				}
				return this.m_clientVersionBlockingSettings;
			}
		}

		// Token: 0x1700A0D7 RID: 41175
		// (get) Token: 0x0601F35F RID: 127839 RVA: 0x00ABE03A File Offset: 0x00ABC23A
		internal ReadOnlyCollection<SyncPolicySettings.SPClientVersionUpgradeRule> ClientVersionUpgradeRules
		{
			get
			{
				return new ReadOnlyCollection<SyncPolicySettings.SPClientVersionUpgradeRule>(this.ClientVersionBlockingSettings.ClientVersionBlockingRules.Select<SPClientVersionBlockingRule, SyncPolicySettings.SPClientVersionUpgradeRule>((SPClientVersionBlockingRule entry) => new SyncPolicySettings.SPClientVersionUpgradeRule(entry)).ToList<SyncPolicySettings.SPClientVersionUpgradeRule>());
			}
		}

		// Token: 0x1700A0D8 RID: 41176
		// (get) Token: 0x0601F360 RID: 127840 RVA: 0x00ABE073 File Offset: 0x00ABC273
		// (set) Token: 0x0601F361 RID: 127841 RVA: 0x00ABE07B File Offset: 0x00ABC27B
		internal int PolicyDocumentPollIntervalSecondsStart
		{
			get
			{
				return this.m_PolicyDocumentPollIntervalSecondsStart;
			}
			set
			{
				this.m_PolicyDocumentPollIntervalSecondsStart = value;
			}
		}

		// Token: 0x1700A0D9 RID: 41177
		// (get) Token: 0x0601F362 RID: 127842 RVA: 0x00ABE084 File Offset: 0x00ABC284
		// (set) Token: 0x0601F363 RID: 127843 RVA: 0x00ABE08C File Offset: 0x00ABC28C
		internal int PolicyDocumentPollIntervalSecondsEnd
		{
			get
			{
				return this.m_PolicyDocumentPollIntervalSecondsEnd;
			}
			set
			{
				this.m_PolicyDocumentPollIntervalSecondsEnd = value;
			}
		}

		// Token: 0x1700A0DA RID: 41178
		// (get) Token: 0x0601F364 RID: 127844 RVA: 0x00ABE095 File Offset: 0x00ABC295
		// (set) Token: 0x0601F365 RID: 127845 RVA: 0x00ABE09D File Offset: 0x00ABC29D
		internal int PolicyDocumentPrefetchIntervalSecondsStart
		{
			get
			{
				return this.m_PolicyDocumentPrefetchIntervalSecondsStart;
			}
			set
			{
				this.m_PolicyDocumentPrefetchIntervalSecondsStart = value;
			}
		}

		// Token: 0x1700A0DB RID: 41179
		// (get) Token: 0x0601F366 RID: 127846 RVA: 0x00ABE0A6 File Offset: 0x00ABC2A6
		// (set) Token: 0x0601F367 RID: 127847 RVA: 0x00ABE0AE File Offset: 0x00ABC2AE
		internal int PolicyDocumentPrefetchIntervalSecondsEnd
		{
			get
			{
				return this.m_PolicyDocumentPrefetchIntervalSecondsEnd;
			}
			set
			{
				this.m_PolicyDocumentPrefetchIntervalSecondsEnd = value;
			}
		}

		// Token: 0x1700A0DC RID: 41180
		// (get) Token: 0x0601F368 RID: 127848 RVA: 0x00ABE0B7 File Offset: 0x00ABC2B7
		// (set) Token: 0x0601F369 RID: 127849 RVA: 0x00ABE0BF File Offset: 0x00ABC2BF
		public int BackgroundPollShortIntervalSecondsStart
		{
			get
			{
				return this.m_BackgroundPollShortIntervalSecondsStart;
			}
			set
			{
				this.m_BackgroundPollShortIntervalSecondsStart = value;
			}
		}

		// Token: 0x1700A0DD RID: 41181
		// (get) Token: 0x0601F36A RID: 127850 RVA: 0x00ABE0C8 File Offset: 0x00ABC2C8
		// (set) Token: 0x0601F36B RID: 127851 RVA: 0x00ABE0D0 File Offset: 0x00ABC2D0
		public int BackgroundPollShortIntervalSecondsEnd
		{
			get
			{
				return this.m_BackgroundPollShortIntervalSecondsEnd;
			}
			set
			{
				this.m_BackgroundPollShortIntervalSecondsEnd = value;
			}
		}

		// Token: 0x1700A0DE RID: 41182
		// (get) Token: 0x0601F36C RID: 127852 RVA: 0x00ABE0D9 File Offset: 0x00ABC2D9
		// (set) Token: 0x0601F36D RID: 127853 RVA: 0x00ABE0E1 File Offset: 0x00ABC2E1
		internal int BackgroundPollLongIntervalSecondsStart
		{
			get
			{
				return this.m_BackgroundPollLongIntervalSecondsStart;
			}
			set
			{
				this.m_BackgroundPollLongIntervalSecondsStart = value;
			}
		}

		// Token: 0x1700A0DF RID: 41183
		// (get) Token: 0x0601F36E RID: 127854 RVA: 0x00ABE0EA File Offset: 0x00ABC2EA
		// (set) Token: 0x0601F36F RID: 127855 RVA: 0x00ABE0F2 File Offset: 0x00ABC2F2
		internal int BackgroundPollLongIntervalSecondsEnd
		{
			get
			{
				return this.m_BackgroundPollLongIntervalSecondsEnd;
			}
			set
			{
				this.m_BackgroundPollLongIntervalSecondsEnd = value;
			}
		}

		// Token: 0x1700A0E0 RID: 41184
		// (get) Token: 0x0601F370 RID: 127856 RVA: 0x00ABE0FB File Offset: 0x00ABC2FB
		// (set) Token: 0x0601F371 RID: 127857 RVA: 0x00ABE103 File Offset: 0x00ABC303
		internal int BackgroundPollLongIntervalSecondsForPermissionsStart
		{
			get
			{
				return this.m_BackgroundPollLongIntervalSecondsForPermissionsStart;
			}
			set
			{
				this.m_BackgroundPollLongIntervalSecondsForPermissionsStart = value;
			}
		}

		// Token: 0x1700A0E1 RID: 41185
		// (get) Token: 0x0601F372 RID: 127858 RVA: 0x00ABE10C File Offset: 0x00ABC30C
		// (set) Token: 0x0601F373 RID: 127859 RVA: 0x00ABE114 File Offset: 0x00ABC314
		internal int BackgroundPollLongIntervalSecondsForPermissionsEnd
		{
			get
			{
				return this.m_BackgroundPollLongIntervalSecondsForPermissionsEnd;
			}
			set
			{
				this.m_BackgroundPollLongIntervalSecondsForPermissionsEnd = value;
			}
		}

		// Token: 0x1700A0E2 RID: 41186
		// (get) Token: 0x0601F374 RID: 127860 RVA: 0x00ABE11D File Offset: 0x00ABC31D
		// (set) Token: 0x0601F375 RID: 127861 RVA: 0x00ABE125 File Offset: 0x00ABC325
		internal int UploadBlockSizeKB
		{
			get
			{
				return this.m_UploadBlockSizeKB;
			}
			set
			{
				this.m_UploadBlockSizeKB = value;
			}
		}

		// Token: 0x1700A0E3 RID: 41187
		// (get) Token: 0x0601F376 RID: 127862 RVA: 0x00ABE12E File Offset: 0x00ABC32E
		// (set) Token: 0x0601F377 RID: 127863 RVA: 0x00ABE136 File Offset: 0x00ABC336
		internal int DownloadBlockSizeKB
		{
			get
			{
				return this.m_DownloadBlockSizeKB;
			}
			set
			{
				this.m_DownloadBlockSizeKB = value;
			}
		}

		// Token: 0x1700A0E4 RID: 41188
		// (get) Token: 0x0601F378 RID: 127864 RVA: 0x00ABE13F File Offset: 0x00ABC33F
		// (set) Token: 0x0601F379 RID: 127865 RVA: 0x00ABE147 File Offset: 0x00ABC347
		internal int MaxClientRequestsPerDay
		{
			get
			{
				return this.m_MaxClientRequestsPerDay;
			}
			set
			{
				this.m_MaxClientRequestsPerDay = value;
			}
		}

		// Token: 0x1700A0E5 RID: 41189
		// (get) Token: 0x0601F37A RID: 127866 RVA: 0x00ABE150 File Offset: 0x00ABC350
		// (set) Token: 0x0601F37B RID: 127867 RVA: 0x00ABE158 File Offset: 0x00ABC358
		internal int MaxClientMBTransferredPerDay
		{
			get
			{
				return this.m_MaxClientMBTransferredPerDay;
			}
			set
			{
				this.m_MaxClientMBTransferredPerDay = value;
			}
		}

		// Token: 0x1700A0E6 RID: 41190
		// (get) Token: 0x0601F37C RID: 127868 RVA: 0x00ABE161 File Offset: 0x00ABC361
		// (set) Token: 0x0601F37D RID: 127869 RVA: 0x00ABE169 File Offset: 0x00ABC369
		internal string HighVisibilityFileExclusionList
		{
			get
			{
				return this.m_HighVisibilityFileExclusionList;
			}
			set
			{
				this.m_HighVisibilityFileExclusionList = value;
			}
		}

		// Token: 0x1700A0E7 RID: 41191
		// (get) Token: 0x0601F37E RID: 127870 RVA: 0x00ABE172 File Offset: 0x00ABC372
		// (set) Token: 0x0601F37F RID: 127871 RVA: 0x00ABE17A File Offset: 0x00ABC37A
		internal string OfficeExcludeList
		{
			get
			{
				return this.m_OfficeExcludeList;
			}
			set
			{
				this.m_OfficeExcludeList = value;
			}
		}

		// Token: 0x1700A0E8 RID: 41192
		// (get) Token: 0x0601F380 RID: 127872 RVA: 0x00ABE183 File Offset: 0x00ABC383
		// (set) Token: 0x0601F381 RID: 127873 RVA: 0x00ABE18B File Offset: 0x00ABC38B
		internal bool QosCollectionEnabled
		{
			get
			{
				return this.m_QosCollectionEnabled;
			}
			set
			{
				this.m_QosCollectionEnabled = value;
			}
		}

		// Token: 0x1700A0E9 RID: 41193
		// (get) Token: 0x0601F382 RID: 127874 RVA: 0x00ABE194 File Offset: 0x00ABC394
		// (set) Token: 0x0601F383 RID: 127875 RVA: 0x00ABE19C File Offset: 0x00ABC39C
		internal int MaxInlineUploadSizeKB
		{
			get
			{
				return this.m_MaxInlineUploadSizeKB;
			}
			set
			{
				this.m_MaxInlineUploadSizeKB = value;
			}
		}

		// Token: 0x1700A0EA RID: 41194
		// (get) Token: 0x0601F384 RID: 127876 RVA: 0x00ABE1A5 File Offset: 0x00ABC3A5
		// (set) Token: 0x0601F385 RID: 127877 RVA: 0x00ABE1AD File Offset: 0x00ABC3AD
		internal int DownloadStreamingMaxStreamSizeKB
		{
			get
			{
				return this.m_DownloadStreamingMaxStreamSizeKB;
			}
			set
			{
				this.m_DownloadStreamingMaxStreamSizeKB = value;
			}
		}

		// Token: 0x1700A0EB RID: 41195
		// (get) Token: 0x0601F386 RID: 127878 RVA: 0x00ABE1B6 File Offset: 0x00ABC3B6
		// (set) Token: 0x0601F387 RID: 127879 RVA: 0x00ABE1BE File Offset: 0x00ABC3BE
		internal int IrmDownloadBlockSizeKB
		{
			get
			{
				return this.m_IrmDownloadBlockSizeKB;
			}
			set
			{
				this.m_IrmDownloadBlockSizeKB = value;
			}
		}

		// Token: 0x1700A0EC RID: 41196
		// (get) Token: 0x0601F388 RID: 127880 RVA: 0x00ABE1C7 File Offset: 0x00ABC3C7
		// (set) Token: 0x0601F389 RID: 127881 RVA: 0x00ABE1CF File Offset: 0x00ABC3CF
		public bool DisableReportProblemDialog
		{
			get
			{
				return this.m_DisableReportProblemDialog;
			}
			set
			{
				this.m_DisableReportProblemDialog = value;
			}
		}

		// Token: 0x1700A0ED RID: 41197
		// (get) Token: 0x0601F38A RID: 127882 RVA: 0x00ABE1D8 File Offset: 0x00ABC3D8
		public SPFileExtensionsCollection ExcludedFileExtensions
		{
			get
			{
				if (this.m_excludedFileExtensions == null)
				{
					IList<string> list = (string.IsNullOrEmpty(this.m_strExcludedFileExtensions) ? new List<string>() : new List<string>(this.m_strExcludedFileExtensions.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries)));
					this.m_excludedFileExtensions = new SPFileExtensionsCollection(list, true);
				}
				return this.m_excludedFileExtensions;
			}
		}

		// Token: 0x0601F38B RID: 127883 RVA: 0x00ABE234 File Offset: 0x00ABC434
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SyncPolicySettings()
		{
			this.DefaultSyncSettings();
		}

		// Token: 0x0601F38C RID: 127884 RVA: 0x00ABE2BC File Offset: 0x00ABC4BC
		public SyncPolicySettings(SPWebApplication parent)
			: base(SyncPolicySettings.SyncPolicySettingsKeyName, parent)
		{
			this.DefaultSyncSettings();
		}

		// Token: 0x0601F38D RID: 127885 RVA: 0x00ABE34C File Offset: 0x00ABC54C
		private void DefaultSyncSettings()
		{
			this.m_BackgroundPollLongIntervalSecondsStart = 7200;
			this.m_BackgroundPollLongIntervalSecondsEnd = 10800;
			this.m_PolicyDocumentPollIntervalSecondsStart = 21600;
			this.m_PolicyDocumentPollIntervalSecondsEnd = 28800;
			this.m_PolicyDocumentPrefetchIntervalSecondsStart = 3600;
			this.m_PolicyDocumentPrefetchIntervalSecondsEnd = 7200;
			this.m_BackgroundPollShortIntervalSecondsStart = 90;
			this.m_BackgroundPollShortIntervalSecondsEnd = 110;
			this.m_BackgroundPollLongIntervalSecondsForPermissionsStart = 3600;
			this.m_BackgroundPollLongIntervalSecondsForPermissionsEnd = 4200;
			this.m_UploadBlockSizeKB = 8160;
			this.m_DownloadBlockSizeKB = 8160;
			this.m_MaxClientMBTransferredPerDay = 1048576;
			this.m_MaxClientRequestsPerDay = 2500000;
			this.m_OfficeExcludeList = "|";
			this.m_QosCollectionEnabled = false;
			this.m_MaxInlineUploadSizeKB = 4080;
			this.m_DownloadStreamingMaxStreamSizeKB = 102400;
			this.m_IrmDownloadBlockSizeKB = 2097152;
			this.m_DisableReportProblemDialog = false;
		}

		// Token: 0x0601F38E RID: 127886 RVA: 0x00ABE427 File Offset: 0x00ABC627
		public override void Update()
		{
			if (this.m_excludedFileExtensions != null)
			{
				this.m_strExcludedFileExtensions = string.Join("|", this.m_excludedFileExtensions);
			}
			base.Update();
		}

		// Token: 0x0601F38F RID: 127887 RVA: 0x00ABE44D File Offset: 0x00ABC64D
		internal static SyncPolicySettings GetCurrent()
		{
			return SyncPolicySettings.GetCurrent(SPContext.Current);
		}

		// Token: 0x0601F390 RID: 127888 RVA: 0x00ABE45C File Offset: 0x00ABC65C
		internal static SyncPolicySettings GetCurrent(SPContext context)
		{
			if (context == null)
			{
				throw new SyncArgumentNullException("context");
			}
			SPSite site = context.Site;
			SPWebApplication webApplication = site.WebApplication;
			return webApplication.SyncPolicySettings;
		}

		// Token: 0x0601F391 RID: 127889 RVA: 0x00ABE48C File Offset: 0x00ABC68C
		internal void InsertClientVersionUpgradeRuleAt(int index, string userAgentPattern, string minimumSupportedVersionValue)
		{
			if (this.m_clientVersionUpgradeRules == null)
			{
				this.m_clientVersionUpgradeRules = new List<SyncPolicySettings.SPClientVersionUpgradeRule>();
			}
			SyncPolicySettings.SPClientVersionUpgradeRule spclientVersionUpgradeRule = new SyncPolicySettings.SPClientVersionUpgradeRule(this.ClientVersionBlockingSettings.InsertClientVersionBlockingRuleAt(index, userAgentPattern, null, minimumSupportedVersionValue));
			this.m_clientVersionUpgradeRules.Insert(spclientVersionUpgradeRule.IndexInRuleCollection, spclientVersionUpgradeRule);
		}

		// Token: 0x0601F392 RID: 127890 RVA: 0x00ABE4D4 File Offset: 0x00ABC6D4
		internal bool TryRemoveClientVersionUpgradeRuleAt(int index)
		{
			if (this.m_clientVersionUpgradeRules == null)
			{
				this.m_clientVersionUpgradeRules = new List<SyncPolicySettings.SPClientVersionUpgradeRule>();
			}
			bool flag = this.ClientVersionBlockingSettings.TryRemoveClientVersionBlockingRuleAt(index);
			if (flag)
			{
				this.m_clientVersionUpgradeRules.RemoveAt(index);
			}
			return flag;
		}

		// Token: 0x0601F393 RID: 127891 RVA: 0x00ABE511 File Offset: 0x00ABC711
		internal bool IsClientUpgradeThroughUserAgentNeeded(string userAgent)
		{
			return this.ClientVersionBlockingSettings.IsClientBlockedByRules(userAgent);
		}

		// Token: 0x0601F394 RID: 127892 RVA: 0x00ABE520 File Offset: 0x00ABC720
		internal string CalculateHighVisibilityFileExclusionList(SPList list)
		{
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			SPWeb parentWeb = list.ParentWeb;
			SPDocumentLibrary spdocumentLibrary = list as SPDocumentLibrary;
			StringBuilder stringBuilder = new StringBuilder();
			if (!parentWeb.IsPoundPercentLegalInStorePath)
			{
				stringBuilder.Append("*#*|");
			}
			if (!parentWeb.IsPoundPercentLegalInStorePath)
			{
				stringBuilder.Append("*%*|");
			}
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			if (spwebApplication != null)
			{
				using (IEnumerator<string> enumerator = (SyncPolicySettings.CanAllowWebFiles(list) ? new Collection<string>() : spwebApplication.WebFileExtensions).Union<string>(spwebApplication.BlockedFileExtensions ?? new Collection<string>()).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						stringBuilder.Append("*.");
						stringBuilder.Append(text);
						stringBuilder.Append('|');
					}
					goto IL_00E5;
				}
			}
			ULS.SendTraceTag(6108760U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncPolicySettings.CalculateHighVisibilityFileExclusionList: Failed to get SPWebApplication");
			IL_00E5:
			stringBuilder.Append("*.| *|* |");
			if (!parentWeb.Site.ThicketSupportDisabled)
			{
				foreach (string text2 in SyncPolicySettings.thicketSuffix)
				{
					stringBuilder.Append('*');
					stringBuilder.Append(text2);
					stringBuilder.Append('|');
				}
			}
			stringBuilder.Append("*_vti_*");
			stringBuilder.Append("|~");
			stringBuilder.Append("|~site");
			stringBuilder.Append("|~sitecollection");
			stringBuilder.Append("|~masterurl");
			stringBuilder.Append("|~templatepageurl");
			if (SPKillSwitch.IsActivated(SyncPolicySettings.s_gAllow_W_T, "3/16/2018", "SNAP_Allow_W_T") || (spdocumentLibrary != null && spdocumentLibrary.ThumbnailsEnabled) || list.BaseTemplate == SPListTemplateType.PictureLibrary)
			{
				stringBuilder.Append("|_t");
				stringBuilder.Append("|_w");
			}
			if (!string.IsNullOrEmpty(this.HighVisibilityFileExclusionList))
			{
				stringBuilder.Append('|');
				stringBuilder.Append(this.HighVisibilityFileExclusionList);
			}
			if (!string.IsNullOrEmpty(this.m_strExcludedFileExtensions))
			{
				foreach (string text3 in this.ExcludedFileExtensions)
				{
					stringBuilder.Append("|*.");
					stringBuilder.Append(text3);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601F395 RID: 127893 RVA: 0x00ABE788 File Offset: 0x00ABC988
		private static bool CanAllowWebFiles(SPList list)
		{
			SPWeb parentWeb = list.ParentWeb;
			return SyncPolicySettings.AllowWWPToNoExecute(list) || !SPKillSwitch.IsActivated(SyncPolicySettings.s_gAlwaysAllowWebFiles, "1/21/2018", "SNAP_AlwaysAllowWebFiles");
		}

		// Token: 0x0601F396 RID: 127894 RVA: 0x00ABE7B2 File Offset: 0x00ABC9B2
		private static bool AllowWWPToNoExecute(SPList list)
		{
			return list != null && (list.BaseType == SPBaseType.DocumentLibrary && !list.IsCatalogLibrary && (list.BaseTemplate == SPListTemplateType.DocumentLibrary || list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary));
		}

		// Token: 0x0601F397 RID: 127895 RVA: 0x00ABE7E4 File Offset: 0x00ABC9E4
		internal static bool CanUploadFilesWithNoExecuteFlag(SPList list)
		{
			return SPUtility.IsMySiteDocumentLibrary(list.BaseTemplate) || !SPKillSwitch.IsActivated(SyncPolicySettings.s_gAlwaysAllowUploadWebFiles, "1/21/2018", "SNAP_AlwaysAllowWebFiles");
		}

		// Token: 0x0601F398 RID: 127896 RVA: 0x00ABE80C File Offset: 0x00ABCA0C
		private string GetTenantSyncExtensionExclusionList(SPWeb web)
		{
			if (web.Site.SiteSubscription == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(web.Site.SiteSubscription);
				if (settings == null)
				{
					return string.Empty;
				}
				string empty = string.Empty;
				if (settings.TryGetProperty("TenantSyncExtensionExclusionList", out empty) && !string.IsNullOrEmpty(empty))
				{
					ULS.SendTraceTag(16917022U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Fetched SyncExtensionExclusionList {0} for subscription id {1}", new object[]
					{
						empty,
						web.Site.SafeSubScriptionId
					});
					stringBuilder.Append('|');
					stringBuilder.Append(empty);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16917023U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Calling the subscription settings service failed in a bad way. Site: {0} Subscription: {1} - {2}", new object[]
				{
					web.Site.ID,
					web.Site.SafeSubScriptionId,
					ex.ToString()
				});
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04019AD2 RID: 105170
		internal static string SyncPolicySettingsKeyName = "SyncPolicySettingsDefault";

		// Token: 0x04019AD3 RID: 105171
		internal static readonly string[] thicketSuffix = new string[]
		{
			".files", "_files", "-Dateien", "_fichiers", "_bestanden", "_file", "_archivos", "-filer", "_tiedostot", "_pliki",
			"_soubory", "_elemei", "_ficheiros", "_arquivos", "_dosyalar", "_datoteke", "_fitxers", "_failid", "_fails", "_bylos",
			"_fajlovi", "_fitxategiak"
		};

		// Token: 0x04019AD4 RID: 105172
		[Persisted]
		private List<SyncPolicySettings.SPClientVersionUpgradeRule> m_clientVersionUpgradeRules = new List<SyncPolicySettings.SPClientVersionUpgradeRule>
		{
			new SyncPolicySettings.SPClientVersionUpgradeRule(new Regex("Microsoft SkyDriveSync (?<version>\\d+\\.\\d+\\.\\d+\\.\\d+) \\w+; Windows .*", RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0)), new Version(16, 0, 0, 0), -1),
			new SyncPolicySettings.SPClientVersionUpgradeRule(new Regex("Microsoft SkyDriveSync (?<version>\\d+\\.\\d+\\.\\d+\\.\\d+) \\w+; Mac OS .*", RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0)), new Version(15, 0, 0, 140928), -1)
		};

		// Token: 0x04019AD5 RID: 105173
		private SPClientVersionBlockingSettings m_clientVersionBlockingSettings;

		// Token: 0x04019AD6 RID: 105174
		[Persisted]
		private int m_PolicyDocumentPollIntervalSecondsStart;

		// Token: 0x04019AD7 RID: 105175
		[Persisted]
		private int m_PolicyDocumentPollIntervalSecondsEnd;

		// Token: 0x04019AD8 RID: 105176
		[Persisted]
		private int m_PolicyDocumentPrefetchIntervalSecondsStart;

		// Token: 0x04019AD9 RID: 105177
		[Persisted]
		private int m_PolicyDocumentPrefetchIntervalSecondsEnd;

		// Token: 0x04019ADA RID: 105178
		[Persisted]
		private int m_BackgroundPollShortIntervalSecondsStart;

		// Token: 0x04019ADB RID: 105179
		[Persisted]
		private int m_BackgroundPollShortIntervalSecondsEnd;

		// Token: 0x04019ADC RID: 105180
		[Persisted]
		private int m_BackgroundPollLongIntervalSecondsStart;

		// Token: 0x04019ADD RID: 105181
		[Persisted]
		private int m_BackgroundPollLongIntervalSecondsEnd;

		// Token: 0x04019ADE RID: 105182
		[Persisted]
		private int m_BackgroundPollLongIntervalSecondsForPermissionsStart;

		// Token: 0x04019ADF RID: 105183
		[Persisted]
		private int m_BackgroundPollLongIntervalSecondsForPermissionsEnd;

		// Token: 0x04019AE0 RID: 105184
		[Persisted]
		private int m_UploadBlockSizeKB;

		// Token: 0x04019AE1 RID: 105185
		[Persisted]
		private int m_DownloadBlockSizeKB;

		// Token: 0x04019AE2 RID: 105186
		[Persisted]
		private int m_MaxClientRequestsPerDay;

		// Token: 0x04019AE3 RID: 105187
		[Persisted]
		private int m_MaxClientMBTransferredPerDay;

		// Token: 0x04019AE4 RID: 105188
		[Persisted]
		private string m_HighVisibilityFileExclusionList;

		// Token: 0x04019AE5 RID: 105189
		[Persisted]
		private string m_OfficeExcludeList;

		// Token: 0x04019AE6 RID: 105190
		[Persisted]
		private bool m_QosCollectionEnabled;

		// Token: 0x04019AE7 RID: 105191
		[Persisted]
		private int m_MaxInlineUploadSizeKB;

		// Token: 0x04019AE8 RID: 105192
		[Persisted]
		private int m_DownloadStreamingMaxStreamSizeKB;

		// Token: 0x04019AE9 RID: 105193
		[Persisted]
		private int m_IrmDownloadBlockSizeKB;

		// Token: 0x04019AEA RID: 105194
		[Persisted]
		private bool m_DisableReportProblemDialog;

		// Token: 0x04019AEB RID: 105195
		[Persisted]
		private string m_strExcludedFileExtensions;

		// Token: 0x04019AEC RID: 105196
		private SPFileExtensionsCollection m_excludedFileExtensions;

		// Token: 0x04019AED RID: 105197
		internal static Guid s_gAllow_W_T = new Guid("AB0F06DB-9E87-4691-B7AF-FFF5EBEE6159");

		// Token: 0x04019AEE RID: 105198
		internal static Guid s_gAlwaysAllowWebFiles = new Guid("06FF35FE-0EBE-4B9B-9C0E-0A9B2DF62E2A");

		// Token: 0x04019AEF RID: 105199
		internal static Guid s_gAlwaysAllowUploadWebFiles = new Guid("B7EAEB40-FD9B-4AAE-9A03-321AA5C849A1");

		// Token: 0x0200344D RID: 13389
		internal class SPClientVersionUpgradeRule : SPAutoSerializingObject
		{
			// Token: 0x1700A0EE RID: 41198
			// (get) Token: 0x0601F39C RID: 127900 RVA: 0x00ABEA3B File Offset: 0x00ABCC3B
			public int IndexInRuleCollection
			{
				get
				{
					return this.BackingRule.IndexInRuleCollection;
				}
			}

			// Token: 0x1700A0EF RID: 41199
			// (get) Token: 0x0601F39D RID: 127901 RVA: 0x00ABEA48 File Offset: 0x00ABCC48
			internal SPClientVersionBlockingRule BackingRule
			{
				get
				{
					if (this.m_backingRule == null)
					{
						Regex regex = null;
						try
						{
							regex = new Regex(this.m_userAgentPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0));
						}
						catch (ArgumentException)
						{
							ULS.SendTraceTag(6350403U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionUpgradeRule.BackingRule: Cannot create backing rule. Rule has null user agent pattern.");
						}
						this.m_backingRule = new SPClientVersionBlockingRule(regex, null, this.m_minimumSupportedVersion, -1, regex != null);
					}
					return this.m_backingRule;
				}
			}

			// Token: 0x1700A0F0 RID: 41200
			// (get) Token: 0x0601F39E RID: 127902 RVA: 0x00ABEAC8 File Offset: 0x00ABCCC8
			public string UserAgentPattern
			{
				get
				{
					return this.BackingRule.UserAgentPattern;
				}
			}

			// Token: 0x1700A0F1 RID: 41201
			// (get) Token: 0x0601F39F RID: 127903 RVA: 0x00ABEAD5 File Offset: 0x00ABCCD5
			public Version MinimumSupportedVersion
			{
				get
				{
					return this.BackingRule.UpperBoundVersion;
				}
			}

			// Token: 0x0601F3A0 RID: 127904 RVA: 0x00ABEAE2 File Offset: 0x00ABCCE2
			public SPClientVersionUpgradeRule()
			{
			}

			// Token: 0x0601F3A1 RID: 127905 RVA: 0x00ABEAEA File Offset: 0x00ABCCEA
			internal SPClientVersionUpgradeRule(SPClientVersionBlockingRule backingRule)
			{
				this.m_backingRule = backingRule;
				this.m_userAgentPattern = backingRule.UserAgentPattern;
				this.m_minimumSupportedVersion = backingRule.UpperBoundVersion;
			}

			// Token: 0x0601F3A2 RID: 127906 RVA: 0x00ABEB11 File Offset: 0x00ABCD11
			internal SPClientVersionUpgradeRule(Regex userAgentPatternRegex, Version minimumSupportedVersion, int indexInRuleCollection = -1)
			{
				this.m_backingRule = new SPClientVersionBlockingRule(userAgentPatternRegex, null, minimumSupportedVersion, indexInRuleCollection, true);
				this.m_userAgentPattern = userAgentPatternRegex.ToString();
				this.m_minimumSupportedVersion = minimumSupportedVersion;
			}

			// Token: 0x04019AF2 RID: 105202
			[Persisted]
			private string m_userAgentPattern;

			// Token: 0x04019AF3 RID: 105203
			[Persisted]
			private Version m_minimumSupportedVersion;

			// Token: 0x04019AF4 RID: 105204
			private SPClientVersionBlockingRule m_backingRule;
		}

		// Token: 0x0200344E RID: 13390
		internal class FlightedRamp
		{
			// Token: 0x1700A0F2 RID: 41202
			// (get) Token: 0x0601F3A3 RID: 127907 RVA: 0x00ABEB3C File Offset: 0x00ABCD3C
			// (set) Token: 0x0601F3A4 RID: 127908 RVA: 0x00ABEB44 File Offset: 0x00ABCD44
			public string RampId { get; private set; }

			// Token: 0x1700A0F3 RID: 41203
			// (get) Token: 0x0601F3A5 RID: 127909 RVA: 0x00ABEB4D File Offset: 0x00ABCD4D
			// (set) Token: 0x0601F3A6 RID: 127910 RVA: 0x00ABEB55 File Offset: 0x00ABCD55
			public ExpFeatureId ExpFeatureId { get; private set; }

			// Token: 0x0601F3A7 RID: 127911 RVA: 0x00ABEB5E File Offset: 0x00ABCD5E
			public FlightedRamp(string rampId, ExpFeatureId featureId)
			{
				this.RampId = rampId;
				this.ExpFeatureId = featureId;
			}
		}

		// Token: 0x0200344F RID: 13391
		internal class KillswitchedRamp
		{
			// Token: 0x1700A0F4 RID: 41204
			// (get) Token: 0x0601F3A8 RID: 127912 RVA: 0x00ABEB74 File Offset: 0x00ABCD74
			// (set) Token: 0x0601F3A9 RID: 127913 RVA: 0x00ABEB7C File Offset: 0x00ABCD7C
			public string RampId { get; private set; }

			// Token: 0x1700A0F5 RID: 41205
			// (get) Token: 0x0601F3AA RID: 127914 RVA: 0x00ABEB85 File Offset: 0x00ABCD85
			// (set) Token: 0x0601F3AB RID: 127915 RVA: 0x00ABEB8D File Offset: 0x00ABCD8D
			public Guid KillswitchId { get; private set; }

			// Token: 0x1700A0F6 RID: 41206
			// (get) Token: 0x0601F3AC RID: 127916 RVA: 0x00ABEB96 File Offset: 0x00ABCD96
			// (set) Token: 0x0601F3AD RID: 127917 RVA: 0x00ABEB9E File Offset: 0x00ABCD9E
			public bool DefaultState { get; private set; }

			// Token: 0x0601F3AE RID: 127918 RVA: 0x00ABEBA7 File Offset: 0x00ABCDA7
			public KillswitchedRamp(string rampId, Guid killswitchId, bool defaultState)
			{
				this.RampId = rampId;
				this.KillswitchId = killswitchId;
				this.DefaultState = defaultState;
			}
		}
	}
}
