using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
internal sealed class InfoPathFailureNoRetryException : InfoPathLocalizedException
{
	public InfoPathFailureNoRetryException(string errorMessage)
		: base(errorMessage)
	{
	}

	public InfoPathFailureNoRetryException(string errorMessage, string detailedMessage)
		: base(errorMessage, detailedMessage)
	{
	}

	public InfoPathFailureNoRetryException(string errorMessage, string detailedMessage, string logId, bool saveSession)
		: base(errorMessage, detailedMessage, logId, saveSession)
	{
	}

	public InfoPathFailureNoRetryException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
