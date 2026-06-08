using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
internal class SqlBatchClosedException : Exception
{
	private const string BatchClosedExceptionMessage = "This SQL batch has already been processed. No additional requests may be made against this SqlBatchRequest object.";

	public SqlBatchClosedException()
		: base("This SQL batch has already been processed. No additional requests may be made against this SqlBatchRequest object.")
	{
	}

	public SqlBatchClosedException(string message)
		: base(message)
	{
	}

	public SqlBatchClosedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SqlBatchClosedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
