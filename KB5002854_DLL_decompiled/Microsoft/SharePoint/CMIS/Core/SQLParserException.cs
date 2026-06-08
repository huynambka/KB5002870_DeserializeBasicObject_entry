using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.CMIS.Core;

public class SQLParserException : Exception
{
	public SQLParserException()
	{
	}

	public SQLParserException(string message)
		: base(message)
	{
	}

	public SQLParserException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected SQLParserException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
