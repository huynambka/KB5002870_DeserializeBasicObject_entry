using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031DF RID: 12767
	[TargetSchemaVersion("16.0.26.0")]
	internal sealed class UpdateDatabaseCompatibilityLevel : SPFarmAction
	{
		// Token: 0x17009D59 RID: 40281
		// (get) Token: 0x0601E75B RID: 124763 RVA: 0x00A7D540 File Offset: 0x00A7B740
		public override string Description
		{
			get
			{
				return "Update compatibility level of databases in the farm to 130.";
			}
		}

		// Token: 0x0601E75C RID: 124764 RVA: 0x00A7D548 File Offset: 0x00A7B748
		public override void Upgrade()
		{
			SPFarm farm = base.Farm;
			if (farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			SPServerCollection spserverCollection = new SPServerCollection(farm);
			foreach (SPServer spserver in spserverCollection)
			{
				SPDatabaseServiceInstanceCollection spdatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(spserver);
				foreach (SPDatabaseServiceInstance spdatabaseServiceInstance in spdatabaseServiceInstanceCollection)
				{
					foreach (SPDatabase spdatabase in spdatabaseServiceInstance.Databases)
					{
						if (UpdateDatabaseCompatibilityLevel.DatabaseTypes.Contains(spdatabase.GetType().FullName))
						{
							SPDatabaseSequence.fixDBCompatLevel(spdatabase.SqlSession, base.Log);
						}
					}
				}
			}
		}

		// Token: 0x04019315 RID: 103189
		private static readonly ReadOnlyCollection<string> DatabaseTypes = new ReadOnlyCollection<string>(new List<string> { "Microsoft.PerformancePoint.Scorecards.BIMonitoringServiceDatabase", "Microsoft.Office.Server.Administration.SynchronizationDatabase" });
	}
}
