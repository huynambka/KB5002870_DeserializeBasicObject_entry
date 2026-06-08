using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TimerRecycleFailed : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_TimerRecycleFailed", new object[0]);

	public override string Explanation
	{
		get
		{
			string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/TimerJobHistory.aspx", "JobId", ((SPPersistedObject)RecycleJob).Id.ToString());
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "View", 4);
			return SPResource.GetString("HealthRule_Explanation_TimerRecycleFailed", new object[1]
			{
				new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), text)
			});
		}
	}

	public override string Remedy
	{
		get
		{
			string relativeUri = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/JobEdit.aspx", "JobId", ((SPPersistedObject)RecycleJob).Id.ToString());
			return SPResource.GetString("HealthRule_Remedy_TimerRecycleFailed", new object[1]
			{
				new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), relativeUri)
			});
		}
	}

	public override long KnowledgeBaseArticleId => 142615L;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)2;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	private SPTimerRecycleJobDefinition RecycleJob
	{
		get
		{
			if (!SPFarm.Joined)
			{
				throw new InvalidOperationException();
			}
			SPTimerService timerService = SPFarm.Local.TimerService;
			if ((SPPersistedObject)(object)timerService == (SPPersistedObject)null)
			{
				throw new InvalidOperationException();
			}
			SPPersistedObject value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)timerService).JobDefinitions).GetValue(typeof(SPTimerRecycleJobDefinition), "job-timer-recycle");
			SPTimerRecycleJobDefinition val = (SPTimerRecycleJobDefinition)(object)((value is SPTimerRecycleJobDefinition) ? value : null);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				throw new InvalidOperationException();
			}
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		SPServer local = SPServer.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		SPTimerRecycleJobDefinition recycleJob = RecycleJob;
		if (!((SPJobDefinition)recycleJob).IsDisabled)
		{
			DateTime dateTime = DateTime.UtcNow.AddDays(-7.0);
			bool flag = false;
			double num = 0.0;
			double num2 = 0.0;
			foreach (SPJobHistory historyEntry in ((SPJobDefinition)recycleJob).HistoryEntries)
			{
				if (historyEntry.EndTime < dateTime)
				{
					break;
				}
				if (historyEntry.ServerId != ((SPPersistedObject)local).Id)
				{
					continue;
				}
				if (!flag)
				{
					if ((int)historyEntry.Status == 2)
					{
						return (SPHealthCheckStatus)0;
					}
					flag = true;
				}
				num2 += 1.0;
				if ((int)historyEntry.Status == 3)
				{
					num += 1.0;
				}
			}
			if (num2 > 0.0 && num / num2 >= 0.5)
			{
				return (SPHealthCheckStatus)1;
			}
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)0;
	}
}
