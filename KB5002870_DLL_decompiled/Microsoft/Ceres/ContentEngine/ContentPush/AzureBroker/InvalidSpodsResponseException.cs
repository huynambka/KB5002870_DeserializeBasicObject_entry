using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

public class InvalidSpodsResponseException : EvaluationException
{
	public InvalidSpodsResponseException()
	{
		((EvaluationException)this).IsTransient = false;
	}

	public InvalidSpodsResponseException(Exception e)
		: base(e)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public InvalidSpodsResponseException(string message)
		: base(message)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public InvalidSpodsResponseException(string message, Exception e)
		: base(message, e)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public InvalidSpodsResponseException(SerializationInfo e, StreamingContext context)
		: base(e, context)
	{
		((EvaluationException)this).IsTransient = false;
	}
}
