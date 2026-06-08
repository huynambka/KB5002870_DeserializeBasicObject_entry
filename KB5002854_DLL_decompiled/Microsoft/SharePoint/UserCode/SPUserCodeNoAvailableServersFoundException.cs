using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeNoAvailableServersFoundException : SPException
{
	public SPUserCodeNoAvailableServersFoundException()
	{
	}

	public SPUserCodeNoAvailableServersFoundException(string message)
		: base(message)
	{
	}

	public SPUserCodeNoAvailableServersFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SPUserCodeNoAvailableServersFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
