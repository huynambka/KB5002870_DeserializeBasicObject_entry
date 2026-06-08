using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("50501503-9574-42FF-9FA2-E5A434A6737B")]
public class SPUpgradeSessionCleanupJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-upgrade-upgradesession-cleanup";

	[Persisted]
	private int m_NumberOfDaysToSaveObjects = 120;

	public override string DisplayName => SPResource.GetString("SPUpgradeSessionCleanupJobName");

	public override string Description => SPResource.GetString("SPUpgradeSessionCleanupJobDescription");

	public int NumberOfDaysToSaveObjects
	{
		get
		{
			return m_NumberOfDaysToSaveObjects;
		}
		set
		{
			m_NumberOfDaysToSaveObjects = value;
		}
	}

	public SPUpgradeSessionCleanupJobDefinition()
	{
	}

	public SPUpgradeSessionCleanupJobDefinition(string name, SPTimerService service)
		: base(name, service, null, SPJobLockType.Job)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPUpgradeSessionCollection sPUpgradeSessionCollection = new SPUpgradeSessionCollection(SPFarm.Local);
		ULS.SendTraceTag(16916829u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Found {0} SPUpgradeSessions objects.", sPUpgradeSessionCollection.Count);
		int num = 0;
		int num2 = 0;
		foreach (SPUpgradeSession item in sPUpgradeSessionCollection)
		{
			if (!(item.LastUpdateTime < DateTime.Now.Subtract(new TimeSpan(m_NumberOfDaysToSaveObjects, 0, 0, 0))))
			{
				continue;
			}
			if (item.Status == SPObjectStatus.Offline)
			{
				try
				{
					item.Delete();
					num++;
					ULS.SendTraceTag(16916830u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "Session Name={0}. Status={1}. Last updated={2}", item.Name, item.Status, item.LastUpdateTime);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(16916831u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Exception deleting object: Session Name={0}. Status={1}. Last updated={2}. Exception: {3}", item.Name, item.Status, item.LastUpdateTime, ex);
				}
			}
			else
			{
				num2++;
			}
		}
		ULS.SendTraceTag(16916832u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Job completed successfully. {0} SPUpgradeSession objects deleted. {1} objects were not deleted because they were not offline.", num, num2);
	}
}
