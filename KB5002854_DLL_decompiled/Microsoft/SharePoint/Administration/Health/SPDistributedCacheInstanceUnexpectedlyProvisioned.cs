using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheInstanceUnexpectedlyProvisioned : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_SPDistributedCacheInstanceUnexpectedlyProvisioned", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_SPDistributedCacheInstanceUnexpectedlyProvisioned", new object[0]);

	public override string Remedy
	{
		get
		{
			string format = SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_SPDistributedCacheInstanceUnexpectedlyProvisioned", new object[0]);
			return string.Format(CultureInfo.InvariantCulture, format, new object[1] { "Remove-SPDistributedCacheServiceInstance" });
		}
	}

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 799164L;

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
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPServer localOrThrow = SPServer.LocalOrThrow;
		SPFarm local = SPFarm.Local;
		SPDistributedCacheService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
		bool flag = (int)localOrThrow.Role == 5 || (int)localOrThrow.Role == 10 || (int)localOrThrow.Role == 4;
		bool flag2 = (int)localOrThrow.Role != 8;
		SPDistributedCacheServiceInstance value2 = ((SPPersistedObjectCollection<SPServiceInstance>)(object)localOrThrow.ServiceInstances).GetValue<SPDistributedCacheServiceInstance>();
		if (flag2 && (!((SPService)value).AutoProvision || !flag) && (SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(19210885u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "HealthRule SPDistributedCacheInstanceUnexpectedProvisioned failed on server '{0}'.", new object[1] { ((SPPersistedObject)localOrThrow).Name });
			return (SPHealthCheckStatus)1;
		}
		ULS.SendTraceTag(19210886u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "HealthRule SPDistributedCacheInstanceUnexpectedProvisioned passed");
		return (SPHealthCheckStatus)0;
	}
}
