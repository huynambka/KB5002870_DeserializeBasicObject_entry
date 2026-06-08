using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheInstanceNotProvisioned : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_SPDistributedCacheInstanceNotProvisioned", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_SPDistributedCacheInstanceNotProvisioned", new object[0]);

	public override string Remedy
	{
		get
		{
			string format = SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_SPDistributedCacheInstanceNotProvisioned", new object[0]);
			return string.Format(CultureInfo.InvariantCulture, format, new object[1] { "Add-SPDistributedCacheServiceInstance" });
		}
	}

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 799585L;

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
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPFarm local = SPFarm.Local;
		SPServer localOrThrow = SPServer.LocalOrThrow;
		SPDistributedCacheService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
		SPDistributedCacheServiceInstance value2 = ((SPPersistedObjectCollection<SPServiceInstance>)(object)localOrThrow.ServiceInstances).GetValue<SPDistributedCacheServiceInstance>();
		if (((int)localOrThrow.Role == 5 || (int)localOrThrow.Role == 10 || (int)localOrThrow.Role == 4) && ((SPService)value).AutoProvision && ((SPPersistedObject)(object)value2 == (SPPersistedObject)null || (int)((SPPersistedObject)value2).Status == 1))
		{
			ULS.SendTraceTag(19210883u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "HealthRule SPDistributedCacheInstanceNotProvisioned failed on server '{0}'.", new object[1] { ((SPPersistedObject)localOrThrow).Name });
			return (SPHealthCheckStatus)1;
		}
		ULS.SendTraceTag(19210884u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "HealthRule SPDistributedCacheInstanceNotProvisioned passed.");
		return (SPHealthCheckStatus)0;
	}
}
