using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.DatabaseProvider;

[Serializable]
public class DatabaseProviderException : Exception
{
	public DatabaseProviderError Error { get; set; }

	public string OriginalStackTrace { get; set; }

	public DatabaseProviderException(DatabaseProviderError error)
	{
		Error = error;
	}

	public DatabaseProviderException()
	{
	}

	public DatabaseProviderException(string message, DatabaseProviderError error, string originalStackTrace)
		: base(message)
	{
		Error = error;
		OriginalStackTrace = originalStackTrace;
	}

	public DatabaseProviderException(string message)
		: base(message)
	{
	}

	public DatabaseProviderException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DatabaseProviderException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			Error = (DatabaseProviderError)info.GetValue("Error", typeof(DatabaseProviderError));
			OriginalStackTrace = (string)info.GetValue("OriginalStackTrace", typeof(string));
		}
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info != null)
		{
			info.AddValue("Error", Error);
			info.AddValue("OriginalStackTrace", OriginalStackTrace);
		}
	}
}
