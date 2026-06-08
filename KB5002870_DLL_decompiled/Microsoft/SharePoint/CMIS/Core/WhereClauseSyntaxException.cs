using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.CMIS.Core;

public class WhereClauseSyntaxException : SQLParserSyntaxException
{
	public WhereClauseSyntaxException()
	{
	}

	public WhereClauseSyntaxException(string message)
		: base(message)
	{
	}

	public WhereClauseSyntaxException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected WhereClauseSyntaxException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
