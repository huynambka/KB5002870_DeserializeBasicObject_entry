using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009DA RID: 2522
	internal class SPSiteMasterManager
	{
		// Token: 0x06006920 RID: 26912 RVA: 0x0031B436 File Offset: 0x00319636
		internal static bool ShouldEnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopy()
		{
			return !SPKillSwitch.IsActivated(SPSiteMasterManager.EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitch, SPSiteMasterManager.EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchLastModifiedDate, SPSiteMasterManager.EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchDescription);
		}

		// Token: 0x06006921 RID: 26913 RVA: 0x0031B44F File Offset: 0x0031964F
		internal static bool ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy()
		{
			return !SPKillSwitch.IsActivated(SPSiteMasterManager.EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitch, SPSiteMasterManager.EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchLastModifiedDate, SPSiteMasterManager.EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchDescription);
		}

		// Token: 0x06006922 RID: 26914 RVA: 0x0031B468 File Offset: 0x00319668
		internal bool ShouldEnsureExplicitListInheritanceBreak()
		{
			return !SPKillSwitch.IsActivated(SPSiteMasterManager.EnsureExplicitListInheritanceBreakKillSwitchGuid, SPSiteMasterManager.EnsureExplicitListInheritanceBreakKillSwitchLastModifiedDate, SPSiteMasterManager.EnsureExplicitListInheritanceBreakKillSwitchDescription);
		}

		// Token: 0x06006923 RID: 26915 RVA: 0x0031B481 File Offset: 0x00319681
		public SPSiteMasterManager(SPContentDatabase cdb)
		{
			this.ContentDatabase = cdb;
		}

		// Token: 0x06006924 RID: 26916 RVA: 0x0031B490 File Offset: 0x00319690
		internal SPSiteMaster RegisterSiteMaster(Guid siteId, string templateName, uint language, int compatibilityLevel, int featureDefHash, string featuresToActivateOnCopy, string featuresToActivateAsync)
		{
			SPSiteMaster spsiteMaster2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.RegisterSiteMaster", TaggingUtilities.ReserveTag(6431878U), TaggingUtilities.ReserveTag(6431879U), TaggingUtilities.ReserveTag(6431880U), SPLogType.Engagement, null))
			{
				try
				{
					SPSiteMaster spsiteMaster = null;
					Guid? guid = new Guid?(siteId);
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RegisterSiteMaster(templateName, new int?((int)language), new int?(compatibilityLevel), guid, new int?(featureDefHash), featuresToActivateOnCopy, featuresToActivateAsync))
					{
						if (!this.ContentDatabase.SupportsFeaturesToActivateAsync)
						{
							SqlParameterCollection parameters = spsqlCommand.Parameters;
							if (parameters.Contains("@FeaturesToActivateAsync"))
							{
								parameters.RemoveAt("@FeaturesToActivateAsync");
							}
						}
						this.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue > 0)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7673114U), string.Format("Existing SiteMaster record found in Database [{0}] with SiteId [{1}], Template [{2}], Language [{3}]", new object[]
							{
								this.ContentDatabase.Name,
								siteId,
								templateName,
								language
							}), null);
						}
						else
						{
							spsiteMaster = new SPSiteMaster(this.ContentDatabase, siteId, templateName, language, compatibilityLevel, featureDefHash, DateTime.UtcNow, featuresToActivateOnCopy, featuresToActivateAsync);
							spreliabilityMonitor.Success(null);
						}
					}
					spsiteMaster2 = spsiteMaster;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return spsiteMaster2;
		}

		// Token: 0x06006925 RID: 26917 RVA: 0x0031B628 File Offset: 0x00319828
		internal List<uint> GetTopLanguagesForSiteMasterCreation(int topLanguageCount)
		{
			List<uint> list = new List<uint>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetTopLanguagesForSiteMasterCreation", TaggingUtilities.ReserveTag(18412323U), TaggingUtilities.ReserveTag(18412352U), TaggingUtilities.ReserveTag(18412353U), SPLogType.Engagement, null))
			{
				try
				{
					if (this.ContentDatabase.SupportsGetTopLanguagesForSiteMasterCreation)
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetTopLanguagesForSiteMasterCreation(new int?(topLanguageCount)))
						{
							using (SqlDataReader sqlDataReader = this.ContentDatabase.SqlSession.ExecuteReader(spsqlCommand))
							{
								while (sqlDataReader.Read())
								{
									uint @int = (uint)sqlDataReader.GetInt32(0);
									list.Add(@int);
								}
							}
							goto IL_00BA;
						}
					}
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18412354U), string.Format("Content Database [{0}] does not support proc_GetTopLanguagesForSiteMasterCreation", this.ContentDatabase.Name), null);
					IL_00BA:;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			return list;
		}

		// Token: 0x06006926 RID: 26918 RVA: 0x0031B748 File Offset: 0x00319948
		internal SPSiteMaster GetSiteMaster(string templateName, uint language, int compatibilityLevel)
		{
			if (string.IsNullOrEmpty(templateName))
			{
				throw new ArgumentNullException("templateName");
			}
			SPSiteMaster spsiteMaster = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetSiteMaster", TaggingUtilities.ReserveTag(6431881U), TaggingUtilities.ReserveTag(6431882U), TaggingUtilities.ReserveTag(6431883U), SPLogType.Engagement, null))
			{
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteMaster(templateName, new int?((int)language), new int?(compatibilityLevel)))
					{
						using (SqlDataReader sqlDataReader = this.ContentDatabase.SqlSession.ExecuteReader(spsqlCommand))
						{
							if (sqlDataReader.Read())
							{
								spsiteMaster = new SPSiteMaster(this.ContentDatabase);
								spsiteMaster.InitFromReader(sqlDataReader);
							}
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			return spsiteMaster;
		}

		// Token: 0x06006927 RID: 26919 RVA: 0x0031B84C File Offset: 0x00319A4C
		internal SPSiteMaster GetSiteMaster(Guid siteId)
		{
			SPSiteMaster spsiteMaster = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetSiteMaster", TaggingUtilities.ReserveTag(6431884U), TaggingUtilities.ReserveTag(6431885U), TaggingUtilities.ReserveTag(6431886U), SPLogType.Engagement, null))
			{
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteMasterBySiteId(new Guid?(siteId)))
					{
						using (SqlDataReader sqlDataReader = this.ContentDatabase.SqlSession.ExecuteReader(spsqlCommand))
						{
							if (sqlDataReader.Read())
							{
								spsiteMaster = new SPSiteMaster(this.ContentDatabase);
								spsiteMaster.InitFromReader(sqlDataReader);
							}
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			return spsiteMaster;
		}

		// Token: 0x06006928 RID: 26920 RVA: 0x0031B934 File Offset: 0x00319B34
		internal IList<SPSiteMaster> GetSiteMasters()
		{
			IList<SPSiteMaster> list = new List<SPSiteMaster>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetSiteMasters", TaggingUtilities.ReserveTag(6431887U), TaggingUtilities.ReserveTag(6431888U), TaggingUtilities.ReserveTag(6431889U), SPLogType.Engagement, null))
			{
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteMasters())
					{
						using (SqlDataReader sqlDataReader = this.ContentDatabase.SqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read())
							{
								SPSiteMaster spsiteMaster = new SPSiteMaster(this.ContentDatabase);
								spsiteMaster.InitFromReader(sqlDataReader);
								list.Add(spsiteMaster);
							}
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			return list;
		}

		// Token: 0x06006929 RID: 26921 RVA: 0x0031BB68 File Offset: 0x00319D68
		internal SPSiteMaster EnsureSiteMaster(string webTemplate, uint nLCID, int compatibilityLevel, bool honorSoftLock = false)
		{
			SPSiteMaster sm = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.EnsureSiteMaster", TaggingUtilities.ReserveTag(6431890U), TaggingUtilities.ReserveTag(6431891U), TaggingUtilities.ReserveTag(6431892U), SPLogType.Engagement, null))
			{
				try
				{
					this.RunWithSpecialPrivileges(delegate
					{
						sm = this.GetSiteMaster(webTemplate, nLCID, compatibilityLevel);
						if (sm != null && !sm.IsValid(honorSoftLock))
						{
							ULS.SendTraceTag(6109320U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SiteMaster Invalid. Deleting site master with id [{0}], Template: [{1}], Database: [{2}], Language: [{3}]", new object[]
							{
								sm.SiteId,
								sm.TemplateName,
								(sm.ContentDatabase == null) ? "null" : sm.ContentDatabase.Name,
								sm.Language
							});
							sm.Delete();
							sm = null;
						}
						if (sm == null)
						{
							sm = this.CreateNewSiteMaster(webTemplate, nLCID, compatibilityLevel);
							return;
						}
						SPFeatureActivationContext.Current.FeaturesToActivateOnCopy = sm.FeaturesToActivateOnCopy;
						SPFeatureActivationContext.Current.FeaturesToActivateAsync = sm.FeaturesToActivateAsync;
					});
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			return sm;
		}

		// Token: 0x0600692A RID: 26922 RVA: 0x0031BC2C File Offset: 0x00319E2C
		internal SPSiteMaster CreateNewSiteMaster(string webTemplate, uint nLCID, int compatibilityLevel)
		{
			SPSite spsite = null;
			SPSiteMaster spsiteMaster = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.CreateNewSiteMaster", TaggingUtilities.ReserveTag(6431893U), TaggingUtilities.ReserveTag(6431894U), TaggingUtilities.ReserveTag(6431895U), SPLogType.Engagement, null))
			{
				try
				{
					spsite = this.CreateSiteForMaster(webTemplate, nLCID, compatibilityLevel);
					this.AddSiteAsMaster(spsite, webTemplate, nLCID, compatibilityLevel);
					spsite.Dispose();
					spsite = null;
					spsiteMaster = this.GetSiteMaster(webTemplate, nLCID, compatibilityLevel);
					if (spsiteMaster == null)
					{
						throw new SPException(SPResource.GetString("SiteMaster_CannotAcquireSiteMaster", new object[] { webTemplate, nLCID, compatibilityLevel }));
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				finally
				{
					if (spsite != null)
					{
						spsite.Delete();
						spsite.Dispose();
					}
				}
				spreliabilityMonitor.Success(null);
			}
			return spsiteMaster;
		}

		// Token: 0x0600692B RID: 26923 RVA: 0x0031BD20 File Offset: 0x00319F20
		internal void AddSiteAsMaster(SPSite masterSite, string webTemplate, uint nLCID, int compatibilityLevel)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.AddSiteAsMaster", TaggingUtilities.ReserveTag(6431896U), TaggingUtilities.ReserveTag(6431897U), TaggingUtilities.ReserveTag(6431898U), SPLogType.Engagement, null))
			{
				try
				{
					int effectiveFeaturesHash = SPSiteMasterManager.GetEffectiveFeaturesHash();
					ULS.SendTraceTag(8721298U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Registering site master. [SiteId={0}] [Template={1}] [Lcid={2}] [CompatibilityLevel={3}] [FeatureHash={4}]", new object[] { masterSite.ID, webTemplate, nLCID, compatibilityLevel, effectiveFeaturesHash });
					this.RegisterSiteMaster(masterSite.ID, webTemplate, nLCID, compatibilityLevel, effectiveFeaturesHash, SPFeatureActivationContext.Current.FeaturesToActivateOnCopy.ToString(), SPFeatureActivationContext.Current.FeaturesToActivateAsync.ToString());
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
		}

		// Token: 0x0600692C RID: 26924 RVA: 0x0031BE18 File Offset: 0x0031A018
		internal SPSite CreateSiteForMaster(string webTemplate, uint nLCID, int compatibilityLevel)
		{
			string text = string.Format(CultureInfo.CurrentCulture, "https://sitemaster-{0}", new object[] { Guid.NewGuid().ToString() });
			SPSite spsite = null;
			SPFarm local = SPFarm.Local;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.CreateSiteForMaster", TaggingUtilities.ReserveTag(6431900U), TaggingUtilities.ReserveTag(6431901U), TaggingUtilities.ReserveTag(6431902U), SPLogType.Engagement, null))
			{
				if (null == local)
				{
					Exception ex = new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6431903U), ex, null);
					throw ex;
				}
				try
				{
					SPSiteCollectionAddParameters spsiteCollectionAddParameters = new SPSiteCollectionAddParameters();
					spsiteCollectionAddParameters.ContentDatabase = this.ContentDatabase;
					spsiteCollectionAddParameters.SiteUrl = text;
					spsiteCollectionAddParameters.LCID = nLCID;
					spsiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
					spsiteCollectionAddParameters.WebTemplate = webTemplate;
					spsiteCollectionAddParameters.OwnerLogin = this.GetSiteMasterOwner();
					spsiteCollectionAddParameters.UseHostHeaderAsSiteName = true;
					spsiteCollectionAddParameters.OverrideCompatibilityRestriction = !SPUtility.Block14ModeSite();
					spsiteCollectionAddParameters.SiteSubscription = new SPSiteSubscription(null, SPSiteMaster.SiteMasterSubscriptionId, local);
					spsiteCollectionAddParameters.CreatingSiteMaster = true;
					spsite = this.ContentDatabase.Sites.Add(spsiteCollectionAddParameters);
					spsite.RootWeb.SetProperty("vti_sitemasterid", spsite.ID.ToString("D"));
					spsite.RootWeb.Provisioned = false;
					spsite.RootWeb.Update();
					SPUser owner = spsite.Owner;
					spsite.Owner = spsite.SystemAccount;
					spsite.RootWeb.SiteUsers.RemoveByID(owner.ID);
					spsite.WriteLocked = true;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(string.Format("Exception creating site {0}: {1}", text, ex2.ToString()), null);
					if (spsite != null)
					{
						spsite.Delete();
						spsite.Dispose();
					}
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			return spsite;
		}

		// Token: 0x0600692D RID: 26925 RVA: 0x0031C02C File Offset: 0x0031A22C
		private string GetSiteMasterOwner()
		{
			SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(this.ContentDatabase.Farm);
			string text = instanceLocalToFarm.ApplicationPool.Username;
			try
			{
				if (this.ContentDatabase.WebApplication.UseClaimsAuthentication && !SPClaimProviderManager.IsEncodedClaim(text))
				{
					SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(text);
					text = spclaim.ToEncodedString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17184735U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Exception while resolving the app pool user: {0}, Exception: {1}", new object[]
				{
					instanceLocalToFarm.ApplicationPool.Username,
					ex.ToString()
				});
			}
			return text;
		}

		// Token: 0x0600692E RID: 26926 RVA: 0x0031C0D0 File Offset: 0x0031A2D0
		internal bool GetEffectiveCreateFromSiteMasterFlag(bool createFromMaster, string webTemplate, bool adAccountCreateMode, bool bCreatingSiteMaster, int CompatibilityLevel)
		{
			SPSiteMasterMode siteMasterMode = SPWebService.ContentService.SiteMasterMode;
			bool flag = SPWebService.ContentService.TemplatesEnabledForSiteMaster.Contains(new SPWebTemplateNameCompatibilityPair(webTemplate, CompatibilityLevel));
			bool flag2 = this.ContentDatabase.WebApplication is SPAdministrationWebApplication;
			string text = string.Format(CultureInfo.InvariantCulture, "Calculating effective CreateFromMaster flag, SiteMasterMode [{0}] Template[{1}] TemplateEnabled [{2}] CreateFromMaster [{3}] CreatingSiteMaster [{4}] DatabaseSupports [{5}] ADAccountCreateMode [{6}] AdminWebApp [{7}] CompatibilityLevel [{8}]", new object[]
			{
				siteMasterMode.ToString(),
				webTemplate,
				flag,
				createFromMaster,
				bCreatingSiteMaster,
				true,
				adAccountCreateMode,
				flag2,
				CompatibilityLevel
			});
			ULS.SendTraceTag(3781470U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, text);
			bool flag3 = !SPKillSwitch.IsActivated(SPSiteMasterManager.RedirectSiteTemplateEnabledKillSwitch, "1/22/2018", "SPSiteMasterManager.RedirectSiteTemplateEnabledKillSwitch");
			if (flag && !flag3)
			{
				string text2 = webTemplate.ToUpperInvariant();
				if (text2.Contains("REDIRECTSITE#"))
				{
					flag = false;
					ULS.SendTraceTag(35136333U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Calculating effective CreateFromMaster flag: RedirectSiteTemplateEnabledKillSwitch activated, Template[{0}] TemplateEnabled [{1}] ", new object[] { webTemplate, flag }));
				}
			}
			return !bCreatingSiteMaster && !flag2 && webTemplate != null && !adAccountCreateMode && (siteMasterMode == SPSiteMasterMode.On && flag) && createFromMaster;
		}

		// Token: 0x0600692F RID: 26927 RVA: 0x0031C5F0 File Offset: 0x0031A7F0
		internal void CopySiteFromSiteMaster(string siteUrl, Guid newSiteId, SPSiteCollectionAddParameters param, SPMonitoredScope scs)
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = utcNow;
			DateTime granularTime2 = utcNow;
			DateTime granularTime3 = utcNow;
			DateTime granularTime4 = utcNow;
			DateTime granularTime5 = utcNow;
			DateTime granularTime6 = utcNow;
			SPSiteMaster sm = null;
			uint num = param.LCID;
			if (num == 0U)
			{
				num = (uint)SPRegionalSettings.GlobalServerLanguage.LCID;
			}
			try
			{
				StackTrace stackTrace = new StackTrace(true);
				ULS.SendTraceTag(16782035U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SPSiteMaster.CopySiteFromSiteMaster called for: {0}\nStack: {1}", new object[]
				{
					siteUrl,
					stackTrace.ToString()
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16782036U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Exception logging stack trace: {0}", new object[] { ex.ToString() });
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.CopySiteFromSiteMaster-EnsureSiteMaster", TaggingUtilities.ReserveTag(6431904U), TaggingUtilities.ReserveTag(6431905U), TaggingUtilities.ReserveTag(6431906U), SPLogType.Engagement, null))
			{
				try
				{
					sm = this.EnsureSiteMaster(param.WebTemplate, num, param.CompatibilityLevel, true);
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(string.Format("Exception in EnsureSiteMaster {0} : {1}", siteUrl, ex2.ToString()), null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
			dateTime = DateTime.UtcNow;
			using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("SPSiteMasterManager.CopySiteFromSiteMaster-Copy", TaggingUtilities.ReserveTag(6431907U), TaggingUtilities.ReserveTag(6431936U), TaggingUtilities.ReserveTag(6431937U), SPLogType.Engagement, null))
			{
				if (sm != null)
				{
					try
					{
						this.RunWithSpecialPrivileges(delegate
						{
							bool flag = false;
							using (SPSite spsite = new SPSite(sm.SiteId))
							{
								SPSiteCopyParameters spsiteCopyParameters = new SPSiteCopyParameters();
								spsiteCopyParameters.NewSiteUrl = siteUrl;
								spsiteCopyParameters.HostHeaderAsSiteName = param.UseHostHeaderAsSiteName;
								spsiteCopyParameters.TargetDb = this.ContentDatabase;
								spsiteCopyParameters.Snapshot = null;
								spsiteCopyParameters.IgnoreSnapshot = true;
								spsiteCopyParameters.NewSiteId = new Guid?(newSiteId);
								spsiteCopyParameters.CopyingFromSiteMaster = true;
								spsiteCopyParameters.DenyPermMaskGroupId = param.DenyPermMaskGroupId;
								spsiteCopyParameters.BatchTableCopy = param.BatchTableCopy;
								spsiteCopyParameters.TablesToExcludeForCopy = this.GetTablesToExcludeForCopy(spsite.RootWeb.WebTemplate);
								spsiteCopyParameters.PreserveValidationKey = true;
								flag = spsiteCopyParameters.TablesToExcludeForCopy != null && spsiteCopyParameters.TablesToExcludeForCopy.Count > 0;
								spsite.Copy(spsiteCopyParameters);
							}
							granularTime2 = DateTime.UtcNow;
							bool flag2 = false;
							bool flag3 = false;
							bool flag4 = false;
							SPSiteMasterManager.ShouldEnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopy();
							using (SPSite spsite2 = new SPSite(newSiteId))
							{
								SPSiteMasterManager.UpdateSiteSettings(spsite2, param, scs);
								if (flag2)
								{
									try
									{
										spsite2.AllowUnsafeUpdates = flag3;
										if (spsite2.RootWeb != null)
										{
											spsite2.RootWeb.AllowUnsafeUpdates = flag4;
										}
									}
									catch (Exception ex5)
									{
										ULS.SendTraceTag(20546978U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMaster.CopySiteFromSiteMaster]: Failed to revert AllowUnsafeUpdates to newSite0 and its rootWeb property.  Swallowing this exception to not break backCompat. Exception [{0}]", new object[] { ex5.ToString() });
									}
								}
							}
							granularTime3 = DateTime.UtcNow;
							bool flag5 = false;
							bool flag6 = false;
							bool flag7 = false;
							using (SPSite spsite3 = new SPSite(newSiteId))
							{
								SPSiteMasterManager.UpdateRootWebProperties(spsite3, param);
								granularTime4 = DateTime.UtcNow;
								SPSiteMasterManager.ActivateFeatures(sm, spsite3);
								granularTime5 = DateTime.UtcNow;
								if (!string.IsNullOrEmpty(sm.FeaturesToActivateAsyncString) || flag)
								{
									spsite3.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow.AddSeconds((double)param.AsyncFeatureActivationDelaySeconds), SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationWorkType, spsite3.RootWeb.ID, spsite3.ID, -1, false, Guid.NewGuid(), Guid.NewGuid(), spsite3.RootWeb.CurrentUser.ID, null, sm.FeaturesToActivateAsyncString, Guid.Empty);
									SPFeatureActivationContext.Current.FeaturesToActivateAsync = sm.FeaturesToActivateAsync;
									spsite3.AsyncFeatureActivationPending = true;
									ULS.SendTraceTag(17367703U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "CopySiteFromSiteMaster: Created work item for Async feature activation for site {0}", new object[] { spsite3.ID });
								}
								spsite3.ResetRootWeb();
								spsite3.RootWeb.Provisioned = true;
								spsite3.RootWeb.Update();
								spsite3.UpdateValidationKey();
								if (flag5)
								{
									try
									{
										spsite3.AllowUnsafeUpdates = flag6;
										if (spsite3.RootWeb != null)
										{
											spsite3.RootWeb.AllowUnsafeUpdates = flag7;
										}
									}
									catch (Exception ex6)
									{
										ULS.SendTraceTag(20547010U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMaster.CopySiteFromSiteMaster]: Failed to revert AllowUnsafeUpdates to newSite and its rootWeb property.  Swallowing this exception to not break backCompat. Exception [{0}]", new object[] { ex6.ToString() });
									}
								}
								granularTime6 = DateTime.UtcNow;
							}
						});
						ULS.SendTraceTag(3781472U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site is copied from site master, new site id {0}", new object[] { newSiteId });
					}
					catch (Exception ex3)
					{
						spreliabilityMonitor2.UnexpectedFailure(string.Format("Exception copying from site master {0} to url {1}: {2}", sm.SiteId, siteUrl, ex3.ToString()), null);
						throw;
					}
					SPSiteCreationMonitor spsiteCreationMonitor = null;
					try
					{
						if (scs != null)
						{
							spsiteCreationMonitor = scs.GetMonitor<SPSiteCreationMonitor>();
							if (spsiteCreationMonitor != null)
							{
								spsiteCreationMonitor.EnsureSiteMasterMillisec = (long)dateTime.Subtract(utcNow).TotalMilliseconds;
								spsiteCreationMonitor.UpdateSiteSettingsMillisec = (long)granularTime3.Subtract(granularTime2).TotalMilliseconds;
								spsiteCreationMonitor.UpdateRootWebPropertiesMillisec = (long)granularTime4.Subtract(granularTime3).TotalMilliseconds;
								spsiteCreationMonitor.CopyFinalizationMillisec = (long)granularTime6.Subtract(granularTime5).TotalMilliseconds;
							}
						}
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(22582740U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Exception calculating granular times, resetting all to 0. Ignoring exception: {0}", new object[] { ex4.ToString() });
						if (spsiteCreationMonitor != null)
						{
							spsiteCreationMonitor.EnsureSiteMasterMillisec = 0L;
							spsiteCreationMonitor.UpdateSiteSettingsMillisec = 0L;
							spsiteCreationMonitor.UpdateRootWebPropertiesMillisec = 0L;
							spsiteCreationMonitor.CopyFinalizationMillisec = 0L;
						}
					}
					spreliabilityMonitor2.Success(null);
				}
			}
		}

		// Token: 0x06006930 RID: 26928 RVA: 0x0031C9EC File Offset: 0x0031ABEC
		internal static bool RemoveListPermissions(SPSite siteMaster, string webTemplate)
		{
			ULS.SendTraceTag(20852929U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]:  STARTED!");
			if (siteMaster == null)
			{
				string text = "[SPSiteMasterManager.RemoveListPermissions]:  Cannot Remove List Permissions!  siteMaster Param is NULL!";
				ULS.SendTraceTag(20852933U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, text);
				throw new Exception(text);
			}
			SPWeb rootWeb = siteMaster.RootWeb;
			if (rootWeb == null)
			{
				string text2 = string.Format("[SPSiteMasterManager.RemoveListPermissions]:  Cannot Remove List Permissions!  spRootWeb from site [{0}] is NULL!", siteMaster.Url);
				ULS.SendTraceTag(20852932U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, text2);
				throw new Exception(text2);
			}
			string listDocumentPropertyNameToBreak = SPSiteMasterManager.GetListDocumentPropertyNameToBreak(webTemplate);
			SPList listToBreakInheritance = SPSiteMasterManager.GetListToBreakInheritance(rootWeb, listDocumentPropertyNameToBreak);
			bool listAllowGuestAccessSetting = SPSiteMasterManager.GetListAllowGuestAccessSetting(webTemplate);
			if (listToBreakInheritance != null)
			{
				SPSiteMasterManager.RemoveListPermissions(listToBreakInheritance, listAllowGuestAccessSetting);
				ULS.SendTraceTag(20852930U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager]: SUCCESS: break list inheritance for template [{0}].  This site [{0}]can be promoted as a SiteMaster!", new object[] { siteMaster.Url });
				bool flag = true;
				ULS.SendTraceTag(20852934U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]:  COMPLETED!");
				return flag;
			}
			string text3 = string.Format("[SPSiteMasterManager.RemoveListPermissions]:  List to break inheritance from site [{0}] is NULL!  List Property [{1}] may not exist! ", siteMaster.Url, listDocumentPropertyNameToBreak);
			ULS.SendTraceTag(20852931U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, text3);
			throw new Exception(text3);
		}

		// Token: 0x06006931 RID: 26929 RVA: 0x0031CB08 File Offset: 0x0031AD08
		private static void RemoveListPermissions(SPList list, bool allowGuestAccess)
		{
			ULS.SendTraceTag(20852935U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager] RemoveListPermissions STARTED!");
			if (list != null)
			{
				if (!list.HasUniqueRoleAssignments)
				{
					try
					{
						list.BreakRoleInheritance(true);
						ULS.SendTraceTag(20852936U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: SUCCESSFULLY broken inheritance for list: [{0}]", new object[] { list.Title });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20852937U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMasterManager.RemoveListPermissions]: FAILED to break inheritance for list: {0}!  Exception [{1}].", new object[]
						{
							list.Title,
							ex.ToString()
						});
						throw;
					}
					try
					{
						SPRoleDefinition byType = list.ParentWeb.RoleDefinitions.GetByType(SPRoleType.Administrator);
						string allUsersLoginName = SPSiteMasterManager.GetAllUsersLoginName(list.ParentWeb);
						SPRoleAssignment sproleAssignment = new SPRoleAssignment(allUsersLoginName, null, null, null);
						sproleAssignment.RoleDefinitionBindings.Add(byType);
						list.RoleAssignments.Add(sproleAssignment);
						ULS.SendTraceTag(20852938U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: SUCCESSFUL to add temporary role assignments to list [{0}]!", new object[] { list.Title });
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(20852939U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMasterManager.RemoveListPermissions]: FAILED to add temporary role assignments to list [{0}]!  Swallowing this exception. Exception [{1}].", new object[]
						{
							list.Title,
							ex2.ToString()
						});
					}
					try
					{
						list.BreakRoleInheritance(true);
						string text = string.Format(CultureInfo.InvariantCulture, "[SPSiteMasterManager.RemoveListPermissions]: SUCCESS to call list.BreakRoleInheritance(true) for list [{0}]", new object[] { list.Title });
						ULS.SendTraceTag(20852940U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, text);
					}
					catch (Exception ex3)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "[SPSiteMasterManager.RemoveListPermissions]: FAILED to call list.BreakRoleInheritance(true) for list [{0}]!  Exception [{1}]", new object[]
						{
							list.Title,
							ex3.ToString()
						});
						ULS.SendTraceTag(20852941U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, text2);
						throw;
					}
					try
					{
						SPRoleAssignmentCollection roleAssignments = list.RoleAssignments;
						if (!allowGuestAccess)
						{
							goto IL_0338;
						}
						using (IEnumerator enumerator = roleAssignments.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								SPRoleAssignment sproleAssignment2 = (SPRoleAssignment)obj;
								SPRoleDefinitionBindingCollection roleDefinitionBindings = sproleAssignment2.RoleDefinitionBindings;
								List<SPRoleDefinition> list2 = new List<SPRoleDefinition>();
								foreach (object obj2 in roleDefinitionBindings)
								{
									SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj2;
									if (sproleDefinition.Type != SPRoleType.Guest)
									{
										list2.Add(sproleDefinition);
									}
									else
									{
										ULS.SendTraceTag(20852942U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: SKIPPING to remove [{0}]!", new object[] { sproleAssignment2.Member.LoginName });
									}
								}
								foreach (SPRoleDefinition sproleDefinition2 in list2)
								{
									roleDefinitionBindings.Remove(sproleDefinition2);
									ULS.SendTraceTag(20852943U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: Removed [{0}]!", new object[] { sproleAssignment2.Member.LoginName });
								}
								sproleAssignment2.Update();
							}
							goto IL_0342;
						}
						IL_0306:
						ULS.SendTraceTag(20852944U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: Removed ALL role Assignments! AllowGuestAccess is [{0}]", new object[] { allowGuestAccess });
						roleAssignments.Remove(0);
						IL_0338:
						if (roleAssignments.Count > 0)
						{
							goto IL_0306;
						}
						IL_0342:
						goto IL_03C0;
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(20852945U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: Failed to remove role Assignments with allowGuestAccess=[{0}]! Exception [{1}].", new object[]
						{
							allowGuestAccess.ToString(),
							ex4.ToString()
						});
						goto IL_03C0;
					}
				}
				ULS.SendTraceTag(20852946U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: List already has unique role Assignments! Skipping this list: [{0}]", new object[] { list.Title });
			}
			else
			{
				ULS.SendTraceTag(20852947U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]:  LIST Param is NULL!");
			}
			IL_03C0:
			ULS.SendTraceTag(20852948U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager] RemoveListPermissions COMPLETED!");
		}

		// Token: 0x06006932 RID: 26930 RVA: 0x0031CF98 File Offset: 0x0031B198
		internal static bool DoesTemplateNeedForceDeleteOrExplicitListInheritanceBreak(string webTemplate)
		{
			bool flag = false;
			string templateRootNameOnly = SPSiteMasterManager.GetTemplateRootNameOnly(webTemplate);
			if (string.IsNullOrEmpty(templateRootNameOnly))
			{
				ULS.SendTraceTag(20852949U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: webTemplateRootName is NULL or Empty!  webTemplate [{0}] may not be in the proper templateName#VersionNumber format (ie SPSPERS#10)!", new object[] { webTemplate });
				return flag;
			}
			string[] templatesToForceDeleteOldVersionAndBreakInheritanceForList = SPSiteMasterManager.TemplatesToForceDeleteOldVersionAndBreakInheritanceForList;
			if (templatesToForceDeleteOldVersionAndBreakInheritanceForList != null && templatesToForceDeleteOldVersionAndBreakInheritanceForList.Length > 0)
			{
				foreach (string text in templatesToForceDeleteOldVersionAndBreakInheritanceForList)
				{
					if (string.Equals(text, templateRootNameOnly, StringComparison.InvariantCultureIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(20852950U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: String array TemplatesToBreakInheritanceForList is NULL or empty.  No Templates need explicit break!");
			}
			if (flag)
			{
				ULS.SendTraceTag(20852951U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: Template [{0}] FOUND in TemplatesToBreakInheritanceForList! We will do explicit list break inheritance for this template!", new object[] { webTemplate });
			}
			else
			{
				ULS.SendTraceTag(20852952U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: Template [{0}] NOT FOUND in TemplatesToBreakInheritanceForList! We will NOT do explicit list break inheritance for this template!", new object[] { webTemplate });
			}
			return flag;
		}

		// Token: 0x06006933 RID: 26931 RVA: 0x0031D080 File Offset: 0x0031B280
		internal static string FindCurrentMaxTemplateVersion(string templatePrefix)
		{
			int num = 0;
			HashSet<string> hashSet = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);
			string text = string.Empty;
			try
			{
				foreach (string text2 in hashSet)
				{
					string[] array = text2.Split(new char[] { '|' });
					if (text2.StartsWith(templatePrefix))
					{
						int templateVersionNumber = SPSiteMasterManager.GetTemplateVersionNumber(array[0]);
						if (templateVersionNumber > num)
						{
							num = templateVersionNumber;
							text = array[0];
						}
					}
				}
			}
			catch (Exception ex)
			{
				text = string.Empty;
				ULS.SendTraceTag(20852953U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "[SPSiteMasterManager.FindCurrentMaxTemplateVersion]: Exception hit while finding the max template version for [{0}].  Exception: [{1}]", new object[]
				{
					templatePrefix,
					ex.ToString()
				});
			}
			return text;
		}

		// Token: 0x06006934 RID: 26932 RVA: 0x0031D160 File Offset: 0x0031B360
		internal static int GetTemplateVersionNumber(string template)
		{
			int num = -1;
			int num2 = 1;
			int num3 = template.IndexOf('#');
			if (template.Length - num3 == 3)
			{
				num2 = 2;
			}
			else if (template.Length - num3 == 2)
			{
				num2 = 1;
			}
			try
			{
				string text = template.Substring(num3 + 1, num2);
				num = Convert.ToInt32(text);
			}
			catch (Exception ex)
			{
				num = -1;
				ULS.SendTraceTag(20852954U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "[SPSiteMasterManager.GetTemplateVersionNumber]: GetTemplateVersionNumber:: FAILED to extract Template Version for [{0}].  Exception: [{1}]", new object[]
				{
					template,
					ex.ToString()
				});
				throw;
			}
			return num;
		}

		// Token: 0x06006935 RID: 26933 RVA: 0x0031D1F4 File Offset: 0x0031B3F4
		private static bool GetListAllowGuestAccessSetting(string webTemplate)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(webTemplate))
			{
				if (webTemplate.ToUpper().Contains("SPSPERS#"))
				{
					flag = true;
				}
			}
			else
			{
				ULS.SendTraceTag(20852955U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[GetListAllowGuestAccessSetting]: WebTemplate is NULL or Empty.");
			}
			return flag;
		}

		// Token: 0x06006936 RID: 26934 RVA: 0x0031D238 File Offset: 0x0031B438
		private static SPList GetListToBreakInheritance(SPWeb web, string listPropertyName)
		{
			SPList splist = null;
			if (!string.IsNullOrEmpty(listPropertyName) && web.AllProperties.ContainsKey(listPropertyName))
			{
				try
				{
					Guid guid = new Guid(web.AllProperties[listPropertyName].ToString());
					splist = web.Lists.GetList(guid, true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20852956U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[GetListToBreakInheritance]: FAILED to find the List List with PropertyName [{0}]!  Exception: [{1}]", new object[]
					{
						listPropertyName,
						ex.ToString()
					});
					throw;
				}
			}
			return splist;
		}

		// Token: 0x06006937 RID: 26935 RVA: 0x0031D2C4 File Offset: 0x0031B4C4
		private static string GetListDocumentPropertyNameToBreak(string webTemplate)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(webTemplate))
			{
				if (webTemplate.ToUpper().Contains("SPSPERS#"))
				{
					text = "c_MySiteMyDocumentsListId";
				}
			}
			else
			{
				ULS.SendTraceTag(20852957U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[GetListDocumentPropertyNameToBreak]: WebTemplate is NULL or Empty.");
			}
			return text;
		}

		// Token: 0x06006938 RID: 26936 RVA: 0x0031D310 File Offset: 0x0031B510
		internal static string GetTemplateRootNameOnly(string webTemplate)
		{
			int num = webTemplate.IndexOf('#');
			string text = string.Empty;
			try
			{
				text = webTemplate.Substring(0, num);
			}
			catch (Exception ex)
			{
				text = string.Empty;
				ULS.SendTraceTag(20852958U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[GetTemplateRootNameOnly]: WebTemplate is NULL or Empty. Exception [{0}]", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x06006939 RID: 26937 RVA: 0x0031D378 File Offset: 0x0031B578
		private static string GetAllUsersLoginName(SPWeb web)
		{
			string text;
			if (web.Site.WebApplication.UseClaimsAuthentication)
			{
				SPClaim spclaim = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
				text = SPClaimProviderManager.Local.EncodeClaim(spclaim);
			}
			else
			{
				text = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
			}
			return text;
		}

		// Token: 0x0600693A RID: 26938 RVA: 0x0031D3CA File Offset: 0x0031B5CA
		private bool IsTablesToExcludeForCopyEnabled(string template)
		{
			return SPFeatureActivationContext.Current.IsAsyncFeatureActivationEnabled(template) && SPFarm.CheckFlag(ServerDebugFlags.EnableTablesToExcludeForCopy);
		}

		// Token: 0x0600693B RID: 26939 RVA: 0x0031D3E8 File Offset: 0x0031B5E8
		private HashSet<string> GetTablesToExcludeForCopy(string template)
		{
			HashSet<string> hashSet = new HashSet<string>();
			if (this.IsTablesToExcludeForCopyEnabled(template))
			{
				hashSet.Add("[dbo].[StorageMetrics]");
			}
			return hashSet;
		}

		// Token: 0x0600693C RID: 26940 RVA: 0x0031D414 File Offset: 0x0031B614
		internal static int GetEffectiveFeaturesHash()
		{
			int num = SPFarm.Local.FeatureDefinitions.Hash;
			if (SPSiteMasterManager.FlightsCheckedForFeatures != null && SPSiteMasterManager.FlightsCheckedForFeatures.Length > 0)
			{
				bool flag = false;
				foreach (ExpFeatureId expFeatureId in SPSiteMasterManager.FlightsCheckedForFeatures)
				{
					flag = false;
					if (DarkDeploymentUtility.TryGetIsFeatureEnabled(expFeatureId, null, Guid.Empty, out flag) && flag)
					{
						num ^= (int)expFeatureId;
					}
				}
			}
			return num;
		}

		// Token: 0x0600693D RID: 26941 RVA: 0x0031D47C File Offset: 0x0031B67C
		private static void UpdateSiteSettings(SPSite site, SPSiteCollectionAddParameters param, SPMonitoredScope scs)
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = utcNow;
			ULS.SendTraceTag(3781474U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.VerboseEx, "Updating site settings for the copied site {0}", new object[] { site.ID });
			site.WriteLocked = false;
			if (param.ShareByEmailEnabled && !site.ShareByEmailEnabled)
			{
				site.ShareByEmailEnabled = true;
			}
			if (!string.IsNullOrEmpty(param.Classification))
			{
				site.Classification = param.Classification;
			}
			bool flag = SPSiteMasterManager.ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy();
			bool flag2 = false;
			if (flag)
			{
				using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(site.ID))
				{
					SPWeb rootWeb = spsiteAdministration.RootWeb;
					if (rootWeb == null)
					{
						ULS.SendTraceTag(20500754U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Root web is null. Skipping adding current user to UserInfo.");
					}
					else if (rootWeb.CurrentUser == null)
					{
						ULS.SendTraceTag(20500755U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Current user is null.");
					}
					else
					{
						ULS.SendTraceTag(20500756U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Found current user. User login: <name>{0}</name>. Web: '{1}'", new object[]
						{
							rootWeb.CurrentUser.LoginName,
							rootWeb.Url
						});
					}
				}
				ULS.SendTraceTag(20500757U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings]:: Setting the site SiteSubscriptionId first, prior to setting the OwnerLoginName.  ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy = [{0}]", new object[] { flag.ToString() });
				if (param.SiteSubscription != null && (site.SiteSubscription == null || site.SiteSubscription.Id.Id == Guid.Empty))
				{
					param.SiteSubscription.Add(site);
					SPSite.InvalidateCacheEntry(new Uri(site.Url), site.ID);
					flag2 = true;
				}
			}
			else
			{
				ULS.SendTraceTag(20500758U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings]:: Reverting to old behavior. Setting the site OwnerLoginName first, then set the SiteSubscriptionId.  ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy = [{0}]", new object[] { flag.ToString() });
			}
			dateTime = DateTime.UtcNow;
			if (string.Compare(param.WebTemplate, "REDIRECTSITE#0", StringComparison.OrdinalIgnoreCase) != 0 || SPKillSwitch.IsActivated(SPSiteMasterManager.SkipRedirectSiteOwnerUpdateEnabledKillSwitch, "04/10/2018", "SkipRedirectSiteOwnerUpdateEnabledKillSwitch"))
			{
				using (SPSiteAdministration spsiteAdministration2 = new SPSiteAdministration(site.ID))
				{
					bool flag3 = param.WebTemplate.IndexOf("SPSPERS", StringComparison.OrdinalIgnoreCase) >= 0 || param.WebTemplate.IndexOf("GROUP", StringComparison.OrdinalIgnoreCase) >= 0;
					if (!flag3)
					{
						ULS.SendTraceTag(22598852U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings - SetSiteOwner]:: Using old behavior - sSetting the site OwnerLoginName using the public Update method for SiteId [{0}], SiteUrl [{1}]", new object[] { site.ID, site.Url });
						spsiteAdministration2.OwnerLoginName = param.OwnerLogin;
						if (!string.IsNullOrEmpty(param.SecondaryContactLogin))
						{
							spsiteAdministration2.SecondaryContactLoginName = param.SecondaryContactLogin;
						}
					}
					else
					{
						ULS.SendTraceTag(22598853U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings - SetSiteOwner]:: Using new behavior - setting the site OwnerLoginName using the internal Update method to skip list item updates for SiteId [{0}], SiteUrl [{1}]", new object[] { site.ID, site.Url });
						spsiteAdministration2.SetOwnerLoginName(param.OwnerLogin, flag3);
						if (!string.IsNullOrEmpty(param.SecondaryContactLogin))
						{
							spsiteAdministration2.SetSecondaryContactLoginName(param.SecondaryContactLogin, flag3);
						}
					}
				}
			}
			DateTime utcNow2 = DateTime.UtcNow;
			if (param.SiteSubscription != null && !flag2)
			{
				param.SiteSubscription.Add(site);
			}
			DateTime utcNow3 = DateTime.UtcNow;
			SPSiteCreationMonitor spsiteCreationMonitor = null;
			try
			{
				if (scs != null)
				{
					spsiteCreationMonitor = scs.GetMonitor<SPSiteCreationMonitor>();
					if (spsiteCreationMonitor != null)
					{
						spsiteCreationMonitor.UpdateSiteSettingsUserInfoMillisec = (long)dateTime.Subtract(utcNow).TotalMilliseconds;
						spsiteCreationMonitor.UpdateSiteSettingsOwnerMillisec = (long)utcNow2.Subtract(dateTime).TotalMilliseconds;
						spsiteCreationMonitor.UpdateSiteSettingsSubscriptionMillisec = (long)utcNow3.Subtract(utcNow2).TotalMilliseconds;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22628255U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Exception calculating granular times, resetting all to 0. Ignoring exception: {0}", new object[] { ex.ToString() });
				if (spsiteCreationMonitor != null)
				{
					spsiteCreationMonitor.UpdateSiteSettingsUserInfoMillisec = 0L;
					spsiteCreationMonitor.UpdateSiteSettingsOwnerMillisec = 0L;
					spsiteCreationMonitor.UpdateSiteSettingsSubscriptionMillisec = 0L;
				}
			}
		}

		// Token: 0x0600693E RID: 26942 RVA: 0x0031D8A0 File Offset: 0x0031BAA0
		private static void UpdateRootWebProperties(SPSite site, SPSiteCollectionAddParameters param)
		{
			ULS.SendTraceTag(4571598U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.VerboseEx, "Updating site settings for the copied site {0}", new object[] { site.ID });
			if (!string.IsNullOrEmpty(param.Title) || !string.IsNullOrEmpty(param.Description))
			{
				if (!string.IsNullOrEmpty(param.Title))
				{
					site.RootWeb.TitleNoResource = param.Title;
				}
				if (!string.IsNullOrEmpty(param.Description))
				{
					site.RootWeb.Description = param.Description;
				}
			}
			site.RootWeb.Author = site.Owner;
			site.RootWeb.DesignPackageId = param.DesignPackageId;
			if (!SPKillSwitch.IsActivated(SPSiteMasterManager.ApplyWebTemplateExtensionsKillSwitch, "7/19/2017", "ApplyWebTemplateExtensions"))
			{
				if (param.WebTemplateExtensionId != Guid.Empty)
				{
					if (WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(site.RootWeb) == Guid.Empty)
					{
						WebTemplateExtensionIdUtility.SetWebTemplateExtensionId(site.RootWeb, param.WebTemplateExtensionId);
						site.RootWeb.HasPendingWebTemplateExtension = true;
					}
				}
				else if (VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.WebTemplateExtensionsDefaults, site.SiteSubscription) && WebTemplateExtensionIdUtility.GetWebTemplateExtensionId(site.RootWeb) == Guid.Empty && (site.RootWeb.WebTemplateId == 64 || site.RootWeb.WebTemplateId == 68))
				{
					site.RootWeb.HasPendingWebTemplateExtension = true;
				}
			}
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SetSiteTimeZoneWebProperty);
			try
			{
				if (flag && param.TimeZoneId > 0)
				{
					site.RootWeb.RegionalSettings.TimeZone.ID = (ushort)param.TimeZoneId;
					ULS.SendTraceTag(24749015U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[UpdateRootWebProperties] Updating the Site's Regional Settings TimeZone property. shouldSetTimeZoneWebProperty=[{0}]; TimeZoneId=[{1}]", new object[] { flag, param.TimeZoneId });
				}
				else
				{
					ULS.SendTraceTag(24749016U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[UpdateRootWebProperties] REVERT to OLD Behavior. shouldSetTimeZoneWebProperty=[{0}]; TimeZoneId=[{1}]", new object[] { flag, param.TimeZoneId });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24749017U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "[UpdateRootWebProperties] Failed to update TimeZone!  REVERT to OLD Behavior. shouldSetTimeZoneWebProperty=[{0}]; TimeZoneId=[{1}].  Exception: [{2}]", new object[]
				{
					flag,
					param.TimeZoneId,
					ex.ToString()
				});
			}
			site.RootWeb.Update();
		}

		// Token: 0x0600693F RID: 26943 RVA: 0x0031DBF4 File Offset: 0x0031BDF4
		private static void ActivateFeatures(SPSiteMaster sm, SPSite site)
		{
			ULS.SendTraceTag(3781475U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.VerboseEx, "Activating features after site copy.");
			SPFeatureActivationContext.Current.ActivationPhase = SPFeatureActivationPhase.CopyingSiteFromSiteMaster;
			SPSecurity.RunAsUser(site.SystemAccount.UserToken, delegate
			{
				using (SPSite spsite = new SPSite(site.ID, site.SystemAccount.UserToken))
				{
					foreach (SPFeatureActivationInfo spfeatureActivationInfo in sm.FeaturesToActivateOnCopy)
					{
						if (spfeatureActivationInfo.WebId == Guid.Empty)
						{
							SPSiteMasterManager.ActivateFeature(spsite.Features, spfeatureActivationInfo);
						}
						else
						{
							using (SPWeb spweb = spsite.OpenWeb(spfeatureActivationInfo.WebId))
							{
								SPSiteMasterManager.ActivateFeature(spweb.Features, spfeatureActivationInfo);
							}
						}
					}
				}
			});
		}

		// Token: 0x06006940 RID: 26944 RVA: 0x0031DC5C File Offset: 0x0031BE5C
		private static void ActivateFeature(SPFeatureCollection collection, SPFeatureActivationInfo fai)
		{
			try
			{
				SPFeature spfeature = collection[fai.FeatureId];
				if (spfeature == null)
				{
					ULS.SendTraceTag(3781504U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Activating feature after site copy, FeatureId {0} WebId {1} FeatureProperties {2}", new object[] { fai.FeatureId, fai.WebId, fai.FeatureProperties });
					SPFeaturePropertyCollection spfeaturePropertyCollection = null;
					if (!string.IsNullOrEmpty(fai.FeatureProperties))
					{
						spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
						spfeaturePropertyCollection.BuildPropertyCollectionFromXml(fai.FeatureProperties);
					}
					collection.AddInternal(fai.FeatureId, null, spfeaturePropertyCollection, false, false, SPFeatureDefinitionScope.Farm);
				}
				else
				{
					ULS.SendTraceTag(5574926U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Calling FeatureActivated for feature with ActivateOnSiteMaster Partial after site copy, FeatureId {0} WebId {1} FeatureProperties {2}", new object[] { fai.FeatureId, fai.WebId, fai.FeatureProperties });
					using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SPSiteMasterManager.ActivateFeature: Calling DoActivationCallout for FeatureId:  " + fai.FeatureId, 1000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(),
						new SPRequestUsageCounter(),
						new SPServiceCallCounter(int.MaxValue),
						new SPCPUCycleCounter()
					}))
					{
						spfeature.DoActivationCallout(true, false);
						try
						{
							Guid guid = Guid.Empty;
							string text = string.Empty;
							Guid guid2 = Guid.Empty;
							string text2 = string.Empty;
							SPSite spsite = null;
							SPWeb spweb = null;
							if (spfeature.Scope == SPFeatureScope.Site)
							{
								spsite = (SPSite)spfeature.Parent;
								spweb = spsite.RootWeb;
							}
							else if (spfeature.Scope == SPFeatureScope.Web)
							{
								spweb = (SPWeb)spfeature.Parent;
								spsite = spweb.Site;
							}
							if (spsite != null)
							{
								guid = spsite.SiteId;
								text = spsite.RootWeb.WebTemplate;
							}
							if (spweb != null)
							{
								guid2 = spweb.ID;
								text2 = spweb.WebTemplate;
							}
							SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(spfeature.DefinitionId);
							bool isAsynchronousFeatureActivationPhase = SPFeatureActivationContext.Current.IsAsynchronousFeatureActivationPhase;
							SPFeatureActivationUsageProvider.LogUsage(spmonitoredScope, guid, text, guid2, text2, spfeature.Definition.DisplayName, fai.FeatureId, effectiveFeatureActivationPhase, isAsynchronousFeatureActivationPhase);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(16868513U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation Usage Logging threw an exception: {0}", new object[] { ex.ToString() });
						}
					}
				}
			}
			catch (DuplicateNameException ex2)
			{
				ULS.SendTraceTag(3781505U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "Feature was already activated, FeatureId {0} WebId {1}: {2}", new object[]
				{
					fai.FeatureId,
					fai.WebId,
					ex2.ToString()
				});
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(3781506U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Exception activating feature after site copy, FeatureId {0} WebId {1}: {2}", new object[]
				{
					fai.FeatureId,
					fai.WebId,
					ex3.ToString()
				});
				throw;
			}
		}

		// Token: 0x06006941 RID: 26945 RVA: 0x0031E01C File Offset: 0x0031C21C
		internal void RunWithSpecialPrivileges(SPSiteMasterManager.CodeToRunWithSpecialPrivileges codeToRun)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (new SPSecurity.SuppressFarmAdminCheckInScope())
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						codeToRun();
					}
				}
			});
		}

		// Token: 0x06006942 RID: 26946 RVA: 0x0031E0F4 File Offset: 0x0031C2F4
		internal bool DoesSiteMasterExist(string templateName, uint language, int compatibilityLevel, bool honorSoftLock = false)
		{
			bool siteMasterExists = false;
			this.RunWithSpecialPrivileges(delegate
			{
				try
				{
					SPSiteMaster siteMaster = this.GetSiteMaster(templateName, language, compatibilityLevel);
					siteMasterExists = siteMaster != null && siteMaster.IsValid(honorSoftLock);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18740120U, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "[DoesSiteMasterExist]:Exception checking if Site Master Exists.  Template Name [{0}]: Language [{1}]: Compatibility Level [{2}]. Exception Details [{3}]", new object[]
					{
						templateName,
						language,
						compatibilityLevel,
						ex.ToString()
					});
				}
			});
			return siteMasterExists;
		}

		// Token: 0x04003E0E RID: 15886
		private SPContentDatabase ContentDatabase;

		// Token: 0x04003E0F RID: 15887
		private static readonly ExpFeatureId[] FlightsCheckedForFeatures = new ExpFeatureId[]
		{
			ExpFeatureId.TwoPhaseFeatureActivationCallOut,
			ExpFeatureId.TwoPhaseFeatureActivationCallOutTaxonomy
		};

		// Token: 0x04003E10 RID: 15888
		private static readonly Guid EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitch = new Guid("BABDD497-4FF7-459E-BD6F-9F9450F53731");

		// Token: 0x04003E11 RID: 15889
		private static readonly string EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchLastModifiedDate = "10/5/2016";

		// Token: 0x04003E12 RID: 15890
		private static readonly string EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchDescription = "SPSiteMaster_EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitch";

		// Token: 0x04003E13 RID: 15891
		private static readonly Guid EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitch = new Guid("AF267454-E23D-4230-8CA6-DE836D143171");

		// Token: 0x04003E14 RID: 15892
		private static readonly string EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchLastModifiedDate = "10/4/2016";

		// Token: 0x04003E15 RID: 15893
		private static readonly string EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchDescription = "SPSiteMaster_EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitch";

		// Token: 0x04003E16 RID: 15894
		private static readonly Guid EnsureExplicitListInheritanceBreakKillSwitchGuid = new Guid("1C4E4D58-AC93-43CE-AA5E-3374060A9B01");

		// Token: 0x04003E17 RID: 15895
		private static readonly string EnsureExplicitListInheritanceBreakKillSwitchLastModifiedDate = "12/6/2016";

		// Token: 0x04003E18 RID: 15896
		private static readonly string EnsureExplicitListInheritanceBreakKillSwitchDescription = "SPSiteMaster_EnsureExplicitListInheritanceBreakKillSwitch";

		// Token: 0x04003E19 RID: 15897
		private static readonly Guid RedirectSiteTemplateEnabledKillSwitch = new Guid("5A4F74B0-DEBA-42C5-B175-DD7E1E1B6F38");

		// Token: 0x04003E1A RID: 15898
		private static readonly Guid SkipRedirectSiteOwnerUpdateEnabledKillSwitch = new Guid("2628E479-DA13-4367-8E5D-A20B967CC957");

		// Token: 0x04003E1B RID: 15899
		internal static readonly string[] TemplatesToForceDeleteOldVersionAndBreakInheritanceForList = new string[] { "SPSPERS" };

		// Token: 0x04003E1C RID: 15900
		private static readonly Guid ApplyWebTemplateExtensionsKillSwitch = new Guid("0e8d802c-4a33-49f9-b9a9-c1a52b6317d3");

		// Token: 0x020009DB RID: 2523
		// (Invoke) Token: 0x06006945 RID: 26949
		internal delegate void CodeToRunWithSpecialPrivileges();
	}
}
