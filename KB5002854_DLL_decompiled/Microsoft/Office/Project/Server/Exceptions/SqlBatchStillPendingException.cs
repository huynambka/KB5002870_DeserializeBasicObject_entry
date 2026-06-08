using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
internal class SqlBatchStillPendingException : Exception
{
	private const string BatchClosedExceptionMessage = "This SQL batch has not been processed stored datasets are not currently available.";

	public SqlBatchStillPendingException()
		: base("This SQL batch has not been processed stored datasets are not currently available.")
	{
	}

	public SqlBatchStillPendingException(string message)
		: base(message)
	{
	}

	public SqlBatchStillPendingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SqlBatchStillPendingException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
