using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Database : TopologyObjectBase
{
	internal const string DatabaseOwnerRole = "db_owner";

	internal const string PortalWriterRole = "sps_writer";

	internal SPDatabase SPDatabase => (SPDatabase)PersistedObject;

	public string Name
	{
		get
		{
			return ((SPPersistedObject)SPDatabase).Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			((SPPersistedObject)SPDatabase).Name = value;
			base.IsDirty = true;
		}
	}

	public int SiteCount
	{
		get
		{
			SPDatabase sPDatabase = SPDatabase;
			SPContentDatabase val = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				return val.CurrentSiteCount;
			}
			return 0;
		}
	}

	public int SiteCountWarning
	{
		get
		{
			SPDatabase sPDatabase = SPDatabase;
			SPContentDatabase val = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				return val.WarningSiteCount;
			}
			return -1;
		}
		set
		{
			SPDatabase sPDatabase = SPDatabase;
			SPContentDatabase val = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				val.WarningSiteCount = value;
			}
			base.IsDirty = true;
		}
	}

	public int SiteCountLimit
	{
		get
		{
			SPDatabase sPDatabase = SPDatabase;
			SPContentDatabase val = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				return val.MaximumSiteCount;
			}
			return -1;
		}
		set
		{
			SPDatabase sPDatabase = SPDatabase;
			SPContentDatabase val = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				val.MaximumSiteCount = value;
			}
			base.IsDirty = true;
		}
	}

	protected internal Guid DatabaseServiceId
	{
		get
		{
			return ((SPPersistedObject)SPDatabase.ServiceInstance).Id;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public DatabaseService DatabaseService
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			return new DatabaseService(base.TopologyManager, SPDatabase.ServiceInstance);
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	protected internal Guid VirtualServerId
	{
		get
		{
			return VirtualServer?.ID ?? Guid.Empty;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public VirtualServer VirtualServer
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			SPDatabase sPDatabase = SPDatabase;
			SPContentDatabase val = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
			{
				SPWebApplication webApplication = val.WebApplication;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)webApplication)
				{
					return new VirtualServer(base.TopologyManager, webApplication);
				}
			}
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public Version SchemaVersion => GetPortalSchemaVersion(SPDatabase);

	public SqlConnectionString SqlConnectionString => new SqlConnectionString(SPDatabase.DatabaseConnectionString);

	internal SqlSession SqlSession
	{
		get
		{
			SPDatabase sPDatabase = SPDatabase;
			if ((SPPersistedObject)null == (SPPersistedObject)(object)sPDatabase)
			{
				return null;
			}
			string databaseConnectionString = sPDatabase.DatabaseConnectionString;
			if (databaseConnectionString == null || databaseConnectionString.Length == 0)
			{
				return null;
			}
			return new SqlSession(databaseConnectionString, SPFeatureId.SPDatabase_Apps);
		}
	}

	public Database(string name, VirtualServer virtualServer, DatabaseService databaseService)
		: this(name, -1, -1, virtualServer, databaseService)
	{
	}

	public Database(string name, int siteCountWarning, int siteCountLimit, VirtualServer virtualServer, DatabaseService databaseService)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (siteCountWarning > siteCountLimit)
		{
			throw new ArgumentOutOfRangeException("siteCountWarning");
		}
		if (virtualServer == null)
		{
			throw new ArgumentNullException("virtualServer");
		}
		if (databaseService == null)
		{
			throw new ArgumentNullException("databaseService");
		}
		SPDatabase persistedObject = new SPDatabase(name, databaseService.SPDatabaseServiceInstance);
		Initialize((SPPersistedObject)(object)persistedObject);
	}

	internal Database(TopologyManager tm, SPDatabase database)
		: base(tm)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)database)
		{
			throw new ArgumentNullException("database");
		}
		Initialize((SPPersistedObject)(object)database);
	}

	internal static Version GetPortalSchemaVersion(SPDatabase spDatabase)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)spDatabase)
		{
			throw new ArgumentNullException("spDatabase");
		}
		return new Version("12.0.0.0");
	}

	internal static long GetVersion(SPDatabase spDatabase)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)spDatabase)
		{
			throw new ArgumentNullException("spDatabase");
		}
		return ((SPPersistedObject)spDatabase).Version;
	}

	public void UpdateUserRights()
	{
	}

	internal static void PrepareForPortalRecovery(SqlSession session, string userProfileDatabaseServer, string userProfileDatabaseName, string servicesDatabaseServer, string servicesDatabaseName)
	{
		throw new NotSupportedException();
	}
}
