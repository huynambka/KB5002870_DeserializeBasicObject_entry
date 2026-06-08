using System;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009D9 RID: 2521
	internal class SPSiteMaster
	{
		// Token: 0x06006901 RID: 26881 RVA: 0x0031A2AA File Offset: 0x003184AA
		internal static bool ShouldIgnoreSiteMasterSubscriptionSettings()
		{
			return !SPKillSwitch.IsActivated(SPSiteMaster.IgnoreSiteMasterSubscriptionSettingsKillSwitch, SPSiteMaster.IgnoreSiteMasterSubscriptionSettingsKillSwitchLastModifiedDate, SPSiteMaster.IgnoreSiteMasterSubscriptionSettingsKillSwitchLabel);
		}

		// Token: 0x06006902 RID: 26882 RVA: 0x0031A2C3 File Offset: 0x003184C3
		internal static bool ShouldSkipFarmFeatureHashCheckForODB()
		{
			return !SPKillSwitch.IsActivated(SPSiteMaster.SkipFarmFeatureHashCheckForODBKillSwitchGuid, SPSiteMaster.SkipFarmFeatureHashCheckForODBKillSwitchLastModifiedDate, SPSiteMaster.SkipFarmFeatureHashCheckForODBKillSwitchLabel);
		}

		// Token: 0x17001DC2 RID: 7618
		// (get) Token: 0x06006903 RID: 26883 RVA: 0x0031A2DC File Offset: 0x003184DC
		// (set) Token: 0x06006904 RID: 26884 RVA: 0x0031A2E4 File Offset: 0x003184E4
		public SPContentDatabase ContentDatabase { get; internal set; }

		// Token: 0x17001DC3 RID: 7619
		// (get) Token: 0x06006905 RID: 26885 RVA: 0x0031A2ED File Offset: 0x003184ED
		// (set) Token: 0x06006906 RID: 26886 RVA: 0x0031A2F5 File Offset: 0x003184F5
		public Guid SiteId { get; internal set; }

		// Token: 0x17001DC4 RID: 7620
		// (get) Token: 0x06006907 RID: 26887 RVA: 0x0031A2FE File Offset: 0x003184FE
		// (set) Token: 0x06006908 RID: 26888 RVA: 0x0031A306 File Offset: 0x00318506
		public string TemplateName { get; internal set; }

		// Token: 0x17001DC5 RID: 7621
		// (get) Token: 0x06006909 RID: 26889 RVA: 0x0031A30F File Offset: 0x0031850F
		// (set) Token: 0x0600690A RID: 26890 RVA: 0x0031A317 File Offset: 0x00318517
		public uint Language { get; internal set; }

		// Token: 0x17001DC6 RID: 7622
		// (get) Token: 0x0600690B RID: 26891 RVA: 0x0031A320 File Offset: 0x00318520
		// (set) Token: 0x0600690C RID: 26892 RVA: 0x0031A328 File Offset: 0x00318528
		public int CompatibilityLevel { get; internal set; }

		// Token: 0x17001DC7 RID: 7623
		// (get) Token: 0x0600690D RID: 26893 RVA: 0x0031A334 File Offset: 0x00318534
		public SPFeatureActivationInfoCollection FeaturesToActivateOnCopy
		{
			get
			{
				if (this.m_faicol == null && !SPFeatureActivationInfoCollection.TryParse(this.FeaturesToActivateString, out this.m_faicol))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid featuresToActivate string: {0}", new object[] { this.FeaturesToActivateString }));
				}
				return this.m_faicol;
			}
		}

		// Token: 0x17001DC8 RID: 7624
		// (get) Token: 0x0600690E RID: 26894 RVA: 0x0031A388 File Offset: 0x00318588
		public SPFeatureActivationInfoCollection FeaturesToActivateAsync
		{
			get
			{
				if (this.m_faicolAsync == null && !SPFeatureActivationInfoCollection.TryParse(this.FeaturesToActivateAsyncString, out this.m_faicolAsync))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid featuresToActivate string: {0}", new object[] { this.FeaturesToActivateAsyncString }));
				}
				return this.m_faicolAsync;
			}
		}

		// Token: 0x17001DC9 RID: 7625
		// (get) Token: 0x0600690F RID: 26895 RVA: 0x0031A3DC File Offset: 0x003185DC
		// (set) Token: 0x06006910 RID: 26896 RVA: 0x0031A3E4 File Offset: 0x003185E4
		internal int FeatureDefHash
		{
			get
			{
				return this.m_featureDefHash;
			}
			set
			{
				this.m_featureDefHash = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17001DCA RID: 7626
		// (get) Token: 0x06006911 RID: 26897 RVA: 0x0031A3F4 File Offset: 0x003185F4
		// (set) Token: 0x06006912 RID: 26898 RVA: 0x0031A3FC File Offset: 0x003185FC
		internal DateTime LastValidationTime
		{
			get
			{
				return this.m_lastValidationTime;
			}
			set
			{
				this.m_lastValidationTime = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17001DCB RID: 7627
		// (get) Token: 0x06006913 RID: 26899 RVA: 0x0031A40C File Offset: 0x0031860C
		// (set) Token: 0x06006914 RID: 26900 RVA: 0x0031A445 File Offset: 0x00318645
		internal int HoursSinceLastValidation
		{
			get
			{
				if (this.ContentDatabase.SupportsSiteMasterInvalidationTimerJob)
				{
					return (DateTime.UtcNow - this.m_lastValidationTime).Hours;
				}
				return this.m_hoursSinceLastInvalidation;
			}
			private set
			{
				this.m_hoursSinceLastInvalidation = value;
			}
		}

		// Token: 0x17001DCC RID: 7628
		// (get) Token: 0x06006915 RID: 26901 RVA: 0x0031A44E File Offset: 0x0031864E
		// (set) Token: 0x06006916 RID: 26902 RVA: 0x0031A456 File Offset: 0x00318656
		private string FeaturesToActivateString { get; set; }

		// Token: 0x17001DCD RID: 7629
		// (get) Token: 0x06006917 RID: 26903 RVA: 0x0031A45F File Offset: 0x0031865F
		// (set) Token: 0x06006918 RID: 26904 RVA: 0x0031A467 File Offset: 0x00318667
		internal string FeaturesToActivateAsyncString { get; set; }

		// Token: 0x06006919 RID: 26905 RVA: 0x0031A470 File Offset: 0x00318670
		internal SPSiteMaster(SPContentDatabase db)
		{
			this.ContentDatabase = db;
		}

		// Token: 0x0600691A RID: 26906 RVA: 0x0031A480 File Offset: 0x00318680
		internal SPSiteMaster(SPContentDatabase db, Guid siteId, string templateName, uint language, int compatibilityLevel, int featureDefHash, DateTime lastValidationTime, string featuresToActivateOnCopy, string featuresToActivateAsync)
		{
			this.ContentDatabase = db;
			this.SiteId = siteId;
			this.TemplateName = templateName;
			this.Language = language;
			this.CompatibilityLevel = compatibilityLevel;
			this.FeatureDefHash = featureDefHash;
			this.m_lastValidationTime = lastValidationTime;
			this.FeaturesToActivateString = featuresToActivateOnCopy;
			this.FeaturesToActivateAsyncString = featuresToActivateAsync;
		}

		// Token: 0x0600691B RID: 26907 RVA: 0x0031A4D8 File Offset: 0x003186D8
		internal void InitFromReader(SqlDataReader dr)
		{
			int num = 0;
			this.SiteId = (Guid)dr[num++];
			this.TemplateName = (string)dr[num++];
			this.Language = (uint)((int)dr[num++]);
			this.CompatibilityLevel = (int)dr[num++];
			this.FeatureDefHash = (int)dr[num++];
			if (this.ContentDatabase.SupportsSiteMasterInvalidationTimerJob)
			{
				this.m_lastValidationTime = (DateTime)dr[num++];
			}
			else
			{
				this.m_hoursSinceLastInvalidation = (int)dr[num++];
			}
			this.FeaturesToActivateString = (string)dr[num++];
			if (!this.ContentDatabase.SupportsFeaturesToActivateAsync)
			{
				this.FeaturesToActivateAsyncString = string.Empty;
				ULS.SendTraceTag(17367702U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Skipped reading FeaturesToActivateAsyncString as DB {0} does not support FeaturesToActivateAsync", new object[] { this.ContentDatabase.Name });
				return;
			}
			int num2 = num++;
			if (!dr.IsDBNull(num2))
			{
				this.FeaturesToActivateAsyncString = (string)dr[num2];
				return;
			}
			this.FeaturesToActivateAsyncString = string.Empty;
		}

		// Token: 0x0600691C RID: 26908 RVA: 0x0031A618 File Offset: 0x00318818
		internal bool IsValid(bool honorSoftLock = false)
		{
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			bool flag5 = true;
			bool flag6 = true;
			bool flag7 = !SPKillSwitch.IsActivated(SPSiteMaster.DoNotOverwriteSiteMasterIsValidChecksKillSwitchGuid, "1/17/2017", "SPSiteMaster.ForceNoValidationODBTemplate");
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMaster.IsValid", TaggingUtilities.ReserveTag(6431840U), TaggingUtilities.ReserveTag(6431841U), TaggingUtilities.ReserveTag(6431842U), SPLogType.Engagement, null))
			{
				string text = string.Empty;
				string text2 = this.TemplateName.ToUpper();
				if (honorSoftLock)
				{
					ULS.SendTraceTag(21845730U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.IsValid]: SoftLock check will be performed.  honorSoftLock=[{0}].  ", new object[] { honorSoftLock.ToString() });
					bool flag8 = SPKillSwitch.IsActivated(SPSiteMaster.ForceNoValidationGroupTemplateKillSwitchGuid, "12/08/2016", "SPSiteMaster.ForceNoValidationGroupTemplate");
					bool flag9 = SPKillSwitch.IsActivated(SPSiteMaster.ForceNoValidationPublishingTemplateKillSwitchGuid, "12/08/2016", "SPSiteMaster.ForceNoValidationPublishingTemplate");
					bool flag10 = SPKillSwitch.IsActivated(SPSiteMaster.ForceNoValidationRedirectSiteTemplateKillSwitchGuid, "1/22/2018", "SPSiteMaster.ForceNoValidationRedirectSiteTemplate");
					if ((!flag8 && text2.Contains("GROUP")) || (!flag9 && text2.Contains("SITEPAGEPUBLISHING")) || (!flag9 && text2.Contains("STS#3")) || (!flag10 && text2.Contains("REDIRECTSITE#")))
					{
						ULS.SendTraceTag(18655434U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.IsValid]: Template [{0}] is in SoftLock! SiteMaster Validation based on Farm Feature Hash, etc NOT NEEDED for Site Id: [{1}] in  Database: [{2}], Language: [{3}].", new object[]
						{
							this.TemplateName,
							this.SiteId.ToString(),
							this.ContentDatabase.Name,
							this.Language
						});
						flag = true;
						flag2 = false;
					}
					else
					{
						ULS.SendTraceTag(18655435U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "[SiteMaster.IsValid]: Template [{0}] is NOT in SoftLock!  SiteMaster Validation based on Farm Feature Hash, etc NEEDED for Site Id: [{1}] in  Database: [{2}], Language: [{3}].", new object[]
						{
							this.TemplateName,
							this.SiteId.ToString(),
							this.ContentDatabase.Name,
							this.Language
						});
					}
				}
				else
				{
					ULS.SendTraceTag(21845731U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.IsValid]: SoftLock check NOT done for template [{0}]! honorSoftLock=[{1}].  Extensive checks will be done.  doAdditionalValidityChecks=[{2}] ", new object[] { this.TemplateName, honorSoftLock, flag2 });
				}
				bool flag11 = !SPKillSwitch.IsActivated(SPSiteMaster.SkipSiteMasterUpgradeCheckKillSwitch, "4/24/2017", "SPSiteMaster.SkipSiteMasterUpgradeCheckKillSwitch");
				bool flag12 = !SPKillSwitch.IsActivated(SPSiteMaster.SkipSiteMasterUpgradeCheckOnRedirectSiteKillSwitch, "1/22/2018", "SPSiteMaster.SkipSiteMasterUpgradeCheckOnRedirectSiteKillSwitch");
				if (flag11)
				{
					if (text2.Contains("SPSPERS") || text2.Contains("GROUP") || text2.Contains("SITEPAGEPUBLISHING") || text2.Contains("STS#3") || (flag12 && text2.Contains("REDIRECTSITE#")))
					{
						ULS.SendTraceTag(22640149U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Skipping Site master needs upgrade check for SiteId [{0}] with Template: [{1}]", new object[]
						{
							this.SiteId.ToString(),
							this.TemplateName
						});
					}
					else
					{
						flag11 = false;
					}
				}
				try
				{
					using (SPSite spsite = new SPSite(this.SiteId))
					{
						text = ((spsite.Url != null) ? spsite.Url : string.Empty);
						ULS.SendTraceTag(3781464U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "Site master validation. Id: [{0}], Url: [{1}] Template: [{2}], Database: [{3}], Language: [{4}], LastValidationTime: [{5}]", new object[]
						{
							this.SiteId.ToString(),
							spsite.Url,
							this.TemplateName,
							this.ContentDatabase.Name,
							this.Language,
							this.LastValidationTime.ToString("o")
						});
						if (spsite.SiteSubscription == null || spsite.SiteSubscription.Id != SPSiteMaster.SiteMasterSubscriptionId)
						{
							uint num = 3781463U;
							ULSCatBase msoulscat_WSS_SiteMaster = ULSCat.msoulscat_WSS_SiteMaster;
							ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
							string text3 = "Site master has invalid subscription id [{1}]. Invalidating this site master. Id: [{0}], Expected Id: [{2}], Url: [{3}], Template: [{4}], Database: [{5}], Language: [{6}]";
							object[] array = new object[7];
							array[0] = this.SiteId.ToString();
							array[1] = ((spsite.SiteSubscription == null) ? "null" : spsite.SiteSubscription.Id.ToString());
							object[] array2 = array;
							int num2 = 2;
							Guid siteMasterSubscriptionId = SPSiteMaster.SiteMasterSubscriptionId;
							array2[num2] = SPSiteMaster.SiteMasterSubscriptionId.ToString();
							array[3] = spsite.Url;
							array[4] = this.TemplateName;
							array[5] = this.ContentDatabase.Name;
							array[6] = this.Language;
							ULS.SendTraceTag(num, msoulscat_WSS_SiteMaster, ulstraceLevel, text3, array);
							flag = false;
							flag3 = false;
						}
						if (flag2 && !flag11 && spsite.NeedsUpgrade)
						{
							ULS.SendTraceTag(3781466U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master needs upgrade, SiteId: [{0}], Url: [{1}] Template: [{2}], Database: [{3}], Language: [{4}]", new object[]
							{
								this.SiteId.ToString(),
								spsite.Url,
								this.TemplateName,
								this.ContentDatabase.Name,
								this.Language
							});
							flag = false;
							flag4 = false;
						}
						bool flag13 = DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SiteMasterInvalidationTimerJob, null, Guid.Empty, out flag13) && flag13;
						bool flag14 = DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SiteMasterInvalidationCache, null, Guid.Empty, out flag14) && flag14 && flag13;
						if (flag2 && ((long)this.HoursSinceLastValidation > (long)((ulong)SPWebService.ContentService.SiteMasterValidationIntervalInHours) || !flag14 || !this.ContentDatabase.SupportsSiteMasterInvalidationTimerJob))
						{
							if (flag14 && this.ContentDatabase.SupportsSiteMasterInvalidationTimerJob)
							{
								ULS.SendTraceTag(6431843U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Master validation period expired. Check if the [{0}] timer job is running. SiteId: [{1}], Template: [{2}], Database: [{3}], Language: [{4}]", new object[]
								{
									SPResource.GetString("SPSiteMasterInvalidationJobName", new object[0]),
									this.SiteId.ToString(),
									this.TemplateName,
									this.ContentDatabase.Name,
									this.Language
								});
							}
							int effectiveFeaturesHash = SPSiteMasterManager.GetEffectiveFeaturesHash();
							bool flag15 = true;
							bool flag16 = SPSiteMaster.ShouldSkipFarmFeatureHashCheckForODB();
							if (honorSoftLock && flag16 && text2.Contains("SPSPERS"))
							{
								flag15 = false;
								ULS.SendTraceTag(21547103U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[ODB Modified Soft Lock]: SKIPPING Feature Hash Check for ODB! shouldSkipFarmFeatureHashCheckForODB; [{0}] Template: [{1}], Database: [{2}], Language: [{3}]", new object[]
								{
									flag16.ToString(),
									this.TemplateName,
									this.ContentDatabase.Name,
									this.Language
								});
							}
							else
							{
								ULS.SendTraceTag(21547104U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[ODB Modified Soft Lock]: Proceeding with Feature Hash Check for ODB! shouldSkipFarmFeatureHashCheckForODB; [{0}] Template: [{1}], Database: [{2}], Language: [{3}]", new object[]
								{
									flag16.ToString(),
									this.TemplateName,
									this.ContentDatabase.Name,
									this.Language
								});
							}
							if (flag2 && flag15 && this.FeatureDefHash != effectiveFeaturesHash)
							{
								ULS.SendTraceTag(3781465U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master Hash does not match features Hash. SiteId: [{0}], stored: [{1}], computed: [{2}], Url: [{3}], Template: [{4}], Database: [{5}], Language: [{6}]", new object[]
								{
									this.SiteId.ToString(),
									this.FeatureDefHash,
									effectiveFeaturesHash,
									spsite.Url,
									this.TemplateName,
									this.ContentDatabase.Name,
									this.Language
								});
								flag = false;
								flag5 = false;
							}
							else
							{
								ULS.SendTraceTag(18655436U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master Hash MATCH features Hash. SiteId: [{0}], stored: [{1}], computed: [{2}], Url: [{3}], Template: [{4}], Database: [{5}], Language: [{6}]", new object[]
								{
									this.SiteId.ToString(),
									this.FeatureDefHash,
									effectiveFeaturesHash,
									text,
									this.TemplateName,
									this.ContentDatabase.Name,
									this.Language
								});
								flag5 = true;
							}
						}
					}
					if (SPSiteCache.LookupById(this.SiteId, SPFarm.Local) == null)
					{
						flag = false;
						flag6 = false;
						ULS.SendTraceTag(19182080U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SiteMaster NOT FOUND from SPSiteCache.LookupById(). SiteMaster is NOT Valid!  Template is [{0}] for Site Id: [{1}] in  Database: [{2}], Language: [{3}].", new object[]
						{
							this.TemplateName,
							this.SiteId.ToString(),
							this.ContentDatabase.Name,
							this.Language
						});
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18655437U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Site master IsValid threw an exception for SiteId: [{0}], Url: [{1}], Template: [{2}], Database: [{3}], Language: [{4}].  Exception Details: [{5}]", new object[]
					{
						this.SiteId.ToString(),
						text,
						this.TemplateName,
						this.ContentDatabase.Name,
						this.Language,
						ex.ToString()
					});
					flag = false;
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			if (flag7)
			{
				if (flag3 && flag4 && flag5 && flag6)
				{
					flag = true;
					ULS.SendTraceTag(21305218U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site master IsValid is TRUE!: [{0}], Template: [{1}], Database: [{2}], Language: [{3}].  siteSubscriptionCheckPassed: [{4}]; upgradeCheckPassed:[{5}]; featuresHashCheckPassed:[{6}]; spSiteLookUpCheckPassed:[{7}];", new object[]
					{
						this.SiteId.ToString(),
						this.TemplateName,
						this.ContentDatabase.Name,
						this.Language,
						flag3.ToString(),
						flag4.ToString(),
						flag5.ToString(),
						flag6.ToString()
					});
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(21305219U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Site master IsValid is FALSE!: [{0}], Template: [{1}], Database: [{2}], Language: [{3}].  siteSubscriptionCheckPassed: [{4}]; upgradeCheckPassed:[{5}]; featuresHashCheckPassed:[{6}]; spSiteLookUpCheckPassed:[{7}];", new object[]
					{
						this.SiteId.ToString(),
						this.TemplateName,
						this.ContentDatabase.Name,
						this.Language,
						flag3.ToString(),
						flag4.ToString(),
						flag5.ToString(),
						flag6.ToString()
					});
				}
			}
			return flag;
		}

		// Token: 0x0600691D RID: 26909 RVA: 0x0031B0D0 File Offset: 0x003192D0
		internal void Delete()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMaster.Delete", TaggingUtilities.ReserveTag(6431872U), TaggingUtilities.ReserveTag(6431873U), TaggingUtilities.ReserveTag(6431874U), SPLogType.Engagement, null))
			{
				try
				{
					using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(this.SiteId))
					{
						spsiteAdministration.Delete();
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(string.Format("Exception deleting site master with id {0} on Content database {1}: {2}", this.SiteId, this.ContentDatabase.Name, ex.ToString()), null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600691E RID: 26910 RVA: 0x0031B194 File Offset: 0x00319394
		internal void Update()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMaster.Update", TaggingUtilities.ReserveTag(6431875U), TaggingUtilities.ReserveTag(6431876U), TaggingUtilities.ReserveTag(6431877U), SPLogType.Engagement, null))
			{
				if (this.m_bIsDirty)
				{
					try
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSiteMaster(new Guid?(this.SiteId), new int?(this.FeatureDefHash), new DateTime?(this.LastValidationTime)))
						{
							this.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
							if (spsqlCommand.ReturnValue > 0)
							{
								throw new SPException(SPResource.GetString("SiteMaster_CannotAcquireSiteMaster", new object[] { this.TemplateName, this.Language, this.CompatibilityLevel }));
							}
							this.m_bIsDirty = false;
						}
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(ex, null);
						throw;
					}
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x04003DF3 RID: 15859
		internal static readonly Guid SiteMasterSubscriptionId = new Guid("791f468c-f0a2-4aa8-a6fa-a7daf205c8a7");

		// Token: 0x04003DF4 RID: 15860
		internal static Guid ForceNoValidationGroupTemplateKillSwitchGuid = new Guid("7682B7C0-B0BB-4031-AAA2-BBB18F60700F");

		// Token: 0x04003DF5 RID: 15861
		internal static Guid ForceNoValidationPublishingTemplateKillSwitchGuid = new Guid("0A45561D-79C9-4CD1-A828-D4464A3540B7");

		// Token: 0x04003DF6 RID: 15862
		internal static Guid ForceNoValidationRedirectSiteTemplateKillSwitchGuid = new Guid("AB4582E4-7413-491B-ABB4-314EAFB2E538");

		// Token: 0x04003DF7 RID: 15863
		internal static Guid DoNotOverwriteSiteMasterIsValidChecksKillSwitchGuid = new Guid("DB9CC11E-B962-492C-B4FC-893355556E06");

		// Token: 0x04003DF8 RID: 15864
		internal static Guid SkipSiteMasterUpgradeCheckKillSwitch = new Guid("d7686693-c528-46ca-b2e9-a821fad2b2da");

		// Token: 0x04003DF9 RID: 15865
		internal static Guid SkipSiteMasterUpgradeCheckOnRedirectSiteKillSwitch = new Guid("8770A065-3D26-413C-917D-D9C03613B76F");

		// Token: 0x04003DFA RID: 15866
		private static Guid SkipFarmFeatureHashCheckForODBKillSwitchGuid = new Guid("0124B281-8F05-413A-B98D-8DD0C818B5CD");

		// Token: 0x04003DFB RID: 15867
		private static readonly string SkipFarmFeatureHashCheckForODBKillSwitchLastModifiedDate = "02/06/2017";

		// Token: 0x04003DFC RID: 15868
		private static readonly string SkipFarmFeatureHashCheckForODBKillSwitchLabel = "SPSiteMaster_SkipFarmFeatureHashCheckForODBKillSwitch";

		// Token: 0x04003DFD RID: 15869
		private static readonly Guid IgnoreSiteMasterSubscriptionSettingsKillSwitch = new Guid("590f3c81-1ba4-40f2-8277-f9515b29290e");

		// Token: 0x04003DFE RID: 15870
		private static readonly string IgnoreSiteMasterSubscriptionSettingsKillSwitchLastModifiedDate = "08/16/2016";

		// Token: 0x04003DFF RID: 15871
		private static readonly string IgnoreSiteMasterSubscriptionSettingsKillSwitchLabel = "SubscriptionSettings_IgnoreSiteMasterSubscriptionSettings";

		// Token: 0x04003E00 RID: 15872
		internal static readonly string[] DefaultTemplatesWithSiteMasterModeOn = new string[]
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

		// Token: 0x04003E01 RID: 15873
		private SPFeatureActivationInfoCollection m_faicol;

		// Token: 0x04003E02 RID: 15874
		private SPFeatureActivationInfoCollection m_faicolAsync;

		// Token: 0x04003E03 RID: 15875
		private bool m_bIsDirty;

		// Token: 0x04003E04 RID: 15876
		private int m_featureDefHash;

		// Token: 0x04003E05 RID: 15877
		private DateTime m_lastValidationTime;

		// Token: 0x04003E06 RID: 15878
		private int m_hoursSinceLastInvalidation;
	}
}
