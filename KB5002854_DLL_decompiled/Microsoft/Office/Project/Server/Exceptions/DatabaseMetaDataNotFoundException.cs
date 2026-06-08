using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
public class DatabaseMetaDataNotFoundException : Exception
{
	public DatabaseMetaDataNotFoundException()
	{
	}

	public DatabaseMetaDataNotFoundException(string message)
		: base(message)
	{
	}

	public DatabaseMetaDataNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DatabaseMetaDataNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
