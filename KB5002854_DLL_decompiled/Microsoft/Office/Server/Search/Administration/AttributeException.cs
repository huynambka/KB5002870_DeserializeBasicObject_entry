using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AttributeException : Exception
{
	public AttributeException()
	{
	}

	public AttributeException(string message)
		: this(message, null)
	{
	}

	public AttributeException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private AttributeException(SerializationInfo info, StreamingContext context)
	{
	}
}
