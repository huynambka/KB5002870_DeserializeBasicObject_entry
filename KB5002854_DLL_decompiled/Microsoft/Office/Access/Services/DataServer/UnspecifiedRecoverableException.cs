using System;

namespace Microsoft.Office.Access.Services.DataServer;

[Serializable]
internal sealed class UnspecifiedRecoverableException : AccessServerMessageIdException
{
	internal UnspecifiedRecoverableException()
	{
	}

	internal UnspecifiedRecoverableException(string message)
		: base(message)
	{
	}

	internal UnspecifiedRecoverableException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal UnspecifiedRecoverableException(Exception innerException)
		: base("A recoverable error has occurred.", innerException)
	{
	}

	public override object Clone()
	{
		return new UnspecifiedRecoverableException(Message, base.InnerException);
	}
}
