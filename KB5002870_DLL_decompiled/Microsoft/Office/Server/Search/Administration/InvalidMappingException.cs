using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidMappingException : SchemaException
{
	public InvalidMappingException(string message)
		: this(message, null)
	{
	}

	public InvalidMappingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private InvalidMappingException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
