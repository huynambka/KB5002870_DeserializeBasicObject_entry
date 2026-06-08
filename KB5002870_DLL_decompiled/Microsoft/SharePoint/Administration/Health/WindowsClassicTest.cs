using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class WindowsClassicTest : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_WindowsClassicTest", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_WindowsClassicTest", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_WindowsClassicTest", new object[0]);

	public override long KnowledgeBaseArticleId => 236865L;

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
			val.ServiceType = typeof(SPWebService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPHealthCheckStatus result = (SPHealthCheckStatus)0;
		bool flag = false;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException();
		}
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)new SPWebServiceCollection(local))
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				if (!item2.UseClaimsAuthentication && !(item2 is SPAdministrationWebApplication))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			result = (SPHealthCheckStatus)1;
		}
		return result;
	}
}
