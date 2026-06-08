using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.TranslationServices;

public class ItemLimitExceededException : Exception, ISerializable
{
	public ItemLimitExceededException()
	{
	}

	public ItemLimitExceededException(string message)
		: base(message)
	{
	}

	public ItemLimitExceededException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ItemLimitExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
