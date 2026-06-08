using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncException : SPException
{
	internal int SyncError { get; private set; }

	internal SyncException()
	{
		SyncError = 3010;
	}

	internal SyncException(string message)
		: base(message)
	{
		SyncError = 3010;
	}

	protected SyncException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		SyncError = 3010;
	}

	internal SyncException(string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = 3010;
	}

	internal SyncException(int errorCode)
	{
		SyncError = errorCode;
	}

	internal SyncException(int errorCode, string message)
		: base(message, errorCode)
	{
		SyncError = errorCode;
	}

	protected SyncException(int errorCode, SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		SyncError = errorCode;
	}

	internal SyncException(int errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		SyncError = errorCode;
	}

	public override string ToString()
	{
		return "SyncError:[" + SyncError + "]. " + base.ToString();
	}
}
