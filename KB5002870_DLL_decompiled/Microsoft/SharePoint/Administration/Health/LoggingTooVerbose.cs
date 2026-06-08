using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class LoggingTooVerbose : SPRepairableHealthAnalysisRule
{
	private List<SPDiagnosticsCategory> m_listCategories = new List<SPDiagnosticsCategory>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_LoggingTooVerbose", new object[0]);

	public override string Explanation
	{
		get
		{
			string result = string.Empty;
			bool flag = true;
			if (m_listCategories.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPDiagnosticsCategory listCategory in m_listCategories)
				{
					if (!flag)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(((SPDiagnosticsItem)listCategory).LocalizedName);
					if (flag)
					{
						flag = false;
					}
				}
				result = SPResource.GetString("HealthRule_Explanation_LoggingTooVerbose", new object[1] { stringBuilder.ToString() });
			}
			return result;
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_LoggingTooVerbose", new object[0]);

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

	public override long KnowledgeBaseArticleId => 142622L;

	public override SPHealthCheckStatus Check()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1667643252u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)50, "running LoggingTooVerbose health rule");
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		foreach (SPDiagnosticsServiceBase allDiagnosticsService in SPDiagnosticsService.GetAllDiagnosticsServices(SPFarm.Local))
		{
			foreach (SPDiagnosticsArea area in allDiagnosticsService.Areas)
			{
				foreach (SPDiagnosticsCategory category in area.Categories)
				{
					if ((int)category.TraceSeverity >= 100)
					{
						m_listCategories.Add(category);
					}
				}
			}
		}
		ULS.SendTraceTag(1667643253u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)50, "found {0} verbose categories", new object[1] { m_listCategories.Count });
		if (m_listCategories.Count > 0)
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1667643254u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "attempting repair");
		List<SPDiagnosticsServiceBase> list = new List<SPDiagnosticsServiceBase>();
		foreach (SPDiagnosticsCategory listCategory in m_listCategories)
		{
			listCategory.TraceSeverity = listCategory.DefaultTraceSeverity;
			if (!list.Contains(listCategory.Area.DiagnosticsService))
			{
				list.Add(listCategory.Area.DiagnosticsService);
			}
		}
		foreach (SPDiagnosticsServiceBase item in list)
		{
			((SPPersistedObject)item).Update();
		}
		ULS.SendTraceTag(1667643255u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)50, "repair succeeded");
		return (SPHealthRepairStatus)0;
	}
}
