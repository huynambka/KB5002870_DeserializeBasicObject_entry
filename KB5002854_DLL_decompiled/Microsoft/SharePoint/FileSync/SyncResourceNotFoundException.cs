using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncResourceNotFoundException : SyncException
{
	protected SyncResourceNotFoundException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncResourceNotFoundException(string message, Exception innerException)
		: base(404, message, innerException)
	{
	}

	internal SyncResourceNotFoundException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncResourceNotFoundException()
		: base(404)
	{
	}

	public SyncResourceNotFoundException(string strMessage)
		: base(404, strMessage)
	{
	}

	internal SyncResourceNotFoundException(int errorCode, string strMessage)
		: base(errorCode, strMessage)
	{
	}
}
