using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheHostApproachingThrottling : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_SPDistributedCacheHostApproachingThrottling", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_SPDistributedCacheHostApproachingThrottling", new object[0]);

	public override string Remedy => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_SPDistributedCacheHostApproachingThrottling", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 224261L;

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
		uint num = 0u;
		num = SPDistributedCacheHealthRulesHelper.GetMemoryLoad();
		if (num >= local.CacheHostApproachingThrottlingThresholdPercentage)
		{
			ULS.SendTraceTag(2451657u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Rule SPDistributedCacheHostApproachingThrottling failed for '{0}' , memory usage is '{1}'", new object[2]
			{
				((SPPersistedObject)local).Name,
				num
			});
			ULSEvent.eventWSS_DistributedCacheItemsWillSoonEvict.Send(((SPPersistedObject)local).Name);
			return (SPHealthCheckStatus)1;
		}
		ULS.SendTraceTag(2451658u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Rule SPDistributedCacheHostApproachingThrottling passed for '{0}' , memory usage is '{1}'", new object[2]
		{
			((SPPersistedObject)local).Name,
			num
		});
		return (SPHealthCheckStatus)0;
	}
}
