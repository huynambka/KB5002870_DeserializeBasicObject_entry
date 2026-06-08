using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ReadOnlyDatabase : SPHealthAnalysisRule
{
	private List<string> m_listDatabase;

	public override string Summary => SPResource.GetString("HealthRule_Summary_ReadOnlyDatabase", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			if (m_listDatabase.Count > 0)
			{
				stringBuilder.Append(SPResource.GetString("HealthRule_Explanation_ReadOnlyDatabase", new object[0]));
				foreach (string item in m_listDatabase)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(item);
					if (flag)
					{
						flag = false;
					}
				}
			}
			return stringBuilder.ToString();
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ReadOnlyDatabase", new object[0]);

	public override long KnowledgeBaseArticleId => 142680L;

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

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckStatus Check()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		m_listDatabase = new List<string>();
		SPFarm local = SPFarm.Local;
		SPWebServiceCollection val = new SPWebServiceCollection(local);
		if (val != null)
		{
			foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
			{
				if (item.WebApplications == null)
				{
					continue;
				}
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
				{
					SPContentDatabaseCollection contentDatabases = item2.ContentDatabases;
					if (contentDatabases == null)
					{
						continue;
					}
					foreach (SPContentDatabase item3 in contentDatabases)
					{
						if (!((SPPersistedObject)(object)item3 == (SPPersistedObject)null) && ((SPDatabase)item3).IsReadOnly)
						{
							m_listDatabase.Add(((object)((SPDatabase)item3).ConnectionString).ToString());
						}
					}
				}
			}
		}
		if (m_listDatabase.Count > 0)
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}
}
