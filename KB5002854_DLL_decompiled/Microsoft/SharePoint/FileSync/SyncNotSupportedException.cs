using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncNotSupportedException : SyncException
{
	protected SyncNotSupportedException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncNotSupportedException(string message, Exception innerException)
		: base(3004, message, innerException)
	{
	}

	internal SyncNotSupportedException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncNotSupportedException()
		: base(3004)
	{
	}

	public SyncNotSupportedException(string strMessage)
		: base(3004, strMessage)
	{
	}

	internal SyncNotSupportedException(int errorCode, string strMessage)
		: base(errorCode, strMessage)
	{
	}
}
