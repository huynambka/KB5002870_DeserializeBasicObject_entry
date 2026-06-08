using System;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Metabase;

internal class MetabaseObject : IDisposable
{
	private ServerManager m_ServerManager;

	internal ServerManager InternalServerManager
	{
		get
		{
			return m_ServerManager;
		}
		set
		{
			m_ServerManager = value;
		}
	}

	internal MetabaseObject()
	{
	}

	public MetabaseObject(string serverName)
	{
		if (serverName == null)
		{
			throw new ArgumentNullException("serverName");
		}
		m_ServerManager = ServerManager.OpenRemote(serverName);
	}

	public virtual void Update()
	{
		if (m_ServerManager == null)
		{
			throw new ObjectDisposedException(GetType().Name);
		}
		m_ServerManager.CommitChanges();
	}

	public virtual void Dispose()
	{
		if (m_ServerManager != null)
		{
			m_ServerManager.Dispose();
			m_ServerManager = null;
		}
	}
}
