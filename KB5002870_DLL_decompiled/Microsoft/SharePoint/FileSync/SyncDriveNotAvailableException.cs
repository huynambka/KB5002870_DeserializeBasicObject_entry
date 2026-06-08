using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncDriveNotAvailableException : SyncException
{
	public SyncDriveNotAvailableException()
	{
	}

	public SyncDriveNotAvailableException(string strMessage)
		: base(strMessage)
	{
	}

	public SyncDriveNotAvailableException(string strMessage, Exception innerException)
		: base(strMessage, innerException)
	{
	}

	protected SyncDriveNotAvailableException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
