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
internal class ClientSyncInternalServerErrorException : ClientServiceException
{
	internal int SyncError { get; private set; }

	protected ClientSyncInternalServerErrorException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		SyncError = 500;
	}

	public ClientSyncInternalServerErrorException(string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = 500;
	}

	internal ClientSyncInternalServerErrorException(int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = errorCode;
	}

	public ClientSyncInternalServerErrorException()
		: base("Sync_RestException_InternalServerError")
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.InternalServerError
		};
		base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
		SyncError = 500;
	}

	public ClientSyncInternalServerErrorException(string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.InternalServerError
		};
		base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
		SyncError = 500;
	}

	internal ClientSyncInternalServerErrorException(int errorCode, string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.InternalServerError
		};
		base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
		SyncError = errorCode;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		GetObjectData(info, context);
	}
}
