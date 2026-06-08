using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DatabasesAreOnAppServers : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_DatabasesAreOnAppServers", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_DatabasesAreOnAppServers", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_DatabasesAreOnAppServers", new object[1] { "https://go.microsoft.com/fwlink/?LinkID=119398" });

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)2;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override long KnowledgeBaseArticleId => 163444L;

	public override bool Enabled => false;

	public override SPHealthCheckStatus Check()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPServer local = SPServer.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		if ((int)local.Role == 4 || (int)local.Role == 3)
		{
			if ((int)local.Role == 3)
			{
				ULS.SendTraceTag(7905485u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			return (SPHealthCheckStatus)0;
		}
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)local.ServiceInstances)
		{
			SPDatabaseServiceInstance val = (SPDatabaseServiceInstance)(object)((item is SPDatabaseServiceInstance) ? item : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null && ((SPPersistedObjectCollection<SPDatabase>)(object)val.Databases).Count > 0)
			{
				return (SPHealthCheckStatus)1;
			}
		}
		return (SPHealthCheckStatus)0;
	}
}
