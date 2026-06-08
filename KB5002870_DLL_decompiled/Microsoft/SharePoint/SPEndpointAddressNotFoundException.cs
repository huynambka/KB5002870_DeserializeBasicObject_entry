using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEndpointAddressNotFoundException : SPException
{
	public SPEndpointAddressNotFoundException()
	{
	}

	public SPEndpointAddressNotFoundException(string message)
		: base(message)
	{
	}

	public SPEndpointAddressNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SPEndpointAddressNotFoundException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
