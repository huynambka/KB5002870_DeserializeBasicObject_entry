using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SafeHtmlWrapperException : Exception
{
	public SafeHtmlWrapperException()
	{
	}

	public SafeHtmlWrapperException(string message)
		: base(message)
	{
	}

	public SafeHtmlWrapperException(string message, Exception exception)
		: base(message, exception)
	{
	}

	private SafeHtmlWrapperException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
