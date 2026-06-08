using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IResourcePlanEventReceiverRemote
{
	[OperationContract]
	ResourcePlanPublishingEventArgs OnResourcePlanPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourcePlanPublishingEventArgs e);

	[OperationContract]
	void OnResourcePlanPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourcePlanPublishedEventArgs e);
}
