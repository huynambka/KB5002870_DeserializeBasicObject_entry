using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncNotConfiguredException : SyncException
{
	protected SyncNotConfiguredException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	internal SyncNotConfiguredException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	internal SyncNotConfiguredException(int errorCode, string message)
		: base(errorCode, message, null)
	{
	}
}
