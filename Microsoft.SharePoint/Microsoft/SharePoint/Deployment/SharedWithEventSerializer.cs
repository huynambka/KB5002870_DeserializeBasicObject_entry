using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017F8 RID: 6136
	internal class SharedWithEventSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FD80 RID: 64896 RVA: 0x0063C7FC File Offset: 0x0063A9FC
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			if (SPKillSwitch.IsActivated(new Guid("{6DAF3E53-9451-4B5B-A300-241A3972B5EA}"), "3/26/2018", "SharedWithContentImport"))
			{
				return null;
			}
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			if (base.HandleDelete(obj as DeploymentObject))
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
				deploymentSharedWithEvent.SharedTime = new DateTime?(info.GetDateTime("SharedTime"));
			}
			else
			{
				deploymentSharedWithEvent.SharedTime = null;
			}
			if (base.InfoHelper.Contains("SharedWithMembers"))
			{
				List<DeploymentSharedWithMember> list = new List<DeploymentSharedWithMember>();
				ArrayList arrayList = (ArrayList)info.GetValue("SharedWithMembers", typeof(ArrayList));
				foreach (object obj2 in arrayList)
				{
					SerializationInfo serializationInfo = (SerializationInfo)obj2;
					SharedWithMemberSerializer sharedWithMemberSerializer = new SharedWithMemberSerializer();
					DeploymentSharedWithMember deploymentSharedWithMember = (DeploymentSharedWithMember)sharedWithMemberSerializer.SetObjectData(null, serializationInfo, context, selector);
					list.Add(deploymentSharedWithMember);
				}
				deploymentSharedWithEvent.SharedWithMembers = list.ToArray();
			}
			return deploymentSharedWithEvent;
		}
	}
}
