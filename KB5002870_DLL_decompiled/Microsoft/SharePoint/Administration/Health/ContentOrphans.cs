using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ContentOrphans : SPRepairableHealthAnalysisRule
{
	private List<SPContentDatabase> m_Databases = new List<SPContentDatabase>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_ContentOrphan", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPContentDatabase database in m_Databases)
			{
				stringBuilder.AppendFormat("{0} on {1}, ", ((SPPersistedObject)database).Name, ((SPDatabase)database).ServiceInstance.NormalizedDataSource);
			}
			stringBuilder.Remove(stringBuilder.Length - 2, 2);
			return SPResource.GetString("HealthRule_Explanation_ContentOrphan", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ContentOrphan", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 142694L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)4;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			val.RepairAutomatically = false;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPFarm local = SPFarm.Local;
		SPWebServiceCollection val = new SPWebServiceCollection(local);
		if (val != null)
		{
			uint num = default(uint);
			foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
			{
				if (item.WebApplications == null)
				{
					continue;
				}
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
				{
					foreach (SPContentDatabase contentDatabase in item2.ContentDatabases)
					{
						ULS.SendTraceTag(959866678u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "Detecting orphaned content in content database {0}...", new object[1] { ((SPPersistedObject)contentDatabase).Name });
						contentDatabase.RepairCore(false, false, ref num);
						if (num != 0 && !m_Databases.Contains(contentDatabase))
						{
							m_Databases.Add(contentDatabase);
						}
					}
				}
			}
		}
		if (m_Databases.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		foreach (SPContentDatabase database in m_Databases)
		{
			try
			{
				ULS.SendTraceTag(959866679u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "Deleting orphaned content in content database {0}...", new object[1] { ((SPPersistedObject)database).Name });
				database.Repair(true);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(959866680u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex, "An error occured while repairing content db orphans in {1}: {0}", new object[2]
				{
					ex.ToString(),
					((SPPersistedObject)database).Name
				});
				result = (SPHealthRepairStatus)1;
			}
		}
		return result;
	}
}
