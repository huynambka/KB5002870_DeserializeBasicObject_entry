using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Streaming;

[Serializable]
public sealed class ExceededRetriesException : BaseStreamingAggregateException, ISerializable
{
	protected override int StreamingHResultCode => 2;

	internal ExceededRetriesException()
	{
	}

	internal ExceededRetriesException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal ExceededRetriesException(params Exception[] innerExceptions)
		: base(innerExceptions)
	{
	}

	internal ExceededRetriesException(string message)
		: base(message)
	{
	}

	internal ExceededRetriesException(IEnumerable<Exception> innerExceptions)
		: base(innerExceptions)
	{
	}

	internal ExceededRetriesException(string message, params Exception[] innerExceptions)
		: base(message, innerExceptions)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	private ExceededRetriesException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
