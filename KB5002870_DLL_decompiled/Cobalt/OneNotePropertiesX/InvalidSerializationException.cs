using System;

namespace Cobalt.OneNotePropertiesX;

[Serializable]
public class InvalidSerializationException : Exception
{
	public InvalidSerializationException()
	{
	}

	public InvalidSerializationException(string message)
		: base(message)
	{
	}

	public InvalidSerializationException(string message, Exception e)
		: base(message, e)
	{
	}
}
