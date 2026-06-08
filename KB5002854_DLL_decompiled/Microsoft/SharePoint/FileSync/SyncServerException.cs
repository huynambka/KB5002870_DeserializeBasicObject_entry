using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncServerException : SyncException
{
	protected SyncServerException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncServerException(string message, Exception innerException)
		: base(3009, message, innerException)
	{
	}

	internal SyncServerException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncServerException()
		: base(3009)
	{
	}

	public SyncServerException(string message)
		: base(3010, message)
	{
	}

	internal SyncServerException(int errorCode)
		: base(errorCode)
	{
	}

	internal SyncServerException(int errorCode, Exception innerException)
		: base(errorCode, string.Empty, innerException)
	{
	}

	internal SyncServerException(int errorCode, string message)
		: base(errorCode, message)
	{
	}
}
