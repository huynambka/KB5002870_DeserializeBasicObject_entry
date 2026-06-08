using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfileProvisionException : Exception
{
	public ProfileProvisionException()
	{
	}

	public ProfileProvisionException(string message)
		: base(message)
	{
	}

	public ProfileProvisionException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ProfileProvisionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
