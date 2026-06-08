using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class ResourcePlanEventReceiver : IResourcePlanEventReceiverRemote
{
	public virtual void OnResourcePlanPublishing(PSContextInfo contextInfo, ResourcePlanPublishingEventArgs e)
	{
	}

	public virtual ResourcePlanPublishingEventArgs OnResourcePlanPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourcePlanPublishingEventArgs e)
	{
		return e;
	}

	public virtual void OnResourcePlanPublished(PSContextInfo contextInfo, ResourcePlanPublishedEventArgs e)
	{
	}

	public virtual void OnResourcePlanPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourcePlanPublishedEventArgs e)
	{
	}
}
