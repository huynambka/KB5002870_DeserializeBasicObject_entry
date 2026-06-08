using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClaimProviderException : Exception
{
	public SPClaimProviderException()
		: this(SPResource.GetString("ClaimProviderExceptionDefaultMessage"))
	{
	}

	public SPClaimProviderException(string message)
		: this(message, null)
	{
	}

	public SPClaimProviderException(string message, Exception exception)
		: base(message, exception)
	{
		base.Source = Assembly.GetAssembly(GetType()).GetName().Name;
	}

	private SPClaimProviderException(SerializationInfo information, StreamingContext context)
		: base(information, context)
	{
	}
}
