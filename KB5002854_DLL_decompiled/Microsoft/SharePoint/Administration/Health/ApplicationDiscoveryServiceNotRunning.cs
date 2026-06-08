using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ApplicationDiscoveryServiceNotRunning : SPHealthAnalysisRule
{
	public override string Summary => string.Format(CultureInfo.CurrentCulture, SPResource.GetString("HealthRule_Summary_ApplicationDiscoveryServiceNotRunning", new object[0]), new object[1] { SPResource.GetString("TopologyServiceTypeName", new object[0]) });

	public override string Explanation
	{
		get
		{
			string text = SPResource.GetString("TopologyServiceTypeName", new object[0]);
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("HealthRule_Explanation_ApplicationDiscoveryServiceNotRunning", new object[0]), new object[2] { text, text });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ApplicationDiscoveryServiceNotRunning", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 142625L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			val.RepairAutomatically = false;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		SPTopologyWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPTopologyWebService>(SPConstants.DefaultLocalObjectName);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)value).Instances)
			{
				if ((int)((SPPersistedObject)item).Status == 0)
				{
					return (SPHealthCheckStatus)0;
				}
			}
		}
		return (SPHealthCheckStatus)1;
	}
}
