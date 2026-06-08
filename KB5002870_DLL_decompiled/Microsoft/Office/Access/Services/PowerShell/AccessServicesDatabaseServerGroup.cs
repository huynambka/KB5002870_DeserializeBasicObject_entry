using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.PowerShell;

public sealed class AccessServicesDatabaseServerGroup
{
	private AccessServicesDatabaseServer[] m_databaseServers;

	internal SPServiceContext ServiceContext { get; private set; }

	internal Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup DatabaseServerGroup { get; private set; }

	public string GroupName => DatabaseServerGroup.GroupName;

	public IEnumerable<AccessServicesDatabaseServer> DatabaseServers
	{
		get
		{
			if (m_databaseServers == null)
			{
				m_databaseServers = ((IEnumerable<Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer>)(object)DatabaseServerGroup.DatabaseServers).Select((Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer databaseServer) => new AccessServicesDatabaseServer(ServiceContext, DatabaseServerGroup, databaseServer)).ToArray();
			}
			return m_databaseServers;
		}
	}

	private AccessServicesDatabaseServerGroup()
	{
	}

	internal AccessServicesDatabaseServerGroup(SPServiceContext serviceContext, Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup databaseServerGroup)
	{
		ServiceContext = serviceContext;
		DatabaseServerGroup = databaseServerGroup;
	}

	public override string ToString()
	{
		return GroupName;
	}
}
