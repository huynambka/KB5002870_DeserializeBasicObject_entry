using System;
using System.Data.Common;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
internal class AnalysisEngineDbException : DbException
{
	public AnalysisEngineDbException(string message)
		: base(message)
	{
	}

	public AnalysisEngineDbException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected AnalysisEngineDbException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
