using System;
using System.Runtime.Serialization;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

[Serializable]
public sealed class InternalCacheDatabaseException : RuntimeException
{
	public InternalCacheDatabaseException()
	{
	}

	public InternalCacheDatabaseException(string message)
		: base(message)
	{
	}

	public InternalCacheDatabaseException(string message, Exception inner)
		: base(message, inner)
	{
	}

	private InternalCacheDatabaseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
