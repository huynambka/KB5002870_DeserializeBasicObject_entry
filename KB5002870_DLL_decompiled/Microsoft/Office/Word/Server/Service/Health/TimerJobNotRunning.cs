using System.Collections;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Word.Server.Service.Health;

public class TimerJobNotRunning : SPHealthAnalysisRule
{
	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override string Explanation => ResourceHelper.GetString(LocStringId.TimerJobNotRunningHealthRuleExplanation);

	public override string Remedy => ResourceHelper.GetString(LocStringId.TimerJobNotRunningHealthRuleRemedy);

	public override string Summary => ResourceHelper.GetString(LocStringId.TimerJobNotRunningHealthRuleSummary);

	public override long KnowledgeBaseArticleId => 163555L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(WordService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		WordService wordService = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
		foreach (WordServiceApplication item in ((IEnumerable)((SPService)wordService).Applications).OfType<WordServiceApplication>())
		{
			if (!CheckServiceApp(item))
			{
				return (SPHealthCheckStatus)1;
			}
		}
		return (SPHealthCheckStatus)0;
	}

	private bool CheckServiceApp(WordServiceApplication serviceApp)
	{
		if ((SPPersistedObject)(object)serviceApp.Database == (SPPersistedObject)null)
		{
			return true;
		}
		if (!serviceApp.Database.HasActiveJobs())
		{
			return true;
		}
		if (serviceApp.QueueJob.CheckStatus())
		{
			return true;
		}
		ULSEvent.eventWordServicesTimerJobInactive.Send(((SPPersistedObject)serviceApp.QueueJob).Id.ToString(), ((SPPersistedObject)serviceApp).Name);
		return false;
	}
}
