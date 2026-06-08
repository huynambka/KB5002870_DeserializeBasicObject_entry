using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.CMIS.Core;

public class SQLParserSyntaxException : SQLParserException
{
	public SQLParserSyntaxException()
	{
	}

	public SQLParserSyntaxException(string message)
		: base(message)
	{
	}

	public SQLParserSyntaxException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected SQLParserSyntaxException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
