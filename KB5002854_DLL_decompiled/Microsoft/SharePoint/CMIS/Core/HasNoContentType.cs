using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.CMIS.Core;

public class HasNoContentType : SQLParserException
{
	public HasNoContentType()
	{
	}

	public HasNoContentType(string message)
		: base(message)
	{
	}

	public HasNoContentType(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected HasNoContentType(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
