using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ObjectNotFoundException : SchemaException
{
	public ObjectNotFoundException(string message)
		: this(message, null)
	{
	}

	public ObjectNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private ObjectNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
