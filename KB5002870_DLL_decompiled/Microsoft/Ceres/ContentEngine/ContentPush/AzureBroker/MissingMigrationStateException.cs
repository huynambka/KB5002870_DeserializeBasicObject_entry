using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

public class MissingMigrationStateException : EvaluationException
{
	public MissingMigrationStateException()
	{
		((EvaluationException)this).IsTransient = true;
	}

	public MissingMigrationStateException(Exception e)
		: base(e)
	{
		((EvaluationException)this).IsTransient = true;
	}

	public MissingMigrationStateException(string message)
		: base(message)
	{
		((EvaluationException)this).IsTransient = true;
	}

	public MissingMigrationStateException(string message, Exception e)
		: base(message, e)
	{
		((EvaluationException)this).IsTransient = true;
	}

	public MissingMigrationStateException(SerializationInfo e, StreamingContext context)
		: base(e, context)
	{
		((EvaluationException)this).IsTransient = true;
	}
}
