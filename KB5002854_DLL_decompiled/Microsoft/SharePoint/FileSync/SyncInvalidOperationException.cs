using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncInvalidOperationException : SyncException
{
	protected SyncInvalidOperationException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	internal SyncInvalidOperationException(string message, Exception innerException)
		: base(3003, message, innerException)
	{
	}

	internal SyncInvalidOperationException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncInvalidOperationException()
		: base(3003)
	{
	}

	public SyncInvalidOperationException(string strMessage)
		: base(3003, strMessage)
	{
	}

	internal SyncInvalidOperationException(int errorCode, string strMessage)
		: base(errorCode, strMessage)
	{
	}
}
