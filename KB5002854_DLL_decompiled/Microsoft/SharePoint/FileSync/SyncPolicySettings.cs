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

namespace Microsoft.SharePoint.FileSync;

[Guid("4E8DB35B-1875-45AA-B4E8-E03DCE5906B9")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SyncPolicySettings : SPPersistedObject
{
	internal class SPClientVersionUpgradeRule : SPAutoSerializingObject
	{
		[Persisted]
		private string m_userAgentPattern;

		[Persisted]
		private Version m_minimumSupportedVersion;

		private SPClientVersionBlockingRule m_backingRule;

		public int IndexInRuleCollection => BackingRule.IndexInRuleCollection;

		internal SPClientVersionBlockingRule BackingRule
		{
			get
			{
				if (m_backingRule == null)
				{
					Regex regex = null;
					try
					{
						regex = new Regex(m_userAgentPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0));
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(6350403u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPClientVersionUpgradeRule.BackingRule: Cannot create backing rule. Rule has null user agent pattern.");
					}
					m_backingRule = new SPClientVersionBlockingRule(regex, null, m_minimumSupportedVersion, -1, regex != null);
				}
				return m_backingRule;
			}
		}

		public string UserAgentPattern => BackingRule.UserAgentPattern;

		public Version MinimumSupportedVersion => BackingRule.UpperBoundVersion;

		public SPClientVersionUpgradeRule()
		{
		}

		internal SPClientVersionUpgradeRule(SPClientVersionBlockingRule backingRule)
		{
			m_backingRule = backingRule;
			m_userAgentPattern = backingRule.UserAgentPattern;
			m_minimumSupportedVersion = backingRule.UpperBoundVersion;
		}

		internal SPClientVersionUpgradeRule(Regex userAgentPatternRegex, Version minimumSupportedVersion, int indexInRuleCollection = -1)
		{
			m_backingRule = new SPClientVersionBlockingRule(userAgentPatternRegex, null, minimumSupportedVersion, indexInRuleCollection);
			m_userAgentPattern = userAgentPatternRegex.ToString();
			m_minimumSupportedVersion = minimumSupportedVersion;
		}
	}

	internal class FlightedRamp
	{
		public string RampId { get; private set; }

		public ExpFeatureId ExpFeatureId { get; private set; }

		public FlightedRamp(string rampId, ExpFeatureId featureId)
		{
			RampId = rampId;
			ExpFeatureId = featureId;
		}
	}

	internal class KillswitchedRamp
	{
		public string RampId { get; private set; }

		public Guid KillswitchId { get; private set; }

		public bool DefaultState { get; private set; }

		public KillswitchedRamp(string rampId, Guid killswitchId, bool defaultState)
		{
			RampId = rampId;
			KillswitchId = killswitchId;
			DefaultState = defaultState;
		}
	}

	internal static string SyncPolicySettingsKeyName = "SyncPolicySettingsDefault";

	internal static readonly string[] thicketSuffix = new string[22]
	{
		".files", "_files", "-Dateien", "_fichiers", "_bestanden", "_file", "_archivos", "-filer", "_tiedostot", "_pliki",
		"_soubory", "_elemei", "_ficheiros", "_arquivos", "_dosyalar", "_datoteke", "_fitxers", "_failid", "_fails", "_bylos",
		"_fajlovi", "_fitxategiak"
	};

	[Persisted]
	private List<SPClientVersionUpgradeRule> m_clientVersionUpgradeRules = new List<SPClientVersionUpgradeRule>
	{
		new SPClientVersionUpgradeRule(new Regex("Microsoft SkyDriveSync (?<version>\\d+\\.\\d+\\.\\d+\\.\\d+) \\w+; Windows .*", RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0)), new Version(16, 0, 0, 0)),
		new SPClientVersionUpgradeRule(new Regex("Microsoft SkyDriveSync (?<version>\\d+\\.\\d+\\.\\d+\\.\\d+) \\w+; Mac OS .*", RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0)), new Version(15, 0, 0, 140928))
	};

	private SPClientVersionBlockingSettings m_clientVersionBlockingSettings;

	[Persisted]
	private int m_PolicyDocumentPollIntervalSecondsStart;

	[Persisted]
	private int m_PolicyDocumentPollIntervalSecondsEnd;

	[Persisted]
	private int m_PolicyDocumentPrefetchIntervalSecondsStart;

	[Persisted]
	private int m_PolicyDocumentPrefetchIntervalSecondsEnd;

	[Persisted]
	private int m_BackgroundPollShortIntervalSecondsStart;

	[Persisted]
	private int m_BackgroundPollShortIntervalSecondsEnd;

	[Persisted]
	private int m_BackgroundPollLongIntervalSecondsStart;

	[Persisted]
	private int m_BackgroundPollLongIntervalSecondsEnd;

	[Persisted]
	private int m_BackgroundPollLongIntervalSecondsForPermissionsStart;

	[Persisted]
	private int m_BackgroundPollLongIntervalSecondsForPermissionsEnd;

	[Persisted]
	private int m_UploadBlockSizeKB;

	[Persisted]
	private int m_DownloadBlockSizeKB;

	[Persisted]
	private int m_MaxClientRequestsPerDay;

	[Persisted]
	private int m_MaxClientMBTransferredPerDay;

	[Persisted]
	private string m_HighVisibilityFileExclusionList;

	[Persisted]
	private string m_OfficeExcludeList;

	[Persisted]
	private bool m_QosCollectionEnabled;

	[Persisted]
	private int m_MaxInlineUploadSizeKB;

	[Persisted]
	private int m_DownloadStreamingMaxStreamSizeKB;

	[Persisted]
	private int m_IrmDownloadBlockSizeKB;

	[Persisted]
	private bool m_DisableReportProblemDialog;

	[Persisted]
	private string m_strExcludedFileExtensions;

	private SPFileExtensionsCollection m_excludedFileExtensions;

	internal static Guid s_gAllow_W_T = new Guid("AB0F06DB-9E87-4691-B7AF-FFF5EBEE6159");

	internal static Guid s_gAlwaysAllowWebFiles = new Guid("06FF35FE-0EBE-4B9B-9C0E-0A9B2DF62E2A");

	internal static Guid s_gAlwaysAllowUploadWebFiles = new Guid("B7EAEB40-FD9B-4AAE-9A03-321AA5C849A1");

	private SPClientVersionBlockingSettings ClientVersionBlockingSettings
	{
		get
		{
			if (m_clientVersionBlockingSettings == null)
			{
				if (m_clientVersionUpgradeRules == null)
				{
					m_clientVersionUpgradeRules = new List<SPClientVersionUpgradeRule>();
				}
				m_clientVersionBlockingSettings = new SPClientVersionBlockingSettings(m_clientVersionUpgradeRules.Select((SPClientVersionUpgradeRule entry) => entry.BackingRule).ToList());
			}
			return m_clientVersionBlockingSettings;
		}
	}

	internal ReadOnlyCollection<SPClientVersionUpgradeRule> ClientVersionUpgradeRules => new ReadOnlyCollection<SPClientVersionUpgradeRule>(ClientVersionBlockingSettings.ClientVersionBlockingRules.Select((SPClientVersionBlockingRule entry) => new SPClientVersionUpgradeRule(entry)).ToList());

	internal int PolicyDocumentPollIntervalSecondsStart
	{
		get
		{
			return m_PolicyDocumentPollIntervalSecondsStart;
		}
		set
		{
			m_PolicyDocumentPollIntervalSecondsStart = value;
		}
	}

	internal int PolicyDocumentPollIntervalSecondsEnd
	{
		get
		{
			return m_PolicyDocumentPollIntervalSecondsEnd;
		}
		set
		{
			m_PolicyDocumentPollIntervalSecondsEnd = value;
		}
	}

	internal int PolicyDocumentPrefetchIntervalSecondsStart
	{
		get
		{
			return m_PolicyDocumentPrefetchIntervalSecondsStart;
		}
		set
		{
			m_PolicyDocumentPrefetchIntervalSecondsStart = value;
		}
	}

	internal int PolicyDocumentPrefetchIntervalSecondsEnd
	{
		get
		{
			return m_PolicyDocumentPrefetchIntervalSecondsEnd;
		}
		set
		{
			m_PolicyDocumentPrefetchIntervalSecondsEnd = value;
		}
	}

	public int BackgroundPollShortIntervalSecondsStart
	{
		get
		{
			return m_BackgroundPollShortIntervalSecondsStart;
		}
		set
		{
			m_BackgroundPollShortIntervalSecondsStart = value;
		}
	}

	public int BackgroundPollShortIntervalSecondsEnd
	{
		get
		{
			return m_BackgroundPollShortIntervalSecondsEnd;
		}
		set
		{
			m_BackgroundPollShortIntervalSecondsEnd = value;
		}
	}

	internal int BackgroundPollLongIntervalSecondsStart
	{
		get
		{
			return m_BackgroundPollLongIntervalSecondsStart;
		}
		set
		{
			m_BackgroundPollLongIntervalSecondsStart = value;
		}
	}

	internal int BackgroundPollLongIntervalSecondsEnd
	{
		get
		{
			return m_BackgroundPollLongIntervalSecondsEnd;
		}
		set
		{
			m_BackgroundPollLongIntervalSecondsEnd = value;
		}
	}

	internal int BackgroundPollLongIntervalSecondsForPermissionsStart
	{
		get
		{
			return m_BackgroundPollLongIntervalSecondsForPermissionsStart;
		}
		set
		{
			m_BackgroundPollLongIntervalSecondsForPermissionsStart = value;
		}
	}

	internal int BackgroundPollLongIntervalSecondsForPermissionsEnd
	{
		get
		{
			return m_BackgroundPollLongIntervalSecondsForPermissionsEnd;
		}
		set
		{
			m_BackgroundPollLongIntervalSecondsForPermissionsEnd = value;
		}
	}

	internal int UploadBlockSizeKB
	{
		get
		{
			return m_UploadBlockSizeKB;
		}
		set
		{
			m_UploadBlockSizeKB = value;
		}
	}

	internal int DownloadBlockSizeKB
	{
		get
		{
			return m_DownloadBlockSizeKB;
		}
		set
		{
			m_DownloadBlockSizeKB = value;
		}
	}

	internal int MaxClientRequestsPerDay
	{
		get
		{
			return m_MaxClientRequestsPerDay;
		}
		set
		{
			m_MaxClientRequestsPerDay = value;
		}
	}

	internal int MaxClientMBTransferredPerDay
	{
		get
		{
			return m_MaxClientMBTransferredPerDay;
		}
		set
		{
			m_MaxClientMBTransferredPerDay = value;
		}
	}

	internal string HighVisibilityFileExclusionList
	{
		get
		{
			return m_HighVisibilityFileExclusionList;
		}
		set
		{
			m_HighVisibilityFileExclusionList = value;
		}
	}

	internal string OfficeExcludeList
	{
		get
		{
			return m_OfficeExcludeList;
		}
		set
		{
			m_OfficeExcludeList = value;
		}
	}

	internal bool QosCollectionEnabled
	{
		get
		{
			return m_QosCollectionEnabled;
		}
		set
		{
			m_QosCollectionEnabled = value;
		}
	}

	internal int MaxInlineUploadSizeKB
	{
		get
		{
			return m_MaxInlineUploadSizeKB;
		}
		set
		{
			m_MaxInlineUploadSizeKB = value;
		}
	}

	internal int DownloadStreamingMaxStreamSizeKB
	{
		get
		{
			return m_DownloadStreamingMaxStreamSizeKB;
		}
		set
		{
			m_DownloadStreamingMaxStreamSizeKB = value;
		}
	}

	internal int IrmDownloadBlockSizeKB
	{
		get
		{
			return m_IrmDownloadBlockSizeKB;
		}
		set
		{
			m_IrmDownloadBlockSizeKB = value;
		}
	}

	public bool DisableReportProblemDialog
	{
		get
		{
			return m_DisableReportProblemDialog;
		}
		set
		{
			m_DisableReportProblemDialog = value;
		}
	}

	public SPFileExtensionsCollection ExcludedFileExtensions
	{
		get
		{
			if (m_excludedFileExtensions == null)
			{
				IList<string> fileExtensions = (string.IsNullOrEmpty(m_strExcludedFileExtensions) ? new List<string>() : new List<string>(m_strExcludedFileExtensions.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries)));
				m_excludedFileExtensions = new SPFileExtensionsCollection(fileExtensions, writeRequireFarmAdmin: true);
			}
			return m_excludedFileExtensions;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SyncPolicySettings()
	{
		DefaultSyncSettings();
	}

	public SyncPolicySettings(SPWebApplication parent)
		: base(SyncPolicySettingsKeyName, parent)
	{
		DefaultSyncSettings();
	}

	private void DefaultSyncSettings()
	{
		m_BackgroundPollLongIntervalSecondsStart = 7200;
		m_BackgroundPollLongIntervalSecondsEnd = 10800;
		m_PolicyDocumentPollIntervalSecondsStart = 21600;
		m_PolicyDocumentPollIntervalSecondsEnd = 28800;
		m_PolicyDocumentPrefetchIntervalSecondsStart = 3600;
		m_PolicyDocumentPrefetchIntervalSecondsEnd = 7200;
		m_BackgroundPollShortIntervalSecondsStart = 90;
		m_BackgroundPollShortIntervalSecondsEnd = 110;
		m_BackgroundPollLongIntervalSecondsForPermissionsStart = 3600;
		m_BackgroundPollLongIntervalSecondsForPermissionsEnd = 4200;
		m_UploadBlockSizeKB = 8160;
		m_DownloadBlockSizeKB = 8160;
		m_MaxClientMBTransferredPerDay = 1048576;
		m_MaxClientRequestsPerDay = 2500000;
		m_OfficeExcludeList = "|";
		m_QosCollectionEnabled = false;
		m_MaxInlineUploadSizeKB = 4080;
		m_DownloadStreamingMaxStreamSizeKB = 102400;
		m_IrmDownloadBlockSizeKB = 2097152;
		m_DisableReportProblemDialog = false;
	}

	public override void Update()
	{
		if (m_excludedFileExtensions != null)
		{
			m_strExcludedFileExtensions = string.Join("|", m_excludedFileExtensions);
		}
		base.Update();
	}

	internal static SyncPolicySettings GetCurrent()
	{
		return GetCurrent(SPContext.Current);
	}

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

	internal void InsertClientVersionUpgradeRuleAt(int index, string userAgentPattern, string minimumSupportedVersionValue)
	{
		if (m_clientVersionUpgradeRules == null)
		{
			m_clientVersionUpgradeRules = new List<SPClientVersionUpgradeRule>();
		}
		SPClientVersionUpgradeRule sPClientVersionUpgradeRule = new SPClientVersionUpgradeRule(ClientVersionBlockingSettings.InsertClientVersionBlockingRuleAt(index, userAgentPattern, null, minimumSupportedVersionValue));
		m_clientVersionUpgradeRules.Insert(sPClientVersionUpgradeRule.IndexInRuleCollection, sPClientVersionUpgradeRule);
	}

	internal bool TryRemoveClientVersionUpgradeRuleAt(int index)
	{
		if (m_clientVersionUpgradeRules == null)
		{
			m_clientVersionUpgradeRules = new List<SPClientVersionUpgradeRule>();
		}
		bool flag = ClientVersionBlockingSettings.TryRemoveClientVersionBlockingRuleAt(index);
		if (flag)
		{
			m_clientVersionUpgradeRules.RemoveAt(index);
		}
		return flag;
	}

	internal bool IsClientUpgradeThroughUserAgentNeeded(string userAgent)
	{
		return ClientVersionBlockingSettings.IsClientBlockedByRules(userAgent);
	}

	internal string CalculateHighVisibilityFileExclusionList(SPList list)
	{
		if (list == null)
		{
			throw new SyncArgumentNullException("list");
		}
		SPWeb parentWeb = list.ParentWeb;
		SPDocumentLibrary sPDocumentLibrary = list as SPDocumentLibrary;
		StringBuilder stringBuilder = new StringBuilder();
		if (!parentWeb.IsPoundPercentLegalInStorePath)
		{
			stringBuilder.Append("*#*|");
		}
		if (!parentWeb.IsPoundPercentLegalInStorePath)
		{
			stringBuilder.Append("*%*|");
		}
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		if (sPWebApplication != null)
		{
			foreach (string item in (CanAllowWebFiles(list) ? new Collection<string>() : sPWebApplication.WebFileExtensions).Union(sPWebApplication.BlockedFileExtensions ?? new Collection<string>()))
			{
				stringBuilder.Append("*.");
				stringBuilder.Append(item);
				stringBuilder.Append('|');
			}
		}
		else
		{
			ULS.SendTraceTag(6108760u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncPolicySettings.CalculateHighVisibilityFileExclusionList: Failed to get SPWebApplication");
		}
		stringBuilder.Append("*.| *|* |");
		if (!parentWeb.Site.ThicketSupportDisabled)
		{
			string[] array = thicketSuffix;
			foreach (string value in array)
			{
				stringBuilder.Append('*');
				stringBuilder.Append(value);
				stringBuilder.Append('|');
			}
		}
		stringBuilder.Append("*_vti_*");
		stringBuilder.Append("|~");
		stringBuilder.Append("|~site");
		stringBuilder.Append("|~sitecollection");
		stringBuilder.Append("|~masterurl");
		stringBuilder.Append("|~templatepageurl");
		if (SPKillSwitch.IsActivated(s_gAllow_W_T, "3/16/2018", "SNAP_Allow_W_T") || (sPDocumentLibrary != null && sPDocumentLibrary.ThumbnailsEnabled) || list.BaseTemplate == SPListTemplateType.PictureLibrary)
		{
			stringBuilder.Append("|_t");
			stringBuilder.Append("|_w");
		}
		if (!string.IsNullOrEmpty(HighVisibilityFileExclusionList))
		{
			stringBuilder.Append('|');
			stringBuilder.Append(HighVisibilityFileExclusionList);
		}
		if (!string.IsNullOrEmpty(m_strExcludedFileExtensions))
		{
			foreach (string excludedFileExtension in ExcludedFileExtensions)
			{
				stringBuilder.Append("|*.");
				stringBuilder.Append(excludedFileExtension);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool CanAllowWebFiles(SPList list)
	{
		_ = list.ParentWeb;
		if (AllowWWPToNoExecute(list))
		{
			return true;
		}
		return !SPKillSwitch.IsActivated(s_gAlwaysAllowWebFiles, "1/21/2018", "SNAP_AlwaysAllowWebFiles");
	}

	private static bool AllowWWPToNoExecute(SPList list)
	{
		if (list == null)
		{
			return false;
		}
		if (list.BaseType == SPBaseType.DocumentLibrary && !list.IsCatalogLibrary && (list.BaseTemplate == SPListTemplateType.DocumentLibrary || list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary))
		{
			return true;
		}
		return false;
	}

	internal static bool CanUploadFilesWithNoExecuteFlag(SPList list)
	{
		if (!SPUtility.IsMySiteDocumentLibrary(list.BaseTemplate))
		{
			return !SPKillSwitch.IsActivated(s_gAlwaysAllowUploadWebFiles, "1/21/2018", "SNAP_AlwaysAllowWebFiles");
		}
		return true;
	}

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
			string value = string.Empty;
			if (settings.TryGetProperty("TenantSyncExtensionExclusionList", out value) && !string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(16917022u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Fetched SyncExtensionExclusionList {0} for subscription id {1}", value, web.Site.SafeSubScriptionId);
				stringBuilder.Append('|');
				stringBuilder.Append(value);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16917023u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Calling the subscription settings service failed in a bad way. Site: {0} Subscription: {1} - {2}", web.Site.ID, web.Site.SafeSubScriptionId, ex.ToString());
		}
		return stringBuilder.ToString();
	}
}
