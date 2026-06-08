using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SPNativeDatabaseJobDefinition : SPNativeJobDefinition
{
	public SPNativeDatabaseJobDefinition()
	{
	}

	public SPNativeDatabaseJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, null, SPJobLockType.ContentDatabase)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		SPContentDatabase sPContentDatabase = sPWebApplication.ContentDatabases[targetInstanceId];
		if (SPContentDatabaseLockManager.CanProcessContentDatabase(sPContentDatabase))
		{
			string normalizedDataSource = SPSqlConnectionString.GetNormalizedDataSource(sPContentDatabase.Server, sPContentDatabase.ServiceInstance.Name);
			using SPRequest sPRequest = SPFarm.Request;
			sPRequest.DispatchTimerJob((int)JobType, base.WebApplication.Id, (int)base.LockType, sPContentDatabase.Id, normalizedDataSource, sPContentDatabase.Name, sPContentDatabase.Username, sPContentDatabase.Password);
		}
	}
}
