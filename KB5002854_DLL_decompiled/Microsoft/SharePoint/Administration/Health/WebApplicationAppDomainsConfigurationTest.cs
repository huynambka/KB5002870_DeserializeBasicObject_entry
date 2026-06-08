using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class WebApplicationAppDomainsConfigurationTest : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_WebApplicationAppDomainsConfigurationTest", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_WebApplicationAppDomainsConfigurationTest", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_WebApplicationAppDomainsConfigurationTest", new object[0]);

	public override long KnowledgeBaseArticleId => 272430L;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)4;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPWebService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPHealthCheckStatus val = (SPHealthCheckStatus)0;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException();
		}
		SPWebService contentService = SPWebService.ContentService;
		if ((SPPersistedObject)(object)contentService != (SPPersistedObject)null && contentService.SupportMultipleAppDomains)
		{
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
			{
				if (item.AlternateUrls.ResponseUrlCount > 1 && item.AlternateUrls.ResponseUrlCount != item.AppDomains.Count)
				{
					val = (SPHealthCheckStatus)1;
					break;
				}
			}
			if ((int)val != 1 && !local.AppDomainCollections.VerifyHealth())
			{
				val = (SPHealthCheckStatus)1;
			}
		}
		return val;
	}
}
