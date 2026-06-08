using System.CodeDom.Compiler;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/", ConfigurationName = "Microsoft.SharePoint.RemoteApp.IRemoteEventService")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public interface IRemoteEventService
{
	[OperationContract(Action = "http://schemas.microsoft.com/sharepoint/remoteapp/IRemoteEventService/ProcessEvent", ReplyAction = "http://schemas.microsoft.com/sharepoint/remoteapp/IRemoteEventService/ProcessEventResponse")]
	SPRemoteEventResult ProcessEvent(SPRemoteEventProperties properties);

	[OperationContract(IsOneWay = true, Action = "http://schemas.microsoft.com/sharepoint/remoteapp/IRemoteEventService/ProcessOneWayEvent")]
	void ProcessOneWayEvent(SPRemoteEventProperties properties);
}
