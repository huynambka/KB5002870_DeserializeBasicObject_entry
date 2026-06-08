using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007AC RID: 1964
	public interface ISPDatabaseServiceInstanceProvider
	{
		// Token: 0x06004D3F RID: 19775
		SPDatabaseServiceInstancePair GetServiceInstances(string databaseName, SPDatabaseServiceInstance databaseServiceInstance, SPDatabaseServiceInstance databaseFailoverServiceInstance);
	}
}
