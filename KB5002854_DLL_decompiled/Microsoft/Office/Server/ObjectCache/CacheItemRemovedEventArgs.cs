using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ObjectCache;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CacheItemRemovedEventArgs : EventArgs
{
	private string m_objectKey;

	private object m_data;

	private DeletionReason m_deletionReason;

	public string ObjectKey => m_objectKey;

	public object Data => m_data;

	public DeletionReason Reason => m_deletionReason;

	internal CacheItemRemovedEventArgs(string objectKey, object data, DeletionReason reason)
	{
		m_objectKey = objectKey;
		m_data = data;
		m_deletionReason = reason;
	}
}
