using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncNotificationErrorException : SyncException
{
	protected SyncNotificationErrorException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncNotificationErrorException(string message, Exception innerException)
		: base(500, message, innerException)
	{
	}

	internal SyncNotificationErrorException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncNotificationErrorException()
		: base(500)
	{
	}

	public SyncNotificationErrorException(string message)
		: base(500, message)
	{
	}

	internal SyncNotificationErrorException(int errorCode, string message)
		: base(errorCode, message)
	{
	}
}
