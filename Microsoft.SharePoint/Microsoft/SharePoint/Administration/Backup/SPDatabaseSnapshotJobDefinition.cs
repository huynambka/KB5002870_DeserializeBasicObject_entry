using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC0 RID: 3264
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPDatabaseSnapshotJobDefinition : SPJobDefinition
	{
		// Token: 0x06008C60 RID: 35936 RVA: 0x003DA490 File Offset: 0x003D8690
		public SPDatabaseSnapshotJobDefinition()
		{
		}

		// Token: 0x06008C61 RID: 35937 RVA: 0x003DA498 File Offset: 0x003D8698
		internal SPDatabaseSnapshotJobDefinition(SPService service)
			: base("job-snapshot-management", service, null, SPJobLockType.Job)
		{
		}

		// Token: 0x17002A19 RID: 10777
		// (get) Token: 0x06008C62 RID: 35938 RVA: 0x003DA4A8 File Offset: 0x003D86A8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SnapshotManagementTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x06008C63 RID: 35939 RVA: 0x003DA4BC File Offset: 0x003D86BC
		internal static void EnsureJobDefinition(SPTimerService timerService)
		{
			if (timerService.JobDefinitions.GetValue(typeof(SPDatabaseSnapshotJobDefinition), "job-snapshot-management") == null)
			{
				SPDatabaseSnapshotJobDefinition spdatabaseSnapshotJobDefinition = new SPDatabaseSnapshotJobDefinition(timerService);
				SPSchedule spschedule = SPSchedule.FromString("hourly between 0 and 59");
				spdatabaseSnapshotJobDefinition.Schedule = spschedule;
				spdatabaseSnapshotJobDefinition.Update(true);
			}
		}

		// Token: 0x06008C64 RID: 35940 RVA: 0x003DA50C File Offset: 0x003D870C
		public override void Execute(Guid targetInstanceId)
		{
			bool flag = true;
			foreach (SPServer spserver in SPFarm.Local.Servers)
			{
				foreach (SPServiceInstance spserviceInstance in spserver.ServiceInstances)
				{
					SPDatabaseServiceInstance spdatabaseServiceInstance = spserviceInstance as SPDatabaseServiceInstance;
					if (!(spdatabaseServiceInstance == null))
					{
						foreach (SPDatabase spdatabase in spdatabaseServiceInstance.Databases)
						{
							if (spdatabase.Snapshots.EnabledManagement)
							{
								ULS.SendTraceTag(947351400U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Snapshot management tool running for database {0}.", new object[] { spdatabase.Name }) });
								flag = false;
								spdatabase.Snapshots.RefreshSnapshots();
								ULS.SendTraceTag(947351401U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Snapshot management tool deleting databases older than {0} hours.", new object[] { spdatabase.Snapshots.MaximumRetention }) });
								for (int i = 0; i < spdatabase.Snapshots.Count; i++)
								{
									SPDatabaseSnapshot spdatabaseSnapshot = spdatabase.Snapshots[i];
									if (!string.IsNullOrEmpty(spdatabase.UpgradeSnapshotName) && string.Equals(spdatabaseSnapshot.Name, spdatabase.UpgradeSnapshotName, StringComparison.OrdinalIgnoreCase))
									{
										ULS.SendTraceTag(1442446U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping deleting snapshot {0} because it is an upgrade snapshot for {1}", new object[] { spdatabaseSnapshot.Name, spdatabase.Name });
									}
									else if (spdatabase.Snapshots.MaximumRetention > 0 && spdatabaseSnapshot.Age > (int)spdatabase.Snapshots.MaximumRetention)
									{
										try
										{
											spdatabaseSnapshot.Delete(false);
										}
										catch (SqlException ex)
										{
											ULS.SendTraceTag(1647408739U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "An error occured while deleting database snapshot with error message %s.", new object[] { ex.Message });
										}
									}
								}
								spdatabase.Snapshots.RefreshSnapshots();
								if (spdatabase.Snapshots.CreationInterval > 0 && (spdatabase.Snapshots.Count == 0 || spdatabase.Snapshots[spdatabase.Snapshots.Count - 1].Age >= (int)spdatabase.Snapshots.CreationInterval))
								{
									spdatabase.Snapshots.CreateSnapshot();
								}
								int num = 0;
								if (spdatabase.Snapshots.SnapshotLimit > 0)
								{
									num = spdatabase.Snapshots.Count - (int)spdatabase.Snapshots.SnapshotLimit;
								}
								if (num > 0)
								{
									ULS.SendTraceTag(947351402U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Snapshot management tool deleting {0} snapshots.", new object[] { num }) });
								}
								for (int j = 0; j < num; j++)
								{
									try
									{
										spdatabase.Snapshots[j].Delete(true);
									}
									catch (SqlException ex2)
									{
										ULS.SendTraceTag(1684616246U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "An error occured while deleting database snapshot with error message %s.", new object[] { ex2.Message });
									}
								}
							}
						}
					}
				}
			}
			if (flag)
			{
				this.Delete();
			}
		}

		// Token: 0x04004E85 RID: 20101
		internal const string DefaultName = "job-snapshot-management";
	}
}
