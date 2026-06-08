using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncParentResourceNotFoundException : SyncException
{
	protected SyncParentResourceNotFoundException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncParentResourceNotFoundException(string message, Exception innerException)
		: base(3007, message, innerException)
	{
	}

	internal SyncParentResourceNotFoundException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncParentResourceNotFoundException()
		: base(3007)
	{
	}

	public SyncParentResourceNotFoundException(string strMessage)
		: base(3007, strMessage)
	{
	}

	internal SyncParentResourceNotFoundException(int errorCode)
		: base(errorCode)
	{
	}

	internal SyncParentResourceNotFoundException(int errorCode, string strMessage)
		: base(errorCode, strMessage)
	{
	}
}
