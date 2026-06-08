using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DatabaseException : Exception
{
	internal DatabaseException(string message)
		: this(message, null)
	{
	}

	internal DatabaseException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private DatabaseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
