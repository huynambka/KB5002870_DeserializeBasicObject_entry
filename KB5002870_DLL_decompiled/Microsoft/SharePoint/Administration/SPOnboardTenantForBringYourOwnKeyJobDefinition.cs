using System;
using System.Collections.Generic;
using System.Globalization;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPOnboardTenantForBringYourOwnKeyJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-byok-onboard-tenant";

	internal static readonly Guid JobWorkItemType = new Guid("4643bfe1-1bbf-4457-a272-7348a5a8b8c3");

	internal static readonly Guid OnboardWorkItemSubType = new Guid("5e847eee-2222-45fc-9dd3-a6462d259e63");

	internal static readonly Guid RollWorkItemSubType = new Guid("bb22924f-3a8e-46dd-b328-a5d11bd162f2");

	private static readonly Guid s_onboardSitesDuringTenantKeyRollKillSwitch = new Guid("f49b7bfc-f9e9-4d60-969a-cd9702447742");

	public override string DisplayName => "SPOnboardTenantForBringYourOwnKey";

	public override string Description => "Job to onboard a tenant for BringYourOwnKey";

	public override bool AutoDeleteWorkItemWhenException => false;

	public override int BatchFetchLimit => 50;

	public override bool EnableBackup => true;

	public SPOnboardTenantForBringYourOwnKeyJobDefinition()
	{
	}

	public SPOnboardTenantForBringYourOwnKeyJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return JobWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		try
		{
			if (jobState != null && jobState.ShouldStop)
			{
				return false;
			}
			string operation = GetOperation(workItem.SubType);
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
			{
				ULS.SendTraceTag(22836170u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[OperationType={0}]: [WorkItemContentDatabase={1}] is marked that it can't be proccessed by timer job.", operation, contentDatabase.Name);
				return false;
			}
			Guid siteId = workItem.SiteId;
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[TenantEncryptionWorkItem={0}] [FunSiteId={1}] can not be processed without Abs store", new object[2] { workItem.Id, siteId }));
			}
			if (!AbsHostServices.Instance.IsSiteBYOKEnabled(siteId))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[OperationType={0}]: [TenantEncryptionWorkItem={1}] BYOK not enabled for [TenantFunSite={2}] [Database={3}]", operation, workItem.Id, siteId, contentDatabase.Name));
			}
			if (!(SPConfigurationDatabase.Local.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription))
			{
				ULS.SendTraceTag(22836171u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Site lookup provider is not available in the current farm.");
				return true;
			}
			using SPSite sPSite = new SPSite(siteId);
			currentContentAbsStore.SiteKeyStore.ClearSiteKeyConfigCache(siteId.ToString("D"));
			List<Guid> contentDatabaseIds = iSPSiteLookupProviderSiteSubscription.GetContentDatabaseIds(sPSite.SafeSubScriptionId);
			bool flag = true;
			foreach (Guid item in contentDatabaseIds)
			{
				SPContentDatabase sPContentDatabase = sPSite.WebApplication.ContentDatabases[item];
				if (jobState != null && jobState.ShouldStop)
				{
					return false;
				}
				if (!SPContentDatabaseLockManager.CanProcessContentDatabase(sPContentDatabase))
				{
					ULS.SendTraceTag(22836173u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[OperationType={0}]: [SiteContentDatabase={1}] is marked that it can't be proccessed by timer job.", operation, sPContentDatabase.Name);
					flag = false;
					continue;
				}
				ULS.SendTraceTag(22836174u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "[OperationType={0}]: Processing [TenantEncryptionWorkItem={1}] [FunSiteId={2}], searching for SiteIds not matching TenantKeyId in [Database={3}]", operation, workItem.Id, siteId, sPContentDatabase.Name);
				List<RawSiteKeyInfo> siteKeyInfoForTenantWithIncorrectKey = sPContentDatabase.GetSiteKeyInfoForTenantWithIncorrectKey(sPSite.SafeSubScriptionId);
				if (flag && siteKeyInfoForTenantWithIncorrectKey != null && siteKeyInfoForTenantWithIncorrectKey.Count != 0)
				{
					flag = false;
				}
				foreach (RawSiteKeyInfo item2 in siteKeyInfoForTenantWithIncorrectKey)
				{
					if (jobState != null && jobState.ShouldStop)
					{
						return false;
					}
					flag &= ProcessBYOKTenantWorkItem(workItem, operation, sPSite, item2);
				}
			}
			if (flag)
			{
				workItem.Delete();
				ULS.SendTraceTag(22836176u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "[OperationType={0}]: Processed and removed [TenantEncryptionWorkItem={1}] [FunSiteId={2}] [Database={3}]", operation, workItem.Id, siteId, contentDatabase.Name);
			}
			else
			{
				workItem.DeliveryDate = DateTime.UtcNow.AddMinutes(15.0);
				workItem.Update();
			}
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Unexpected failure in ProcessWorkItem on [TenantEncryptionWorkItem={0}] [FunSiteId={1}] [Database={2}]. Exception: {3}", workItem.Id, workItem.SiteId, contentDatabase.Name, ex);
			ULS.SendTraceTag(22836177u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
			AbsHostServices.Instance.RaiseEscalation("AbsBringYourOwnKeyWorkItemProcessingFailed", "Processing BringYourOwnKey Tenant WorkItem failed", text);
		}
		return true;
	}

	private bool ProcessBYOKTenantWorkItem(SPWorkItem workItem, string operationType, SPSite funSite, RawSiteKeyInfo siteInfo)
	{
		if (workItem.SubType == OnboardWorkItemSubType || (workItem.SubType == RollWorkItemSubType && !AbsHostServices.Instance.IsSiteBYOKEnabled(siteInfo.SiteId)))
		{
			try
			{
				ULS.SendTraceTag(25289218u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "[OperationType={0}]: [TenantEncryptionWorkItem={1}] [SiteId={2}] not BYOK enabled, creating onboarding workitem", operationType, workItem.Id, siteInfo.SiteId);
				SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteOnboardingWorkItem(funSite, siteInfo.SiteId);
				return true;
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "[OperationType={0}]: Processing [TenantEncryptionWorkItem={1}], Could not enable tenant key for [Tenant={2}]. SiteId={3} [Error={4}]", operationType, workItem.Id, funSite.SafeSubScriptionId, siteInfo.SiteId, ex);
				ULS.SendTraceTag(25723844u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
				AbsHostServices.Instance.RaiseEscalation("AbsInitializeSiteForBringYourOwnKeyFailed", "Initialzing BringYourOwnKey for site failed", text, new Dictionary<string, string>
				{
					{
						"SiteSubscriptionId",
						funSite.SafeSubScriptionId.ToString()
					},
					{
						"SiteId",
						siteInfo.SiteId.ToString()
					}
				});
			}
		}
		else if (workItem.SubType == RollWorkItemSubType)
		{
			try
			{
				SPOnboardSiteForBringYourOwnKeyJobDefinition.UpdateSiteForTenantKeyRoll(workItem, funSite.ID, siteInfo.SiteId);
				return true;
			}
			catch (Exception ex2)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "[OperationType={0}]: Processing [TenantEncryptionWorkItem={1}], Could not roll tenant key for [Tenant={2}]. [Error={3}]", operationType, workItem.Id, funSite.SafeSubScriptionId, ex2);
				ULS.SendTraceTag(22857697u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
				AbsHostServices.Instance.RaiseEscalation("AbsRollTenantBringYourOwnKeyFailed", "Rolling BringYourOwnKey for tenant failed", text2, new Dictionary<string, string>
				{
					{
						"SiteSubscriptionId",
						funSite.SafeSubScriptionId.ToString()
					},
					{
						"SiteId",
						siteInfo.SiteId.ToString()
					}
				});
			}
		}
		return false;
	}

	private string GetOperation(Guid workItemSubType)
	{
		if (workItemSubType == OnboardWorkItemSubType)
		{
			return "Onboarding";
		}
		if (workItemSubType == RollWorkItemSubType)
		{
			return "TenantKeyRoll";
		}
		throw new ArgumentException("unsupported workItemSubType", "workItemSubType");
	}
}
