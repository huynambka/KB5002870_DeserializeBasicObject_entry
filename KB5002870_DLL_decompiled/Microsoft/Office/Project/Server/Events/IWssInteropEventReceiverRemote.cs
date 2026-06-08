using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IWssInteropEventReceiverRemote
{
	[OperationContract]
	WssWorkspaceCreatingEventArgs OnWssWorkspaceCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceCreatingEventArgs e);

	[OperationContract]
	void OnWssWorkspaceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceCreatedEventArgs e);
}
