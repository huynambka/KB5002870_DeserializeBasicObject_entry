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
internal class ClientSyncMethodNotAllowedException : ClientServiceException
{
	internal int SyncError { get; private set; }

	protected ClientSyncMethodNotAllowedException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		SyncError = 405;
	}

	public ClientSyncMethodNotAllowedException(string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = 405;
	}

	internal ClientSyncMethodNotAllowedException(int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = errorCode;
	}

	public ClientSyncMethodNotAllowedException()
		: base("SyncMethodNotAllowed")
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.MethodNotAllowed
		};
		base.ErrorInformation.ErrorTypeName = "SPFileSyncException";
		SyncError = 405;
	}

	public ClientSyncMethodNotAllowedException(string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.MethodNotAllowed
		};
		SyncError = 405;
	}

	internal ClientSyncMethodNotAllowedException(int errorCode, string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.MethodNotAllowed
		};
		SyncError = errorCode;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		GetObjectData(info, context);
	}
}
