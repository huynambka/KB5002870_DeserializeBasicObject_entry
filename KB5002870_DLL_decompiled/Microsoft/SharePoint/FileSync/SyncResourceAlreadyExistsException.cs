using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SyncResourceAlreadyExistsException : SyncException
{
	private WriteStatus m_itemExistsStatus = WriteStatus.ItemAlreadyExists;

	internal WriteStatus ItemExistsStatus
	{
		get
		{
			return m_itemExistsStatus;
		}
		set
		{
			m_itemExistsStatus = value;
		}
	}

	protected SyncResourceAlreadyExistsException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public SyncResourceAlreadyExistsException(string message, Exception innerException)
		: base(3008, message, innerException)
	{
	}

	internal SyncResourceAlreadyExistsException(int errorCode, string message, Exception innerException)
		: base(errorCode, message, innerException)
	{
	}

	public SyncResourceAlreadyExistsException()
		: base(3008)
	{
	}

	public SyncResourceAlreadyExistsException(string message)
		: base(3008, message)
	{
	}

	internal SyncResourceAlreadyExistsException(int errorCode)
		: base(errorCode)
	{
	}

	internal SyncResourceAlreadyExistsException(int errorCode, string message)
		: base(errorCode, message)
	{
	}
}
