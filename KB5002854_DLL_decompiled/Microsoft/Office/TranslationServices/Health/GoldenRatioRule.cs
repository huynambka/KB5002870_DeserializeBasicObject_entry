using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.TranslationServices.Health;

public class GoldenRatioRule : SPHealthAnalysisRule
{
	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override string Explanation => ResourceHelper.GetString(LocStringId.GoldenRatioRuleExplanation);

	public override string Remedy => ResourceHelper.GetString(LocStringId.GoldenRatioRuleRemedy);

	public override string Summary => ResourceHelper.GetString(LocStringId.GoldenRatioRuleSummary);

	public override long KnowledgeBaseArticleId => 251047L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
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
		return serviceApp.ConversionsPerInstance / (int)serviceApp.TimerJobFrequency.TotalMinutes <= serviceApp.GoldenRatio;
	}
}
