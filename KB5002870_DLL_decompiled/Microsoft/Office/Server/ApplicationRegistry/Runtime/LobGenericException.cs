using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LobGenericException : RuntimeException
{
	public LobGenericException()
	{
	}

	public LobGenericException(string message)
		: base(message)
	{
	}

	public LobGenericException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected LobGenericException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
