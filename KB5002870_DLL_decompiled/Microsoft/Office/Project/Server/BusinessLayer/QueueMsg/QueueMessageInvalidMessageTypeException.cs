using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QueueMessageInvalidMessageTypeException : Exception
{
	private int _messageId;

	private int _messageType;

	internal int MessageId => _messageId;

	internal int MessageType => _messageType;

	internal QueueMessageInvalidMessageTypeException(string message, int messageId, short messageType)
		: base(message)
	{
		_messageId = messageId;
		_messageType = messageType;
	}
}
