using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

public class DirectoryTemporarilyUnavailableException : EvaluationException
{
	public DirectoryTemporarilyUnavailableException()
	{
		((EvaluationException)this).IsTransient = true;
	}

	public DirectoryTemporarilyUnavailableException(Exception e)
		: base(e)
	{
		((EvaluationException)this).IsTransient = true;
	}

	public DirectoryTemporarilyUnavailableException(string message)
		: base(message)
	{
		((EvaluationException)this).IsTransient = true;
	}

	public DirectoryTemporarilyUnavailableException(string message, Exception e)
		: base(message, e)
	{
		((EvaluationException)this).IsTransient = true;
	}

	public DirectoryTemporarilyUnavailableException(SerializationInfo e, StreamingContext context)
		: base(e, context)
	{
		((EvaluationException)this).IsTransient = true;
	}
}
