using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncPreconditionFailedException : SyncException
{
	protected SyncPreconditionFailedException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	internal SyncPreconditionFailedException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	internal SyncPreconditionFailedException(int errorCode, string message)
		: base(errorCode, message, null)
	{
	}

	internal SyncPreconditionFailedException(int errorCode)
		: base(errorCode)
	{
	}
}
