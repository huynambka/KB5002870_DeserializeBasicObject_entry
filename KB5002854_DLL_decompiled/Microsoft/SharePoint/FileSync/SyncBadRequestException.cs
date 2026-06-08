using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncBadRequestException : SyncException
{
	protected SyncBadRequestException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncBadRequestException(string message, Exception innerException)
		: base(4004, message, innerException)
	{
	}

	internal SyncBadRequestException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncBadRequestException()
		: base(4004)
	{
	}

	public SyncBadRequestException(string message)
		: base(4004, message)
	{
	}

	internal SyncBadRequestException(int errorCode)
		: base(errorCode)
	{
	}

	internal SyncBadRequestException(int errorCode, string message)
		: base(errorCode, message)
	{
	}
}
