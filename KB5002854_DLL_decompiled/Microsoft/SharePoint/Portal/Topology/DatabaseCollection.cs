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
public class DatabaseCollection : TopologyObjectCollectionBase
{
	private SPWebApplication m_WebApplication;

	private SPDatabaseServiceInstance m_DatabaseServiceInstance;

	public Database this[Guid databaseId]
	{
		get
		{
			if (Guid.Empty == databaseId)
			{
				return null;
			}
			SPDatabase sPDatabase = GetSPDatabase(databaseId);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)sPDatabase)
			{
				return null;
			}
			return new Database(base.TopologyManager, sPDatabase);
		}
	}

	protected internal DatabaseCollection(TopologyManager tm)
		: base(tm)
	{
	}

	protected internal DatabaseCollection(TopologyManager tm, VirtualServer virtualServer)
		: base(tm)
	{
		if (virtualServer == null)
		{
			throw new ArgumentNullException("virtualServer");
		}
		if (Guid.Empty == virtualServer.ID)
		{
			throw new ArgumentOutOfRangeException("virtualServer");
		}
		m_WebApplication = virtualServer.WebApplication;
	}

	protected internal DatabaseCollection(TopologyManager tm, DatabaseService service)
		: base(tm)
	{
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		if (Guid.Empty == service.ID)
		{
			throw new ArgumentException("Value does not have a valid object identifier. (Guid.Empty)", "service");
		}
		m_DatabaseServiceInstance = service.SPDatabaseServiceInstance;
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
		if ((SPPersistedObject)null != (SPPersistedObject)(object)m_DatabaseServiceInstance)
		{
			foreach (SPDatabase item in (SPPersistedObjectCollection<SPDatabase>)(object)m_DatabaseServiceInstance.Databases)
			{
				yield return item;
			}
			yield break;
		}
		if ((SPPersistedObject)null != (SPPersistedObject)(object)m_WebApplication)
		{
			foreach (SPContentDatabase contentDatabase in m_WebApplication.ContentDatabases)
			{
				yield return contentDatabase;
			}
			yield break;
		}
		foreach (SPServer spServer in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
		{
			SPDatabaseServiceInstanceCollection spDatabaseServiceInstances = new SPDatabaseServiceInstanceCollection(spServer);
			foreach (SPDatabaseServiceInstance spDatabaseServiceInstance in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)spDatabaseServiceInstances)
			{
				foreach (SPDatabase item2 in (SPPersistedObjectCollection<SPDatabase>)(object)spDatabaseServiceInstance.Databases)
				{
					yield return item2;
				}
			}
		}
	}

	protected override object CreateCollectionItem(object database)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new Database(base.TopologyManager, (SPDatabase)database);
	}

	public Database Add(Database database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		database.TopologyManager = base.TopologyManager;
		database.Commit();
		return database;
	}

	public void Remove(Guid databaseId)
	{
		if (Guid.Empty == databaseId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "databaseId");
		}
		SPDatabase sPDatabase = GetSPDatabase(databaseId);
		if (!((SPPersistedObject)null == (SPPersistedObject)(object)sPDatabase))
		{
			((SPPersistedObject)sPDatabase).Delete();
		}
	}

	internal void Delete(Guid databaseId)
	{
		if (Guid.Empty == databaseId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "databaseId");
		}
		SPDatabase sPDatabase = GetSPDatabase(databaseId);
		if (!((SPPersistedObject)null == (SPPersistedObject)(object)sPDatabase))
		{
			((SPPersistedObject)sPDatabase).Status = (SPObjectStatus)2;
			((SPPersistedObject)sPDatabase).Update();
			((SPPersistedObject)sPDatabase).Unprovision();
			((SPPersistedObject)sPDatabase).Delete();
		}
	}

	private SPDatabase GetSPDatabase(Guid databaseId)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (Guid.Empty == databaseId)
		{
			return null;
		}
		SPDatabase val = null;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)m_DatabaseServiceInstance)
		{
			val = ((SPPersistedObjectCollection<SPDatabase>)(object)m_DatabaseServiceInstance.Databases).GetValue<SPDatabase>(databaseId);
		}
		else
		{
			foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)base.Farm.Servers)
			{
				SPDatabaseServiceInstanceCollection val2 = new SPDatabaseServiceInstanceCollection(item);
				foreach (SPDatabaseServiceInstance item2 in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val2)
				{
					SPDatabaseCollection databases = item2.Databases;
					val = ((SPPersistedObjectCollection<SPDatabase>)(object)databases).GetValue<SPDatabase>(databaseId);
					if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
					{
						return val;
					}
				}
			}
		}
		return val;
	}
}
