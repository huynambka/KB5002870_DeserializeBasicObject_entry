using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ClientSyncNotImplementedException : ClientServiceException
{
	internal int SyncError { get; private set; }

	protected ClientSyncNotImplementedException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		SyncError = 501;
	}

	public ClientSyncNotImplementedException(string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = 501;
	}

	internal ClientSyncNotImplementedException(int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = errorCode;
	}

	public ClientSyncNotImplementedException()
		: base("ClientSyncNotImplementedException")
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotImplemented
		};
		base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
		SyncError = 501;
	}

	public ClientSyncNotImplementedException(string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotImplemented
		};
		SyncError = 501;
	}

	internal ClientSyncNotImplementedException(int errorCode, string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotImplemented
		};
		SyncError = errorCode;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		GetObjectData(info, context);
	}
}
