using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidPropertyTypeException : SchemaException
{
	public InvalidPropertyTypeException(string message)
		: this(message, null)
	{
	}

	public InvalidPropertyTypeException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private InvalidPropertyTypeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
