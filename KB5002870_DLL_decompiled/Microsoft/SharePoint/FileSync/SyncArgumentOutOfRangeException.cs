using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncArgumentOutOfRangeException : SyncException
{
	internal string ParamName { get; private set; }

	protected SyncArgumentOutOfRangeException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncArgumentOutOfRangeException(string message, Exception innerException)
		: base(3002, message, innerException)
	{
	}

	internal SyncArgumentOutOfRangeException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncArgumentOutOfRangeException()
		: base(3002)
	{
	}

	public SyncArgumentOutOfRangeException(string paramName)
		: base(3002)
	{
		ParamName = paramName;
	}

	internal SyncArgumentOutOfRangeException(int errorCode, string paramName)
		: base(errorCode)
	{
		ParamName = paramName;
	}

	public SyncArgumentOutOfRangeException(string paramName, string message)
		: base(3002, message)
	{
		ParamName = paramName;
	}

	internal SyncArgumentOutOfRangeException(int errorCode, string paramName, string message)
		: base(errorCode, message)
	{
		ParamName = paramName;
	}

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(ParamName))
		{
			return "Parameter \"" + ParamName + "\" is out of Range. " + base.ToString();
		}
		return base.ToString();
	}
}
