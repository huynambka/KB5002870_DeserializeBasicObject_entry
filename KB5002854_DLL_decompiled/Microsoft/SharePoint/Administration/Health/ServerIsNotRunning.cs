using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ServerIsNotRunning : SPHealthAnalysisRule
{
	private const int s_HoursToDelay = 2;

	private List<SPServer> m_Failures;

	public override string Summary => SPResource.GetString("HealthRule_Summary_ServerIsNotRunning", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPServer failure in m_Failures)
			{
				stringBuilder.Append(((SPPersistedObject)failure).Name);
				stringBuilder.Append(", ");
			}
			if (stringBuilder.Length > 3)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return SPResource.GetString("HealthRule_Explanation_ServerIsNotRunning", new object[2]
			{
				stringBuilder.ToString(),
				2
			});
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ServerIsNotRunning", new object[1]
	{
		new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/FarmServers.aspx")
	});

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 142656L;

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
			val.RepairAutomatically = false;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1664573807u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Cannot connect to the local server farm.");
			throw new InvalidOperationException();
		}
		m_Failures = new List<SPServer>();
		SPServerCollection servers = local.Servers;
		ULS.SendTraceTag(1664573808u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Found {0} servers in the farm.", new object[1] { ((SPPersistedObjectCollection<SPServer>)(object)servers).Count });
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)servers)
		{
			ULS.SendTraceTag(1664573809u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Checking the server: {0}", new object[1] { ((SPPersistedObject)item).Name });
			if ((int)item.Role == 0)
			{
				continue;
			}
			using IEnumerator<SPJobHistory> enumerator2 = new SPJobHistoryEnumerator(local, (HistoryScope)1, ((SPPersistedObject)item).Id, 1u);
			if (enumerator2.MoveNext() && enumerator2.Current != null)
			{
				DateTime endTime = enumerator2.Current.EndTime;
				ULS.SendTraceTag(1664573810u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The server last completed a timer job at ", new object[1] { endTime.ToLocalTime().ToString() });
				if (endTime.ToLocalTime() < DateTime.Now.AddHours(-2.0))
				{
					m_Failures.Add(item);
				}
			}
			else
			{
				ULS.SendTraceTag(1664573811u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The server has no timer job history.");
				m_Failures.Add(item);
			}
		}
		if (m_Failures.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}
