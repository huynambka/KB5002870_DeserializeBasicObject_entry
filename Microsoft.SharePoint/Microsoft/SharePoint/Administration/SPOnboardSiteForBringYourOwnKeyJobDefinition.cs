using System;
using System.Collections;
using System.Globalization;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000772 RID: 1906
	internal class SPOnboardSiteForBringYourOwnKeyJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06004A4E RID: 19022 RVA: 0x00244AF9 File Offset: 0x00242CF9
		public SPOnboardSiteForBringYourOwnKeyJobDefinition()
		{
		}

		// Token: 0x06004A4F RID: 19023 RVA: 0x00244B01 File Offset: 0x00242D01
		public SPOnboardSiteForBringYourOwnKeyJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x06004A50 RID: 19024 RVA: 0x00244B0C File Offset: 0x00242D0C
		public override string DisplayName
		{
			get
			{
				return "SPOnboardSiteForBringYourOwnKey";
			}
		}

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x06004A51 RID: 19025 RVA: 0x00244B13 File Offset: 0x00242D13
		public override string Description
		{
			get
			{
				return "Job to onboard a site for BringYourOwnKey";
			}
		}

		// Token: 0x06004A52 RID: 19026 RVA: 0x00244B1A File Offset: 0x00242D1A
		public override Guid WorkItemType()
		{
			return SPOnboardSiteForBringYourOwnKeyJobDefinition.JobWorkItemType;
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x06004A53 RID: 19027 RVA: 0x00244B21 File Offset: 0x00242D21
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x06004A54 RID: 19028 RVA: 0x00244B24 File Offset: 0x00242D24
		public override int BatchFetchLimit
		{
			get
			{
				return 500;
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x06004A55 RID: 19029 RVA: 0x00244B2B File Offset: 0x00242D2B
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004A56 RID: 19030 RVA: 0x00244B30 File Offset: 0x00242D30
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
					ULS.SendTraceTag(22836178U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[WorkItemContentDatabase={0}] is marked that it can't be proccessed by timer job.", new object[] { contentDatabase.Name });
					return false;
				}
				SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(webId, contentDatabase);
				if (spdatabaseFromSiteId == null)
				{
					ULS.SendTraceTag(22836179U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[SiteEncryptionWorkItem={0}] Could not find database for [SiteId={1}]", new object[] { workItem.Id, webId });
					return true;
				}
				if (!SPContentDatabaseLockManager.CanProcessContentDatabase(spdatabaseFromSiteId))
				{
					ULS.SendTraceTag(22836180U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[SiteContentDatabase={0}] is marked that it can't be proccessed by timer job.", new object[] { spdatabaseFromSiteId.Name });
					return false;
				}
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					ULS.SendTraceTag(22836181U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "[SiteEncryptionWorkItem={0}] [SiteId={1}] [Database={2}] can not be processed without Abs store", new object[] { workItem.Id, webId, spdatabaseFromSiteId.Name });
					return true;
				}
				if (workItem.SubType == SPOnboardSiteForBringYourOwnKeyJobDefinition.OnboardWorkItemSubType && !AbsHostServices.Instance.IsSiteBYOKEnabled(webId))
				{
					try
					{
						AbsHostServices.OnboardSiteForBringYourOwnKey(webId);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22836182U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not initialize [SiteId={0}] [Database={1}] for BYOK. Exception: {2}", new object[] { webId, spdatabaseFromSiteId.Name, ex });
						return true;
					}
				}
				long num = 0L;
				bool flag = spdatabaseFromSiteId.RemoteBlobStorageSettings.UpdateAbsInfosWithSiteKey(currentContentAbsStore, webId, 250, 800, jobState, out num);
				ULS.SendTraceTag(22836183U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Processed [BlobCount={0}] for [SiteEncryptionWorkItem={1}] [SiteId={2}] [Database={3}]", new object[] { num, workItem.Id, webId, spdatabaseFromSiteId.Name });
				if (!flag)
				{
					workItem.Delete();
					ULS.SendTraceTag(22836184U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Processed and removed [SiteEncryptionWorkItem={0}] [SiteId={1}] [Database={2}]", new object[] { workItem.Id, webId, spdatabaseFromSiteId.Name });
				}
			}
			catch (Exception ex2)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Unexpected failure in ProcessWorkItem on [SiteEncryptionWorkItem={0}] [SiteId={1}] [Database={2}]. Exception: {3}", new object[] { workItem.Id, webId, contentDatabase.Name, ex2 });
				ULS.SendTraceTag(22836185U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
				AbsHostServices.Instance.RaiseEscalation("AbsBringYourOwnKeyWorkItemProcessingFailed", "Processing BringYourOwnKey Site WorkItem failed", text);
			}
			return true;
		}

		// Token: 0x06004A57 RID: 19031 RVA: 0x00244E44 File Offset: 0x00243044
		internal static void CreateSiteOnboardingWorkItem(SPSite funSite, Guid siteId)
		{
			SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteSpecificWorkItem(funSite, siteId, SPOnboardSiteForBringYourOwnKeyJobDefinition.OnboardWorkItemSubType, "SiteOnboarding");
		}

		// Token: 0x06004A58 RID: 19032 RVA: 0x00244E57 File Offset: 0x00243057
		internal static void CreateAbsInfoUpdateWorkItem(SPSite funSite, Guid siteId)
		{
			SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteSpecificWorkItem(funSite, siteId, SPOnboardSiteForBringYourOwnKeyJobDefinition.UpdateAbsInfosWorkItemSubType, "UpdateAbsInfos");
		}

		// Token: 0x06004A59 RID: 19033 RVA: 0x00244E6C File Offset: 0x0024306C
		private static void CreateSiteSpecificWorkItem(SPSite funSite, Guid siteId, Guid subType, string operationType)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, localOrThrow);
			if (spsiteLookupInfo != null)
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					if (!spsite.IsReadLocked)
					{
						Guid guid = SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteEncryptionWorkItem(spsite, siteId, subType);
						ULS.SendTraceTag(23476129U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Created {0} [SiteEncryptionWorkItem={1}] for [SiteId={2}] in [Database={3}]", new object[]
						{
							operationType,
							guid,
							siteId,
							spsite.ContentDatabase.Name
						});
						return;
					}
					Guid guid2 = SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteEncryptionWorkItem(funSite, siteId, subType);
					ULS.SendTraceTag(25723845U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Created {0} [SiteEncryptionWorkItem={1}] for Deleted [SiteId={2}] in [FunSite={3}] in [Database={4}]", new object[]
					{
						operationType,
						guid2,
						siteId,
						funSite.ID,
						funSite.ContentDatabase.Name
					});
					return;
				}
			}
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = SPConfigurationDatabase.Local.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null)
			{
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					ArrayList arrayList = ispsiteLookupProviderRecycleBin.LookupDeletedSitesBySiteId(spwebApplication, siteId, 1);
					if (arrayList != null && arrayList.Count == 1)
					{
						object obj = arrayList[0];
						Guid guid3 = SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteEncryptionWorkItem(funSite, siteId, subType);
						ULS.SendTraceTag(23476131U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Created {0} [SiteEncryptionWorkItem={1}] for Deleted [SiteId={2}] in [FunSite={3}] in [Database={4}]", new object[]
						{
							operationType,
							guid3,
							siteId,
							funSite.ID,
							funSite.ContentDatabase.Name
						});
						return;
					}
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create {0} SiteEncryptionWorkItem for [SiteId={1}]", new object[] { operationType, siteId }));
			}
			ULS.SendTraceTag(23476130U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "ISPSiteLookupProviderRecycleBin is not available in the current farm.");
		}

		// Token: 0x06004A5A RID: 19034 RVA: 0x00245134 File Offset: 0x00243334
		private static Guid CreateSiteEncryptionWorkItem(SPSite site, Guid siteId, Guid subType)
		{
			bool flag = false;
			Guid workItemId = Guid.Empty;
			if (site.ID == siteId)
			{
				try
				{
					flag = SPWorkItemCollection.DoesUserHaveWorkItems(site.RootWeb.CurrentUser.ID, site.ID, site.ContentDatabase, new Guid[] { SPOnboardSiteForBringYourOwnKeyJobDefinition.JobWorkItemType });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25256541U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not determine whether SiteEncryptionWorkItem exists for [SiteId={0}] in [Site={1}] in [Database={2}]. {3}", new object[]
					{
						siteId,
						site.ID,
						site.ContentDatabase.Name,
						ex
					});
					flag = false;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(25256542U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "SiteEncryptionWorkItem already exists for [SiteId={0}] in [Site={1}] in [Database={2}]", new object[]
				{
					siteId,
					site.ID,
					site.ContentDatabase.Name
				});
				return workItemId;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(site.ID, SPUserToken.SystemAccount))
				{
					workItemId = spsite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPOnboardSiteForBringYourOwnKeyJobDefinition.JobWorkItemType, subType, siteId, Guid.Empty, 1, true, Guid.Empty, Guid.Empty, spsite.RootWeb.CurrentUser.ID, null, null, Guid.Empty, true);
				}
			});
			return workItemId;
		}

		// Token: 0x06004A5B RID: 19035 RVA: 0x002452BC File Offset: 0x002434BC
		internal static void UpdateSiteForTenantKeyRoll(SPWorkItem workItem, Guid funSiteId, Guid siteId)
		{
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (null == currentContentAbsStore.SiteKeyStore.UpdateSiteKeyConfigWithLatestTenantKey(funSiteId.ToString("D"), siteId.ToString("D"), ULS.CorrelationGetVisibleID()))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not update [SiteId={0}] with latest tenant key for [FunSiteId={1}]", new object[] { siteId, funSiteId }));
			}
		}

		// Token: 0x04002E2E RID: 11822
		internal const string DefaultName = "job-byok-onboard-site";

		// Token: 0x04002E2F RID: 11823
		internal static readonly Guid JobWorkItemType = new Guid("4579e1f6-e545-4f63-8dcc-033d2c1a306b");

		// Token: 0x04002E30 RID: 11824
		private static readonly Guid OnboardWorkItemSubType = new Guid("282747d9-e948-4897-b7ca-f38e3487a592");

		// Token: 0x04002E31 RID: 11825
		private static readonly Guid UpdateAbsInfosWorkItemSubType = new Guid("6c3c2d7d-492f-484d-87da-8c46a80e4268");
	}
}
