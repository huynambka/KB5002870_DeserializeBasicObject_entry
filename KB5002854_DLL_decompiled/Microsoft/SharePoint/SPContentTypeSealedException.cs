using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPContentTypeSealedException : SPException
{
	protected SPContentTypeSealedException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SPContentTypeSealedException()
	{
	}

	public SPContentTypeSealedException(string msg)
		: base(msg)
	{
	}

	public SPContentTypeSealedException(string message, Exception e)
		: base(message, e)
	{
	}
}
