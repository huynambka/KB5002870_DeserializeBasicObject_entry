using System;
using Microsoft.SharePoint.Administration.CrossFarm;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BF8 RID: 7160
	internal class SPTrackedItemCommunicationChannel
	{
		// Token: 0x06011CAD RID: 72877 RVA: 0x006E1A2B File Offset: 0x006DFC2B
		internal virtual string SendMessage(string userObjectId, byte[] messagePayload, UserObjectTypeEnum userObjectType = UserObjectTypeEnum.LoginName)
		{
			return SPCrossFarmMessenger.SendCrossFarmMessage(userObjectId, TrackedItemMessageHandler.MessageType, messagePayload, null, null, userObjectType);
		}
	}
}
