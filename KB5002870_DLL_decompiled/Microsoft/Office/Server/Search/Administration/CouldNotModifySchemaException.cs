using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CouldNotModifySchemaException : SchemaException
{
	public CouldNotModifySchemaException(string message)
		: this(message, null)
	{
	}

	public CouldNotModifySchemaException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private CouldNotModifySchemaException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
