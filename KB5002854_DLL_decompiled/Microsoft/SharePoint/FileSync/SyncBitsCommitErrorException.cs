using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncBitsCommitErrorException : SyncException
{
	internal WriteStatus WriteStatus { get; private set; }

	protected SyncBitsCommitErrorException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncBitsCommitErrorException(string message, Exception innerException)
		: base(3013, message, innerException)
	{
	}

	internal SyncBitsCommitErrorException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncBitsCommitErrorException()
		: base(3013)
	{
	}

	public SyncBitsCommitErrorException(string message)
		: base(3013, message)
	{
	}

	public SyncBitsCommitErrorException(WriteStatus writeStatus)
		: base(3013)
	{
		WriteStatus = writeStatus;
	}

	internal SyncBitsCommitErrorException(WriteStatus writeStatus, string message)
		: base(3013, message)
	{
		WriteStatus = writeStatus;
	}
}
