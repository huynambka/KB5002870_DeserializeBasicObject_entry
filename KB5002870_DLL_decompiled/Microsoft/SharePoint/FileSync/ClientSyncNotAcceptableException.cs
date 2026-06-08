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
internal class ClientSyncNotAcceptableException : ClientServiceException
{
	internal int SyncError { get; private set; }

	protected ClientSyncNotAcceptableException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		SyncError = 406;
	}

	public ClientSyncNotAcceptableException(string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = 406;
	}

	internal ClientSyncNotAcceptableException(int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = errorCode;
	}

	public ClientSyncNotAcceptableException()
		: base("ClientSyncNotAcceptableException")
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotAcceptable
		};
		SyncError = 406;
	}

	public ClientSyncNotAcceptableException(string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotAcceptable
		};
		SyncError = 406;
	}

	internal ClientSyncNotAcceptableException(int errorCode, string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotAcceptable
		};
		SyncError = errorCode;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		GetObjectData(info, context);
	}
}
