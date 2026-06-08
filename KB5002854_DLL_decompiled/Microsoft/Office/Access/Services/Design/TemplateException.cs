using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.Design;

[Serializable]
internal class TemplateException : AccessServerMessageIdException
{
	public override bool CanReturnMessageToClient => true;

	internal TemplateException()
	{
	}

	internal TemplateException(AccessServerMessageId messageId)
		: base(messageId)
	{
	}

	internal TemplateException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	protected TemplateException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
