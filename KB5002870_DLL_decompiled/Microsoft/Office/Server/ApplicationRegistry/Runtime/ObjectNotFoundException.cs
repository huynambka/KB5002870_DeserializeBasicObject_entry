using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ObjectNotFoundException : RuntimeException
{
	public ObjectNotFoundException()
	{
	}

	public ObjectNotFoundException(string message)
		: base(message)
	{
	}

	public ObjectNotFoundException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ObjectNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
