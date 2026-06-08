using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000811 RID: 2065
	[Guid("B21F7A3A-BEAE-465A-928A-890E1F4FBE92")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class SPSiteQuerySitesJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060054D3 RID: 21715 RVA: 0x0028F640 File Offset: 0x0028D840
		protected SPSiteQuerySitesJobDefinition()
		{
		}

		// Token: 0x060054D4 RID: 21716 RVA: 0x0028F648 File Offset: 0x0028D848
		protected SPSiteQuerySitesJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x060054D5 RID: 21717 RVA: 0x0028F652 File Offset: 0x0028D852
		private string DBInfoLastProcessedTimeKey
		{
			get
			{
				return "SiteQueryJobDefinitionLastProcessedTime_" + this.JobName;
			}
		}

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x060054D6 RID: 21718 RVA: 0x0028F664 File Offset: 0x0028D864
		private string DBInfoSiteIdToStartKey
		{
			get
			{
				return "SiteQueryJobDefinitionSiteIdToStart_" + this.JobName;
			}
		}

		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x060054D7 RID: 21719 RVA: 0x0028F676 File Offset: 0x0028D876
		private string RefreshInternalFarmPropertyKey
		{
			get
			{
				return "SiteQueryJobDefinitionRefreshInternal_" + this.JobName;
			}
		}

		// Token: 0x060054D8 RID: 21720 RVA: 0x0028F688 File Offset: 0x0028D888
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (db == null)
			{
				throw new ArgumentException("db");
			}
			if (jobState == null)
			{
				throw new ArgumentException("jobState");
			}
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
			{
				return;
			}
			if (!this.FlightEnabled(db))
			{
				return;
			}
			string text = "SiteQueryJobDefinition_" + this.JobName;
			if (this.UseHighAvailabilityLock && !db.AcquireUnsafeHighActivityLock(text, "HighActivityLock"))
			{
				ULS.SendTraceTag(19796548U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Skipping {0} job for database {1}, because it was unable to acquire HighActivityLock.", new object[] { this.JobName, db.Name });
				return;
			}
			try
			{
				long dbinfoLastProcessedTime = SPSiteQuerySitesJobDefinition.GetDBInfoLastProcessedTime(db, this.DBInfoLastProcessedTimeKey);
				string databaseInformation = db.GetDatabaseInformation(this.DBInfoSiteIdToStartKey);
				if (dbinfoLastProcessedTime != 0L && string.IsNullOrEmpty(databaseInformation))
				{
					int num = this.RefreshInternalInDays;
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties.ContainsKey(this.RefreshInternalFarmPropertyKey))
					{
						string text2 = local.Properties[this.RefreshInternalFarmPropertyKey] as string;
						int num2;
						if (text2 != null && int.TryParse(text2, out num2))
						{
							num = num2;
						}
					}
					DateTime dateTime = new DateTime(dbinfoLastProcessedTime, DateTimeKind.Utc);
					if (dateTime.AddDays((double)num) > DateTime.UtcNow)
					{
						TimeSpan timeSpan = DateTime.UtcNow - dateTime;
						ULS.SendTraceTag(19796549U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Skipping database {1} Id: {2} because it was processed {3} days ago.", new object[]
						{
							this.JobName,
							db.Name,
							db.Id.ToString(),
							timeSpan.Days
						});
						return;
					}
				}
				Guid guid;
				Guid.TryParse(databaseInformation, out guid);
				SPSiteQuery spsiteQuery = new SPSiteQuery(db);
				this.ModifySiteQuery(spsiteQuery);
				spsiteQuery.SiteIdStart = guid;
				spsiteQuery.DatabaseIdStart = db.Id;
				SPSiteInfoCollection spsiteInfoCollection = spsiteQuery.Execute();
				int num3 = 0;
				int num4 = 0;
				foreach (SPSiteInfo spsiteInfo in spsiteInfoCollection)
				{
					ULS.SendTraceTag(19796550U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing site ID: {0}", new object[] { spsiteInfo.SiteId.ToString() });
					if (!this.ProcessSite(db, spsiteInfo.SiteId, jobState))
					{
						ULS.SendTraceTag(19796551U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Stopping due to failure on content database {1} Id: {2} Sites Processed: {3}", new object[]
						{
							this.JobName,
							db.Name,
							db.Id.ToString(),
							num4
						});
						return;
					}
					num4++;
					if (++num3 >= this.CheckpointThreshold)
					{
						db.SetDatabaseInformation(this.DBInfoSiteIdToStartKey, spsiteInfo.SiteId.ToString());
						SPSiteQuerySitesJobDefinition.SetDBInfoLastProcessedTimeValue(db, this.DBInfoLastProcessedTimeKey);
						ULS.SendTraceTag(19796552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Batch finished on content database {1} Id: {2} DatabaseInformation: RecalcThicketsJobSiteIdToStart: {3} ", new object[]
						{
							this.JobName,
							db.Name,
							db.Id.ToString(),
							spsiteInfo.SiteId.ToString()
						});
						num3 = 0;
						if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
						{
							ULS.SendTraceTag(19796553U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: System asks for stop on content database {1} Id: {2} Sites Processed: {3}", new object[]
							{
								this.JobName,
								db.Name,
								db.Id.ToString(),
								num4
							});
							return;
						}
					}
				}
				db.SetDatabaseInformation(this.DBInfoSiteIdToStartKey, null);
				SPSiteQuerySitesJobDefinition.SetDBInfoLastProcessedTimeValue(db, this.DBInfoLastProcessedTimeKey);
				ULS.SendTraceTag(19796554U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} Execute: Finished on content database {1} Id: {2} Sites Processed: {3}", new object[]
				{
					this.JobName,
					db.Name,
					db.Id.ToString(),
					num4
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19796555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0} Execute: Exception: {1}", new object[]
				{
					this.JobName,
					ex.ToString()
				});
			}
			finally
			{
				if (this.UseHighAvailabilityLock)
				{
					db.ReleaseUnsafeHighActivityLock(text, "HighActivityLock");
				}
			}
		}

		// Token: 0x060054D9 RID: 21721 RVA: 0x0028FB80 File Offset: 0x0028DD80
		internal static long GetDBInfoLastProcessedTime(SPContentDatabase db, string strDBInfoLastProcessedTimeField)
		{
			long num = 0L;
			if (SPKillSwitch.IsActivated(new Guid("6EFF7173-39A8-46F8-8D15-A1BD3DDAA03B"), "10/19/2017", "SNAP_DBInfoLastProcessedV2"))
			{
				string databaseInformation = db.GetDatabaseInformation(strDBInfoLastProcessedTimeField);
				long.TryParse(databaseInformation, out num);
			}
			else
			{
				string databaseInformation2 = db.GetDatabaseInformation(strDBInfoLastProcessedTimeField);
				if (databaseInformation2 != null)
				{
					char[] array = new char[] { ',' };
					string[] array2 = databaseInformation2.Split(array);
					long.TryParse(array2[0], out num);
				}
			}
			return num;
		}

		// Token: 0x060054DA RID: 21722 RVA: 0x0028FBF0 File Offset: 0x0028DDF0
		internal static void SetDBInfoLastProcessedTimeValue(SPContentDatabase db, string strDBInfoLastProcessedTimeField)
		{
			string text;
			if (SPKillSwitch.IsActivated(new Guid("6EFF7173-39A8-46F8-8D15-A1BD3DDAA03B"), "10/19/2017", "SNAP_DBInfoLastProcessedV2"))
			{
				text = DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				text = string.Format("{0},{1},{2},{3}", new object[]
				{
					DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture),
					DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
					Environment.MachineName,
					ULS.CorrelationGetVisibleID().ToString()
				});
			}
			db.SetDatabaseInformation(strDBInfoLastProcessedTimeField, text);
		}

		// Token: 0x060054DB RID: 21723
		public abstract bool ProcessSite(SPContentDatabase db, Guid siteId, SPJobState jobState);

		// Token: 0x060054DC RID: 21724 RVA: 0x0028FCA4 File Offset: 0x0028DEA4
		public virtual void ModifySiteQuery(SPSiteQuery query)
		{
		}

		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x060054DD RID: 21725
		public abstract string JobName { get; }

		// Token: 0x060054DE RID: 21726 RVA: 0x0028FCA6 File Offset: 0x0028DEA6
		public virtual bool FlightEnabled(SPContentDatabase db)
		{
			return true;
		}

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x060054DF RID: 21727 RVA: 0x0028FCA9 File Offset: 0x0028DEA9
		public virtual bool UseHighAvailabilityLock
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x060054E0 RID: 21728 RVA: 0x0028FCAC File Offset: 0x0028DEAC
		public virtual int RefreshInternalInDays
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x060054E1 RID: 21729 RVA: 0x0028FCB0 File Offset: 0x0028DEB0
		public virtual int CheckpointThreshold
		{
			get
			{
				return 25;
			}
		}

		// Token: 0x0400341D RID: 13341
		private const string c_DBInfoSiteIdToStartPrefix = "SiteQueryJobDefinitionSiteIdToStart_";

		// Token: 0x0400341E RID: 13342
		private const string c_DBInfoLastProcessedTimePrefix = "SiteQueryJobDefinitionLastProcessedTime_";

		// Token: 0x0400341F RID: 13343
		private const int c_refreshInternalInDays = 30;

		// Token: 0x04003420 RID: 13344
		private const int c_checkpointThreshold = 25;

		// Token: 0x04003421 RID: 13345
		private const string c_refreshInternalFarmPropertyPrefix = "SiteQueryJobDefinitionRefreshInternal_";
	}
}
