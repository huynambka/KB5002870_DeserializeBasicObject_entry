using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncArgumentNullException : SyncException
{
	internal string ParamName { get; private set; }

	protected SyncArgumentNullException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncArgumentNullException(string message, Exception innerException)
		: base(3001, message, innerException)
	{
	}

	internal SyncArgumentNullException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncArgumentNullException()
		: base(3001)
	{
	}

	public SyncArgumentNullException(string paramName)
		: base(3001)
	{
		ParamName = paramName;
	}

	internal SyncArgumentNullException(int errorCode, string paramName)
		: base(errorCode)
	{
		ParamName = paramName;
	}

	public SyncArgumentNullException(string paramName, string message)
		: base(3001, message)
	{
		ParamName = paramName;
	}

	internal SyncArgumentNullException(int errorCode, string paramName, string message)
		: base(errorCode, message)
	{
		ParamName = paramName;
	}

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(ParamName))
		{
			return "Parameter \"" + ParamName + "\" is null. " + base.ToString();
		}
		return base.ToString();
	}
}
