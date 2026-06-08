using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DatabaseUpgradeRecommended : SPHealthAnalysisRule
{
	private List<SPDatabase> m_lstDatabase = new List<SPDatabase>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_DatabasesUpgradeRecommended", new object[0]);

	public override bool Enabled => false;

	public override long KnowledgeBaseArticleId => 142697L;

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (m_lstDatabase.Count > 0)
			{
				stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_DatabasesUpgradeRecommended", new object[0]));
				int num = 0;
				foreach (SPDatabase item in m_lstDatabase)
				{
					num++;
					if (num > 1)
					{
						stringBuilder.AppendLine(",");
					}
					stringBuilder.Append(((SPPersistedObject)item).Name);
					if (num == m_lstDatabase.Count)
					{
						stringBuilder.AppendLine(".");
					}
				}
			}
			return stringBuilder.ToString();
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_DatabaseUpgradeRecommended", new object[0]);

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)
		{
			ULS.SendTraceTag(963013424u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning all databases on {0} for anything outside compatibility range.", new object[1] { ((SPPersistedObject)item).Name });
			SPDatabaseServiceInstanceCollection val = new SPDatabaseServiceInstanceCollection(item);
			foreach (SPDatabaseServiceInstance item2 in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val)
			{
				foreach (SPDatabase item3 in (SPPersistedObjectCollection<SPDatabase>)(object)item2.Databases)
				{
					if ((SPPersistedObject)(object)item3 == (SPPersistedObject)null)
					{
						continue;
					}
					ULS.SendTraceTag(963013425u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning the database, {0}, compatibility range.", new object[1] { ((SPPersistedObject)item3).Name });
					try
					{
						if (((SPPersistedUpgradableObject)item3).NeedsUpgrade && (int)((SPPersistedUpgradableObject)item3).IsBackwardsCompatible == 1)
						{
							m_lstDatabase.Add(item3);
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(1731293045u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Failed to scan the database {0}. {1}", new object[2]
						{
							((SPPersistedObject)item3).Name,
							ex
						});
					}
				}
			}
		}
		if (m_lstDatabase.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}
