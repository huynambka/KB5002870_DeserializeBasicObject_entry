using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class AccessException : AccessServerMessageIdException
{
	public override bool CanReturnMessageToClient => true;

	internal AccessException(AccessServerMessageId exceptionMessageId)
		: base(exceptionMessageId)
	{
	}

	internal AccessException(AccessServerMessageId exceptionMessageId, IList<string> args)
		: base(exceptionMessageId, args?.ToArray())
	{
	}

	internal AccessException(AccessServerMessageId exceptionMessageId, params string[] args)
		: base(exceptionMessageId, ((IEnumerable<object>)args).ToArray())
	{
	}

	internal AccessException()
		: base(AccessServerMessageId.AccessSqlException_GenericError)
	{
	}

	public AccessException(string s, Exception e)
		: base(s, e)
	{
	}

	protected AccessException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
