using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ContentDbsAreTooLarge : SPRepairableHealthAnalysisRule
{
	private const int s_MaxSizeInGB = 100;

	private List<SPDatabase> m_Databases = new List<SPDatabase>();

	private static readonly Guid ExplanationFormattingKillSwitch = new Guid("538fc4e5-2004-49c3-98a0-1e5e63f84a36");

	public override string Summary => SPResource.GetString("HealthRule_Summary_ContentDbsAreTooLarge", new object[0]);

	public override string Explanation
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPContentDatabase database in m_Databases)
			{
				SPContentDatabase val = database;
				if (!SPKillSwitch.IsActivated(ExplanationFormattingKillSwitch, "11/28/2017", " Separating each content database with a newline instead of a comma"))
				{
					stringBuilder.AppendFormat("\n{0} on {1}", ((SPPersistedObject)val).Name, ((SPDatabase)val).ServiceInstance.NormalizedDataSource);
				}
				else
				{
					stringBuilder.AppendFormat("{0} on {1}, ", ((SPPersistedObject)val).Name, ((SPDatabase)val).ServiceInstance.NormalizedDataSource);
				}
			}
			if (stringBuilder.Length > 2)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return SPResource.GetString("HealthRule_Explanation_ContentDbsAreTooLarge", new object[2]
			{
				stringBuilder.ToString(),
				100
			});
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ContentDbsAreTooLarge", new object[1] { string.Concat(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/cntdbadm.aspx".Substring(1)) });

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 142693L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)new SPWebServiceCollection(SPFarm.Local))
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				ULS.SendTraceTag(959866681u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning all databases in the web application {0} for their size.", new object[1] { ((SPPersistedObject)item2).Name });
				foreach (SPContentDatabase contentDatabase in item2.ContentDatabases)
				{
					CheckDb((SPDatabase)(object)contentDatabase);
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		foreach (SPContentDatabase database in m_Databases)
		{
			SPContentDatabase val = database;
			try
			{
				((SPPersistedObject)val).Status = (SPObjectStatus)2;
				((SPPersistedObject)val).Update();
			}
			catch (Exception ex)
			{
				result = (SPHealthRepairStatus)1;
				ULS.SendExceptionTag(959866721u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex, "An error occured while updating the site count limit for {0}.", new object[1] { ((SPPersistedObject)val).Name });
			}
		}
		return result;
	}

	private void CheckDb(SPDatabase db)
	{
		if ((SPPersistedObject)(object)db == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1681422899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "The database passed into CheckDb was null.  The size of this database will not be checked at this time.");
			return;
		}
		ULS.SendTraceTag(1681422900u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Checking the size of the database, {0}.", new object[1] { SqlSession.GetConnectionStringForLogging(((object)db.ConnectionString).ToString()) });
		double num2 = default(double);
		double num = default(double);
		if (SPDatabase.GetDatabaseSpaceInMB(db, ref num, ref num2))
		{
			num /= 1024.0;
			if (num > 100.0)
			{
				m_Databases.Add(db);
			}
		}
	}
}
