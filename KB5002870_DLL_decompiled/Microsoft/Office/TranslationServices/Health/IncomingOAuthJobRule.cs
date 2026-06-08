using Microsoft.Office.ConversionServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.TranslationServices.Health;

public class IncomingOAuthJobRule : SPHealthAnalysisRule
{
	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override string Explanation => ResourceHelper.GetString(LocStringId.IncomingOAuthRuleExplanation);

	public override string Remedy => ResourceHelper.GetString(LocStringId.IncomingOAuthRuleRemedy);

	public override string Summary => ResourceHelper.GetString(LocStringId.IncomingOAuthRuleSummary);

	public override long KnowledgeBaseArticleId => 251043L;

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
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)value.WebApplications)
		{
			if (!CheckIncomingOAuth(item))
			{
				return (SPHealthCheckStatus)1;
			}
		}
		return (SPHealthCheckStatus)0;
	}

	private bool CheckIncomingOAuth(SPWebApplication webApp)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (SPServiceApplicationProxy defaultProxy in webApp.ServiceApplicationProxyGroup.DefaultProxies)
		{
			if (defaultProxy is TranslationServiceApplicationProxy)
			{
				flag = true;
			}
			else if (((object)defaultProxy).GetType().Name.Equals("UserProfileApplicationProxy"))
			{
				flag2 = true;
			}
			else if (((object)defaultProxy).GetType().Name.Equals("AppManagementServiceApplicationProxy"))
			{
				flag3 = true;
			}
		}
		if (!flag)
		{
			return true;
		}
		if (!flag2)
		{
			Log.TraceTag(1884748u, Log.Category.Generic, Log.Level.Warning, "Translation service configuration problem: Web app {0} does not have a user profile service application connection.", ((SPPersistedObject)webApp).Name);
			return false;
		}
		if (!flag3)
		{
			Log.TraceTag(1884749u, Log.Category.Generic, Log.Level.Warning, "Translation service configuration problem: Web app {0} does not have an app management service application connection.", ((SPPersistedObject)webApp).Name);
			return false;
		}
		if (!webApp.UseClaimsAuthentication)
		{
			Log.TraceTag(1884750u, Log.Category.Generic, Log.Level.Warning, "Translation service configuration problem: Web app {0} is not configured for claims authentication.", ((SPPersistedObject)webApp).Name);
			return false;
		}
		return true;
	}
}
