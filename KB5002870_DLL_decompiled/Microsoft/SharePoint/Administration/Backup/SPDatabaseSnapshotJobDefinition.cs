using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Backup;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPDatabaseSnapshotJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-snapshot-management";

	public override string DisplayName => SPResource.GetString("SnapshotManagementTimerJobTitle");

	public SPDatabaseSnapshotJobDefinition()
	{
	}

	internal SPDatabaseSnapshotJobDefinition(SPService service)
		: base("job-snapshot-management", service, null, SPJobLockType.Job)
	{
	}

	internal static void EnsureJobDefinition(SPTimerService timerService)
	{
		if (timerService.JobDefinitions.GetValue(typeof(SPDatabaseSnapshotJobDefinition), "job-snapshot-management") == null)
		{
			SPDatabaseSnapshotJobDefinition sPDatabaseSnapshotJobDefinition = new SPDatabaseSnapshotJobDefinition(timerService);
			SPSchedule schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPDatabaseSnapshotJobDefinition.Schedule = schedule;
			sPDatabaseSnapshotJobDefinition.Update(ensure: true);
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		bool flag = true;
		foreach (SPServer server in SPFarm.Local.Servers)
		{
			foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
			{
				SPDatabaseServiceInstance sPDatabaseServiceInstance = serviceInstance as SPDatabaseServiceInstance;
				if (sPDatabaseServiceInstance == null)
				{
					continue;
				}
				foreach (SPDatabase database in sPDatabaseServiceInstance.Databases)
				{
					if (!database.Snapshots.EnabledManagement)
					{
						continue;
					}
					ULS.SendTraceTag(947351400u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Snapshot management tool running for database {0}.", new object[1] { database.Name }));
					flag = false;
					database.Snapshots.RefreshSnapshots();
					ULS.SendTraceTag(947351401u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Snapshot management tool deleting databases older than {0} hours.", new object[1] { database.Snapshots.MaximumRetention }));
					for (int i = 0; i < database.Snapshots.Count; i++)
					{
						SPDatabaseSnapshot sPDatabaseSnapshot = database.Snapshots[i];
						if (!string.IsNullOrEmpty(database.UpgradeSnapshotName) && string.Equals(sPDatabaseSnapshot.Name, database.UpgradeSnapshotName, StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(1442446u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping deleting snapshot {0} because it is an upgrade snapshot for {1}", sPDatabaseSnapshot.Name, database.Name);
						}
						else if (database.Snapshots.MaximumRetention > 0 && sPDatabaseSnapshot.Age > database.Snapshots.MaximumRetention)
						{
							try
							{
								sPDatabaseSnapshot.Delete(force: false);
							}
							catch (SqlException ex)
							{
								ULS.SendTraceTag(1647408739u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "An error occured while deleting database snapshot with error message %s.", ex.Message);
							}
						}
					}
					database.Snapshots.RefreshSnapshots();
					if (database.Snapshots.CreationInterval > 0 && (database.Snapshots.Count == 0 || database.Snapshots[database.Snapshots.Count - 1].Age >= database.Snapshots.CreationInterval))
					{
						database.Snapshots.CreateSnapshot();
					}
					int num = 0;
					if (database.Snapshots.SnapshotLimit > 0)
					{
						num = database.Snapshots.Count - database.Snapshots.SnapshotLimit;
					}
					if (num > 0)
					{
						ULS.SendTraceTag(947351402u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Snapshot management tool deleting {0} snapshots.", new object[1] { num }));
					}
					for (int j = 0; j < num; j++)
					{
						try
						{
							database.Snapshots[j].Delete(force: true);
						}
						catch (SqlException ex2)
						{
							ULS.SendTraceTag(1684616246u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "An error occured while deleting database snapshot with error message %s.", ex2.Message);
						}
					}
				}
			}
		}
		if (flag)
		{
			Delete();
		}
	}
}
