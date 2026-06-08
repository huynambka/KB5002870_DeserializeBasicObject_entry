using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ContentDatabaseCorruption : SPHealthAnalysisRule
{
	private StringBuilder m_sbInfo;

	public override string Summary => SPResource.GetString("HealthRule_Summary_ContentDatabaseCorruption", new object[0]);

	public override string Explanation
	{
		get
		{
			if (m_sbInfo != null)
			{
				return m_sbInfo.ToString();
			}
			return string.Empty;
		}
	}

	public override string Remedy => string.Empty;

	public override long KnowledgeBaseArticleId => 142689L;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)2;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPWebService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		m_sbInfo = new StringBuilder();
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
						if (!((SPPersistedObject)(object)item3 == (SPPersistedObject)null))
						{
							SPContentDatabaseIntegrity val2 = new SPContentDatabaseIntegrity(item3.WebApplication, item3, true, SPManager.Instance.Log);
							val2.Check(true);
							if (val2.TestResults.Count > 0)
							{
								m_sbInfo.AppendLine(val2.GetResult());
							}
						}
					}
				}
			}
		}
		if (m_sbInfo.Length == 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}
