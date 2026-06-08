using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPContentTypeReadOnlyException : SPException
{
	protected SPContentTypeReadOnlyException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SPContentTypeReadOnlyException()
	{
	}

	public SPContentTypeReadOnlyException(string msg)
		: base(msg)
	{
	}

	public SPContentTypeReadOnlyException(string message, Exception e)
		: base(message, e)
	{
	}
}
