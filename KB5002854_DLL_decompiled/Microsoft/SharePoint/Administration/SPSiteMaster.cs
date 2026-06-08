using System;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteMaster
{
	internal static readonly Guid SiteMasterSubscriptionId = new Guid("791f468c-f0a2-4aa8-a6fa-a7daf205c8a7");

	internal static Guid ForceNoValidationGroupTemplateKillSwitchGuid = new Guid("7682B7C0-B0BB-4031-AAA2-BBB18F60700F");

	internal static Guid ForceNoValidationPublishingTemplateKillSwitchGuid = new Guid("0A45561D-79C9-4CD1-A828-D4464A3540B7");

	internal static Guid ForceNoValidationRedirectSiteTemplateKillSwitchGuid = new Guid("AB4582E4-7413-491B-ABB4-314EAFB2E538");

	internal static Guid DoNotOverwriteSiteMasterIsValidChecksKillSwitchGuid = new Guid("DB9CC11E-B962-492C-B4FC-893355556E06");

	internal static Guid SkipSiteMasterUpgradeCheckKillSwitch = new Guid("d7686693-c528-46ca-b2e9-a821fad2b2da");

	internal static Guid SkipSiteMasterUpgradeCheckOnRedirectSiteKillSwitch = new Guid("8770A065-3D26-413C-917D-D9C03613B76F");

	private static Guid SkipFarmFeatureHashCheckForODBKillSwitchGuid = new Guid("0124B281-8F05-413A-B98D-8DD0C818B5CD");

	private static readonly string SkipFarmFeatureHashCheckForODBKillSwitchLastModifiedDate = "02/06/2017";

	private static readonly string SkipFarmFeatureHashCheckForODBKillSwitchLabel = "SPSiteMaster_SkipFarmFeatureHashCheckForODBKillSwitch";

	private static readonly Guid IgnoreSiteMasterSubscriptionSettingsKillSwitch = new Guid("590f3c81-1ba4-40f2-8277-f9515b29290e");

	private static readonly string IgnoreSiteMasterSubscriptionSettingsKillSwitchLastModifiedDate = "08/16/2016";

	private static readonly string IgnoreSiteMasterSubscriptionSettingsKillSwitchLabel = "SubscriptionSettings_IgnoreSiteMasterSubscriptionSettings";

	internal static readonly string[] DefaultTemplatesWithSiteMasterModeOn = new string[9]
	{
		new SPWebTemplateNameCompatibilityPair("SPSPERS#2", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("SPSPERS#6", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("SPSPERS#7", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("SPSPERS#8", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("SPSPERS#9", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("SPSPERS#10", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("STS#0", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("STS#3", 15).ToString(),
		new SPWebTemplateNameCompatibilityPair("SITEPAGEPUBLISHING#0", 15).ToString()
	};

	private SPFeatureActivationInfoCollection m_faicol;

	private SPFeatureActivationInfoCollection m_faicolAsync;

	private bool m_bIsDirty;

	private int m_featureDefHash;

	private DateTime m_lastValidationTime;

	private int m_hoursSinceLastInvalidation;

	public SPContentDatabase ContentDatabase { get; internal set; }

	public Guid SiteId { get; internal set; }

	public string TemplateName { get; internal set; }

	public uint Language { get; internal set; }

	public int CompatibilityLevel { get; internal set; }

	public SPFeatureActivationInfoCollection FeaturesToActivateOnCopy
	{
		get
		{
			if (m_faicol == null && !SPFeatureActivationInfoCollection.TryParse(FeaturesToActivateString, out m_faicol))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid featuresToActivate string: {0}", new object[1] { FeaturesToActivateString }));
			}
			return m_faicol;
		}
	}

	public SPFeatureActivationInfoCollection FeaturesToActivateAsync
	{
		get
		{
			if (m_faicolAsync == null && !SPFeatureActivationInfoCollection.TryParse(FeaturesToActivateAsyncString, out m_faicolAsync))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid featuresToActivate string: {0}", new object[1] { FeaturesToActivateAsyncString }));
			}
			return m_faicolAsync;
		}
	}

	internal int FeatureDefHash
	{
		get
		{
			return m_featureDefHash;
		}
		set
		{
			m_featureDefHash = value;
			m_bIsDirty = true;
		}
	}

	internal DateTime LastValidationTime
	{
		get
		{
			return m_lastValidationTime;
		}
		set
		{
			m_lastValidationTime = value;
			m_bIsDirty = true;
		}
	}

	internal int HoursSinceLastValidation
	{
		get
		{
			if (ContentDatabase.SupportsSiteMasterInvalidationTimerJob)
			{
				return (DateTime.UtcNow - m_lastValidationTime).Hours;
			}
			return m_hoursSinceLastInvalidation;
		}
		private set
		{
			m_hoursSinceLastInvalidation = value;
		}
	}

	private string FeaturesToActivateString { get; set; }

	internal string FeaturesToActivateAsyncString { get; set; }

	internal static bool ShouldIgnoreSiteMasterSubscriptionSettings()
	{
		return !SPKillSwitch.IsActivated(IgnoreSiteMasterSubscriptionSettingsKillSwitch, IgnoreSiteMasterSubscriptionSettingsKillSwitchLastModifiedDate, IgnoreSiteMasterSubscriptionSettingsKillSwitchLabel);
	}

	internal static bool ShouldSkipFarmFeatureHashCheckForODB()
	{
		return !SPKillSwitch.IsActivated(SkipFarmFeatureHashCheckForODBKillSwitchGuid, SkipFarmFeatureHashCheckForODBKillSwitchLastModifiedDate, SkipFarmFeatureHashCheckForODBKillSwitchLabel);
	}

	internal SPSiteMaster(SPContentDatabase db)
	{
		ContentDatabase = db;
	}

	internal SPSiteMaster(SPContentDatabase db, Guid siteId, string templateName, uint language, int compatibilityLevel, int featureDefHash, DateTime lastValidationTime, string featuresToActivateOnCopy, string featuresToActivateAsync)
	{
		ContentDatabase = db;
		SiteId = siteId;
		TemplateName = templateName;
		Language = language;
		CompatibilityLevel = compatibilityLevel;
		FeatureDefHash = featureDefHash;
		m_lastValidationTime = lastValidationTime;
		FeaturesToActivateString = featuresToActivateOnCopy;
		FeaturesToActivateAsyncString = featuresToActivateAsync;
	}

	internal void InitFromReader(SqlDataReader dr)
	{
		int num = 0;
		SiteId = (Guid)dr[num++];
		TemplateName = (string)dr[num++];
		Language = (uint)(int)dr[num++];
		CompatibilityLevel = (int)dr[num++];
		FeatureDefHash = (int)dr[num++];
		if (ContentDatabase.SupportsSiteMasterInvalidationTimerJob)
		{
			m_lastValidationTime = (DateTime)dr[num++];
		}
		else
		{
			m_hoursSinceLastInvalidation = (int)dr[num++];
		}
		FeaturesToActivateString = (string)dr[num++];
		if (ContentDatabase.SupportsFeaturesToActivateAsync)
		{
			int ordinal = num++;
			if (!dr.IsDBNull(ordinal))
			{
				FeaturesToActivateAsyncString = (string)dr[ordinal];
			}
			else
			{
				FeaturesToActivateAsyncString = string.Empty;
			}
		}
		else
		{
			FeaturesToActivateAsyncString = string.Empty;
			ULS.SendTraceTag(17367702u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Skipped reading FeaturesToActivateAsyncString as DB {0} does not support FeaturesToActivateAsync", ContentDatabase.Name);
		}
	}

	internal bool IsValid(bool honorSoftLock = false)
	{
		bool result = true;
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		bool flag5 = true;
		bool flag6 = !SPKillSwitch.IsActivated(DoNotOverwriteSiteMasterIsValidChecksKillSwitchGuid, "1/17/2017", "SPSiteMaster.ForceNoValidationODBTemplate");
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMaster.IsValid", TaggingUtilities.ReserveTag(6431840u), TaggingUtilities.ReserveTag(6431841u), TaggingUtilities.ReserveTag(6431842u)))
		{
			string text = string.Empty;
			string text2 = TemplateName.ToUpper();
			if (honorSoftLock)
			{
				ULS.SendTraceTag(21845730u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.IsValid]: SoftLock check will be performed.  honorSoftLock=[{0}].  ", honorSoftLock.ToString());
				bool flag7 = SPKillSwitch.IsActivated(ForceNoValidationGroupTemplateKillSwitchGuid, "12/08/2016", "SPSiteMaster.ForceNoValidationGroupTemplate");
				bool flag8 = SPKillSwitch.IsActivated(ForceNoValidationPublishingTemplateKillSwitchGuid, "12/08/2016", "SPSiteMaster.ForceNoValidationPublishingTemplate");
				bool flag9 = SPKillSwitch.IsActivated(ForceNoValidationRedirectSiteTemplateKillSwitchGuid, "1/22/2018", "SPSiteMaster.ForceNoValidationRedirectSiteTemplate");
				if ((!flag7 && text2.Contains("GROUP")) || (!flag8 && text2.Contains("SITEPAGEPUBLISHING")) || (!flag8 && text2.Contains("STS#3")) || (!flag9 && text2.Contains("REDIRECTSITE#")))
				{
					ULS.SendTraceTag(18655434u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.IsValid]: Template [{0}] is in SoftLock! SiteMaster Validation based on Farm Feature Hash, etc NOT NEEDED for Site Id: [{1}] in  Database: [{2}], Language: [{3}].", TemplateName, SiteId.ToString(), ContentDatabase.Name, Language);
					result = true;
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(18655435u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "[SiteMaster.IsValid]: Template [{0}] is NOT in SoftLock!  SiteMaster Validation based on Farm Feature Hash, etc NEEDED for Site Id: [{1}] in  Database: [{2}], Language: [{3}].", TemplateName, SiteId.ToString(), ContentDatabase.Name, Language);
				}
			}
			else
			{
				ULS.SendTraceTag(21845731u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.IsValid]: SoftLock check NOT done for template [{0}]! honorSoftLock=[{1}].  Extensive checks will be done.  doAdditionalValidityChecks=[{2}] ", TemplateName, honorSoftLock, flag);
			}
			bool flag10 = !SPKillSwitch.IsActivated(SkipSiteMasterUpgradeCheckKillSwitch, "4/24/2017", "SPSiteMaster.SkipSiteMasterUpgradeCheckKillSwitch");
			bool flag11 = !SPKillSwitch.IsActivated(SkipSiteMasterUpgradeCheckOnRedirectSiteKillSwitch, "1/22/2018", "SPSiteMaster.SkipSiteMasterUpgradeCheckOnRedirectSiteKillSwitch");
			if (flag10)
			{
				if (text2.Contains("SPSPERS") || text2.Contains("GROUP") || text2.Contains("SITEPAGEPUBLISHING") || text2.Contains("STS#3") || (flag11 && text2.Contains("REDIRECTSITE#")))
				{
					ULS.SendTraceTag(22640149u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Skipping Site master needs upgrade check for SiteId [{0}] with Template: [{1}]", SiteId.ToString(), TemplateName);
				}
				else
				{
					flag10 = false;
				}
			}
			try
			{
				using (SPSite sPSite = new SPSite(SiteId))
				{
					text = ((sPSite.Url != null) ? sPSite.Url : string.Empty);
					ULS.SendTraceTag(3781464u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "Site master validation. Id: [{0}], Url: [{1}] Template: [{2}], Database: [{3}], Language: [{4}], LastValidationTime: [{5}]", SiteId.ToString(), sPSite.Url, TemplateName, ContentDatabase.Name, Language, LastValidationTime.ToString("o"));
					if (sPSite.SiteSubscription == null || sPSite.SiteSubscription.Id != SiteMasterSubscriptionId)
					{
						ULSCat msoulscat_WSS_SiteMaster = ULSCat.msoulscat_WSS_SiteMaster;
						object[] array = new object[7]
						{
							SiteId.ToString(),
							(sPSite.SiteSubscription == null) ? "null" : sPSite.SiteSubscription.Id.ToString(),
							null,
							null,
							null,
							null,
							null
						};
						_ = SiteMasterSubscriptionId;
						array[2] = SiteMasterSubscriptionId.ToString();
						array[3] = sPSite.Url;
						array[4] = TemplateName;
						array[5] = ContentDatabase.Name;
						array[6] = Language;
						ULS.SendTraceTag(3781463u, msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Site master has invalid subscription id [{1}]. Invalidating this site master. Id: [{0}], Expected Id: [{2}], Url: [{3}], Template: [{4}], Database: [{5}], Language: [{6}]", array);
						result = false;
						flag2 = false;
					}
					if (flag && !flag10 && sPSite.NeedsUpgrade)
					{
						ULS.SendTraceTag(3781466u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master needs upgrade, SiteId: [{0}], Url: [{1}] Template: [{2}], Database: [{3}], Language: [{4}]", SiteId.ToString(), sPSite.Url, TemplateName, ContentDatabase.Name, Language);
						result = false;
						flag3 = false;
					}
					int num = 0;
					bool flag12 = DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SiteMasterInvalidationTimerJob, null, Guid.Empty, out flag12) && flag12;
					bool flag13 = DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SiteMasterInvalidationCache, null, Guid.Empty, out flag13) && flag13 && flag12;
					if (flag && (HoursSinceLastValidation > SPWebService.ContentService.SiteMasterValidationIntervalInHours || !flag13 || !ContentDatabase.SupportsSiteMasterInvalidationTimerJob))
					{
						if (flag13 && ContentDatabase.SupportsSiteMasterInvalidationTimerJob)
						{
							ULS.SendTraceTag(6431843u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Master validation period expired. Check if the [{0}] timer job is running. SiteId: [{1}], Template: [{2}], Database: [{3}], Language: [{4}]", SPResource.GetString("SPSiteMasterInvalidationJobName"), SiteId.ToString(), TemplateName, ContentDatabase.Name, Language);
						}
						num = SPSiteMasterManager.GetEffectiveFeaturesHash();
						bool flag14 = true;
						bool flag15 = ShouldSkipFarmFeatureHashCheckForODB();
						if (honorSoftLock && flag15 && text2.Contains("SPSPERS"))
						{
							flag14 = false;
							ULS.SendTraceTag(21547103u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[ODB Modified Soft Lock]: SKIPPING Feature Hash Check for ODB! shouldSkipFarmFeatureHashCheckForODB; [{0}] Template: [{1}], Database: [{2}], Language: [{3}]", flag15.ToString(), TemplateName, ContentDatabase.Name, Language);
						}
						else
						{
							ULS.SendTraceTag(21547104u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[ODB Modified Soft Lock]: Proceeding with Feature Hash Check for ODB! shouldSkipFarmFeatureHashCheckForODB; [{0}] Template: [{1}], Database: [{2}], Language: [{3}]", flag15.ToString(), TemplateName, ContentDatabase.Name, Language);
						}
						if (flag && flag14 && FeatureDefHash != num)
						{
							ULS.SendTraceTag(3781465u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master Hash does not match features Hash. SiteId: [{0}], stored: [{1}], computed: [{2}], Url: [{3}], Template: [{4}], Database: [{5}], Language: [{6}]", SiteId.ToString(), FeatureDefHash, num, sPSite.Url, TemplateName, ContentDatabase.Name, Language);
							result = false;
							flag4 = false;
						}
						else
						{
							ULS.SendTraceTag(18655436u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master Hash MATCH features Hash. SiteId: [{0}], stored: [{1}], computed: [{2}], Url: [{3}], Template: [{4}], Database: [{5}], Language: [{6}]", SiteId.ToString(), FeatureDefHash, num, text, TemplateName, ContentDatabase.Name, Language);
							flag4 = true;
						}
					}
				}
				SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(SiteId, SPFarm.Local);
				if (sPSiteLookupInfo == null)
				{
					result = false;
					flag5 = false;
					ULS.SendTraceTag(19182080u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SiteMaster NOT FOUND from SPSiteCache.LookupById(). SiteMaster is NOT Valid!  Template is [{0}] for Site Id: [{1}] in  Database: [{2}], Language: [{3}].", TemplateName, SiteId.ToString(), ContentDatabase.Name, Language);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18655437u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Site master IsValid threw an exception for SiteId: [{0}], Url: [{1}], Template: [{2}], Database: [{3}], Language: [{4}].  Exception Details: [{5}]", SiteId.ToString(), text, TemplateName, ContentDatabase.Name, Language, ex.ToString());
				result = false;
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
			sPReliabilityMonitor.Success();
		}
		if (flag6)
		{
			if (flag2 && flag3 && flag4 && flag5)
			{
				result = true;
				ULS.SendTraceTag(21305218u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master IsValid is TRUE!: [{0}], Template: [{1}], Database: [{2}], Language: [{3}].  siteSubscriptionCheckPassed: [{4}]; upgradeCheckPassed:[{5}]; featuresHashCheckPassed:[{6}]; spSiteLookUpCheckPassed:[{7}];", SiteId.ToString(), TemplateName, ContentDatabase.Name, Language, flag2.ToString(), flag3.ToString(), flag4.ToString(), flag5.ToString());
			}
			else
			{
				result = false;
				ULS.SendTraceTag(21305219u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Site master IsValid is FALSE!: [{0}], Template: [{1}], Database: [{2}], Language: [{3}].  siteSubscriptionCheckPassed: [{4}]; upgradeCheckPassed:[{5}]; featuresHashCheckPassed:[{6}]; spSiteLookUpCheckPassed:[{7}];", SiteId.ToString(), TemplateName, ContentDatabase.Name, Language, flag2.ToString(), flag3.ToString(), flag4.ToString(), flag5.ToString());
			}
		}
		return result;
	}

	internal void Delete()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMaster.Delete", TaggingUtilities.ReserveTag(6431872u), TaggingUtilities.ReserveTag(6431873u), TaggingUtilities.ReserveTag(6431874u));
		try
		{
			using SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(SiteId);
			sPSiteAdministration.Delete();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure($"Exception deleting site master with id {SiteId} on Content database {ContentDatabase.Name}: {ex.ToString()}");
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	internal void Update()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMaster.Update", TaggingUtilities.ReserveTag(6431875u), TaggingUtilities.ReserveTag(6431876u), TaggingUtilities.ReserveTag(6431877u));
		if (!m_bIsDirty)
		{
			return;
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSiteMaster(SiteId, FeatureDefHash, LastValidationTime);
			ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue > 0)
			{
				throw new SPException(SPResource.GetString("SiteMaster_CannotAcquireSiteMaster", TemplateName, Language, CompatibilityLevel));
			}
			m_bIsDirty = false;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}
}
