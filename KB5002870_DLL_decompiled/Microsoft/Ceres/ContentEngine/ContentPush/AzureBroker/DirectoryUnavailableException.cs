using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

public class DirectoryUnavailableException : EvaluationException
{
	public DirectoryUnavailableException()
	{
		((EvaluationException)this).IsTransient = false;
	}

	public DirectoryUnavailableException(Exception e)
		: base(e)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public DirectoryUnavailableException(string message)
		: base(message)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public DirectoryUnavailableException(string message, Exception e)
		: base(message, e)
	{
		((EvaluationException)this).IsTransient = false;
	}

	public DirectoryUnavailableException(SerializationInfo e, StreamingContext context)
		: base(e, context)
	{
		((EvaluationException)this).IsTransient = false;
	}
}
