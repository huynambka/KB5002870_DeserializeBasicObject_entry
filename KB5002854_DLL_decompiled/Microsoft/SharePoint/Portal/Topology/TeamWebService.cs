using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TeamWebService : Service
{
	public static readonly Guid ServiceClass = new Guid("{B660ABD4-11B2-4BCC-A178-7566F0ECCAF3}");

	internal SPWebServiceInstance SPWebServiceInstance => (SPWebServiceInstance)PersistedObject;

	public TeamWebService(Server server)
		: base(ServiceClass, null, server)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPWebService>(string.Empty);
		SPWebServiceInstance persistedObject = new SPWebServiceInstance(string.Empty, server.SPServer, value);
		Initialize((SPPersistedObject)(object)persistedObject);
	}

	protected internal TeamWebService(TopologyManager tm, SPWebServiceInstance serviceInstance)
		: base(tm, ServiceClass, (SPServiceInstance)(object)serviceInstance)
	{
	}
}
