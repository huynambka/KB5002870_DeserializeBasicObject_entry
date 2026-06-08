using System;
using System.Collections.Generic;
using System.Globalization;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000771 RID: 1905
	internal class SPOnboardTenantForBringYourOwnKeyJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06004A42 RID: 19010 RVA: 0x002443A9 File Offset: 0x002425A9
		public SPOnboardTenantForBringYourOwnKeyJobDefinition()
		{
		}

		// Token: 0x06004A43 RID: 19011 RVA: 0x002443B1 File Offset: 0x002425B1
		public SPOnboardTenantForBringYourOwnKeyJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x06004A44 RID: 19012 RVA: 0x002443BC File Offset: 0x002425BC
		public override string DisplayName
		{
			get
			{
				return "SPOnboardTenantForBringYourOwnKey";
			}
		}

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x06004A45 RID: 19013 RVA: 0x002443C3 File Offset: 0x002425C3
		public override string Description
		{
			get
			{
				return "Job to onboard a tenant for BringYourOwnKey";
			}
		}

		// Token: 0x06004A46 RID: 19014 RVA: 0x002443CA File Offset: 0x002425CA
		public override Guid WorkItemType()
		{
			return SPOnboardTenantForBringYourOwnKeyJobDefinition.JobWorkItemType;
		}

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x06004A47 RID: 19015 RVA: 0x002443D1 File Offset: 0x002425D1
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x06004A48 RID: 19016 RVA: 0x002443D4 File Offset: 0x002425D4
		public override int BatchFetchLimit
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x06004A49 RID: 19017 RVA: 0x002443D8 File Offset: 0x002425D8
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004A4A RID: 19018 RVA: 0x002443DC File Offset: 0x002425DC
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			try
			{
				if (jobState != null && jobState.ShouldStop)
				{
					return false;
				}
				string operation = this.GetOperation(workItem.SubType);
				if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
				{
					ULS.SendTraceTag(22836170U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[OperationType={0}]: [WorkItemContentDatabase={1}] is marked that it can't be proccessed by timer job.", new object[] { operation, contentDatabase.Name });
					return false;
				}
				Guid siteId = workItem.SiteId;
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[TenantEncryptionWorkItem={0}] [FunSiteId={1}] can not be processed without Abs store", new object[] { workItem.Id, siteId }));
				}
				if (!AbsHostServices.Instance.IsSiteBYOKEnabled(siteId))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[OperationType={0}]: [TenantEncryptionWorkItem={1}] BYOK not enabled for [TenantFunSite={2}] [Database={3}]", new object[] { operation, workItem.Id, siteId, contentDatabase.Name }));
				}
				ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = SPConfigurationDatabase.Local.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
				if (ispsiteLookupProviderSiteSubscription == null)
				{
					ULS.SendTraceTag(22836171U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Site lookup provider is not available in the current farm.");
					return true;
				}
				using (SPSite spsite = new SPSite(siteId))
				{
					currentContentAbsStore.SiteKeyStore.ClearSiteKeyConfigCache(siteId.ToString("D"));
					List<Guid> contentDatabaseIds = ispsiteLookupProviderSiteSubscription.GetContentDatabaseIds(spsite.SafeSubScriptionId);
					bool flag = true;
					foreach (Guid guid in contentDatabaseIds)
					{
						SPContentDatabase spcontentDatabase = spsite.WebApplication.ContentDatabases[guid];
						if (jobState != null && jobState.ShouldStop)
						{
							return false;
						}
						if (!SPContentDatabaseLockManager.CanProcessContentDatabase(spcontentDatabase))
						{
							ULS.SendTraceTag(22836173U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[OperationType={0}]: [SiteContentDatabase={1}] is marked that it can't be proccessed by timer job.", new object[] { operation, spcontentDatabase.Name });
							flag = false;
						}
						else
						{
							ULS.SendTraceTag(22836174U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "[OperationType={0}]: Processing [TenantEncryptionWorkItem={1}] [FunSiteId={2}], searching for SiteIds not matching TenantKeyId in [Database={3}]", new object[] { operation, workItem.Id, siteId, spcontentDatabase.Name });
							List<RawSiteKeyInfo> siteKeyInfoForTenantWithIncorrectKey = spcontentDatabase.GetSiteKeyInfoForTenantWithIncorrectKey(spsite.SafeSubScriptionId);
							if (flag && siteKeyInfoForTenantWithIncorrectKey != null && siteKeyInfoForTenantWithIncorrectKey.Count != 0)
							{
								flag = false;
							}
							foreach (RawSiteKeyInfo rawSiteKeyInfo in siteKeyInfoForTenantWithIncorrectKey)
							{
								if (jobState != null && jobState.ShouldStop)
								{
									return false;
								}
								flag &= this.ProcessBYOKTenantWorkItem(workItem, operation, spsite, rawSiteKeyInfo);
							}
						}
					}
					if (flag)
					{
						workItem.Delete();
						ULS.SendTraceTag(22836176U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "[OperationType={0}]: Processed and removed [TenantEncryptionWorkItem={1}] [FunSiteId={2}] [Database={3}]", new object[] { operation, workItem.Id, siteId, contentDatabase.Name });
					}
					else
					{
						workItem.DeliveryDate = DateTime.UtcNow.AddMinutes(15.0);
						workItem.Update();
					}
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Unexpected failure in ProcessWorkItem on [TenantEncryptionWorkItem={0}] [FunSiteId={1}] [Database={2}]. Exception: {3}", new object[] { workItem.Id, workItem.SiteId, contentDatabase.Name, ex });
				ULS.SendTraceTag(22836177U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
				AbsHostServices.Instance.RaiseEscalation("AbsBringYourOwnKeyWorkItemProcessingFailed", "Processing BringYourOwnKey Tenant WorkItem failed", text);
			}
			return true;
		}

		// Token: 0x06004A4B RID: 19019 RVA: 0x0024480C File Offset: 0x00242A0C
		private bool ProcessBYOKTenantWorkItem(SPWorkItem workItem, string operationType, SPSite funSite, RawSiteKeyInfo siteInfo)
		{
			if (!(workItem.SubType == SPOnboardTenantForBringYourOwnKeyJobDefinition.OnboardWorkItemSubType))
			{
				if (!(workItem.SubType == SPOnboardTenantForBringYourOwnKeyJobDefinition.RollWorkItemSubType) || AbsHostServices.Instance.IsSiteBYOKEnabled(siteInfo.SiteId))
				{
					goto IL_015D;
				}
			}
			try
			{
				ULS.SendTraceTag(25289218U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "[OperationType={0}]: [TenantEncryptionWorkItem={1}] [SiteId={2}] not BYOK enabled, creating onboarding workitem", new object[] { operationType, workItem.Id, siteInfo.SiteId });
				SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteOnboardingWorkItem(funSite, siteInfo.SiteId);
				return true;
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "[OperationType={0}]: Processing [TenantEncryptionWorkItem={1}], Could not enable tenant key for [Tenant={2}]. SiteId={3} [Error={4}]", new object[] { operationType, workItem.Id, funSite.SafeSubScriptionId, siteInfo.SiteId, ex });
				ULS.SendTraceTag(25723844U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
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
				return false;
			}
			IL_015D:
			if (workItem.SubType == SPOnboardTenantForBringYourOwnKeyJobDefinition.RollWorkItemSubType)
			{
				try
				{
					SPOnboardSiteForBringYourOwnKeyJobDefinition.UpdateSiteForTenantKeyRoll(workItem, funSite.ID, siteInfo.SiteId);
					return true;
				}
				catch (Exception ex2)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "[OperationType={0}]: Processing [TenantEncryptionWorkItem={1}], Could not roll tenant key for [Tenant={2}]. [Error={3}]", new object[] { operationType, workItem.Id, funSite.SafeSubScriptionId, ex2 });
					ULS.SendTraceTag(22857697U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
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

		// Token: 0x06004A4C RID: 19020 RVA: 0x00244A84 File Offset: 0x00242C84
		private string GetOperation(Guid workItemSubType)
		{
			if (workItemSubType == SPOnboardTenantForBringYourOwnKeyJobDefinition.OnboardWorkItemSubType)
			{
				return "Onboarding";
			}
			if (workItemSubType == SPOnboardTenantForBringYourOwnKeyJobDefinition.RollWorkItemSubType)
			{
				return "TenantKeyRoll";
			}
			throw new ArgumentException("unsupported workItemSubType", "workItemSubType");
		}

		// Token: 0x04002E29 RID: 11817
		internal const string DefaultName = "job-byok-onboard-tenant";

		// Token: 0x04002E2A RID: 11818
		internal static readonly Guid JobWorkItemType = new Guid("4643bfe1-1bbf-4457-a272-7348a5a8b8c3");

		// Token: 0x04002E2B RID: 11819
		internal static readonly Guid OnboardWorkItemSubType = new Guid("5e847eee-2222-45fc-9dd3-a6462d259e63");

		// Token: 0x04002E2C RID: 11820
		internal static readonly Guid RollWorkItemSubType = new Guid("bb22924f-3a8e-46dd-b328-a5d11bd162f2");

		// Token: 0x04002E2D RID: 11821
		private static readonly Guid s_onboardSitesDuringTenantKeyRollKillSwitch = new Guid("f49b7bfc-f9e9-4d60-969a-cd9702447742");
	}
}
