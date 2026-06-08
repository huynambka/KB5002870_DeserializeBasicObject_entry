using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("96BBF59D-5ABB-4deb-94D1-1B899F50290D")]
internal sealed class AccessServicesDatabaseServerGroupCollection : SPPersistedChildCollection<AccessServicesDatabaseServerGroup>
{
	public AccessServicesDatabaseServerGroupCollection(AccessServicesWebServiceApplication parent)
		: base((SPPersistedObject)(object)parent)
	{
	}

	public AccessServicesDatabaseServer GetDatabaseServer(Guid refId)
	{
		foreach (AccessServicesDatabaseServerGroup item in (SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)this)
		{
			AccessServicesDatabaseServer byRefId = item.DatabaseServers.GetByRefId(refId);
			if ((SPPersistedObject)(object)byRefId != (SPPersistedObject)null)
			{
				return byRefId;
			}
		}
		ULS.SendTraceTag(2883680u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "AccessServicesDatabaseServerGroupCollection.GetDatabaseServer: Could not find a server matching reference id '{0}'. Returning null.", refId);
		return null;
	}

	public AccessServicesDatabaseServerGroup GetByGroupName(string groupName, bool autoCreate)
	{
		if (autoCreate)
		{
			AccessServicesDatabaseServerGroup accessServicesDatabaseServerGroup = new AccessServicesDatabaseServerGroup((AccessServicesWebServiceApplication)(object)((SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)this).Parent, groupName);
			return ((SPPersistedChildCollection<AccessServicesDatabaseServerGroup>)this).Ensure(accessServicesDatabaseServerGroup);
		}
		return ((SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)this)[AccessServicesDatabaseServerGroup.GetObjectName(((SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)this).Parent.Id, groupName)];
	}
}
