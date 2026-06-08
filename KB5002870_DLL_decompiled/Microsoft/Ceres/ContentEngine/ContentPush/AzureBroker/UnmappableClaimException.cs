using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

public class UnmappableClaimException : EvaluationException
{
	public UnmappableClaimException()
	{
		((EvaluationException)this).IsTransient = false;
	}

	public UnmappableClaimException(Exception e)
		: base(e)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public UnmappableClaimException(string message)
		: base(message)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public UnmappableClaimException(string message, Exception e)
		: base(message, e)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public UnmappableClaimException(SerializationInfo e, StreamingContext context)
		: base(e, context)
	{
		((EvaluationException)this).IsTransient = false;
	}
}
