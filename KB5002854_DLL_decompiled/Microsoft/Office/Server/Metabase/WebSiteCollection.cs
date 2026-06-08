using System;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Metabase;

internal sealed class WebSiteCollection
{
	private ServerManager m_ServerManager;

	private SiteCollection m_Sites;

	public WebSite this[string name] => Find(name);

	internal WebSiteCollection(ServerManager serverManager)
	{
		m_ServerManager = serverManager;
		m_Sites = m_ServerManager.Sites;
	}

	public WebSite Add(string name, string path, int port)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		Site site = m_Sites.Add(name, path, port);
		WebSite result = new WebSite(site);
		m_ServerManager.CommitChanges();
		return result;
	}

	public void Remove(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		Site val = m_Sites[name];
		m_Sites.Remove(val);
		m_ServerManager.CommitChanges();
	}

	public bool Contains(string name)
	{
		return m_Sites[name] != null;
	}

	public WebSite Find(string name)
	{
		WebSite result = null;
		Site val = m_Sites[name];
		if (val != null)
		{
			result = new WebSite(val);
		}
		return result;
	}
}
