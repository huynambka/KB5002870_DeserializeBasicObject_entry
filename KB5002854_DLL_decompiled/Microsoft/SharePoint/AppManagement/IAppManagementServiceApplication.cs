using System.ServiceModel;

namespace Microsoft.SharePoint.AppManagement;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
internal interface IAppManagementServiceApplication
{
	[FaultContract(typeof(AppManagementServiceFault))]
	[OperationContract]
	AppMngMapEntryData[] GetAppManagementDatabaseMap();
}
