using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PropertyIsReadOnlyException : SchemaException
{
	public PropertyIsReadOnlyException(string message)
		: this(message, null)
	{
	}

	public PropertyIsReadOnlyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private PropertyIsReadOnlyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
