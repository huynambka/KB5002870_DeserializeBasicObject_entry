using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class HealthRulesHaveNoMatchingTimerJob : SPRepairableHealthAnalysisRule
{
	private List<SPHealthAnalysisRuleAutomaticExecutionParameters> m_RuleParameters = new List<SPHealthAnalysisRuleAutomaticExecutionParameters>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_HealthRulesDoNotHaveMatchingTimerJobs", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_HealthRulesDoNotHaveMatchingTimerJobs", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_HealthRulesDoNotHaveMatchingTimerJobs", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)4;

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
			val.RepairAutomatically = true;
			return val;
		}
	}

	public override long KnowledgeBaseArticleId => 142698L;

	public override SPHealthCheckStatus Check()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		SPHealthRulesList local = SPHealthRulesList.Local;
		try
		{
			if (local == null)
			{
				return (SPHealthRepairStatus)0;
			}
			foreach (SPListItem item in (SPBaseCollection)((SPList)local).Items)
			{
				SPListItem val = item;
				SPHealthAnalyzerJobDefinition.Ensure(((SPItem)val)["HealthRuleSchedule"] as string, ((SPItem)val)["HealthRuleScope"] as string, ((SPItem)val)["HealthRuleService"] as string);
			}
		}
		finally
		{
			((IDisposable)local)?.Dispose();
		}
		return (SPHealthRepairStatus)0;
	}
}
