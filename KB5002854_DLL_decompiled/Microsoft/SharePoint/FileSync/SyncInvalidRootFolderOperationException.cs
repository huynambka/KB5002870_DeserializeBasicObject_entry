using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncInvalidRootFolderOperationException : SyncException
{
	protected SyncInvalidRootFolderOperationException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	internal SyncInvalidRootFolderOperationException(string message, Exception innerException)
		: base(3003, message, innerException)
	{
	}

	internal SyncInvalidRootFolderOperationException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncInvalidRootFolderOperationException()
		: base(3003)
	{
	}

	public SyncInvalidRootFolderOperationException(string strMessage)
		: base(3003, strMessage)
	{
	}

	internal SyncInvalidRootFolderOperationException(int errorCode, string strMessage)
		: base(errorCode, strMessage)
	{
	}
}
