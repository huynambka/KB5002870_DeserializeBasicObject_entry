using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TopologyLock
{
	private Guid m_Cookie;

	private string m_Owner;

	private string m_Client;

	private DateTime m_DateTime;

	private static object m_LockObject = new object();

	public bool IsHeld => Guid.Empty != m_Cookie;

	public string Owner => m_Owner;

	public string Client => m_Client;

	public DateTime DateTime => m_DateTime;

	internal TopologyLock(TopologyManager topologyManager)
	{
		if (topologyManager == null)
		{
			throw new ArgumentNullException("topologyManager");
		}
		m_Cookie = Guid.Empty;
		m_Owner = null;
		m_Client = null;
		m_DateTime = DateTime.MaxValue;
	}

	public bool Acquire()
	{
		return Acquire(force: false);
	}

	public bool Acquire(bool force)
	{
		if (IsHeld && !force)
		{
			throw new InvalidOperationException("An attempt was made to acquire a lock that is already held.");
		}
		bool flag = false;
		lock (m_LockObject)
		{
			return true;
		}
	}

	public bool Release()
	{
		return Release(force: false);
	}

	public bool Release(bool force)
	{
		bool result = false;
		lock (m_LockObject)
		{
			if (!force && !IsHeld)
			{
				result = true;
			}
		}
		return result;
	}
}
