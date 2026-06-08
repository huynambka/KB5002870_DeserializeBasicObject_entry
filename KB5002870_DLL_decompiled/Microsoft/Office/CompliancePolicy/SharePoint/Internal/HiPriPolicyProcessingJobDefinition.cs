using System;
using System.Globalization;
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

[Guid("FEB0393C-DBD3-4D17-9B3D-356BF9BC37D6")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class HiPriPolicyProcessingJobDefinition : SPContentDatabaseJobDefinition
{
	private const int DatabaseUpdateMaxTryCount = 5;

	internal const string JobName = "HiPriPolicyProcessing";

	internal const string LastPolicyProcessingPatrolTimePropertyName = "LastPolicyProcessingPatrolTime";

	public override bool EnableBackup => true;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.HiPriPolicyProcessingJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.HiPriPolicyProcessingJobDescription);

	public HiPriPolicyProcessingJobDefinition()
	{
	}

	public HiPriPolicyProcessingJobDefinition(SPWebApplication webApp)
		: base("HiPriPolicyProcessing", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(9187353u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy Processing: SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
		}
		else
		{
			InternalExecute(contentDatabase, jobState);
		}
	}

	protected override void Validate()
	{
		SPComplianceUtility.ValidateComplianceTimerJob((SPJobDefinition)(object)this);
		((SPJobDefinition)this).Validate();
	}

	private static void InternalExecute(SPContentDatabase contentDatabase, SPJobState jobState, bool skipFlightCheck = false)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		TimeSpan maxRunTime = TimeSpan.FromMinutes(15.0);
		DateTime utcNow = DateTime.UtcNow;
		bool flag = false;
		ULS.SendTraceTag(6608161u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy Processing Job has started");
		if (skipFlightCheck)
		{
			ULS.SendTraceTag(6608162u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping flight check for IPHiPriPolicyProcessing flight");
		}
		else
		{
			if (!SPComplianceUtility.IsHiPriPolicyProcessingFlightEnaled())
			{
				ULS.SendTraceTag(6608163u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping HiPriPolicyProcessing as IPHiPriPolicyProcessing flight is not enabled");
				return;
			}
			if (!SPComplianceUtility.IsDLPExpressLaneMuxFlightEnabled())
			{
				ULS.SendTraceTag(9281756u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping high piority policy processing as IPHiPriPolicyProcessingMux flight is enabled.");
				return;
			}
			ULS.SendTraceTag(18474851u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy processing job runs under patrol mode.");
			flag = true;
		}
		int num = 0;
		SPMonitoredScope val = new SPMonitoredScope("HiPriPolicy Processing Job");
		try
		{
			if (GetWorkItemCount(contentDatabase) == 0)
			{
				ULS.SendTraceTag(6608192u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy Processing: No Dar TimerJob WorkItems found for Content Database: {0}. Skipping processing", ((SPPersistedObject)contentDatabase).Name);
				return;
			}
			ULS.SendTraceTag(6608193u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy Processing: Content Database: {0} has a Dar TimerJob WorkItem. Trying to dequeue tasks", ((SPPersistedObject)contentDatabase).Name);
			bool flag2 = true;
			if (flag)
			{
				DateTime lastHighPriorityPolicyPatrolProcessingTime = GetLastHighPriorityPolicyPatrolProcessingTime(contentDatabase);
				int highPriorityPolicyPatrolProcessingIntervalInMinutes = SPWebService.ContentService.ComplianceSettings.HighPriorityPolicyPatrolProcessingIntervalInMinutes;
				DateTime dateTime = lastHighPriorityPolicyPatrolProcessingTime.AddMinutes(highPriorityPolicyPatrolProcessingIntervalInMinutes);
				if (dateTime > DateTime.UtcNow)
				{
					ULS.SendTraceTag(18474880u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skip processing before next patrol time: [{0}].", dateTime.ToString("o", CultureInfo.InvariantCulture));
					flag2 = false;
				}
				else
				{
					ULS.SendTraceTag(18474881u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Patrol run time: [{0}]. Need to run task now if exists.", dateTime.ToString("o", CultureInfo.InvariantCulture));
				}
			}
			if (flag2)
			{
				SPDarServiceProvider darServiceProvider = new SPDarServiceProvider(contentDatabase, jobState);
				DarTaskManager taskManager = new DarTaskManager(darServiceProvider);
				bool flag3 = false;
				try
				{
					while (!flag3 && (jobState == null || !jobState.ShouldStop))
					{
						flag3 = SPRunDarTasksUtil.RunDarTasks(taskManager, DarTaskCategory.High, "HiPriPolicyProcessing", maxRunTime, utcNow, jobState);
						num++;
					}
				}
				finally
				{
					SetHighPriorityPolicyPatrolProcessingTime(contentDatabase, DateTime.UtcNow);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(6608194u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "HiPriPolicy Processing Job has finished.\nTime Spent: {0}. Content database {1}. Task processed: {2}.", DateTime.UtcNow.Subtract(utcNow).ToString(), ((SPPersistedObject)contentDatabase).Name, num);
	}

	private static int GetWorkItemCount(SPContentDatabase contentDatabase)
	{
		return SPWorkItemCollection.GetWorkItemCount(contentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType);
	}

	private static DateTime GetLastHighPriorityPolicyPatrolProcessingTime(SPContentDatabase contentDatabase)
	{
		DateTime dateTime = DateTime.MinValue;
		try
		{
			string databaseInformation = contentDatabase.GetDatabaseInformation("LastPolicyProcessingPatrolTime");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				dateTime = DateTime.Parse(databaseInformation, CultureInfo.InvariantCulture);
			}
		}
		catch (FormatException)
		{
		}
		return dateTime.ToUniversalTime();
	}

	private static void SetHighPriorityPolicyPatrolProcessingTime(SPContentDatabase contentDatabase, DateTime patrolTime)
	{
		contentDatabase.SetDatabaseInformation("LastPolicyProcessingPatrolTime", patrolTime.ToString("o", CultureInfo.InvariantCulture));
	}
}
