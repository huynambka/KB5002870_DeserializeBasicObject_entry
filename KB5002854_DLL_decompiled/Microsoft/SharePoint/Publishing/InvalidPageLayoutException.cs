using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InvalidPageLayoutException : SPException
{
	public InvalidPageLayoutException()
	{
	}

	public InvalidPageLayoutException(string message)
		: base(message)
	{
	}

	public InvalidPageLayoutException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected InvalidPageLayoutException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
