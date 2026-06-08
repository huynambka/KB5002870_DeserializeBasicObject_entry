using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheHostDisabled : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_SPDistributedCacheHostDisabled", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_SPDistributedCacheHostDisabled", new object[0]);

	public override string Remedy => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_SPDistributedCacheHostDisabled", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 3136960L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPServer localOrThrow = SPServer.LocalOrThrow;
		SPDistributedCacheServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)localOrThrow.ServiceInstances).GetValue<SPDistributedCacheServiceInstance>();
		if ((int)localOrThrow.Role == 8 && (SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 1)
		{
			ULS.SendTraceTag(2494985u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "HealthRule SPDistributedCacheHostDisabled failed with '{0}'.", new object[1] { ((SPPersistedObject)localOrThrow).Name });
			return (SPHealthCheckStatus)1;
		}
		ULS.SendTraceTag(2494986u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "HealthRule SPDistributedCacheHostDisabled passed for '{0}'", new object[1] { ((SPPersistedObject)localOrThrow).Name });
		return (SPHealthCheckStatus)0;
	}
}
