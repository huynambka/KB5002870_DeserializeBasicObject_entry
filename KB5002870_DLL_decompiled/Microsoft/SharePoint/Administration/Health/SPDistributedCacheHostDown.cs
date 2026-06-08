using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheHostDown : SPRepairableHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_SPDistributedCacheHostDown", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_SPDistributedCacheHostDown", new object[0]);

	public override string Remedy => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_SPDistributedCacheHostDown", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 224174L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPDistributedCacheService);
			val.RepairAutomatically = true;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPServer local = SPServer.Local;
		if (SPDistributedCacheHealthRulesHelper.IsCacheHostRunningStatusOutOfSync(false))
		{
			ULS.SendTraceTag(909836u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "HealthRule SPDistributedCacheHostOutOfSync failed for '{0}'.", new object[1] { ((SPPersistedObject)local).Name });
			return (SPHealthCheckStatus)1;
		}
		ULS.SendTraceTag(909837u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "HealthRule SPDistributedCacheHostOutOfSync passed for '{0}'", new object[1] { ((SPPersistedObject)local).Name });
		return (SPHealthCheckStatus)0;
	}

	public override SPHealthRepairStatus Repair()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPServer local = SPServer.Local;
		if (SPDistributedCacheHealthRulesHelper.RepairCacheHostRunningStatus())
		{
			ULS.SendTraceTag(909838u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Repair of SPDistributedCacheHostOutOfSync succeeded for '{0}'.", new object[1] { ((SPPersistedObject)local).Name });
			return (SPHealthRepairStatus)0;
		}
		ULS.SendTraceTag(909839u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Repair SPDistributedCacheHostOutOfSync failed for '{0}'", new object[1] { ((SPPersistedObject)local).Name });
		ULSEvent.eventWSS_DistributedCacheHostIsDown.Send(((SPPersistedObject)local).Name);
		return (SPHealthRepairStatus)1;
	}
}
