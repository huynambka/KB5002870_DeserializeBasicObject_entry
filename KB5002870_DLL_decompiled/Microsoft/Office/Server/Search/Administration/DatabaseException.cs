using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DatabaseException : Exception
{
	public int SqlErrorNumber { get; private set; }

	internal DatabaseException(string message, int sqlErrorNumber)
		: this(message)
	{
		SqlErrorNumber = sqlErrorNumber;
	}

	internal DatabaseException(string message)
		: this(message, null)
	{
	}

	internal DatabaseException(string message, Exception innerException, int sqlErrorNumber)
		: this(message, innerException)
	{
		SqlErrorNumber = sqlErrorNumber;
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
