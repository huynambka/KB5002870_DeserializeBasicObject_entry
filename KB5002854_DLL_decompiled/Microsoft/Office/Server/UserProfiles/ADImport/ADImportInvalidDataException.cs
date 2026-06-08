using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

[Serializable]
public class ADImportInvalidDataException : IOException
{
	public ADImportInvalidDataException()
	{
	}

	public ADImportInvalidDataException(string message)
	{
	}

	public ADImportInvalidDataException(string message, Exception innerException)
	{
	}

	protected ADImportInvalidDataException(SerializationInfo s, StreamingContext c)
	{
	}
}
