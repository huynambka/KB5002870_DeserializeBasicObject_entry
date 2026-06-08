using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPLongOperationState : IDisposable
{
	private string m_status;

	private SPReaderWriterLock m_lock = new SPReaderWriterLock("SPLongOperationState.Status");

	public string Status
	{
		get
		{
			using (m_lock.AcquireReaderLock())
			{
				return m_status;
			}
		}
		set
		{
			using (m_lock.AcquireWriterLock())
			{
				m_status = value;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (m_lock != null)
		{
			m_lock.Dispose();
		}
	}
}
