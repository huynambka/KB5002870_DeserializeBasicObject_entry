using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SchemaExportException : SchemaException
{
	public SchemaExportException(string message)
		: this(message, null)
	{
	}

	public SchemaExportException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SchemaExportException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
