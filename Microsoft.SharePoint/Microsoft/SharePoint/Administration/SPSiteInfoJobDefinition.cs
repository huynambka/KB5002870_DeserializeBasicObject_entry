using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A8C RID: 2700
	[Guid("a0cb4cfe-edf9-488f-9168-8aae408d9e15")]
	internal class SPSiteInfoJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x0600732F RID: 29487 RVA: 0x00351B5D File Offset: 0x0034FD5D
		public SPSiteInfoJobDefinition()
		{
		}

		// Token: 0x06007330 RID: 29488 RVA: 0x00351B65 File Offset: 0x0034FD65
		public SPSiteInfoJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700214F RID: 8527
		// (get) Token: 0x06007331 RID: 29489 RVA: 0x00351B6F File Offset: 0x0034FD6F
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobSiteInfo", new object[0]);
			}
		}

		// Token: 0x06007332 RID: 29490 RVA: 0x00351B84 File Offset: 0x0034FD84
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			int num = 0;
			bool flag = true;
			string text = string.Empty;
			this.cachedInstanceIds = new Dictionary<Guid, Guid> { 
			{
				SPSiteMaster.SiteMasterSubscriptionId,
				default(Guid)
			} };
			DateTime utcNow = DateTime.UtcNow;
			using (new SPMonitoredScope("SiteInfoJob", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SiteInfoJob", TaggingUtilities.ReserveTag(7222928U), TaggingUtilities.ReserveTag(7222929U), TaggingUtilities.ReserveTag(7222930U), SPLogType.Diagnostic, null))
				{
					try
					{
						SPUsageManager local = SPUsageManager.Local;
						if (local == null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222931U), "SPUsageManager for SiteInfoJob was null", null);
							return;
						}
						if (!local.LoggingEnabled)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222932U), "SPUsageManager for SiteInfoJob did not have logging enabled", null);
							return;
						}
						SPSiteQuery spsiteQuery = new SPSiteQuery(contentDatabase);
						spsiteQuery.DatabaseIdStart = contentDatabase.Id;
						if (jobState["LastSiteId"] != null)
						{
							spsiteQuery.SiteIdStart = (Guid)jobState["LastSiteId"];
						}
						SPSiteInfoCollection spsiteInfoCollection = spsiteQuery.Execute();
						bool flag2 = SPKillSwitch.IsActivated(SPSiteInfoJobDefinition.getTenantIntanceIdAndGeoKillSwitchId, "1/3/2017", "GetTenantIntanceIdAndGeoInSPSiteInfoJob");
						string text2 = (flag2 ? null : SPFarm.GeoLocation);
						int value = SPFarm.Local.InitializationSettings.GetValue<int>("GridFarmId");
						foreach (SPSiteInfo spsiteInfo in spsiteInfoCollection)
						{
							local.LogUsage(new SPSiteInfoUsageEntry
							{
								SiteId = new Guid?(spsiteInfo.SiteId),
								ContentDBId = new Guid?(contentDatabase.Id),
								TimeCreated = spsiteInfo.TimeCreated,
								DiskUsed = spsiteInfo.DiskUsed,
								DiskQuota = spsiteInfo.DiskQuota,
								LastContentChange = spsiteInfo.LastContentChange,
								Deleted = false,
								PlatformVersion = spsiteInfo.PlatformVersion,
								SubscriptionId = new Guid?(spsiteInfo.SiteSubscriptionId),
								SiteOwnerUserLogin = spsiteInfo.SiteOwnerLogin,
								SiteOwnerSystemUserKey = spsiteInfo.SiteOwnerSystemUserKey,
								AuditFlags = new int?(spsiteInfo.AuditFlags),
								TrimAuditLog = spsiteInfo.TrimAuditLog,
								SiteSecondaryOwnerLogin = spsiteInfo.SiteSecondaryOwnerLogin,
								ShareByEmailEnabled = ((spsiteInfo.SiteFlags & 2147483648U) == 2147483648U),
								ShareByLinkEnabled = ((spsiteInfo.SiteFlags & 67108864U) == 67108864U),
								DocumentCount = new int?((int)spsiteInfo.StorageMetrics.TotalFileCount),
								SiteUrl = spsiteInfo.Path,
								IsOneDrive = (spsiteInfo.TemplateId == 21),
								SiteOwnerName = spsiteInfo.SiteOwnerName,
								SiteSecondaryOwnerName = spsiteInfo.SiteSecondaryOwnerName,
								StorageMetricsTotalSize = spsiteInfo.StorageMetrics.TotalSize,
								GroupId = new Guid?(spsiteInfo.GroupId),
								GridFarmId = new int?(value),
								SiteClassification = spsiteInfo.SiteClassification,
								HubSiteId = new Guid?(spsiteInfo.HubSiteId),
								GeoLocation = text2,
								TenantInstanceId = (flag2 ? null : this.TryGetTenantInstanceId(spsiteInfo.SiteSubscriptionId))
							});
							num++;
							jobState["LastSiteId"] = spsiteInfo.SiteId;
						}
					}
					catch (Exception ex)
					{
						text = ex.ToString();
						flag = false;
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222933U), ex, null);
					}
					finally
					{
						jobState["LastSiteId"] = null;
					}
					int num2 = (int)(DateTime.UtcNow - utcNow).TotalSeconds;
					try
					{
						SPSimpleUsageEventLog.WriteLog("StaticDataUploader", new Dictionary<string, object>
						{
							{ "DataType", "AllSites" },
							{ "ContentDBId", contentDatabase.Id },
							{ "TimerJobRunningResult", flag },
							{ "RunningTimeInSec", num2 },
							{ "RecordNumber", num },
							{ "ErrorMessage", text }
						});
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(3732118U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "logging telemetry stream for the SiteInfo failed with an exception: {0}", new object[] { ex2.ToString() });
					}
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x06007333 RID: 29491 RVA: 0x003520C4 File Offset: 0x003502C4
		private Guid? TryGetTenantInstanceId(Guid siteSubscriptionId)
		{
			return new Guid?(default(Guid));
		}

		// Token: 0x040042C9 RID: 17097
		private const string LastSiteId = "LastSiteId";

		// Token: 0x040042CA RID: 17098
		internal const string DefaultName = "job-siteinfo";

		// Token: 0x040042CB RID: 17099
		private Dictionary<Guid, Guid> cachedInstanceIds;

		// Token: 0x040042CC RID: 17100
		private static readonly Guid getTenantIntanceIdAndGeoKillSwitchId = new Guid("FCD6D1A5-311C-4791-A0B7-9B2DFD8A8E4E");
	}
}
