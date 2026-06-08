using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
internal class SqlApplicationLockFailureException : Exception
{
	public SqlApplicationLockFailureException(string message)
		: base(message)
	{
	}

	public SqlApplicationLockFailureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SqlApplicationLockFailureException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
