using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DatabaseService : Service
{
	public static readonly Guid ServiceClass = new Guid("{EE5C0FF4-B182-42A3-A6E7-E12F54A4AF13}");

	internal SPDatabaseServiceInstance SPDatabaseServiceInstance => (SPDatabaseServiceInstance)PersistedObject;

	public DatabaseCollection Databases => new DatabaseCollection(base.TopologyManager, this);

	internal string DataSource => SqlConnectionString.GetNormalizedDataSource(((SPServiceInstance)SPDatabaseServiceInstance).Server.Address, ((SPServiceInstance)SPDatabaseServiceInstance).Instance);

	public DatabaseService(Server server)
		: this(server, string.Empty)
	{
	}

	public DatabaseService(Server server, string instance)
		: base(ServiceClass, instance, server)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (instance == null)
		{
			instance = string.Empty;
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		SPDatabaseService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPDatabaseService>(string.Empty);
		SPDatabaseServiceInstance persistedObject = new SPDatabaseServiceInstance(instance, server.SPServer, value);
		Initialize((SPPersistedObject)(object)persistedObject);
	}

	protected internal DatabaseService(TopologyManager tm, SPDatabaseServiceInstance serviceInstance)
		: base(tm, ServiceClass, (SPServiceInstance)(object)serviceInstance)
	{
	}
}
