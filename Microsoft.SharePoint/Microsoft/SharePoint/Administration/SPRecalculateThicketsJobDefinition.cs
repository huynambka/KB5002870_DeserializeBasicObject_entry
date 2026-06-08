using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AAA RID: 2730
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("B8CC0445-5282-4F3B-A0C1-BBBD0CB5D5DA")]
	internal class SPRecalculateThicketsJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060073EA RID: 29674 RVA: 0x00355920 File Offset: 0x00353B20
		public SPRecalculateThicketsJobDefinition()
		{
		}

		// Token: 0x060073EB RID: 29675 RVA: 0x00355928 File Offset: 0x00353B28
		public SPRecalculateThicketsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17002192 RID: 8594
		// (get) Token: 0x060073EC RID: 29676 RVA: 0x00355932 File Offset: 0x00353B32
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleRecalculateThickets", new object[0]);
			}
		}

		// Token: 0x17002193 RID: 8595
		// (get) Token: 0x060073ED RID: 29677 RVA: 0x00355944 File Offset: 0x00353B44
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionRecalculateThickets", new object[0]);
			}
		}

		// Token: 0x060073EE RID: 29678 RVA: 0x00355958 File Offset: 0x00353B58
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
			{
				return;
			}
			if (!db.SupportsRecalculateThickets)
			{
				return;
			}
			if (!db.AcquireUnsafeHighActivityLock("SPRecalculateThicketsJobDefinition", "HighActivityLock"))
			{
				ULS.SendTraceTag(17650133U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SPRecalculateThicketsJobDefinition job for database {0}, because it was unable to acquire HighActivityLock.", new object[] { db.Name });
				return;
			}
			try
			{
				string databaseInformation = db.GetDatabaseInformation("RecalThicketsJobLastProcessedTime");
				long num;
				long.TryParse(databaseInformation, out num);
				string databaseInformation2 = db.GetDatabaseInformation("RecalcThicketsJobSiteIdToStart");
				if (num != 0L && string.IsNullOrEmpty(databaseInformation2))
				{
					int num2 = 30;
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties.ContainsKey("RecalculateThicketsRefreshInternal"))
					{
						string text = local.Properties["RecalculateThicketsRefreshInternal"] as string;
						int num3;
						if (text != null && int.TryParse(text, out num3))
						{
							num2 = num3;
						}
					}
					DateTime dateTime = new DateTime(num, DateTimeKind.Utc);
					if (dateTime.AddDays((double)num2) > DateTime.UtcNow)
					{
						TimeSpan timeSpan = DateTime.UtcNow - dateTime;
						ULS.SendTraceTag(17897353U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRecalculateThickets.Execute: Skipping database {0} Id: {1} because it was processed {2} days ago.", new object[]
						{
							db.Name,
							db.Id.ToString(),
							timeSpan.Days
						});
						return;
					}
				}
				Guid guid;
				Guid.TryParse(databaseInformation2, out guid);
				SPSiteInfoCollection spsiteInfoCollection = new SPSiteQuery(db)
				{
					SiteIdStart = guid,
					DatabaseIdStart = db.Id,
					NotSiteFlags2 = SPSite.SiteFlags2Field.ThicketSupportDisabled
				}.Execute();
				int num4 = 0;
				int num5 = 0;
				foreach (SPSiteInfo spsiteInfo in spsiteInfoCollection)
				{
					ULS.SendTraceTag(17650134U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Currently recalculating thicket enable state in site ID: {0}", new object[] { spsiteInfo.SiteId.ToString() });
					if (!this.RecalculateThicketEnabledState(spsiteInfo.SiteId))
					{
						ULS.SendTraceTag(17897354U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Stopping due to failure on content database {0} Id: {1} Sites Processed: {2}", new object[]
						{
							db.Name,
							db.Id.ToString(),
							num5
						});
						return;
					}
					num5++;
					if ((long)(++num4) >= base.FetchLimit)
					{
						db.SetDatabaseInformation("RecalcThicketsJobSiteIdToStart", spsiteInfo.SiteId.ToString());
						db.SetDatabaseInformation("RecalThicketsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
						ULS.SendTraceTag(17650135U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Batch finished on content database {0} Id: {1} DatabaseInformation: RecalcThicketsJobSiteIdToStart: {2} ", new object[]
						{
							db.Name,
							db.Id.ToString(),
							spsiteInfo.SiteId.ToString()
						});
						num4 = 0;
						if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
						{
							ULS.SendTraceTag(17650136U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: System asks for stop on content database {0} Id: {1} Sites Processed: {2}", new object[]
							{
								db.Name,
								db.Id.ToString(),
								num5
							});
							return;
						}
					}
				}
				db.SetDatabaseInformation("RecalcThicketsJobSiteIdToStart", null);
				db.SetDatabaseInformation("RecalThicketsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
				ULS.SendTraceTag(17650137U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Finished on content database {0} Id: {1} Sites Processed: {2}", new object[]
				{
					db.Name,
					db.Id.ToString(),
					num5
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17650138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.Execute: Exception: {0}", new object[] { ex.ToString() });
			}
			finally
			{
				db.ReleaseUnsafeHighActivityLock("SPRecalculateThicketsJobDefinition", "HighActivityLock");
			}
		}

		// Token: 0x17002194 RID: 8596
		// (get) Token: 0x060073EF RID: 29679 RVA: 0x00355E00 File Offset: 0x00354000
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060073F0 RID: 29680 RVA: 0x00355E04 File Offset: 0x00354004
		private bool RecalculateThicketEnabledState(Guid siteId)
		{
			try
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					spsite.RecalculateThicketEnabledState();
				}
			}
			catch (SqlException ex)
			{
				int number = ex.Number;
				if (number <= 2)
				{
					if (number != -2 && number != 2)
					{
						goto IL_0084;
					}
				}
				else if (number != 17 && number != 3906 && number != 17142)
				{
					goto IL_0084;
				}
				ULS.SendTraceTag(17650139U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.RecalculateThicketEnabledState: Failure on site: {0}; Exception: {1}", new object[] { siteId, ex });
				return false;
				IL_0084:
				ULS.SendTraceTag(17650140U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.RecalculateThicketEnabledState: Failure on site: {0}; Exception: {1}", new object[] { siteId, ex });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17650141U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRecalculateThickets.RecalculateThicketEnabledState: Failure on site: {0}; Exception: {1}", new object[] { siteId, ex2 });
			}
			return true;
		}

		// Token: 0x04004311 RID: 17169
		internal const string DefaultName = "job-recalc-thickets";

		// Token: 0x04004312 RID: 17170
		private const string c_DBInfoSiteIdToStartField = "RecalcThicketsJobSiteIdToStart";

		// Token: 0x04004313 RID: 17171
		private const string c_DBInfoLastProcessedTimeField = "RecalThicketsJobLastProcessedTime";

		// Token: 0x04004314 RID: 17172
		private const int c_refreshInternalInDays = 30;

		// Token: 0x04004315 RID: 17173
		private const string c_refreshInternalFarmPropertyName = "RecalculateThicketsRefreshInternal";
	}
}
