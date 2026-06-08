using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteDirectory;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LinksCheckerException : Exception
{
	public LinksCheckerException()
	{
	}

	public LinksCheckerException(string message)
		: base(message)
	{
	}

	public LinksCheckerException(string s, Exception inner)
		: base(s, inner)
	{
	}

	protected LinksCheckerException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
