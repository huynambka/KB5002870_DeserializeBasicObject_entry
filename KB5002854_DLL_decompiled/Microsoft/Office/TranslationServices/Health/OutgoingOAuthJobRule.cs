using Microsoft.Office.ConversionServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.TranslationServices.Health;

public class OutgoingOAuthJobRule : SPHealthAnalysisRule
{
	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override string Explanation => ResourceHelper.GetString(LocStringId.OutgoingOAuthRuleExplanation);

	public override string Remedy => ResourceHelper.GetString(LocStringId.OutgoingOAuthRuleRemedy);

	public override string Summary => ResourceHelper.GetString(LocStringId.OutgoingOAuthRuleSummary);

	public override long KnowledgeBaseArticleId => 251039L;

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
		TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
		if (((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).Count > 0 && !CheckOutgoingOAuth())
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}

	private bool CheckOutgoingOAuth()
	{
		foreach (SPServiceApplicationProxy defaultProxy in SPServiceApplicationProxyGroup.Default.DefaultProxies)
		{
			if (((object)defaultProxy).GetType().Name.Equals("UserProfileApplicationProxy"))
			{
				return true;
			}
		}
		Log.TraceTag(1884751u, Log.Category.Generic, Log.Level.Warning, "Translation service configuration problem: There is no user profile service application connect in the farm's default proxy group.");
		return false;
	}
}
