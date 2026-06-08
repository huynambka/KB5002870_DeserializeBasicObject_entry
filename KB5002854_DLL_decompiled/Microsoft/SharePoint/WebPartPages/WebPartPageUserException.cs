using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebPartPageUserException : ApplicationException
{
	public WebPartPageUserException()
	{
	}

	public WebPartPageUserException(string s)
		: base(s)
	{
	}

	public WebPartPageUserException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public WebPartPageUserException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
