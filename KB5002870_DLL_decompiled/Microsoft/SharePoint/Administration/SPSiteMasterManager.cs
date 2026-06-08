using System;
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

namespace Microsoft.SharePoint.Administration;

internal class SPSiteMasterManager
{
	internal delegate void CodeToRunWithSpecialPrivileges();

	private SPContentDatabase ContentDatabase;

	private static readonly ExpFeatureId[] FlightsCheckedForFeatures = new ExpFeatureId[2]
	{
		ExpFeatureId.TwoPhaseFeatureActivationCallOut,
		ExpFeatureId.TwoPhaseFeatureActivationCallOutTaxonomy
	};

	private static readonly Guid EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitch = new Guid("BABDD497-4FF7-459E-BD6F-9F9450F53731");

	private static readonly string EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchLastModifiedDate = "10/5/2016";

	private static readonly string EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchDescription = "SPSiteMaster_EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitch";

	private static readonly Guid EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitch = new Guid("AF267454-E23D-4230-8CA6-DE836D143171");

	private static readonly string EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchLastModifiedDate = "10/4/2016";

	private static readonly string EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchDescription = "SPSiteMaster_EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitch";

	private static readonly Guid EnsureExplicitListInheritanceBreakKillSwitchGuid = new Guid("1C4E4D58-AC93-43CE-AA5E-3374060A9B01");

	private static readonly string EnsureExplicitListInheritanceBreakKillSwitchLastModifiedDate = "12/6/2016";

	private static readonly string EnsureExplicitListInheritanceBreakKillSwitchDescription = "SPSiteMaster_EnsureExplicitListInheritanceBreakKillSwitch";

	private static readonly Guid RedirectSiteTemplateEnabledKillSwitch = new Guid("5A4F74B0-DEBA-42C5-B175-DD7E1E1B6F38");

	private static readonly Guid SkipRedirectSiteOwnerUpdateEnabledKillSwitch = new Guid("2628E479-DA13-4367-8E5D-A20B967CC957");

	internal static readonly string[] TemplatesToForceDeleteOldVersionAndBreakInheritanceForList = new string[1] { "SPSPERS" };

	private static readonly Guid ApplyWebTemplateExtensionsKillSwitch = new Guid("0e8d802c-4a33-49f9-b9a9-c1a52b6317d3");

	internal static bool ShouldEnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopy()
	{
		return !SPKillSwitch.IsActivated(EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitch, EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchLastModifiedDate, EnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopyKillSwitchDescription);
	}

	internal static bool ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy()
	{
		return !SPKillSwitch.IsActivated(EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitch, EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchLastModifiedDate, EnsureSiteSubscriptionSetOnSiteMasterCopyKillSwitchDescription);
	}

	internal bool ShouldEnsureExplicitListInheritanceBreak()
	{
		return !SPKillSwitch.IsActivated(EnsureExplicitListInheritanceBreakKillSwitchGuid, EnsureExplicitListInheritanceBreakKillSwitchLastModifiedDate, EnsureExplicitListInheritanceBreakKillSwitchDescription);
	}

	public SPSiteMasterManager(SPContentDatabase cdb)
	{
		ContentDatabase = cdb;
	}

	internal SPSiteMaster RegisterSiteMaster(Guid siteId, string templateName, uint language, int compatibilityLevel, int featureDefHash, string featuresToActivateOnCopy, string featuresToActivateAsync)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.RegisterSiteMaster", TaggingUtilities.ReserveTag(6431878u), TaggingUtilities.ReserveTag(6431879u), TaggingUtilities.ReserveTag(6431880u));
		try
		{
			SPSiteMaster result = null;
			Guid? siteId2 = siteId;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RegisterSiteMaster(templateName, (int)language, compatibilityLevel, siteId2, featureDefHash, featuresToActivateOnCopy, featuresToActivateAsync))
			{
				if (!ContentDatabase.SupportsFeaturesToActivateAsync)
				{
					SqlParameterCollection parameters = sPSqlCommand.Parameters;
					if (parameters.Contains("@FeaturesToActivateAsync"))
					{
						parameters.RemoveAt("@FeaturesToActivateAsync");
					}
				}
				ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
				if (sPSqlCommand.ReturnValue > 0)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7673114u), $"Existing SiteMaster record found in Database [{ContentDatabase.Name}] with SiteId [{siteId}], Template [{templateName}], Language [{language}]");
				}
				else
				{
					result = new SPSiteMaster(ContentDatabase, siteId, templateName, language, compatibilityLevel, featureDefHash, DateTime.UtcNow, featuresToActivateOnCopy, featuresToActivateAsync);
					sPReliabilityMonitor.Success();
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal List<uint> GetTopLanguagesForSiteMasterCreation(int topLanguageCount)
	{
		List<uint> list = new List<uint>();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetTopLanguagesForSiteMasterCreation", TaggingUtilities.ReserveTag(18412323u), TaggingUtilities.ReserveTag(18412352u), TaggingUtilities.ReserveTag(18412353u));
		try
		{
			if (ContentDatabase.SupportsGetTopLanguagesForSiteMasterCreation)
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetTopLanguagesForSiteMasterCreation(topLanguageCount);
				using SqlDataReader sqlDataReader = ContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					uint @int = (uint)sqlDataReader.GetInt32(0);
					list.Add(@int);
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18412354u), $"Content Database [{ContentDatabase.Name}] does not support proc_GetTopLanguagesForSiteMasterCreation");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
		return list;
	}

	internal SPSiteMaster GetSiteMaster(string templateName, uint language, int compatibilityLevel)
	{
		if (string.IsNullOrEmpty(templateName))
		{
			throw new ArgumentNullException("templateName");
		}
		SPSiteMaster sPSiteMaster = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetSiteMaster", TaggingUtilities.ReserveTag(6431881u), TaggingUtilities.ReserveTag(6431882u), TaggingUtilities.ReserveTag(6431883u));
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteMaster(templateName, (int)language, compatibilityLevel);
			using SqlDataReader sqlDataReader = ContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				sPSiteMaster = new SPSiteMaster(ContentDatabase);
				sPSiteMaster.InitFromReader(sqlDataReader);
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
		return sPSiteMaster;
	}

	internal SPSiteMaster GetSiteMaster(Guid siteId)
	{
		SPSiteMaster sPSiteMaster = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetSiteMaster", TaggingUtilities.ReserveTag(6431884u), TaggingUtilities.ReserveTag(6431885u), TaggingUtilities.ReserveTag(6431886u));
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteMasterBySiteId(siteId);
			using SqlDataReader sqlDataReader = ContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				sPSiteMaster = new SPSiteMaster(ContentDatabase);
				sPSiteMaster.InitFromReader(sqlDataReader);
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
		return sPSiteMaster;
	}

	internal IList<SPSiteMaster> GetSiteMasters()
	{
		IList<SPSiteMaster> list = new List<SPSiteMaster>();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.GetSiteMasters", TaggingUtilities.ReserveTag(6431887u), TaggingUtilities.ReserveTag(6431888u), TaggingUtilities.ReserveTag(6431889u));
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteMasters();
			using SqlDataReader sqlDataReader = ContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				SPSiteMaster sPSiteMaster = new SPSiteMaster(ContentDatabase);
				sPSiteMaster.InitFromReader(sqlDataReader);
				list.Add(sPSiteMaster);
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
		return list;
	}

	internal SPSiteMaster EnsureSiteMaster(string webTemplate, uint nLCID, int compatibilityLevel, bool honorSoftLock = false)
	{
		SPSiteMaster sm = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.EnsureSiteMaster", TaggingUtilities.ReserveTag(6431890u), TaggingUtilities.ReserveTag(6431891u), TaggingUtilities.ReserveTag(6431892u)))
		{
			try
			{
				RunWithSpecialPrivileges(delegate
				{
					sm = GetSiteMaster(webTemplate, nLCID, compatibilityLevel);
					if (sm != null && !sm.IsValid(honorSoftLock))
					{
						ULS.SendTraceTag(6109320u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SiteMaster Invalid. Deleting site master with id [{0}], Template: [{1}], Database: [{2}], Language: [{3}]", sm.SiteId, sm.TemplateName, (sm.ContentDatabase == null) ? "null" : sm.ContentDatabase.Name, sm.Language);
						sm.Delete();
						sm = null;
					}
					if (sm == null)
					{
						sm = CreateNewSiteMaster(webTemplate, nLCID, compatibilityLevel);
					}
					else
					{
						SPFeatureActivationContext.Current.FeaturesToActivateOnCopy = sm.FeaturesToActivateOnCopy;
						SPFeatureActivationContext.Current.FeaturesToActivateAsync = sm.FeaturesToActivateAsync;
					}
				});
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
			sPReliabilityMonitor.Success();
		}
		return sm;
	}

	internal SPSiteMaster CreateNewSiteMaster(string webTemplate, uint nLCID, int compatibilityLevel)
	{
		SPSite sPSite = null;
		SPSiteMaster sPSiteMaster = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.CreateNewSiteMaster", TaggingUtilities.ReserveTag(6431893u), TaggingUtilities.ReserveTag(6431894u), TaggingUtilities.ReserveTag(6431895u));
		try
		{
			sPSite = CreateSiteForMaster(webTemplate, nLCID, compatibilityLevel);
			AddSiteAsMaster(sPSite, webTemplate, nLCID, compatibilityLevel);
			sPSite.Dispose();
			sPSite = null;
			sPSiteMaster = GetSiteMaster(webTemplate, nLCID, compatibilityLevel);
			if (sPSiteMaster == null)
			{
				throw new SPException(SPResource.GetString("SiteMaster_CannotAcquireSiteMaster", webTemplate, nLCID, compatibilityLevel));
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		finally
		{
			if (sPSite != null)
			{
				sPSite.Delete();
				sPSite.Dispose();
			}
		}
		sPReliabilityMonitor.Success();
		return sPSiteMaster;
	}

	internal void AddSiteAsMaster(SPSite masterSite, string webTemplate, uint nLCID, int compatibilityLevel)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.AddSiteAsMaster", TaggingUtilities.ReserveTag(6431896u), TaggingUtilities.ReserveTag(6431897u), TaggingUtilities.ReserveTag(6431898u));
		try
		{
			int effectiveFeaturesHash = GetEffectiveFeaturesHash();
			ULS.SendTraceTag(8721298u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Registering site master. [SiteId={0}] [Template={1}] [Lcid={2}] [CompatibilityLevel={3}] [FeatureHash={4}]", masterSite.ID, webTemplate, nLCID, compatibilityLevel, effectiveFeaturesHash);
			RegisterSiteMaster(masterSite.ID, webTemplate, nLCID, compatibilityLevel, effectiveFeaturesHash, SPFeatureActivationContext.Current.FeaturesToActivateOnCopy.ToString(), SPFeatureActivationContext.Current.FeaturesToActivateAsync.ToString());
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal SPSite CreateSiteForMaster(string webTemplate, uint nLCID, int compatibilityLevel)
	{
		string text = string.Format(CultureInfo.CurrentCulture, "https://sitemaster-{0}", new object[1] { Guid.NewGuid().ToString() });
		SPSite sPSite = null;
		SPFarm local = SPFarm.Local;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.CreateSiteForMaster", TaggingUtilities.ReserveTag(6431900u), TaggingUtilities.ReserveTag(6431901u), TaggingUtilities.ReserveTag(6431902u));
		if (null == local)
		{
			Exception ex = new InvalidOperationException(SPResource.GetString("NoFarmObject"));
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6431903u), ex);
			throw ex;
		}
		try
		{
			SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
			sPSiteCollectionAddParameters.ContentDatabase = ContentDatabase;
			sPSiteCollectionAddParameters.SiteUrl = text;
			sPSiteCollectionAddParameters.LCID = nLCID;
			sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
			sPSiteCollectionAddParameters.WebTemplate = webTemplate;
			sPSiteCollectionAddParameters.OwnerLogin = GetSiteMasterOwner();
			sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = true;
			sPSiteCollectionAddParameters.OverrideCompatibilityRestriction = !SPUtility.Block14ModeSite();
			sPSiteCollectionAddParameters.SiteSubscription = new SPSiteSubscription(null, SPSiteMaster.SiteMasterSubscriptionId, local);
			sPSiteCollectionAddParameters.CreatingSiteMaster = true;
			sPSite = ContentDatabase.Sites.Add(sPSiteCollectionAddParameters);
			sPSite.RootWeb.SetProperty("vti_sitemasterid", sPSite.ID.ToString("D"));
			sPSite.RootWeb.Provisioned = false;
			sPSite.RootWeb.Update();
			SPUser owner = sPSite.Owner;
			sPSite.Owner = sPSite.SystemAccount;
			sPSite.RootWeb.SiteUsers.RemoveByID(owner.ID);
			sPSite.WriteLocked = true;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure($"Exception creating site {text}: {ex2.ToString()}");
			if (sPSite != null)
			{
				sPSite.Delete();
				sPSite.Dispose();
			}
			throw;
		}
		sPReliabilityMonitor.Success();
		return sPSite;
	}

	private string GetSiteMasterOwner()
	{
		SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(ContentDatabase.Farm);
		string text = instanceLocalToFarm.ApplicationPool.Username;
		try
		{
			if (ContentDatabase.WebApplication.UseClaimsAuthentication && !SPClaimProviderManager.IsEncodedClaim(text))
			{
				SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateUserClaim(text);
				text = sPClaim.ToEncodedString();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17184735u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Exception while resolving the app pool user: {0}, Exception: {1}", instanceLocalToFarm.ApplicationPool.Username, ex.ToString());
		}
		return text;
	}

	internal bool GetEffectiveCreateFromSiteMasterFlag(bool createFromMaster, string webTemplate, bool adAccountCreateMode, bool bCreatingSiteMaster, int CompatibilityLevel)
	{
		SPSiteMasterMode siteMasterMode = SPWebService.ContentService.SiteMasterMode;
		bool flag = SPWebService.ContentService.TemplatesEnabledForSiteMaster.Contains(new SPWebTemplateNameCompatibilityPair(webTemplate, CompatibilityLevel));
		bool flag2 = ContentDatabase.WebApplication is SPAdministrationWebApplication;
		string output = string.Format(CultureInfo.InvariantCulture, "Calculating effective CreateFromMaster flag, SiteMasterMode [{0}] Template[{1}] TemplateEnabled [{2}] CreateFromMaster [{3}] CreatingSiteMaster [{4}] DatabaseSupports [{5}] ADAccountCreateMode [{6}] AdminWebApp [{7}] CompatibilityLevel [{8}]", siteMasterMode.ToString(), webTemplate, flag, createFromMaster, bCreatingSiteMaster, true, adAccountCreateMode, flag2, CompatibilityLevel);
		ULS.SendTraceTag(3781470u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, output);
		bool flag3 = !SPKillSwitch.IsActivated(RedirectSiteTemplateEnabledKillSwitch, "1/22/2018", "SPSiteMasterManager.RedirectSiteTemplateEnabledKillSwitch");
		if (flag && !flag3)
		{
			string text = webTemplate.ToUpperInvariant();
			if (text.Contains("REDIRECTSITE#"))
			{
				flag = false;
				ULS.SendTraceTag(35136333u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Calculating effective CreateFromMaster flag: RedirectSiteTemplateEnabledKillSwitch activated, Template[{0}] TemplateEnabled [{1}] ", new object[2] { webTemplate, flag }));
			}
		}
		if (bCreatingSiteMaster || flag2 || webTemplate == null || adAccountCreateMode)
		{
			return false;
		}
		if (siteMasterMode == SPSiteMasterMode.On && flag)
		{
			return createFromMaster;
		}
		return false;
	}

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
		uint lCID = param.LCID;
		if (lCID == 0)
		{
			lCID = (uint)SPRegionalSettings.GlobalServerLanguage.LCID;
		}
		try
		{
			StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
			ULS.SendTraceTag(16782035u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "SPSiteMaster.CopySiteFromSiteMaster called for: {0}\nStack: {1}", siteUrl, stackTrace.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16782036u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Exception logging stack trace: {0}", ex.ToString());
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSiteMasterManager.CopySiteFromSiteMaster-EnsureSiteMaster", TaggingUtilities.ReserveTag(6431904u), TaggingUtilities.ReserveTag(6431905u), TaggingUtilities.ReserveTag(6431906u)))
		{
			try
			{
				sm = EnsureSiteMaster(param.WebTemplate, lCID, param.CompatibilityLevel, honorSoftLock: true);
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure($"Exception in EnsureSiteMaster {siteUrl} : {ex2.ToString()}");
				throw;
			}
			sPReliabilityMonitor.Success();
		}
		dateTime = DateTime.UtcNow;
		using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("SPSiteMasterManager.CopySiteFromSiteMaster-Copy", TaggingUtilities.ReserveTag(6431907u), TaggingUtilities.ReserveTag(6431936u), TaggingUtilities.ReserveTag(6431937u));
		if (sm == null)
		{
			return;
		}
		try
		{
			RunWithSpecialPrivileges(delegate
			{
				bool flag = false;
				using (SPSite sPSite = new SPSite(sm.SiteId))
				{
					SPSiteCopyParameters sPSiteCopyParameters = new SPSiteCopyParameters
					{
						NewSiteUrl = siteUrl,
						HostHeaderAsSiteName = param.UseHostHeaderAsSiteName,
						TargetDb = ContentDatabase,
						Snapshot = null,
						IgnoreSnapshot = true,
						NewSiteId = newSiteId,
						CopyingFromSiteMaster = true,
						DenyPermMaskGroupId = param.DenyPermMaskGroupId,
						BatchTableCopy = param.BatchTableCopy,
						TablesToExcludeForCopy = GetTablesToExcludeForCopy(sPSite.RootWeb.WebTemplate),
						PreserveValidationKey = true
					};
					flag = sPSiteCopyParameters.TablesToExcludeForCopy != null && sPSiteCopyParameters.TablesToExcludeForCopy.Count > 0;
					sPSite.Copy(sPSiteCopyParameters);
				}
				granularTime2 = DateTime.UtcNow;
				bool flag2 = false;
				bool allowUnsafeUpdates = false;
				bool allowUnsafeUpdates2 = false;
				ShouldEnsureAllowUnsafeUpdatesBubbleUpOnSiteMasterCopy();
				using (SPSite sPSite2 = new SPSite(newSiteId))
				{
					UpdateSiteSettings(sPSite2, param, scs);
					if (flag2)
					{
						try
						{
							sPSite2.AllowUnsafeUpdates = allowUnsafeUpdates;
							if (sPSite2.RootWeb != null)
							{
								sPSite2.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates2;
							}
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(20546978u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMaster.CopySiteFromSiteMaster]: Failed to revert AllowUnsafeUpdates to newSite0 and its rootWeb property.  Swallowing this exception to not break backCompat. Exception [{0}]", ex5.ToString());
						}
					}
				}
				granularTime3 = DateTime.UtcNow;
				bool flag3 = false;
				bool allowUnsafeUpdates3 = false;
				bool allowUnsafeUpdates4 = false;
				using SPSite sPSite3 = new SPSite(newSiteId);
				UpdateRootWebProperties(sPSite3, param);
				granularTime4 = DateTime.UtcNow;
				ActivateFeatures(sm, sPSite3);
				granularTime5 = DateTime.UtcNow;
				if (!string.IsNullOrEmpty(sm.FeaturesToActivateAsyncString) || flag)
				{
					sPSite3.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow.AddSeconds(param.AsyncFeatureActivationDelaySeconds), SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationWorkType, sPSite3.RootWeb.ID, sPSite3.ID, -1, fSetWebId: false, Guid.NewGuid(), Guid.NewGuid(), sPSite3.RootWeb.CurrentUser.ID, null, sm.FeaturesToActivateAsyncString, Guid.Empty);
					SPFeatureActivationContext.Current.FeaturesToActivateAsync = sm.FeaturesToActivateAsync;
					sPSite3.AsyncFeatureActivationPending = true;
					ULS.SendTraceTag(17367703u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "CopySiteFromSiteMaster: Created work item for Async feature activation for site {0}", sPSite3.ID);
				}
				sPSite3.ResetRootWeb();
				sPSite3.RootWeb.Provisioned = true;
				sPSite3.RootWeb.Update();
				sPSite3.UpdateValidationKey();
				if (flag3)
				{
					try
					{
						sPSite3.AllowUnsafeUpdates = allowUnsafeUpdates3;
						if (sPSite3.RootWeb != null)
						{
							sPSite3.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates4;
						}
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(20547010u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMaster.CopySiteFromSiteMaster]: Failed to revert AllowUnsafeUpdates to newSite and its rootWeb property.  Swallowing this exception to not break backCompat. Exception [{0}]", ex6.ToString());
					}
				}
				granularTime6 = DateTime.UtcNow;
			});
			ULS.SendTraceTag(3781472u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Site is copied from site master, new site id {0}", newSiteId);
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor2.UnexpectedFailure($"Exception copying from site master {sm.SiteId} to url {siteUrl}: {ex3.ToString()}");
			throw;
		}
		SPSiteCreationMonitor sPSiteCreationMonitor = null;
		try
		{
			if (scs != null)
			{
				sPSiteCreationMonitor = scs.GetMonitor<SPSiteCreationMonitor>();
				if (sPSiteCreationMonitor != null)
				{
					sPSiteCreationMonitor.EnsureSiteMasterMillisec = (long)dateTime.Subtract(utcNow).TotalMilliseconds;
					sPSiteCreationMonitor.UpdateSiteSettingsMillisec = (long)granularTime3.Subtract(granularTime2).TotalMilliseconds;
					sPSiteCreationMonitor.UpdateRootWebPropertiesMillisec = (long)granularTime4.Subtract(granularTime3).TotalMilliseconds;
					sPSiteCreationMonitor.CopyFinalizationMillisec = (long)granularTime6.Subtract(granularTime5).TotalMilliseconds;
				}
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(22582740u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Exception calculating granular times, resetting all to 0. Ignoring exception: {0}", ex4.ToString());
			if (sPSiteCreationMonitor != null)
			{
				sPSiteCreationMonitor.EnsureSiteMasterMillisec = 0L;
				sPSiteCreationMonitor.UpdateSiteSettingsMillisec = 0L;
				sPSiteCreationMonitor.UpdateRootWebPropertiesMillisec = 0L;
				sPSiteCreationMonitor.CopyFinalizationMillisec = 0L;
			}
		}
		sPReliabilityMonitor2.Success();
	}

	internal static bool RemoveListPermissions(SPSite siteMaster, string webTemplate)
	{
		bool flag = false;
		ULS.SendTraceTag(20852929u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]:  STARTED!");
		if (siteMaster != null)
		{
			SPWeb rootWeb = siteMaster.RootWeb;
			if (rootWeb != null)
			{
				string listDocumentPropertyNameToBreak = GetListDocumentPropertyNameToBreak(webTemplate);
				SPList listToBreakInheritance = GetListToBreakInheritance(rootWeb, listDocumentPropertyNameToBreak);
				bool listAllowGuestAccessSetting = GetListAllowGuestAccessSetting(webTemplate);
				if (listToBreakInheritance != null)
				{
					RemoveListPermissions(listToBreakInheritance, listAllowGuestAccessSetting);
					ULS.SendTraceTag(20852930u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager]: SUCCESS: break list inheritance for template [{0}].  This site [{0}]can be promoted as a SiteMaster!", siteMaster.Url);
					flag = true;
					ULS.SendTraceTag(20852934u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]:  COMPLETED!");
					return flag;
				}
				string text = $"[SPSiteMasterManager.RemoveListPermissions]:  List to break inheritance from site [{siteMaster.Url}] is NULL!  List Property [{listDocumentPropertyNameToBreak}] may not exist! ";
				ULS.SendTraceTag(20852931u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, text);
				throw new Exception(text);
			}
			string text2 = $"[SPSiteMasterManager.RemoveListPermissions]:  Cannot Remove List Permissions!  spRootWeb from site [{siteMaster.Url}] is NULL!";
			ULS.SendTraceTag(20852932u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, text2);
			throw new Exception(text2);
		}
		string text3 = "[SPSiteMasterManager.RemoveListPermissions]:  Cannot Remove List Permissions!  siteMaster Param is NULL!";
		ULS.SendTraceTag(20852933u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, text3);
		throw new Exception(text3);
	}

	private static void RemoveListPermissions(SPList list, bool allowGuestAccess)
	{
		ULS.SendTraceTag(20852935u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager] RemoveListPermissions STARTED!");
		if (list != null)
		{
			if (!list.HasUniqueRoleAssignments)
			{
				try
				{
					list.BreakRoleInheritance(copyRoleAssignments: true);
					ULS.SendTraceTag(20852936u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: SUCCESSFULLY broken inheritance for list: [{0}]", list.Title);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20852937u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMasterManager.RemoveListPermissions]: FAILED to break inheritance for list: {0}!  Exception [{1}].", list.Title, ex.ToString());
					throw;
				}
				try
				{
					SPRoleDefinition byType = list.ParentWeb.RoleDefinitions.GetByType(SPRoleType.Administrator);
					string allUsersLoginName = GetAllUsersLoginName(list.ParentWeb);
					SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(allUsersLoginName, null, null, null);
					sPRoleAssignment.RoleDefinitionBindings.Add(byType);
					list.RoleAssignments.Add(sPRoleAssignment);
					ULS.SendTraceTag(20852938u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: SUCCESSFUL to add temporary role assignments to list [{0}]!", list.Title);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20852939u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[SPSiteMasterManager.RemoveListPermissions]: FAILED to add temporary role assignments to list [{0}]!  Swallowing this exception. Exception [{1}].", list.Title, ex2.ToString());
				}
				try
				{
					list.BreakRoleInheritance(copyRoleAssignments: true);
					string output = string.Format(CultureInfo.InvariantCulture, "[SPSiteMasterManager.RemoveListPermissions]: SUCCESS to call list.BreakRoleInheritance(true) for list [{0}]", new object[1] { list.Title });
					ULS.SendTraceTag(20852940u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, output);
				}
				catch (Exception ex3)
				{
					string output2 = string.Format(CultureInfo.InvariantCulture, "[SPSiteMasterManager.RemoveListPermissions]: FAILED to call list.BreakRoleInheritance(true) for list [{0}]!  Exception [{1}]", new object[2]
					{
						list.Title,
						ex3.ToString()
					});
					ULS.SendTraceTag(20852941u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, output2);
					throw;
				}
				try
				{
					SPRoleAssignmentCollection roleAssignments = list.RoleAssignments;
					if (allowGuestAccess)
					{
						foreach (SPRoleAssignment item in roleAssignments)
						{
							SPRoleDefinitionBindingCollection roleDefinitionBindings = item.RoleDefinitionBindings;
							List<SPRoleDefinition> list2 = new List<SPRoleDefinition>();
							foreach (SPRoleDefinition item2 in roleDefinitionBindings)
							{
								if (item2.Type != SPRoleType.Guest)
								{
									list2.Add(item2);
									continue;
								}
								ULS.SendTraceTag(20852942u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: SKIPPING to remove [{0}]!", item.Member.LoginName);
							}
							foreach (SPRoleDefinition item3 in list2)
							{
								roleDefinitionBindings.Remove(item3);
								ULS.SendTraceTag(20852943u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: Removed [{0}]!", item.Member.LoginName);
							}
							item.Update();
						}
					}
					else
					{
						while (roleAssignments.Count > 0)
						{
							ULS.SendTraceTag(20852944u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: Removed ALL role Assignments! AllowGuestAccess is [{0}]", allowGuestAccess);
							roleAssignments.Remove(0);
						}
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(20852945u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: Failed to remove role Assignments with allowGuestAccess=[{0}]! Exception [{1}].", allowGuestAccess.ToString(), ex4.ToString());
				}
			}
			else
			{
				ULS.SendTraceTag(20852946u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]: List already has unique role Assignments! Skipping this list: [{0}]", list.Title);
			}
		}
		else
		{
			ULS.SendTraceTag(20852947u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.RemoveListPermissions]:  LIST Param is NULL!");
		}
		ULS.SendTraceTag(20852948u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager] RemoveListPermissions COMPLETED!");
	}

	internal static bool DoesTemplateNeedForceDeleteOrExplicitListInheritanceBreak(string webTemplate)
	{
		bool flag = false;
		string templateRootNameOnly = GetTemplateRootNameOnly(webTemplate);
		if (string.IsNullOrEmpty(templateRootNameOnly))
		{
			ULS.SendTraceTag(20852949u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: webTemplateRootName is NULL or Empty!  webTemplate [{0}] may not be in the proper templateName#VersionNumber format (ie SPSPERS#10)!", webTemplate);
			return flag;
		}
		string[] templatesToForceDeleteOldVersionAndBreakInheritanceForList = TemplatesToForceDeleteOldVersionAndBreakInheritanceForList;
		if (templatesToForceDeleteOldVersionAndBreakInheritanceForList != null && templatesToForceDeleteOldVersionAndBreakInheritanceForList.Length > 0)
		{
			string[] array = templatesToForceDeleteOldVersionAndBreakInheritanceForList;
			foreach (string a in array)
			{
				if (string.Equals(a, templateRootNameOnly, StringComparison.InvariantCultureIgnoreCase))
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(20852950u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: String array TemplatesToBreakInheritanceForList is NULL or empty.  No Templates need explicit break!");
		}
		if (flag)
		{
			ULS.SendTraceTag(20852951u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: Template [{0}] FOUND in TemplatesToBreakInheritanceForList! We will do explicit list break inheritance for this template!", webTemplate);
		}
		else
		{
			ULS.SendTraceTag(20852952u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SPSiteMasterManager.DoesTemplateNeedExplicitListInheritanceBreak]: Template [{0}] NOT FOUND in TemplatesToBreakInheritanceForList! We will NOT do explicit list break inheritance for this template!", webTemplate);
		}
		return flag;
	}

	internal static string FindCurrentMaxTemplateVersion(string templatePrefix)
	{
		int num = 0;
		HashSet<string> hashSet = new HashSet<string>(SPSiteMaster.DefaultTemplatesWithSiteMasterModeOn);
		string result = string.Empty;
		try
		{
			foreach (string item in hashSet)
			{
				string[] array = item.Split('|');
				if (item.StartsWith(templatePrefix))
				{
					int templateVersionNumber = GetTemplateVersionNumber(array[0]);
					if (templateVersionNumber > num)
					{
						num = templateVersionNumber;
						result = array[0];
					}
				}
			}
		}
		catch (Exception ex)
		{
			result = string.Empty;
			ULS.SendTraceTag(20852953u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "[SPSiteMasterManager.FindCurrentMaxTemplateVersion]: Exception hit while finding the max template version for [{0}].  Exception: [{1}]", templatePrefix, ex.ToString());
		}
		return result;
	}

	internal static int GetTemplateVersionNumber(string template)
	{
		int num = -1;
		int length = 1;
		int num2 = template.IndexOf('#');
		if (template.Length - num2 == 3)
		{
			length = 2;
		}
		else if (template.Length - num2 == 2)
		{
			length = 1;
		}
		try
		{
			string value = template.Substring(num2 + 1, length);
			return Convert.ToInt32(value);
		}
		catch (Exception ex)
		{
			num = -1;
			ULS.SendTraceTag(20852954u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "[SPSiteMasterManager.GetTemplateVersionNumber]: GetTemplateVersionNumber:: FAILED to extract Template Version for [{0}].  Exception: [{1}]", template, ex.ToString());
			throw;
		}
	}

	private static bool GetListAllowGuestAccessSetting(string webTemplate)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(webTemplate))
		{
			if (webTemplate.ToUpper().Contains("SPSPERS#"))
			{
				result = true;
			}
		}
		else
		{
			ULS.SendTraceTag(20852955u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[GetListAllowGuestAccessSetting]: WebTemplate is NULL or Empty.");
		}
		return result;
	}

	private static SPList GetListToBreakInheritance(SPWeb web, string listPropertyName)
	{
		SPList result = null;
		if (!string.IsNullOrEmpty(listPropertyName) && web.AllProperties.ContainsKey(listPropertyName))
		{
			try
			{
				Guid uniqueId = new Guid(web.AllProperties[listPropertyName].ToString());
				result = web.Lists.GetList(uniqueId, fetchMetadata: true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20852956u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "[GetListToBreakInheritance]: FAILED to find the List List with PropertyName [{0}]!  Exception: [{1}]", listPropertyName, ex.ToString());
				throw;
			}
		}
		return result;
	}

	private static string GetListDocumentPropertyNameToBreak(string webTemplate)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(webTemplate))
		{
			if (webTemplate.ToUpper().Contains("SPSPERS#"))
			{
				result = "c_MySiteMyDocumentsListId";
			}
		}
		else
		{
			ULS.SendTraceTag(20852957u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[GetListDocumentPropertyNameToBreak]: WebTemplate is NULL or Empty.");
		}
		return result;
	}

	internal static string GetTemplateRootNameOnly(string webTemplate)
	{
		int length = webTemplate.IndexOf('#');
		string empty = string.Empty;
		try
		{
			empty = webTemplate.Substring(0, length);
		}
		catch (Exception ex)
		{
			empty = string.Empty;
			ULS.SendTraceTag(20852958u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[GetTemplateRootNameOnly]: WebTemplate is NULL or Empty. Exception [{0}]", ex.ToString());
		}
		return empty;
	}

	private static string GetAllUsersLoginName(SPWeb web)
	{
		if (web.Site.WebApplication.UseClaimsAuthentication)
		{
			SPClaim claim = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(authenticated: true);
			return SPClaimProviderManager.Local.EncodeClaim(claim);
		}
		return new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
	}

	private bool IsTablesToExcludeForCopyEnabled(string template)
	{
		if (SPFeatureActivationContext.Current.IsAsyncFeatureActivationEnabled(template))
		{
			return SPFarm.CheckFlag((ServerDebugFlags)52009);
		}
		return false;
	}

	private HashSet<string> GetTablesToExcludeForCopy(string template)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (IsTablesToExcludeForCopyEnabled(template))
		{
			hashSet.Add("[dbo].[StorageMetrics]");
		}
		return hashSet;
	}

	internal static int GetEffectiveFeaturesHash()
	{
		int num = SPFarm.Local.FeatureDefinitions.Hash;
		if (FlightsCheckedForFeatures != null && FlightsCheckedForFeatures.Length > 0)
		{
			bool flag = false;
			ExpFeatureId[] flightsCheckedForFeatures = FlightsCheckedForFeatures;
			foreach (ExpFeatureId expFeatureId in flightsCheckedForFeatures)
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

	private static void UpdateSiteSettings(SPSite site, SPSiteCollectionAddParameters param, SPMonitoredScope scs)
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = utcNow;
		DateTime dateTime2 = utcNow;
		DateTime dateTime3 = utcNow;
		ULS.SendTraceTag(3781474u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.VerboseEx, "Updating site settings for the copied site {0}", site.ID);
		site.WriteLocked = false;
		if (param.ShareByEmailEnabled && !site.ShareByEmailEnabled)
		{
			site.ShareByEmailEnabled = true;
		}
		if (!string.IsNullOrEmpty(param.Classification))
		{
			site.Classification = param.Classification;
		}
		bool flag = ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy();
		bool flag2 = false;
		if (flag)
		{
			using (SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(site.ID))
			{
				SPWeb rootWeb = sPSiteAdministration.RootWeb;
				if (rootWeb == null)
				{
					ULS.SendTraceTag(20500754u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Root web is null. Skipping adding current user to UserInfo.");
				}
				else if (rootWeb.CurrentUser == null)
				{
					ULS.SendTraceTag(20500755u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Current user is null.");
				}
				else
				{
					ULS.SendTraceTag(20500756u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Found current user. User login: <name>{0}</name>. Web: '{1}'", rootWeb.CurrentUser.LoginName, rootWeb.Url);
				}
			}
			ULS.SendTraceTag(20500757u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings]:: Setting the site SiteSubscriptionId first, prior to setting the OwnerLoginName.  ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy = [{0}]", flag.ToString());
			if (param.SiteSubscription != null && (site.SiteSubscription == null || site.SiteSubscription.Id.Id == Guid.Empty))
			{
				param.SiteSubscription.Add(site);
				SPSite.InvalidateCacheEntry(new Uri(site.Url), site.ID);
				flag2 = true;
			}
		}
		else
		{
			ULS.SendTraceTag(20500758u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings]:: Reverting to old behavior. Setting the site OwnerLoginName first, then set the SiteSubscriptionId.  ShouldEnsureSiteSubscriptionSetOnSiteMasterCopy = [{0}]", flag.ToString());
		}
		dateTime = DateTime.UtcNow;
		if (string.Compare(param.WebTemplate, "REDIRECTSITE#0", StringComparison.OrdinalIgnoreCase) != 0 || SPKillSwitch.IsActivated(SkipRedirectSiteOwnerUpdateEnabledKillSwitch, "04/10/2018", "SkipRedirectSiteOwnerUpdateEnabledKillSwitch"))
		{
			using SPSiteAdministration sPSiteAdministration2 = new SPSiteAdministration(site.ID);
			bool flag3 = param.WebTemplate.IndexOf("SPSPERS", StringComparison.OrdinalIgnoreCase) >= 0 || param.WebTemplate.IndexOf("GROUP", StringComparison.OrdinalIgnoreCase) >= 0;
			if (!flag3)
			{
				ULS.SendTraceTag(22598852u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings - SetSiteOwner]:: Using old behavior - sSetting the site OwnerLoginName using the public Update method for SiteId [{0}], SiteUrl [{1}]", site.ID, site.Url);
				sPSiteAdministration2.OwnerLoginName = param.OwnerLogin;
				if (!string.IsNullOrEmpty(param.SecondaryContactLogin))
				{
					sPSiteAdministration2.SecondaryContactLoginName = param.SecondaryContactLogin;
				}
			}
			else
			{
				ULS.SendTraceTag(22598853u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[SiteMaster.UpdateSiteSettings - SetSiteOwner]:: Using new behavior - setting the site OwnerLoginName using the internal Update method to skip list item updates for SiteId [{0}], SiteUrl [{1}]", site.ID, site.Url);
				sPSiteAdministration2.SetOwnerLoginName(param.OwnerLogin, flag3);
				if (!string.IsNullOrEmpty(param.SecondaryContactLogin))
				{
					sPSiteAdministration2.SetSecondaryContactLoginName(param.SecondaryContactLogin, flag3);
				}
			}
		}
		dateTime2 = DateTime.UtcNow;
		if (param.SiteSubscription != null && !flag2)
		{
			param.SiteSubscription.Add(site);
		}
		dateTime3 = DateTime.UtcNow;
		SPSiteCreationMonitor sPSiteCreationMonitor = null;
		try
		{
			if (scs != null)
			{
				sPSiteCreationMonitor = scs.GetMonitor<SPSiteCreationMonitor>();
				if (sPSiteCreationMonitor != null)
				{
					sPSiteCreationMonitor.UpdateSiteSettingsUserInfoMillisec = (long)dateTime.Subtract(utcNow).TotalMilliseconds;
					sPSiteCreationMonitor.UpdateSiteSettingsOwnerMillisec = (long)dateTime2.Subtract(dateTime).TotalMilliseconds;
					sPSiteCreationMonitor.UpdateSiteSettingsSubscriptionMillisec = (long)dateTime3.Subtract(dateTime2).TotalMilliseconds;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22628255u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.High, "Exception calculating granular times, resetting all to 0. Ignoring exception: {0}", ex.ToString());
			if (sPSiteCreationMonitor != null)
			{
				sPSiteCreationMonitor.UpdateSiteSettingsUserInfoMillisec = 0L;
				sPSiteCreationMonitor.UpdateSiteSettingsOwnerMillisec = 0L;
				sPSiteCreationMonitor.UpdateSiteSettingsSubscriptionMillisec = 0L;
			}
		}
	}

	private static void UpdateRootWebProperties(SPSite site, SPSiteCollectionAddParameters param)
	{
		ULS.SendTraceTag(4571598u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.VerboseEx, "Updating site settings for the copied site {0}", site.ID);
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
		if (!SPKillSwitch.IsActivated(ApplyWebTemplateExtensionsKillSwitch, "7/19/2017", "ApplyWebTemplateExtensions"))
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
				ULS.SendTraceTag(24749015u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[UpdateRootWebProperties] Updating the Site's Regional Settings TimeZone property. shouldSetTimeZoneWebProperty=[{0}]; TimeZoneId=[{1}]", flag, param.TimeZoneId);
			}
			else
			{
				ULS.SendTraceTag(24749016u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "[UpdateRootWebProperties] REVERT to OLD Behavior. shouldSetTimeZoneWebProperty=[{0}]; TimeZoneId=[{1}]", flag, param.TimeZoneId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24749017u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "[UpdateRootWebProperties] Failed to update TimeZone!  REVERT to OLD Behavior. shouldSetTimeZoneWebProperty=[{0}]; TimeZoneId=[{1}].  Exception: [{2}]", flag, param.TimeZoneId, ex.ToString());
		}
		site.RootWeb.Update();
	}

	private static void ActivateFeatures(SPSiteMaster sm, SPSite site)
	{
		ULS.SendTraceTag(3781475u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.VerboseEx, "Activating features after site copy.");
		SPFeatureActivationContext.Current.ActivationPhase = SPFeatureActivationPhase.CopyingSiteFromSiteMaster;
		SPSecurity.RunAsUser(site.SystemAccount.UserToken, delegate
		{
			using SPSite sPSite = new SPSite(site.ID, site.SystemAccount.UserToken);
			foreach (SPFeatureActivationInfo item in sm.FeaturesToActivateOnCopy)
			{
				if (item.WebId == Guid.Empty)
				{
					ActivateFeature(sPSite.Features, item);
				}
				else
				{
					using SPWeb sPWeb = sPSite.OpenWeb(item.WebId);
					ActivateFeature(sPWeb.Features, item);
				}
			}
		});
	}

	private static void ActivateFeature(SPFeatureCollection collection, SPFeatureActivationInfo fai)
	{
		try
		{
			SPFeature sPFeature = collection[fai.FeatureId];
			if (sPFeature == null)
			{
				ULS.SendTraceTag(3781504u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Activating feature after site copy, FeatureId {0} WebId {1} FeatureProperties {2}", fai.FeatureId, fai.WebId, fai.FeatureProperties);
				SPFeaturePropertyCollection sPFeaturePropertyCollection = null;
				if (!string.IsNullOrEmpty(fai.FeatureProperties))
				{
					sPFeaturePropertyCollection = new SPFeaturePropertyCollection(null);
					sPFeaturePropertyCollection.BuildPropertyCollectionFromXml(fai.FeatureProperties);
				}
				collection.AddInternal(fai.FeatureId, null, sPFeaturePropertyCollection, force: false, fMarkOnly: false, SPFeatureDefinitionScope.Farm);
				return;
			}
			ULS.SendTraceTag(5574926u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Medium, "Calling FeatureActivated for feature with ActivateOnSiteMaster Partial after site copy, FeatureId {0} WebId {1} FeatureProperties {2}", fai.FeatureId, fai.WebId, fai.FeatureProperties);
			using SPMonitoredScope scope = new SPMonitoredScope("SPSiteMasterManager.ActivateFeature: Calling DoActivationCallout for FeatureId:  " + fai.FeatureId, 1000u, new SPSqlQueryCounter(), new SPRequestUsageCounter(), new SPServiceCallCounter(int.MaxValue), new SPCPUCycleCounter());
			sPFeature.DoActivationCallout(fActivate: true, fForce: false);
			try
			{
				Guid siteId = Guid.Empty;
				string rootWebTemplate = string.Empty;
				Guid webId = Guid.Empty;
				string webTemplate = string.Empty;
				SPSite sPSite = null;
				SPWeb sPWeb = null;
				if (sPFeature.Scope == SPFeatureScope.Site)
				{
					sPSite = (SPSite)sPFeature.Parent;
					sPWeb = sPSite.RootWeb;
				}
				else if (sPFeature.Scope == SPFeatureScope.Web)
				{
					sPWeb = (SPWeb)sPFeature.Parent;
					sPSite = sPWeb.Site;
				}
				if (sPSite != null)
				{
					siteId = sPSite.SiteId;
					rootWebTemplate = sPSite.RootWeb.WebTemplate;
				}
				if (sPWeb != null)
				{
					webId = sPWeb.ID;
					webTemplate = sPWeb.WebTemplate;
				}
				SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(sPFeature.DefinitionId);
				bool isAsynchronousFeatureActivationPhase = SPFeatureActivationContext.Current.IsAsynchronousFeatureActivationPhase;
				SPFeatureActivationUsageProvider.LogUsage(scope, siteId, rootWebTemplate, webId, webTemplate, sPFeature.Definition.DisplayName, fai.FeatureId, effectiveFeatureActivationPhase, isAsynchronousFeatureActivationPhase);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16868513u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Feature Activation Usage Logging threw an exception: {0}", ex.ToString());
			}
		}
		catch (DuplicateNameException ex2)
		{
			ULS.SendTraceTag(3781505u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Verbose, "Feature was already activated, FeatureId {0} WebId {1}: {2}", fai.FeatureId, fai.WebId, ex2.ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(3781506u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "Exception activating feature after site copy, FeatureId {0} WebId {1}: {2}", fai.FeatureId, fai.WebId, ex3.ToString());
			throw;
		}
	}

	internal void RunWithSpecialPrivileges(CodeToRunWithSpecialPrivileges codeToRun)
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

	internal bool DoesSiteMasterExist(string templateName, uint language, int compatibilityLevel, bool honorSoftLock = false)
	{
		bool siteMasterExists = false;
		RunWithSpecialPrivileges(delegate
		{
			try
			{
				siteMasterExists = GetSiteMaster(templateName, language, compatibilityLevel)?.IsValid(honorSoftLock) ?? false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18740120u, ULSCat.msoulscat_WSS_SiteMaster, ULSTraceLevel.Unexpected, "[DoesSiteMasterExist]:Exception checking if Site Master Exists.  Template Name [{0}]: Language [{1}]: Compatibility Level [{2}]. Exception Details [{3}]", templateName, language, compatibilityLevel, ex.ToString());
			}
		});
		return siteMasterExists;
	}
}
