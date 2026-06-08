using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.4")]
internal class FixControlServerPermission : SPFarmAction
{
	public override string Description => "Remove high SQL permission of timer service account";

	public override void Upgrade()
	{
		SPServerCollection sPServerCollection = new SPServerCollection(base.Farm);
		HashSet<SPDatabaseServiceInstance> hashSet = new HashSet<SPDatabaseServiceInstance>();
		foreach (SPServer item in sPServerCollection)
		{
			foreach (SPDatabaseServiceInstance item2 in new SPDatabaseServiceInstanceCollection(item))
			{
				hashSet.Add(item2);
			}
		}
		foreach (SPDatabaseServiceInstance item3 in hashSet)
		{
			item3.FixPermission();
			foreach (SPDatabase database in item3.Databases)
			{
				database.GrantOwnerAccessToDatabaseAccount();
			}
		}
	}
}
