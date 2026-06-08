using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Http;

[Serializable]
public class TemporaryRedirectException : Exception
{
	public TemporaryRedirectException(string message)
		: base(message)
	{
	}

	protected TemporaryRedirectException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
