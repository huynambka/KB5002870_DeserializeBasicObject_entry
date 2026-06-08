using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class VersioningException : AccessServerMessageIdException
{
	public override bool CanReturnMessageToClient => true;

	public VersioningException()
	{
	}

	public VersioningException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	protected VersioningException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
