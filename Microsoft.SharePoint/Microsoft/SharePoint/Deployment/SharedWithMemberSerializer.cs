using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017F7 RID: 6135
	internal class SharedWithMemberSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FD7E RID: 64894 RVA: 0x0063C774 File Offset: 0x0063A974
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
			SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(info);
			return new DeploymentSharedWithMember
			{
				SharedWithPrincipal = base.ImportObjectManager.GetUser(serializationInfoHelper, base.ImportObjectManager.CurrentWeb, "SharedWithId")
			};
		}
	}
}
