using System;
using System.CodeDom.Compiler;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001391 RID: 5009
	[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/", ConfigurationName = "Microsoft.SharePoint.RemoteApp.IRemoteEventService")]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public interface IRemoteEventService
	{
		// Token: 0x0600C8E4 RID: 51428
		[OperationContract(Action = "http://schemas.microsoft.com/sharepoint/remoteapp/IRemoteEventService/ProcessEvent", ReplyAction = "http://schemas.microsoft.com/sharepoint/remoteapp/IRemoteEventService/ProcessEventResponse")]
		SPRemoteEventResult ProcessEvent(SPRemoteEventProperties properties);

		// Token: 0x0600C8E5 RID: 51429
		[OperationContract(IsOneWay = true, Action = "http://schemas.microsoft.com/sharepoint/remoteapp/IRemoteEventService/ProcessOneWayEvent")]
		void ProcessOneWayEvent(SPRemoteEventProperties properties);
	}
}
