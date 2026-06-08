using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidManagedPropertyValue : SchemaException
{
	public InvalidManagedPropertyValue(string message)
		: this(message, null)
	{
	}

	public InvalidManagedPropertyValue(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private InvalidManagedPropertyValue(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
