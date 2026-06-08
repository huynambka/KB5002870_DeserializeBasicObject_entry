using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheObjectEvicted : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_SPDistributedCacheObjectEvicted", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_SPDistributedCacheObjectEvicted", new object[0]);

	public override string Remedy => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_SPDistributedCacheObjectEvicted", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 224264L;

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
		if (SPDistributedCacheHealthRulesHelper.CheckIfObjectsGotEvicted())
		{
			ULS.SendTraceTag(1079193u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Rule SPDistributedCacheObjectEvicted failed.");
			SPServer local = SPServer.Local;
			ULSEvent.eventWSS_DistributedCacheItemsEviction.Send(((SPPersistedObject)local).Name);
			return (SPHealthCheckStatus)1;
		}
		ULS.SendTraceTag(1079194u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Rule SPDistributedCacheObjectEvicted passed.");
		return (SPHealthCheckStatus)0;
	}
}
