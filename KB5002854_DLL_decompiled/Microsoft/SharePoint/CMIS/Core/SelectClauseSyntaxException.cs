using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.CMIS.Core;

public class SelectClauseSyntaxException : SQLParserSyntaxException
{
	public SelectClauseSyntaxException()
	{
	}

	public SelectClauseSyntaxException(string message)
		: base(message)
	{
	}

	public SelectClauseSyntaxException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected SelectClauseSyntaxException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
