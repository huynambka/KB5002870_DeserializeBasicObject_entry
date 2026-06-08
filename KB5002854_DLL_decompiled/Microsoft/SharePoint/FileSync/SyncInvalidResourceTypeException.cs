using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncInvalidResourceTypeException : SyncException
{
	protected SyncInvalidResourceTypeException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncInvalidResourceTypeException(string message, Exception innerException)
		: base(3009, message, innerException)
	{
	}

	internal SyncInvalidResourceTypeException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncInvalidResourceTypeException()
		: base(3009)
	{
	}

	public SyncInvalidResourceTypeException(string message)
		: base(3009, message)
	{
	}

	internal SyncInvalidResourceTypeException(int errorCode)
		: base(errorCode)
	{
	}

	internal SyncInvalidResourceTypeException(int errorCode, string message)
		: base(errorCode, message)
	{
	}
}
