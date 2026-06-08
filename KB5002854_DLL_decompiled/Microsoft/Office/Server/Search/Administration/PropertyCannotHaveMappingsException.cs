using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PropertyCannotHaveMappingsException : SchemaException
{
	public PropertyCannotHaveMappingsException(string message)
		: this(message, null)
	{
	}

	public PropertyCannotHaveMappingsException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private PropertyCannotHaveMappingsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
