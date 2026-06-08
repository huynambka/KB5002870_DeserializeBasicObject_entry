using System;

namespace Microsoft.Office.Access.Services;

[Serializable]
public sealed class InvalidEmailRecipientException : Exception
{
	public InvalidEmailRecipientException(Exception inner)
		: base(inner.Message, inner)
	{
	}
}
