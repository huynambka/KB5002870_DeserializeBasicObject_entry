using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InvalidPublishingWebException : ApplicationException
{
	public InvalidPublishingWebException()
	{
	}

	public InvalidPublishingWebException(string message)
		: base(message)
	{
	}

	public InvalidPublishingWebException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidPublishingWebException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
