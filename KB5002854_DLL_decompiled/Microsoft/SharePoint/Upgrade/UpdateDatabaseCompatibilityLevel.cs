using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.0")]
internal sealed class UpdateDatabaseCompatibilityLevel : SPFarmAction
{
	private static readonly ReadOnlyCollection<string> DatabaseTypes = new ReadOnlyCollection<string>(new List<string> { "Microsoft.PerformancePoint.Scorecards.BIMonitoringServiceDatabase", "Microsoft.Office.Server.Administration.SynchronizationDatabase" });

	public override string Description => "Update compatibility level of databases in the farm to 130.";

	public override void Upgrade()
	{
		SPFarm farm = base.Farm;
		if (farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		SPServerCollection sPServerCollection = new SPServerCollection(farm);
		foreach (SPServer item in sPServerCollection)
		{
			SPDatabaseServiceInstanceCollection sPDatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(item);
			foreach (SPDatabaseServiceInstance item2 in sPDatabaseServiceInstanceCollection)
			{
				foreach (SPDatabase database in item2.Databases)
				{
					if (DatabaseTypes.Contains(database.GetType().FullName))
					{
						SPDatabaseSequence.fixDBCompatLevel(database.SqlSession, base.Log);
					}
				}
			}
		}
	}
}
