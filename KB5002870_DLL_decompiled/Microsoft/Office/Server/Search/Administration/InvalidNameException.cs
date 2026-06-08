using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidNameException : SchemaException
{
	public InvalidNameException(string message)
		: this(message, null)
	{
	}

	public InvalidNameException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private InvalidNameException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
