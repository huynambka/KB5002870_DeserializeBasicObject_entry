using System;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Metabase;

internal sealed class ApplicationPoolCollection
{
	private ServerManager m_ServerManager;

	private ApplicationPoolCollection m_ApplicationPools;

	public ApplicationPool this[string name]
	{
		get
		{
			ApplicationPool result = null;
			ApplicationPool val = m_ApplicationPools[name];
			if (val != null)
			{
				result = new ApplicationPool(val);
			}
			return result;
		}
	}

	internal ApplicationPoolCollection(ServerManager serverManager)
	{
		m_ServerManager = serverManager;
		m_ApplicationPools = m_ServerManager.ApplicationPools;
	}

	public ApplicationPool Add(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		ApplicationPool applicationPool = m_ApplicationPools.Add(name);
		ApplicationPool result = new ApplicationPool(applicationPool);
		m_ServerManager.CommitChanges();
		return result;
	}

	public void Remove(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		ApplicationPool val = m_ApplicationPools[name];
		((ConfigurationElementCollectionBase<ApplicationPool>)(object)m_ApplicationPools).Remove(val);
		m_ServerManager.CommitChanges();
	}

	public bool Contains(string name)
	{
		return m_ApplicationPools[name] != null;
	}
}
