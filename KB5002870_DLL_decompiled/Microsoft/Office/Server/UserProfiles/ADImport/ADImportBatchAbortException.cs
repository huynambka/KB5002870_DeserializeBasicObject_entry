using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

[Serializable]
public class ADImportBatchAbortException : IOException
{
	public ADImportBatchAbortException()
	{
	}

	public ADImportBatchAbortException(string message)
	{
	}

	public ADImportBatchAbortException(string message, Exception innerException)
	{
	}

	protected ADImportBatchAbortException(SerializationInfo s, StreamingContext c)
	{
	}
}
