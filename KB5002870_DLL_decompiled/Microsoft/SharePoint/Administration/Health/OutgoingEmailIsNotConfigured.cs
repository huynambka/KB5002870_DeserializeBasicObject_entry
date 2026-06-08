using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class OutgoingEmailIsNotConfigured : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_OutgoingEmailIsNotConfigured", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_OutgoingEmailIsNotConfigured", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_OutgoingEmailIsNotConfigured", new object[1]
	{
		new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/globalemailconfig.aspx")
	});

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 142684L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)2;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		if (!((SPPersistedObject)(object)((SPWebApplication)local).OutboundMailServiceInstance != (SPPersistedObject)null))
		{
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)
			{
				if ((SPPersistedObject)(object)item.OutboundMailServiceInstance == (SPPersistedObject)null)
				{
					return (SPHealthCheckStatus)1;
				}
			}
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)0;
	}
}
