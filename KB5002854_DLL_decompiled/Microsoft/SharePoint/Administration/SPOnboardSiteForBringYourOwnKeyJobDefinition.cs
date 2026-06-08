using System;
using System.Collections;
using System.Globalization;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPOnboardSiteForBringYourOwnKeyJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-byok-onboard-site";

	internal static readonly Guid JobWorkItemType = new Guid("4579e1f6-e545-4f63-8dcc-033d2c1a306b");

	private static readonly Guid OnboardWorkItemSubType = new Guid("282747d9-e948-4897-b7ca-f38e3487a592");

	private static readonly Guid UpdateAbsInfosWorkItemSubType = new Guid("6c3c2d7d-492f-484d-87da-8c46a80e4268");

	public override string DisplayName => "SPOnboardSiteForBringYourOwnKey";

	public override string Description => "Job to onboard a site for BringYourOwnKey";

	public override bool AutoDeleteWorkItemWhenException => false;

	public override int BatchFetchLimit => 500;

	public override bool EnableBackup => true;

	public SPOnboardSiteForBringYourOwnKeyJobDefinition()
	{
	}

	public SPOnboardSiteForBringYourOwnKeyJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return JobWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		Guid webId = workItem.WebId;
		try
		{
			if (jobState != null && jobState.ShouldStop)
			{
				return false;
			}
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
			{
				ULS.SendTraceTag(22836178u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[WorkItemContentDatabase={0}] is marked that it can't be proccessed by timer job.", contentDatabase.Name);
				return false;
			}
			SPContentDatabase sPDatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(webId, contentDatabase);
			if (sPDatabaseFromSiteId == null)
			{
				ULS.SendTraceTag(22836179u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[SiteEncryptionWorkItem={0}] Could not find database for [SiteId={1}]", workItem.Id, webId);
				return true;
			}
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(sPDatabaseFromSiteId))
			{
				ULS.SendTraceTag(22836180u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[SiteContentDatabase={0}] is marked that it can't be proccessed by timer job.", sPDatabaseFromSiteId.Name);
				return false;
			}
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				ULS.SendTraceTag(22836181u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "[SiteEncryptionWorkItem={0}] [SiteId={1}] [Database={2}] can not be processed without Abs store", workItem.Id, webId, sPDatabaseFromSiteId.Name);
				return true;
			}
			if (workItem.SubType == OnboardWorkItemSubType && !AbsHostServices.Instance.IsSiteBYOKEnabled(webId))
			{
				try
				{
					AbsHostServices.OnboardSiteForBringYourOwnKey(webId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22836182u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not initialize [SiteId={0}] [Database={1}] for BYOK. Exception: {2}", webId, sPDatabaseFromSiteId.Name, ex);
					return true;
				}
			}
			long totalBlobsProcessed = 0L;
			bool flag = sPDatabaseFromSiteId.RemoteBlobStorageSettings.UpdateAbsInfosWithSiteKey(currentContentAbsStore, webId, 250, 800, jobState, out totalBlobsProcessed);
			ULS.SendTraceTag(22836183u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Processed [BlobCount={0}] for [SiteEncryptionWorkItem={1}] [SiteId={2}] [Database={3}]", totalBlobsProcessed, workItem.Id, webId, sPDatabaseFromSiteId.Name);
			if (!flag)
			{
				workItem.Delete();
				ULS.SendTraceTag(22836184u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Processed and removed [SiteEncryptionWorkItem={0}] [SiteId={1}] [Database={2}]", workItem.Id, webId, sPDatabaseFromSiteId.Name);
			}
		}
		catch (Exception ex2)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Unexpected failure in ProcessWorkItem on [SiteEncryptionWorkItem={0}] [SiteId={1}] [Database={2}]. Exception: {3}", workItem.Id, webId, contentDatabase.Name, ex2);
			ULS.SendTraceTag(22836185u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
			AbsHostServices.Instance.RaiseEscalation("AbsBringYourOwnKeyWorkItemProcessingFailed", "Processing BringYourOwnKey Site WorkItem failed", text);
		}
		return true;
	}

	internal static void CreateSiteOnboardingWorkItem(SPSite funSite, Guid siteId)
	{
		CreateSiteSpecificWorkItem(funSite, siteId, OnboardWorkItemSubType, "SiteOnboarding");
	}

	internal static void CreateAbsInfoUpdateWorkItem(SPSite funSite, Guid siteId)
	{
		CreateSiteSpecificWorkItem(funSite, siteId, UpdateAbsInfosWorkItemSubType, "UpdateAbsInfos");
	}

	private static void CreateSiteSpecificWorkItem(SPSite funSite, Guid siteId, Guid subType, string operationType)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(siteId, localOrThrow);
		if (sPSiteLookupInfo != null)
		{
			using (SPSite sPSite = new SPSite(siteId))
			{
				if (!sPSite.IsReadLocked)
				{
					Guid guid = CreateSiteEncryptionWorkItem(sPSite, siteId, subType);
					ULS.SendTraceTag(23476129u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Created {0} [SiteEncryptionWorkItem={1}] for [SiteId={2}] in [Database={3}]", operationType, guid, siteId, sPSite.ContentDatabase.Name);
				}
				else
				{
					Guid guid2 = CreateSiteEncryptionWorkItem(funSite, siteId, subType);
					ULS.SendTraceTag(25723845u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Created {0} [SiteEncryptionWorkItem={1}] for Deleted [SiteId={2}] in [FunSite={3}] in [Database={4}]", operationType, guid2, siteId, funSite.ID, funSite.ContentDatabase.Name);
				}
				return;
			}
		}
		if (!(SPConfigurationDatabase.Local.SiteLookupProvider is ISPSiteLookupProviderRecycleBin iSPSiteLookupProviderRecycleBin))
		{
			ULS.SendTraceTag(23476130u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "ISPSiteLookupProviderRecycleBin is not available in the current farm.");
			return;
		}
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			ArrayList arrayList = iSPSiteLookupProviderRecycleBin.LookupDeletedSitesBySiteId(webApplication, siteId, 1);
			if (arrayList != null && arrayList.Count == 1)
			{
				_ = arrayList[0];
				Guid guid3 = CreateSiteEncryptionWorkItem(funSite, siteId, subType);
				ULS.SendTraceTag(23476131u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Created {0} [SiteEncryptionWorkItem={1}] for Deleted [SiteId={2}] in [FunSite={3}] in [Database={4}]", operationType, guid3, siteId, funSite.ID, funSite.ContentDatabase.Name);
				return;
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create {0} SiteEncryptionWorkItem for [SiteId={1}]", new object[2] { operationType, siteId }));
	}

	private static Guid CreateSiteEncryptionWorkItem(SPSite site, Guid siteId, Guid subType)
	{
		bool flag = false;
		Guid workItemId = Guid.Empty;
		if (site.ID == siteId)
		{
			try
			{
				flag = SPWorkItemCollection.DoesUserHaveWorkItems(site.RootWeb.CurrentUser.ID, site.ID, site.ContentDatabase, JobWorkItemType);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25256541u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not determine whether SiteEncryptionWorkItem exists for [SiteId={0}] in [Site={1}] in [Database={2}]. {3}", siteId, site.ID, site.ContentDatabase.Name, ex);
				flag = false;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(25256542u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "SiteEncryptionWorkItem already exists for [SiteId={0}] in [Site={1}] in [Database={2}]", siteId, site.ID, site.ContentDatabase.Name);
			return workItemId;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(site.ID, SPUserToken.SystemAccount);
			workItemId = sPSite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, JobWorkItemType, subType, siteId, Guid.Empty, 1, fSetWebId: true, Guid.Empty, Guid.Empty, sPSite.RootWeb.CurrentUser.ID, null, null, Guid.Empty, useExponentialRetryBackOff: true);
		});
		return workItemId;
	}

	internal static void UpdateSiteForTenantKeyRoll(SPWorkItem workItem, Guid funSiteId, Guid siteId)
	{
		BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
		if (null == currentContentAbsStore.SiteKeyStore.UpdateSiteKeyConfigWithLatestTenantKey(funSiteId.ToString("D"), siteId.ToString("D"), ULS.CorrelationGetVisibleID()))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not update [SiteId={0}] with latest tenant key for [FunSiteId={1}]", new object[2] { siteId, funSiteId }));
		}
	}
}
