using System.Runtime.Serialization;

namespace Microsoft.SharePoint.AppManagement;

[DataContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
internal class AppManagementServiceFault
{
	[DataMember]
	public string Message { get; set; }

	public AppManagementServiceFault(AppManagementServiceException appManagementServiceException)
	{
		Message = appManagementServiceException.Message;
	}

	public AppManagementServiceException GetAppManagementServiceException()
	{
		return new AppManagementServiceException(Message);
	}
}
