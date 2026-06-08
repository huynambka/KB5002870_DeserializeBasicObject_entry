using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment;

internal class SharedWithEventSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		if (SPKillSwitch.IsActivated(new Guid("{6DAF3E53-9451-4B5B-A300-241A3972B5EA}"), "3/26/2018", "SharedWithContentImport"))
		{
			return null;
		}
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (HandleDelete(obj as DeploymentObject))
		{
			return null;
		}
		DeploymentSharedWithEvent deploymentSharedWithEvent = new DeploymentSharedWithEvent();
		deploymentSharedWithEvent.SharedByPrincipalId = info.GetInt32("SharedById");
		if (base.InfoHelper.Contains("SharingInitiatorId"))
		{
			deploymentSharedWithEvent.SharingInitiatorPrincipalId = info.GetInt32("SharingInitiatorId");
		}
		else
		{
			deploymentSharedWithEvent.SharingInitiatorPrincipalId = deploymentSharedWithEvent.SharedByPrincipalId;
		}
		if (base.InfoHelper.Contains("SharedTime"))
		{
			deploymentSharedWithEvent.SharedTime = info.GetDateTime("SharedTime");
		}
		else
		{
			deploymentSharedWithEvent.SharedTime = null;
		}
		if (base.InfoHelper.Contains("SharedWithMembers"))
		{
			List<DeploymentSharedWithMember> list = new List<DeploymentSharedWithMember>();
			ArrayList arrayList = (ArrayList)info.GetValue("SharedWithMembers", typeof(ArrayList));
			foreach (object item2 in arrayList)
			{
				SerializationInfo info2 = (SerializationInfo)item2;
				SharedWithMemberSerializer sharedWithMemberSerializer = new SharedWithMemberSerializer();
				DeploymentSharedWithMember item = (DeploymentSharedWithMember)sharedWithMemberSerializer.SetObjectData(null, info2, context, selector);
				list.Add(item);
			}
			deploymentSharedWithEvent.SharedWithMembers = list.ToArray();
		}
		return deploymentSharedWithEvent;
	}
}
