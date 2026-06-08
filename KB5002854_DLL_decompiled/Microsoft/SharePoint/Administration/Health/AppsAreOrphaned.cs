using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AppsAreOrphaned : SPRepairableHealthAnalysisRule
{
	private List<SPContentDatabase> m_Databases = new List<SPContentDatabase>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_AppOrphan", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_AppOrphan", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_AppOrphan", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 252685L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)3;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			val.RepairAutomatically = false;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPFarm local = SPFarm.Local;
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		SPWebServiceCollection val = new SPWebServiceCollection(local);
		if (val != null)
		{
			foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
			{
				if (item.WebApplications != null)
				{
					foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
					{
						foreach (SPContentDatabase contentDatabase in item2.ContentDatabases)
						{
							ULS.SendTraceTag(2242644u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Detecting orphaned app instances in content database {0}...", new object[1] { ((SPPersistedObject)contentDatabase).Name });
							try
							{
								IList<Tuple<Guid, Guid>> list2 = SPApp.SuperuserDetectOrphans(((SPDatabase)contentDatabase).SqlSession, ((SPPersistedObject)contentDatabase).Id);
								if (list2.Count > 0)
								{
									list.Add(contentDatabase);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(2242645u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Failure Detecting orphaned app instances in content database {0}: {1}", new object[2]
								{
									((SPPersistedObject)contentDatabase).Name,
									ex.ToString()
								});
								list.Add(contentDatabase);
							}
						}
					}
				}
				else
				{
					ULS.SendTraceTag(2242646u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Web service '{0}' does not have web application collection. Skipping App orphan detection.", new object[1] { ((SPPersistedObject)item).Name });
				}
			}
		}
		else
		{
			ULS.SendTraceTag(2242647u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Farm doesn't have a web service collection. Skipping App orphan detection.");
		}
		m_Databases = list;
		if (m_Databases.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		IList<SPContentDatabase> databases = m_Databases;
		IList<bool> list = default(IList<bool>);
		foreach (SPContentDatabase item in databases)
		{
			try
			{
				ULS.SendTraceTag(2242648u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Repairing orphaned apps in content database {0}...", new object[1] { ((SPPersistedObject)item).Name });
				SPApp.SuperuserUninstallOrphans(((SPDatabase)item).SqlSession, ((SPPersistedObject)item).Id, ref list);
				foreach (bool item2 in list)
				{
					if (!item2)
					{
						result = (SPHealthRepairStatus)1;
					}
				}
				ULS.SendTraceTag(2242649u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Repaired orphaned apps in content database {0}...", new object[1] { ((SPPersistedObject)item).Name });
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2242650u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex, "An error occured while repairing app orphans in content database {1}: {0}", new object[2]
				{
					ex.ToString(),
					((SPPersistedObject)item).Name
				});
				result = (SPHealthRepairStatus)1;
			}
		}
		return result;
	}
}
