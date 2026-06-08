using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

[Serializable]
public class ADImportInvalidOperationException : InvalidOperationException
{
	public ADImportInvalidOperationException()
	{
	}

	public ADImportInvalidOperationException(string message)
	{
	}

	public ADImportInvalidOperationException(string message, Exception innerException)
	{
	}

	protected ADImportInvalidOperationException(SerializationInfo s, StreamingContext c)
	{
	}
}
