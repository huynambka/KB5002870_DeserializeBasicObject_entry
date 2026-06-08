using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWebServerCollection : SPBaseCollection
{
	private List<SPWebServer> m_FrontEndServers;

	public SPWebServer this[int index] => m_FrontEndServers[index];

	internal override bool IsDirty => false;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_FrontEndServers.Count;
		}
	}

	internal SPWebServerCollection()
	{
		m_FrontEndServers = new List<SPWebServer>();
		SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>(string.Empty);
		foreach (SPServiceInstance instance in value.Instances)
		{
			m_FrontEndServers.Add(new SPWebServer(instance.Server.Id));
		}
	}

	public void Delete(string strName)
	{
		SPServer sPServer = SPFarm.Local.Servers[strName];
		if (sPServer != null)
		{
			sPServer.Delete();
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}
}
