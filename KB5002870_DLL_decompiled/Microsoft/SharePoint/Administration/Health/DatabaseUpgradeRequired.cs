using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DatabaseUpgradeRequired : SPHealthAnalysisRule
{
	private List<SPDatabase> m_lstDatabaseTooOld = new List<SPDatabase>();

	private List<SPDatabase> m_lstDatabaseTooNew = new List<SPDatabase>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_DatabasesUpgradeRequired", new object[0]);

	public override long KnowledgeBaseArticleId => 142697L;

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (m_lstDatabaseTooOld.Count > 0)
			{
				stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_DatabasesUpgradeRequired1", new object[0]));
				int num = 0;
				foreach (SPDatabase item in m_lstDatabaseTooOld)
				{
					num++;
					if (num > 1)
					{
						stringBuilder.AppendLine(",");
					}
					stringBuilder.Append(((SPPersistedObject)item).Name);
					if (num == m_lstDatabaseTooOld.Count)
					{
						stringBuilder.AppendLine(".");
					}
				}
			}
			if (m_lstDatabaseTooNew.Count > 0)
			{
				stringBuilder.Append(SPResource.GetString("HealthRule_Explanation_DatabasesUpgradeRequired2", new object[0]));
				int num2 = 0;
				foreach (SPDatabase item2 in m_lstDatabaseTooNew)
				{
					num2++;
					if (num2 > 1)
					{
						stringBuilder.AppendLine(", ");
					}
					stringBuilder.Append(((SPPersistedObject)item2).Name);
					if (num2 == m_lstDatabaseTooNew.Count)
					{
						stringBuilder.AppendLine(".");
					}
				}
			}
			return stringBuilder.ToString();
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_DatabaseUpgradeRequired", new object[0]);

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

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
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Invalid comparison between Unknown and I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)
		{
			ULS.SendTraceTag(963013426u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning all databases on {0} for anything outside compatibility range.", new object[1] { ((SPPersistedObject)item).Name });
			SPDatabaseServiceInstanceCollection val = new SPDatabaseServiceInstanceCollection(item);
			foreach (SPDatabaseServiceInstance item2 in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val)
			{
				foreach (SPDatabase item3 in (SPPersistedObjectCollection<SPDatabase>)(object)item2.Databases)
				{
					if ((SPPersistedObject)(object)item3 == (SPPersistedObject)null)
					{
						continue;
					}
					ULS.SendTraceTag(963013427u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning the database, {0}, compatibility range.", new object[1] { ((SPPersistedObject)item3).Name });
					try
					{
						if (((SPPersistedUpgradableObject)item3).NeedsUpgrade && (int)((SPPersistedUpgradableObject)item3).IsBackwardsCompatible == 0)
						{
							ULS.SendTraceTag(1667445859u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "database [{0}] is too old.", new object[1] { ((SPPersistedObject)item3).Name });
							m_lstDatabaseTooOld.Add(item3);
						}
						else if ((int)((SPPersistedUpgradableObject)item3).IsBackwardsCompatible == 2)
						{
							ULS.SendTraceTag(1667445860u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "database [{0}] is too new.", new object[1] { ((SPPersistedObject)item3).Name });
							m_lstDatabaseTooNew.Add(item3);
						}
						else
						{
							ULS.SendTraceTag(1667445861u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "database [{0}] is up to date.", new object[1] { ((SPPersistedObject)item3).Name });
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(1731293046u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Failed to scan the database {0}. {1}", new object[2]
						{
							((SPPersistedObject)item3).Name,
							ex
						});
					}
				}
			}
		}
		if (m_lstDatabaseTooNew.Count <= 0 && m_lstDatabaseTooOld.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}
