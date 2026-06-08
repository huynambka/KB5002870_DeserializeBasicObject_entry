using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.CMIS.Core;

public class OrderbyClauseSyntaxException : SQLParserSyntaxException
{
	public OrderbyClauseSyntaxException()
	{
	}

	public OrderbyClauseSyntaxException(string message)
		: base(message)
	{
	}

	public OrderbyClauseSyntaxException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected OrderbyClauseSyntaxException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
