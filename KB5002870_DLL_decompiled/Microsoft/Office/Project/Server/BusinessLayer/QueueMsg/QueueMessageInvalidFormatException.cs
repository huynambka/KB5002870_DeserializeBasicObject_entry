using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QueueMessageInvalidFormatException : Exception
{
	internal QueueMessageInvalidFormatException(string message)
		: base(message)
	{
	}
}
