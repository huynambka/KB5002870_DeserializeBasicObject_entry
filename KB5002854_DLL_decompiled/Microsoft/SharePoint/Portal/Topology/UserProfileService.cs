using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileService : Service
{
	public static readonly Guid ServiceClass = new Guid("{BD5FE65E-4FFE-42a7-940A-B7C64DD100D9}");

	internal UserProfileServiceInstance UserProfileServiceInstance => (UserProfileServiceInstance)(object)PersistedObject;

	public UserProfileService(Server server)
		: base(ServiceClass, null, server)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		Microsoft.Office.Server.Administration.UserProfileService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>(string.Empty);
		UserProfileServiceInstance persistedObject = new UserProfileServiceInstance(string.Empty, server.SPServer, value);
		Initialize((SPPersistedObject)(object)persistedObject);
	}

	internal UserProfileService(TopologyManager tm, UserProfileServiceInstance serviceInstance)
		: base(tm, ServiceClass, (SPServiceInstance)(object)serviceInstance)
	{
	}
}
