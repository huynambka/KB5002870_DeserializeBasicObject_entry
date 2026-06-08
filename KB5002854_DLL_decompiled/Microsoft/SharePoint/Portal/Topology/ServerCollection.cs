using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ServerCollection : TopologyObjectCollectionBase
{
	public Server this[Guid serverId]
	{
		get
		{
			if (Guid.Empty == serverId)
			{
				return null;
			}
			Server result = null;
			SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers).GetValue<SPServer>(serverId);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				result = new Server(base.TopologyManager, value);
			}
			return result;
		}
	}

	public Server this[string name]
	{
		get
		{
			if (name == null)
			{
				return null;
			}
			Server result = null;
			SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers).GetValue<SPServer>(name);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				result = new Server(base.TopologyManager, value);
			}
			return result;
		}
	}

	public Server Current => new Server(base.TopologyManager, SPServer.Local);

	internal ServerCollection(TopologyManager tm)
		: base(tm)
	{
	}

	protected override SqlDataReader InitializeSqlCollection()
	{
		throw new NotSupportedException();
	}

	protected override object CreateSqlCollectionItem(SqlDataReader dr)
	{
		throw new NotSupportedException();
	}

	protected override IEnumerator InitializeCollection()
	{
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
		{
			yield return item;
		}
	}

	protected override object CreateCollectionItem(object spServer)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new Server(base.TopologyManager, (SPServer)spServer);
	}

	public Server Add(Server server)
	{
		if (server == null)
		{
			throw new ArgumentNullException("server");
		}
		server.TopologyManager = base.TopologyManager;
		server.Commit();
		return server;
	}

	public void Remove(Guid serverId)
	{
		if (Guid.Empty == serverId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "serverId");
		}
		((SPPersistedChildCollection<SPServer>)(object)base.Farm.Servers).Remove(serverId);
	}
}
