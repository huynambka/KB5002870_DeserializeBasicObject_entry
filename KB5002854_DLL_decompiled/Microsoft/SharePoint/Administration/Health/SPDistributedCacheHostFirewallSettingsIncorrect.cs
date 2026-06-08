using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheHostFirewallSettingsIncorrect : SPRepairableHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_SPDistributedCacheHostFirewallSettingsIncorrect", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_SPDistributedCacheHostFirewallSettingsIncorrect", new object[0]);

	public override string Remedy => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_SPDistributedCacheHostFirewallSettingsIncorrect", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 224259L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)1;
			val.RepairAutomatically = true;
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
		if (SPDistributedCacheHealthRulesHelper.IsFirewallRulesEnabled())
		{
			ULS.SendTraceTag(909840u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Health Rule SPDistributedCacheHostFirewallSettingsIncorrect passed for '{0}'", new object[1] { ((SPPersistedObject)local).Name });
			return (SPHealthCheckStatus)0;
		}
		ULS.SendTraceTag(909841u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health Rule SPDistributedCacheHostFirewallSettingsIncorrect failed for '{0}'", new object[1] { ((SPPersistedObject)local).Name });
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPServer local = SPServer.Local;
		if (SPDistributedCacheHealthRulesHelper.RepairFirewallRules())
		{
			ULS.SendTraceTag(909842u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Repair SPDistributedCacheHostFirewallSettingsIncorrect passed for '{0}'", new object[1] { ((SPPersistedObject)local).Name });
			return (SPHealthRepairStatus)0;
		}
		ULS.SendTraceTag(909843u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Repair SPDistributedCacheHostFirewallSettingsIncorrect failed for '{0}'", new object[1] { ((SPPersistedObject)local).Name });
		return (SPHealthRepairStatus)1;
	}
}
