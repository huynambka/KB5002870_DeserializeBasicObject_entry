using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("D4BAD04C-CDB4-4845-BD31-1F207EDD3845")]
internal sealed class AccessServicesDatabaseServerCollection : SPPersistedChildCollection<AccessServicesDatabaseServer>
{
	public AccessServicesDatabaseServerCollection(AccessServicesDatabaseServerGroup parent)
		: base((SPPersistedObject)(object)parent, (Comparison<AccessServicesDatabaseServer>)Comparison)
	{
	}

	public AccessServicesDatabaseServer Ensure(Guid serverReferenceId, string serverName, NetworkCredential credential, bool availableForCreate, bool encrypt, bool trustServerCertificate, string secondaryServerName, string userDomain)
	{
		return Ensure(serverReferenceId, serverName, credential, availableForCreate, encrypt, trustServerCertificate, secondaryServerName, userDomain, LoginType.ServerLogin);
	}

	public AccessServicesDatabaseServer Ensure(Guid serverReferenceId, string serverName, NetworkCredential credential, bool availableForCreate, bool encrypt, bool trustServerCertificate, string secondaryServerName, string userDomain, LoginType loginType)
	{
		return Ensure(serverReferenceId, serverName, credential, availableForCreate, encrypt, trustServerCertificate, secondaryServerName, userDomain, loginType, DatabaseServerStates.Active, ServerStateOwner.NoOwner);
	}

	public AccessServicesDatabaseServer Ensure(Guid serverReferenceId, string serverName, NetworkCredential credential, bool availableForCreate, bool encrypt, bool trustServerCertificate, string secondaryServerName, string userDomain, LoginType loginType, DatabaseServerStates state, ServerStateOwner owner)
	{
		AccessServicesDatabaseServerGroup parent = (AccessServicesDatabaseServerGroup)(object)((SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)this).Parent;
		AccessServicesDatabaseServer accessServicesDatabaseServer = new AccessServicesDatabaseServer(parent, serverReferenceId, serverName, credential, availableForCreate, encrypt, trustServerCertificate, secondaryServerName, userDomain, state, owner);
		accessServicesDatabaseServer.LoginType = loginType;
		return ((SPPersistedChildCollection<AccessServicesDatabaseServer>)this).Ensure(accessServicesDatabaseServer);
	}

	public AccessServicesDatabaseServer GetByRefId(Guid refId)
	{
		return ((SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)this)[AccessServicesDatabaseServer.GetObjectName(((SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)this).Parent.Id, refId)];
	}

	public void SetExclusive(AccessServicesDatabaseServer databaseServer)
	{
		if (!databaseServer.AvailableForCreate)
		{
			databaseServer.AvailableForCreate = true;
			((SPPersistedObject)databaseServer).Update();
		}
		foreach (AccessServicesDatabaseServer item in (SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)this)
		{
			if (((SPPersistedObject)item).Id != ((SPPersistedObject)databaseServer).Id && item.AvailableForCreate)
			{
				item.AvailableForCreate = false;
				((SPPersistedObject)item).Update();
			}
		}
	}

	public AccessServicesDatabaseServer GetServerByPrimaryName(string serverName)
	{
		return ((IEnumerable<AccessServicesDatabaseServer>)(object)this).SingleOrDefault((AccessServicesDatabaseServer s) => s.PrimaryServerName.Equals(serverName, StringComparison.CurrentCultureIgnoreCase));
	}

	private static int Comparison(AccessServicesDatabaseServer databaseServer1, AccessServicesDatabaseServer databaseServer2)
	{
		if ((SPPersistedObject)(object)databaseServer1 == (SPPersistedObject)null)
		{
			if ((SPPersistedObject)(object)databaseServer2 == (SPPersistedObject)null)
			{
				return 0;
			}
			return -1;
		}
		if ((SPPersistedObject)(object)databaseServer1 == (SPPersistedObject)null)
		{
			return 1;
		}
		int num = databaseServer1.AvailableForCreate.CompareTo(databaseServer2.AvailableForCreate);
		if (num != 0)
		{
			return num;
		}
		num = string.Compare(databaseServer1.ServerSecretId, databaseServer2.ServerSecretId, StringComparison.CurrentCultureIgnoreCase);
		if (num != 0)
		{
			return num;
		}
		return string.Compare(((SPPersistedObject)databaseServer1).Name, ((SPPersistedObject)databaseServer2).Name, StringComparison.CurrentCultureIgnoreCase);
	}
}
