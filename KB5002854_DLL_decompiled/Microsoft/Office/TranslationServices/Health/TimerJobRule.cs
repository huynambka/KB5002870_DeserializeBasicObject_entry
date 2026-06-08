using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.TranslationServices.Health;

public class TimerJobRule : SPHealthAnalysisRule
{
	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override string Explanation => ResourceHelper.GetString(LocStringId.TimerJobRuleExplanation);

	public override string Remedy => ResourceHelper.GetString(LocStringId.TimerJobRuleRemedy);

	public override string Summary => ResourceHelper.GetString(LocStringId.TimerJobRuleSummary);

	public override long KnowledgeBaseArticleId => 251044L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(TranslationService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)
		{
			if (!CheckServiceApp((TranslationServiceApplication)(object)item))
			{
				return (SPHealthCheckStatus)1;
			}
		}
		return (SPHealthCheckStatus)0;
	}

	private bool CheckServiceApp(TranslationServiceApplication serviceApp)
	{
		if ((SPPersistedObject)(object)serviceApp.Database == (SPPersistedObject)null)
		{
			return true;
		}
		if (!serviceApp.Database.HasActiveJobs())
		{
			return true;
		}
		return serviceApp.QueueJob.CheckStatus();
	}
}
