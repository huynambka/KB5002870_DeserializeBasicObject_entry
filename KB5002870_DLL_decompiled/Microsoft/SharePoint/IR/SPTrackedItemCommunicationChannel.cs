using Microsoft.SharePoint.Administration.CrossFarm;

namespace Microsoft.SharePoint.IR;

internal class SPTrackedItemCommunicationChannel
{
	internal virtual string SendMessage(string userObjectId, byte[] messagePayload, UserObjectTypeEnum userObjectType = UserObjectTypeEnum.LoginName)
	{
		return SPCrossFarmMessenger.SendCrossFarmMessage(userObjectId, TrackedItemMessageHandler.MessageType, messagePayload, null, null, userObjectType);
	}
}
