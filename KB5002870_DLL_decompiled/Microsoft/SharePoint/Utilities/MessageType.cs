namespace Microsoft.SharePoint.Utilities;

internal class MessageType
{
	internal SandboxMessageType type;

	internal bool isStart;

	internal bool isCallFailed;

	internal MessageType(SandboxMessageType aType, bool aIsStart, bool aIsCallFailed)
	{
		type = aType;
		isStart = aIsStart;
		isCallFailed = aIsCallFailed;
	}
}
