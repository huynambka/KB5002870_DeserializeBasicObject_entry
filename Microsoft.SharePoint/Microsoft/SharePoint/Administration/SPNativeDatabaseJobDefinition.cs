using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC1 RID: 2753
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class SPNativeDatabaseJobDefinition : SPNativeJobDefinition
	{
		// Token: 0x06007492 RID: 29842 RVA: 0x0035A3B4 File Offset: 0x003585B4
		public SPNativeDatabaseJobDefinition()
		{
		}

		// Token: 0x06007493 RID: 29843 RVA: 0x0035A3BC File Offset: 0x003585BC
		public SPNativeDatabaseJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, null, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x06007494 RID: 29844 RVA: 0x0035A3C8 File Offset: 0x003585C8
		public override void Execute(Guid targetInstanceId)
		{
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[targetInstanceId];
			if (SPContentDatabaseLockManager.CanProcessContentDatabase(spcontentDatabase))
			{
				string normalizedDataSource = SPSqlConnectionString.GetNormalizedDataSource(spcontentDatabase.Server, spcontentDatabase.ServiceInstance.Name);
				using (SPRequest request = SPFarm.Request)
				{
					request.DispatchTimerJob((int)this.JobType, base.WebApplication.Id, (int)base.LockType, spcontentDatabase.Id, normalizedDataSource, spcontentDatabase.Name, spcontentDatabase.Username, spcontentDatabase.Password);
				}
			}
		}
	}
}
