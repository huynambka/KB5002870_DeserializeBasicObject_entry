using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment;

internal class SharedWithMemberSerializer : DeploymentSerializationSurrogate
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
		SerializationInfoHelper infoHelper = new SerializationInfoHelper(info);
		DeploymentSharedWithMember deploymentSharedWithMember = new DeploymentSharedWithMember();
		deploymentSharedWithMember.SharedWithPrincipal = base.ImportObjectManager.GetUser(infoHelper, base.ImportObjectManager.CurrentWeb, "SharedWithId");
		return deploymentSharedWithMember;
	}
}
