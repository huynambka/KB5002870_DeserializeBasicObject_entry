using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Server.Administration;

internal class SessionStateSQLServerAgentHealthRule : SPHealthAnalysisRule
{
	public override long KnowledgeBaseArticleId => 142650L;

	public override string Explanation => StringResourceManager.GetString("SessionStateSqlServerAgentExplanation");

	public override string Remedy => StringResourceManager.GetString("SessionStateSqlServerAgentRemedy");

	public override string Summary => StringResourceManager.GetString("SessionStateSqlServerAgentSummary");

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)0;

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
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SPHealthCheckStatus status = (SPHealthCheckStatus)0;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			SessionStateService sessionStateService = SessionStateService.TryGetService(SPFarm.Local);
			if (!((SPPersistedObject)(object)sessionStateService == (SPPersistedObject)null) && sessionStateService.SessionStateEnabled && !((SPPersistedObject)(object)sessionStateService.Application == (SPPersistedObject)null))
			{
				SessionStateDatabase database = sessionStateService.Application.Database;
				if ((SPPersistedObject)(object)database != (SPPersistedObject)null && database.HasUncleanedExpiredSessions())
				{
					status = (SPHealthCheckStatus)1;
				}
			}
		});
		return status;
	}
}
