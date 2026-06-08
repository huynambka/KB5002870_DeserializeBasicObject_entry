using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthCheckerException : Exception
{
	public SPSiteHealthCheckerException(string s)
		: base(s)
	{
	}

	public SPSiteHealthCheckerException(string s, Exception e)
		: base(s, e)
	{
	}

	protected SPSiteHealthCheckerException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
