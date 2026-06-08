using System;

namespace Microsoft.SharePoint.Utilities;

internal class SPTranLockerData
{
	private Guid m_tranLockerId;

	public Guid LockerId
	{
		get
		{
			return m_tranLockerId;
		}
		set
		{
			m_tranLockerId = value;
		}
	}

	public SPTranLockerData()
	{
		m_tranLockerId = Guid.Empty;
	}
}
