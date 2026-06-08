using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A3E RID: 2622
	[Guid("50501503-9574-42FF-9FA2-E5A434A6737B")]
	public class SPUpgradeSessionCleanupJobDefinition : SPJobDefinition
	{
		// Token: 0x06006D4D RID: 27981 RVA: 0x0033447A File Offset: 0x0033267A
		public SPUpgradeSessionCleanupJobDefinition()
		{
		}

		// Token: 0x06006D4E RID: 27982 RVA: 0x0033448A File Offset: 0x0033268A
		public SPUpgradeSessionCleanupJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.Job)
		{
		}

		// Token: 0x17001EF3 RID: 7923
		// (get) Token: 0x06006D4F RID: 27983 RVA: 0x0033449E File Offset: 0x0033269E
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPUpgradeSessionCleanupJobName", new object[0]);
			}
		}

		// Token: 0x17001EF4 RID: 7924
		// (get) Token: 0x06006D50 RID: 27984 RVA: 0x003344B0 File Offset: 0x003326B0
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUpgradeSessionCleanupJobDescription", new object[0]);
			}
		}

		// Token: 0x17001EF5 RID: 7925
		// (get) Token: 0x06006D51 RID: 27985 RVA: 0x003344C2 File Offset: 0x003326C2
		// (set) Token: 0x06006D52 RID: 27986 RVA: 0x003344CA File Offset: 0x003326CA
		public int NumberOfDaysToSaveObjects
		{
			get
			{
				return this.m_NumberOfDaysToSaveObjects;
			}
			set
			{
				this.m_NumberOfDaysToSaveObjects = value;
			}
		}

		// Token: 0x06006D53 RID: 27987 RVA: 0x003344D4 File Offset: 0x003326D4
		public override void Execute(Guid targetInstanceId)
		{
			SPUpgradeSessionCollection spupgradeSessionCollection = new SPUpgradeSessionCollection(SPFarm.Local);
			ULS.SendTraceTag(16916829U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Found {0} SPUpgradeSessions objects.", new object[] { spupgradeSessionCollection.Count });
			int num = 0;
			int num2 = 0;
			foreach (SPUpgradeSession spupgradeSession in spupgradeSessionCollection)
			{
				if (spupgradeSession.LastUpdateTime < DateTime.Now.Subtract(new TimeSpan(this.m_NumberOfDaysToSaveObjects, 0, 0, 0)))
				{
					if (spupgradeSession.Status == SPObjectStatus.Offline)
					{
						try
						{
							spupgradeSession.Delete();
							num++;
							ULS.SendTraceTag(16916830U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "Session Name={0}. Status={1}. Last updated={2}", new object[] { spupgradeSession.Name, spupgradeSession.Status, spupgradeSession.LastUpdateTime });
							continue;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(16916831U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Exception deleting object: Session Name={0}. Status={1}. Last updated={2}. Exception: {3}", new object[] { spupgradeSession.Name, spupgradeSession.Status, spupgradeSession.LastUpdateTime, ex });
							continue;
						}
					}
					num2++;
				}
			}
			ULS.SendTraceTag(16916832U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Job completed successfully. {0} SPUpgradeSession objects deleted. {1} objects were not deleted because they were not offline.", new object[] { num, num2 });
		}

		// Token: 0x04004025 RID: 16421
		internal const string DefaultName = "job-upgrade-upgradesession-cleanup";

		// Token: 0x04004026 RID: 16422
		[Persisted]
		private int m_NumberOfDaysToSaveObjects = 120;
	}
}
