using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server.Health;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MinCacheAgeZeroHealthRule : SPRepairableHealthAnalysisRule
{
	private string failureLog = string.Empty;

	public override string Explanation => failureLog;

	public override string Remedy => StringResourceManager.GetString("Health_MinCacheAgeZeroRuleRemedy");

	public override string Summary => StringResourceManager.GetString("Health_MinCacheAgeZeroRuleSummary");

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
			val.ServiceType = typeof(VisioGraphicsService);
			val.RepairAutomatically = false;
			return val;
		}
	}

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override long KnowledgeBaseArticleId => 142657L;

	public override SPHealthCheckStatus Check()
	{
		ULS.SendTraceTag(1650667825u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeZeroHealthRule::Check");
		failureLog = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(StringResourceManager.GetString("Health_MinCacheAgeZeroRuleExplanation"));
		int num = 0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667826u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeZeroHealthRule: Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (configurationManager.ServiceSettings.MinDiagramCacheAge == 0)
					{
						ULS.SendTraceTag(1650667827u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeZeroHealthRule::Check -Failure. {0}", ((SPPersistedObject)item).Name);
						stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
						{
							StringResourceManager.GetString("Health_MinCacheAgeZeroRuleFailed"),
							((SPPersistedObject)item).Name
						}));
						num = checked(num + 1);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1650667828u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MinCacheAgeZeroHealthRule::Check failed. {0}", ex.Message);
			throw;
		}
		if (num > 0)
		{
			failureLog = stringBuilder.ToString();
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667829u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeZeroHealthRule::Repair. Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (configurationManager.ServiceSettings.MinDiagramCacheAge == 0)
					{
						configurationManager.ServiceSettings.MinDiagramCacheAge = 5;
						configurationManager.SaveConfiguration();
						ULS.SendTraceTag(1650667830u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.High, "MinCacheAgeZeroHealthRule::Repair. Set MinDiagramCacheAge back to default for service app {0}", ((SPPersistedObject)item).Name);
					}
				}
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1650667831u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MinCacheAgeZeroHealthRule::Repair failed. {0}", ex.Message);
			result = (SPHealthRepairStatus)1;
		}
		return result;
	}
}
