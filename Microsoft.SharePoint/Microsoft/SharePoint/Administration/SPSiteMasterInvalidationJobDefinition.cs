using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009DC RID: 2524
	internal class SPSiteMasterInvalidationJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x17001DCE RID: 7630
		// (get) Token: 0x06006948 RID: 26952 RVA: 0x0031E221 File Offset: 0x0031C421
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPSiteMasterInvalidationJobName", new object[0]);
			}
		}

		// Token: 0x17001DCF RID: 7631
		// (get) Token: 0x06006949 RID: 26953 RVA: 0x0031E233 File Offset: 0x0031C433
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteMasterInvalidationJobDescription", new object[0]);
			}
		}

		// Token: 0x0600694A RID: 26954 RVA: 0x0031E245 File Offset: 0x0031C445
		public SPSiteMasterInvalidationJobDefinition()
		{
		}

		// Token: 0x0600694B RID: 26955 RVA: 0x0031E272 File Offset: 0x0031C472
		public SPSiteMasterInvalidationJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x0600694C RID: 26956 RVA: 0x0031E908 File Offset: 0x0031CB08
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (!this.CanExecute(contentDatabase))
			{
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterInvalidationJobDefinition-Execute", TaggingUtilities.ReserveTag(6431941U), TaggingUtilities.ReserveTag(6431942U), TaggingUtilities.ReserveTag(6431943U), SPLogType.Engagement, null))
			{
				try
				{
					SPSiteMasterManager mgr = new SPSiteMasterManager(contentDatabase);
					int featureDefHash = SPSiteMasterManager.GetEffectiveFeaturesHash();
					IEnumerable<SPSiteMaster> enumerable = from m in mgr.GetSiteMasters()
						orderby m.LastValidationTime descending
						select m;
					using (IEnumerator<SPSiteMaster> enumerator = enumerable.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SPSiteMaster currentMaster = enumerator.Current;
							bool sitemasterExpired = currentMaster.LastValidationTime < this.sitemasterExpirationTime;
							if (sitemasterExpired)
							{
								ULS.SendTraceTag(17409756U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master has expired [LastValidationTime={0}] [sitemasterExpirationTime = {1}]. Forcing recreate", new object[] { currentMaster.LastValidationTime, this.sitemasterExpirationTime });
							}
							if (sitemasterExpired || currentMaster.FeatureDefHash != featureDefHash)
							{
								string webTemplate = currentMaster.TemplateName;
								uint nLCID = currentMaster.Language;
								int compatibilityLevel = currentMaster.CompatibilityLevel;
								SPSite masterSite = null;
								SPSite tempMasterSite = null;
								using (SPReliabilityMonitor loopMonitor = new SPReliabilityMonitor("SPSiteMasterInvalidationJobDefinition.Execute-MasterValidationLoop", TaggingUtilities.ReserveTag(6431944U), TaggingUtilities.ReserveTag(6431945U), TaggingUtilities.ReserveTag(6431946U), SPLogType.Engagement, null))
								{
									mgr.RunWithSpecialPrivileges(delegate
									{
										try
										{
											ULS.SendTraceTag(6431947U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Farm level Feature hash is different [MasterSiteId={0}] [MasterLevelHash={1}] [FarmLevelHash={2}] [LastValidationTime={3}] [ContentDBName={4}] [ContentDBID={5}].", new object[] { currentMaster.SiteId, currentMaster.FeatureDefHash, featureDefHash, currentMaster.LastValidationTime, contentDatabase.Name, contentDatabase.Id });
											using (masterSite = new SPSite(currentMaster.SiteId))
											{
												string cachedFeatureHashKey = this.GetCachedFeatureHashKey(currentMaster);
												if (this.cachedFeatureHashes.ContainsKey(cachedFeatureHashKey))
												{
													DateTime created = this.cachedFeatureHashes[cachedFeatureHashKey].Created;
													if (!(created.Add(this.CachedFeatureHashExpiration) < DateTime.UtcNow))
													{
														goto IL_01B6;
													}
												}
												tempMasterSite = mgr.CreateSiteForMaster(webTemplate, nLCID, compatibilityLevel);
												this.cachedFeatureHashes[cachedFeatureHashKey] = new SPSiteMasterInvalidationJobDefinition.CachedFeatureHash(this.CalculateFeatureHash(tempMasterSite), DateTime.UtcNow);
												IL_01B6:
												if (this.IsActivatedFeaturesHashChanged(masterSite, this.cachedFeatureHashes[cachedFeatureHashKey].FeatureHash) || !currentMaster.IsValid(false) || sitemasterExpired)
												{
													ULS.SendTraceTag(6431948U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Invalidating site master [SiteId={0}] [Url={1}] [Database={2}] [DatabaseId={3}] [Template={4}] [LCID={5}] [CompatibilityLevel={6}].", new object[] { masterSite.ID, masterSite.Url, contentDatabase.Name, contentDatabase.Id, webTemplate, nLCID, compatibilityLevel });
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
													ULS.SendTraceTag(6431949U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "New master is created successfully [Database={0}] [DatabaseId={1}] [Template={2}] [LCID={3}] [CompatibilityLevel={4}].", new object[] { contentDatabase.Name, contentDatabase.Id, webTemplate, nLCID, compatibilityLevel });
												}
												else
												{
													ULS.SendTraceTag(6431950U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Master is still valid. Updating Validation time and Feature hash. [SiteId={0}] [Url={1}] [Database={2}] [DatabaseId={3}] [Template={4}] [LCID={5}] [CompatibilityLevel={6}].", new object[] { masterSite.ID, masterSite.Url, contentDatabase.Name, contentDatabase.Id, webTemplate, nLCID, compatibilityLevel });
													currentMaster.FeatureDefHash = featureDefHash;
													currentMaster.LastValidationTime = DateTime.UtcNow;
													currentMaster.Update();
												}
											}
											loopMonitor.Success(null);
										}
										catch (Exception ex2)
										{
											string text2 = string.Format("Exception while invalidating master [SiteId={0}] [Database={1}] [DatabaseId={2}] [Template={3}] [LCID={4}] [CompatibilityLevel={5}]. {6}", new object[] { currentMaster.SiteId, contentDatabase.Name, contentDatabase.Id, webTemplate, nLCID, compatibilityLevel, ex2 });
											loopMonitor.UnexpectedFailure(text2, null);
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
							}
						}
					}
				}
				catch (Exception ex)
				{
					string text = string.Format("Error while executing [{0}] timer job for Database [Name={1}] [Id={2}] {3}", new object[] { this.DisplayName, contentDatabase.Name, contentDatabase.Id, ex });
					spreliabilityMonitor.UnexpectedFailure(text, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600694D RID: 26957 RVA: 0x0031EC30 File Offset: 0x0031CE30
		private string GetCachedFeatureHashKey(SPSiteMaster currentMaster)
		{
			return currentMaster.CompatibilityLevel + currentMaster.TemplateName;
		}

		// Token: 0x0600694E RID: 26958 RVA: 0x0031EC48 File Offset: 0x0031CE48
		private bool CanExecute(SPContentDatabase contentDatabase)
		{
			bool flag = false;
			if (!DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SiteMasterInvalidationTimerJob, null, Guid.Empty, out flag) || !flag)
			{
				ULS.SendTraceTag(6431938U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SiteMasterInvalidationTimerJob flight is not enabled. [DatabaseName={0}] [DatabaseId={1}].", new object[] { contentDatabase.Name, contentDatabase.Id });
				return false;
			}
			SPSiteMasterMode siteMasterMode = SPWebService.ContentService.SiteMasterMode;
			if (siteMasterMode != SPSiteMasterMode.On)
			{
				ULS.SendTraceTag(6431939U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master mode is not On. [SiteMasterMode={0}] [DatabaseName={1}] [DatabaseId={2}].", new object[] { siteMasterMode, contentDatabase.Name, contentDatabase.Id });
				return false;
			}
			if (!contentDatabase.SupportsSiteMasterInvalidationTimerJob)
			{
				ULS.SendTraceTag(6431940U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "Database [Name={0}] [Id={1}] [SchemaVersion={2}] [SProcSchemaVersion={3}] Dosent support site master invalidation timer job.", new object[] { contentDatabase.Name, contentDatabase.Id, contentDatabase.SchemaVersion, contentDatabase.StoredProceduresSchemaVersion });
				return false;
			}
			return true;
		}

		// Token: 0x0600694F RID: 26959 RVA: 0x0031ED9C File Offset: 0x0031CF9C
		private bool AreActivateOnCopyFeaturesChanged(SPSiteMaster master)
		{
			Dictionary<Guid, SPFeatureActivationInfo> dictionary = (from fai in master.FeaturesToActivateOnCopy
				group fai by fai.FeatureId into grp
				select grp.First<SPFeatureActivationInfo>()).ToDictionary<SPFeatureActivationInfo, Guid>((SPFeatureActivationInfo fai) => fai.FeatureId);
			IEnumerable<SPFeatureActivationInfo> enumerable = from fai in SPFeatureActivationContext.Current.FeaturesToActivateOnCopy
				group fai by fai.FeatureId into grp
				select grp.First<SPFeatureActivationInfo>();
			Dictionary<Guid, SPFeatureActivationInfo> dictionary2 = (from fai in master.FeaturesToActivateAsync
				group fai by fai.FeatureId into grp
				select grp.First<SPFeatureActivationInfo>()).ToDictionary<SPFeatureActivationInfo, Guid>((SPFeatureActivationInfo fai) => fai.FeatureId);
			IEnumerable<SPFeatureActivationInfo> enumerable2 = from fai in SPFeatureActivationContext.Current.FeaturesToActivateAsync
				group fai by fai.FeatureId into grp
				select grp.First<SPFeatureActivationInfo>();
			bool flag = false;
			if (dictionary.Count != enumerable.Count<SPFeatureActivationInfo>() || dictionary2.Count != enumerable2.Count<SPFeatureActivationInfo>())
			{
				flag = true;
			}
			else
			{
				foreach (SPFeatureActivationInfo spfeatureActivationInfo in enumerable)
				{
					if (!dictionary.ContainsKey(spfeatureActivationInfo.FeatureId))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					foreach (SPFeatureActivationInfo spfeatureActivationInfo2 in enumerable2)
					{
						if (!dictionary.ContainsKey(spfeatureActivationInfo2.FeatureId))
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(6431951U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Features to activate on copy are changed [MasterId={0}].", new object[] { master.SiteId });
			}
			return flag;
		}

		// Token: 0x06006950 RID: 26960 RVA: 0x0031F01C File Offset: 0x0031D21C
		private bool IsActivatedFeaturesHashChanged(SPSite master, int cachedFeatureHash)
		{
			int num = this.CalculateFeatureHash(master);
			bool flag = num != cachedFeatureHash;
			if (flag)
			{
				ULS.SendTraceTag(6431952U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Feature hash is changed [MasterUrl={0}, FeatureHash={1}] [CachedFeatureHash={2}].", new object[] { master.Url, num, cachedFeatureHash });
			}
			return flag;
		}

		// Token: 0x06006951 RID: 26961 RVA: 0x0031F078 File Offset: 0x0031D278
		private int CalculateFeatureHash(SPSite site)
		{
			int num = 0;
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)site.Features))
			{
				if (spfeature.Definition != null)
				{
					num ^= spfeature.Definition.Hash;
				}
			}
			foreach (SPFeature spfeature2 in ((IEnumerable<SPFeature>)site.RootWeb.Features))
			{
				if (spfeature2.Definition != null)
				{
					num ^= spfeature2.Definition.Hash;
				}
			}
			return num;
		}

		// Token: 0x04003E1D RID: 15901
		internal const string DefaultName = "job-site-master-invalidation";

		// Token: 0x04003E1E RID: 15902
		internal readonly TimeSpan CachedFeatureHashExpiration = new TimeSpan(1, 0, 0, 0);

		// Token: 0x04003E1F RID: 15903
		private Dictionary<string, SPSiteMasterInvalidationJobDefinition.CachedFeatureHash> cachedFeatureHashes = new Dictionary<string, SPSiteMasterInvalidationJobDefinition.CachedFeatureHash>();

		// Token: 0x04003E20 RID: 15904
		[Persisted]
		private DateTime sitemasterExpirationTime = DateTime.MinValue;

		// Token: 0x020009DD RID: 2525
		private struct CachedFeatureHash
		{
			// Token: 0x0600695D RID: 26973 RVA: 0x0031F138 File Offset: 0x0031D338
			internal CachedFeatureHash(int featureHash, DateTime created)
			{
				this.FeatureHash = featureHash;
				this.Created = created;
			}

			// Token: 0x04003E2C RID: 15916
			internal int FeatureHash;

			// Token: 0x04003E2D RID: 15917
			internal DateTime Created;
		}
	}
}
