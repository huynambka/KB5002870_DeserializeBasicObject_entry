using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExternalApplicationRegistrationException : SPException
{
	public SPExternalApplicationRegistrationException(string message)
		: base(message)
	{
	}

	private SPExternalApplicationRegistrationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
