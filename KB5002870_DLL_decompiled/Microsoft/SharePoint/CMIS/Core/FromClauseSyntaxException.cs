using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.CMIS.Core;

public class FromClauseSyntaxException : SQLParserSyntaxException
{
	public FromClauseSyntaxException()
	{
	}

	public FromClauseSyntaxException(string message)
		: base(message)
	{
	}

	public FromClauseSyntaxException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected FromClauseSyntaxException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
