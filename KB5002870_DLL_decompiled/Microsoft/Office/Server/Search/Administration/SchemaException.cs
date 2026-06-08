using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class SchemaException : Exception
{
	internal SchemaException(string message)
		: this(message, null)
	{
	}

	internal SchemaException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SchemaException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
