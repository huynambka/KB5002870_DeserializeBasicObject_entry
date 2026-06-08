using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

[Serializable]
public class ADImportNotSupportedException : NotSupportedException
{
	public ADImportNotSupportedException()
	{
	}

	public ADImportNotSupportedException(string message)
	{
	}

	public ADImportNotSupportedException(string message, Exception innerException)
	{
	}

	protected ADImportNotSupportedException(SerializationInfo s, StreamingContext c)
	{
	}
}
