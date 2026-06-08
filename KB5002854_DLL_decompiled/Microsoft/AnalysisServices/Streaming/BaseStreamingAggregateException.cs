using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Streaming;

[Serializable]
public abstract class BaseStreamingAggregateException : AggregateException, ISerializable
{
	protected abstract int StreamingHResultCode { get; }

	internal BaseStreamingAggregateException()
	{
		InitializeHResult();
	}

	internal BaseStreamingAggregateException(string message)
		: base(message)
	{
		InitializeHResult();
	}

	internal BaseStreamingAggregateException(string message, Exception innerException)
		: base(message, innerException)
	{
		InitializeHResult();
	}

	internal BaseStreamingAggregateException(IEnumerable<Exception> innerExceptions)
		: base(innerExceptions)
	{
		InitializeHResult();
	}

	internal BaseStreamingAggregateException(params Exception[] innerExceptions)
		: base(innerExceptions)
	{
		InitializeHResult();
	}

	internal BaseStreamingAggregateException(string message, IEnumerable<Exception> innerExceptions)
		: base(message, innerExceptions)
	{
		InitializeHResult();
	}

	internal BaseStreamingAggregateException(string message, params Exception[] innerExceptions)
		: base(message, innerExceptions)
	{
		InitializeHResult();
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	internal BaseStreamingAggregateException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		InitializeHResult();
	}

	private void InitializeHResult()
	{
		base.HResult = BaseStreamingException.GetHResultFromCode(StreamingHResultCode);
	}
}
