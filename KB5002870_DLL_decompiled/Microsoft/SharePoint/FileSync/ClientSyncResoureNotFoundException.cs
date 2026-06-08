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
internal class ClientSyncResoureNotFoundException : ClientServiceException
{
	internal int SyncError { get; private set; }

	protected ClientSyncResoureNotFoundException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		SyncError = 404;
	}

	public ClientSyncResoureNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = 404;
	}

	internal ClientSyncResoureNotFoundException(int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = errorCode;
	}

	public ClientSyncResoureNotFoundException()
		: base("ClientSyncResoureNotFoundException")
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
		SyncError = 404;
	}

	public ClientSyncResoureNotFoundException(string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
		SyncError = 404;
	}

	internal ClientSyncResoureNotFoundException(int errorCode, string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
		SyncError = errorCode;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		GetObjectData(info, context);
	}
}
