using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("65328524-F297-4A74-8DA1-6EBBE31F2B2D")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DarProcessingJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "DarProcessing";

	public override bool EnableBackup => true;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.DarProcessingJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.DarProcessingJobDescription);

	public DarProcessingJobDefinition()
	{
	}

	public DarProcessingJobDefinition(SPWebApplication webApp)
		: base("DarProcessing", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(9187354u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "DarProcessing: SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
		}
		else
		{
			InternalExecute(contentDatabase, jobState, skipFlightCheck: false);
		}
	}

	public static void Execute(SPContentDatabase contentDatabase, bool skipFlightCheck = false)
	{
		InternalExecute(contentDatabase, null, skipFlightCheck);
	}

	private static void InternalExecute(SPContentDatabase contentDatabase, SPJobState jobState, bool skipFlightCheck)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		TimeSpan maxRunTime = TimeSpan.FromMinutes(10.0);
		DateTime utcNow = DateTime.UtcNow;
		ULS.SendTraceTag(4781128u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Dar Task Processing Job has started");
		if (skipFlightCheck)
		{
			ULS.SendTraceTag(5891414u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping flight check for IPDarProcessing flight");
			SPMonitoredScope val = new SPMonitoredScope("Dar Processing Job");
			try
			{
				if (GetWorkItemCount(contentDatabase) == 0)
				{
					ULS.SendTraceTag(5834650u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Dar Processing: No Dar TimerJob WorkItems found for Content Database: {0}. Skipping processing", ((SPPersistedObject)contentDatabase).Name);
					return;
				}
				ULS.SendTraceTag(5834651u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Dar Processing: Content Database: {0} has a Dar TimerJob WorkItem. Trying to dequeue tasks", ((SPPersistedObject)contentDatabase).Name);
				SPDarServiceProvider sPDarServiceProvider = null;
				DarTaskManager darTaskManager = null;
				bool flag = false;
				sPDarServiceProvider = new SPDarServiceProvider(contentDatabase, jobState);
				darTaskManager = new DarTaskManager(sPDarServiceProvider);
				while (!flag && (jobState == null || !jobState.ShouldStop))
				{
					flag = SPRunDarTasksUtil.RunDarTasks(darTaskManager, DarTaskCategory.Urgent, "DarProcessing", maxRunTime, utcNow, jobState);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULS.SendTraceTag(4781134u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Dar Processing Job has finished.\nTime Spent: {0}. Content database {1}.", DateTime.UtcNow.Subtract(utcNow).ToString(), ((SPPersistedObject)contentDatabase).Name);
		}
		else if (!SPComplianceUtility.IsDarProcessingFlightEnabled())
		{
			ULS.SendTraceTag(4781129u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping Dar Processing as IPDarProcessing flight is not enabled");
		}
		else
		{
			ULS.SendTraceTag(9281796u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping Dar Processing as IPDarProcessingMux flight is enabled.");
		}
	}

	private static int GetWorkItemCount(SPContentDatabase contentDatabase)
	{
		return SPWorkItemCollection.GetWorkItemCount(contentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType);
	}
}
