using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Server.Administration;

internal class StateServicePausedDatabaseHealthRule : SPHealthAnalysisRule
{
	private List<string> stateServiceApplicationsWithErrors = new List<string>();

	public override long KnowledgeBaseArticleId => 142646L;

	public override string Explanation => string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("StateServiceDatabasePausedExplanation"), new object[1] { string.Join(", ", stateServiceApplicationsWithErrors.ToArray()) });

	public override string Remedy => StringResourceManager.GetString("StateServiceDatabasePausedRemedy");

	public override string Summary => StringResourceManager.GetString("StateServiceDatabasePausedSummary");

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SPHealthCheckStatus result = (SPHealthCheckStatus)0;
		stateServiceApplicationsWithErrors.Clear();
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			StateService stateService = StateService.TryGetService(SPFarm.Local);
			if ((SPPersistedObject)(object)stateService == (SPPersistedObject)null)
			{
				return;
			}
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)stateService).Applications)
			{
				StateServiceApplication stateServiceApplication = item as StateServiceApplication;
				if (!((SPPersistedObject)null == (SPPersistedObject)(object)stateServiceApplication))
				{
					bool flag = false;
					foreach (StateDatabase item2 in (SPPersistedObjectCollection<StateDatabase>)(object)stateServiceApplication.Databases)
					{
						if (!item2.Paused)
						{
							flag = false;
							break;
						}
						flag = true;
					}
					if (flag)
					{
						stateServiceApplicationsWithErrors.Add(((SPPersistedObject)stateServiceApplication).Name);
					}
				}
			}
		});
		if (stateServiceApplicationsWithErrors.Count != 0)
		{
			result = (SPHealthCheckStatus)1;
		}
		return result;
	}
}
