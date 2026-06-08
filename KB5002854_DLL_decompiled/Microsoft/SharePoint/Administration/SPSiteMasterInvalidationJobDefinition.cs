using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteMasterInvalidationJobDefinition : SPContentDatabaseJobDefinition
{
	private struct CachedFeatureHash
	{
		internal int FeatureHash;

		internal DateTime Created;

		internal CachedFeatureHash(int featureHash, DateTime created)
		{
			FeatureHash = featureHash;
			Created = created;
		}
	}

	internal const string DefaultName = "job-site-master-invalidation";

	internal readonly TimeSpan CachedFeatureHashExpiration = new TimeSpan(1, 0, 0, 0);

	private Dictionary<string, CachedFeatureHash> cachedFeatureHashes = new Dictionary<string, CachedFeatureHash>();

	[Persisted]
	private DateTime sitemasterExpirationTime = DateTime.MinValue;

	public override string DisplayName => SPResource.GetString("SPSiteMasterInvalidationJobName");

	public override string Description => SPResource.GetString("SPSiteMasterInvalidationJobDescription");

	public SPSiteMasterInvalidationJobDefinition()
	{
	}

	public SPSiteMasterInvalidationJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!CanExecute(contentDatabase))
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterInvalidationJobDefinition-Execute", TaggingUtilities.ReserveTag(6431941u), TaggingUtilities.ReserveTag(6431942u), TaggingUtilities.ReserveTag(6431943u));
		try
		{
			SPSiteMasterManager mgr = new SPSiteMasterManager(contentDatabase);
			int featureDefHash = SPSiteMasterManager.GetEffectiveFeaturesHash();
			IEnumerable<SPSiteMaster> enumerable = from m in mgr.GetSiteMasters()
				orderby m.LastValidationTime descending
				select m;
			foreach (SPSiteMaster currentMaster in enumerable)
			{
				bool sitemasterExpired = currentMaster.LastValidationTime < sitemasterExpirationTime;
				if (sitemasterExpired)
				{
					ULS.SendTraceTag(17409756u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master has expired [LastValidationTime={0}] [sitemasterExpirationTime = {1}]. Forcing recreate", currentMaster.LastValidationTime, sitemasterExpirationTime);
				}
				if (!sitemasterExpired && currentMaster.FeatureDefHash == featureDefHash)
				{
					continue;
				}
				string webTemplate = currentMaster.TemplateName;
				uint nLCID = currentMaster.Language;
				int compatibilityLevel = currentMaster.CompatibilityLevel;
				SPSite masterSite = null;
				SPSite tempMasterSite = null;
				SPReliabilityMonitor loopMonitor = new SPReliabilityMonitor("SPSiteMasterInvalidationJobDefinition.Execute-MasterValidationLoop", TaggingUtilities.ReserveTag(6431944u), TaggingUtilities.ReserveTag(6431945u), TaggingUtilities.ReserveTag(6431946u));
				try
				{
					mgr.RunWithSpecialPrivileges(delegate
					{
						try
						{
							ULS.SendTraceTag(6431947u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Farm level Feature hash is different [MasterSiteId={0}] [MasterLevelHash={1}] [FarmLevelHash={2}] [LastValidationTime={3}] [ContentDBName={4}] [ContentDBID={5}].", currentMaster.SiteId, currentMaster.FeatureDefHash, featureDefHash, currentMaster.LastValidationTime, contentDatabase.Name, contentDatabase.Id);
							using (masterSite = new SPSite(currentMaster.SiteId))
							{
								string cachedFeatureHashKey = GetCachedFeatureHashKey(currentMaster);
								if (!cachedFeatureHashes.ContainsKey(cachedFeatureHashKey) || cachedFeatureHashes[cachedFeatureHashKey].Created.Add(CachedFeatureHashExpiration) < DateTime.UtcNow)
								{
									tempMasterSite = mgr.CreateSiteForMaster(webTemplate, nLCID, compatibilityLevel);
									cachedFeatureHashes[cachedFeatureHashKey] = new CachedFeatureHash(CalculateFeatureHash(tempMasterSite), DateTime.UtcNow);
								}
								if (IsActivatedFeaturesHashChanged(masterSite, cachedFeatureHashes[cachedFeatureHashKey].FeatureHash) || !currentMaster.IsValid() || sitemasterExpired)
								{
									ULS.SendTraceTag(6431948u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Invalidating site master [SiteId={0}] [Url={1}] [Database={2}] [DatabaseId={3}] [Template={4}] [LCID={5}] [CompatibilityLevel={6}].", masterSite.ID, masterSite.Url, contentDatabase.Name, contentDatabase.Id, webTemplate, nLCID, compatibilityLevel);
									currentMaster.Delete();
									if (tempMasterSite == null)
									{
										mgr.CreateNewSiteMaster(webTemplate, nLCID, compatibilityLevel);
									}
									else
									{
										mgr.AddSiteAsMaster(tempMasterSite, webTemplate, nLCID, compatibilityLevel);
										tempMasterSite.Dispose();
										tempMasterSite = null;
									}
									ULS.SendTraceTag(6431949u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "New master is created successfully [Database={0}] [DatabaseId={1}] [Template={2}] [LCID={3}] [CompatibilityLevel={4}].", contentDatabase.Name, contentDatabase.Id, webTemplate, nLCID, compatibilityLevel);
								}
								else
								{
									ULS.SendTraceTag(6431950u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Master is still valid. Updating Validation time and Feature hash. [SiteId={0}] [Url={1}] [Database={2}] [DatabaseId={3}] [Template={4}] [LCID={5}] [CompatibilityLevel={6}].", masterSite.ID, masterSite.Url, contentDatabase.Name, contentDatabase.Id, webTemplate, nLCID, compatibilityLevel);
									currentMaster.FeatureDefHash = featureDefHash;
									currentMaster.LastValidationTime = DateTime.UtcNow;
									currentMaster.Update();
								}
							}
							loopMonitor.Success();
						}
						catch (Exception ex2)
						{
							string message2 = $"Exception while invalidating master [SiteId={currentMaster.SiteId}] [Database={contentDatabase.Name}] [DatabaseId={contentDatabase.Id}] [Template={webTemplate}] [LCID={nLCID}] [CompatibilityLevel={compatibilityLevel}]. {ex2}";
							loopMonitor.UnexpectedFailure(message2);
						}
						finally
						{
							if (tempMasterSite != null)
							{
								tempMasterSite.Delete();
								tempMasterSite.Dispose();
							}
						}
					});
				}
				finally
				{
					if (loopMonitor != null)
					{
						((IDisposable)loopMonitor).Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			string message = $"Error while executing [{DisplayName}] timer job for Database [Name={contentDatabase.Name}] [Id={contentDatabase.Id}] {ex}";
			sPReliabilityMonitor.UnexpectedFailure(message);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	private string GetCachedFeatureHashKey(SPSiteMaster currentMaster)
	{
		return currentMaster.CompatibilityLevel + currentMaster.TemplateName;
	}

	private bool CanExecute(SPContentDatabase contentDatabase)
	{
		bool isEnabled = false;
		if (!DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SiteMasterInvalidationTimerJob, null, Guid.Empty, out isEnabled) || !isEnabled)
		{
			ULS.SendTraceTag(6431938u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SiteMasterInvalidationTimerJob flight is not enabled. [DatabaseName={0}] [DatabaseId={1}].", contentDatabase.Name, contentDatabase.Id);
			return false;
		}
		SPSiteMasterMode siteMasterMode = SPWebService.ContentService.SiteMasterMode;
		if (siteMasterMode != SPSiteMasterMode.On)
		{
			ULS.SendTraceTag(6431939u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master mode is not On. [SiteMasterMode={0}] [DatabaseName={1}] [DatabaseId={2}].", siteMasterMode, contentDatabase.Name, contentDatabase.Id);
			return false;
		}
		if (!contentDatabase.SupportsSiteMasterInvalidationTimerJob)
		{
			ULS.SendTraceTag(6431940u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "Database [Name={0}] [Id={1}] [SchemaVersion={2}] [SProcSchemaVersion={3}] Dosent support site master invalidation timer job.", contentDatabase.Name, contentDatabase.Id, contentDatabase.SchemaVersion, contentDatabase.StoredProceduresSchemaVersion);
			return false;
		}
		return true;
	}

	private bool AreActivateOnCopyFeaturesChanged(SPSiteMaster master)
	{
		Dictionary<Guid, SPFeatureActivationInfo> dictionary = (from fai in master.FeaturesToActivateOnCopy
			group fai by fai.FeatureId into grp
			select grp.First()).ToDictionary((SPFeatureActivationInfo fai) => fai.FeatureId);
		IEnumerable<SPFeatureActivationInfo> enumerable = from fai in SPFeatureActivationContext.Current.FeaturesToActivateOnCopy
			group fai by fai.FeatureId into grp
			select grp.First();
		Dictionary<Guid, SPFeatureActivationInfo> dictionary2 = (from fai in master.FeaturesToActivateAsync
			group fai by fai.FeatureId into grp
			select grp.First()).ToDictionary((SPFeatureActivationInfo fai) => fai.FeatureId);
		IEnumerable<SPFeatureActivationInfo> enumerable2 = from fai in SPFeatureActivationContext.Current.FeaturesToActivateAsync
			group fai by fai.FeatureId into grp
			select grp.First();
		bool flag = false;
		if (dictionary.Count != enumerable.Count() || dictionary2.Count != enumerable2.Count())
		{
			flag = true;
		}
		else
		{
			foreach (SPFeatureActivationInfo item in enumerable)
			{
				if (!dictionary.ContainsKey(item.FeatureId))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				foreach (SPFeatureActivationInfo item2 in enumerable2)
				{
					if (!dictionary.ContainsKey(item2.FeatureId))
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(6431951u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Features to activate on copy are changed [MasterId={0}].", master.SiteId);
		}
		return flag;
	}

	private bool IsActivatedFeaturesHashChanged(SPSite master, int cachedFeatureHash)
	{
		int num = CalculateFeatureHash(master);
		bool flag = num != cachedFeatureHash;
		if (flag)
		{
			ULS.SendTraceTag(6431952u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Feature hash is changed [MasterUrl={0}, FeatureHash={1}] [CachedFeatureHash={2}].", master.Url, num, cachedFeatureHash);
		}
		return flag;
	}

	private int CalculateFeatureHash(SPSite site)
	{
		int num = 0;
		foreach (SPFeature item in (IEnumerable<SPFeature>)site.Features)
		{
			if (item.Definition != null)
			{
				num ^= item.Definition.Hash;
			}
		}
		foreach (SPFeature item2 in (IEnumerable<SPFeature>)site.RootWeb.Features)
		{
			if (item2.Definition != null)
			{
				num ^= item2.Definition.Hash;
			}
		}
		return num;
	}
}
