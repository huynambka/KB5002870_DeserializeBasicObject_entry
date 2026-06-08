using System;

namespace Microsoft.Office.Access.SharedClient;

public class ClientMessage
{
	[IntrinsicProperty]
	[PreserveCase]
	public ClientMessageID MessageID { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public object[] Context { get; set; }

	public ClientMessage()
	{
	}

	public ClientMessage(ClientMessageID messageID, params object[] context)
	{
		MessageID = messageID;
		Context = context;
	}
}
