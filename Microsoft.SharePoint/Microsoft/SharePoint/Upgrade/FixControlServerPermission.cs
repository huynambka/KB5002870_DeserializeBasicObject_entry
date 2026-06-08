using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E3 RID: 12771
	[TargetSchemaVersion("16.0.26.4")]
	internal class FixControlServerPermission : SPFarmAction
	{
		// Token: 0x17009D5D RID: 40285
		// (get) Token: 0x0601E768 RID: 124776 RVA: 0x00A7D780 File Offset: 0x00A7B980
		public override string Description
		{
			get
			{
				return "Remove high SQL permission of timer service account";
			}
		}

		// Token: 0x0601E769 RID: 124777 RVA: 0x00A7D788 File Offset: 0x00A7B988
		public override void Upgrade()
		{
			SPServerCollection spserverCollection = new SPServerCollection(base.Farm);
			HashSet<SPDatabaseServiceInstance> hashSet = new HashSet<SPDatabaseServiceInstance>();
			foreach (SPServer spserver in spserverCollection)
			{
				foreach (SPDatabaseServiceInstance spdatabaseServiceInstance in new SPDatabaseServiceInstanceCollection(spserver))
				{
					hashSet.Add(spdatabaseServiceInstance);
				}
			}
			foreach (SPDatabaseServiceInstance spdatabaseServiceInstance2 in hashSet)
			{
				spdatabaseServiceInstance2.FixPermission();
				foreach (SPDatabase spdatabase in spdatabaseServiceInstance2.Databases)
				{
					spdatabase.GrantOwnerAccessToDatabaseAccount();
				}
			}
		}
	}
}
