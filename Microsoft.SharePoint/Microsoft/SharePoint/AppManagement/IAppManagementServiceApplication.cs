using System;
using System.ServiceModel;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003899 RID: 14489
	[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
	internal interface IAppManagementServiceApplication
	{
		// Token: 0x060218B0 RID: 137392
		[FaultContract(typeof(AppManagementServiceFault))]
		[OperationContract]
		AppMngMapEntryData[] GetAppManagementDatabaseMap();
	}
}
