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
public class MinCacheAgeHealthRule : SPRepairableHealthAnalysisRule
{
	private string failureLog = string.Empty;

	public override string Explanation => failureLog;

	public override string Remedy => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Health_MinCacheAgeRuleRemedy"), new object[1] { 3 });

	public override string Summary => StringResourceManager.GetString("Health_MinCacheAgeRuleSummary");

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
			val.ServiceType = typeof(VisioGraphicsService);
			val.RepairAutomatically = false;
			return val;
		}
	}

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override long KnowledgeBaseArticleId => 142659L;

	public override SPHealthCheckStatus Check()
	{
		ULS.SendTraceTag(1650667637u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeHealthRule::Check");
		failureLog = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Health_MinCacheAgeRuleExplanation"), new object[1] { 3 }));
		int num = 0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667638u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeHealthRule: Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (3 > configurationManager.ServiceSettings.MinDiagramCacheAge && 0 < configurationManager.ServiceSettings.MinDiagramCacheAge)
					{
						ULS.SendTraceTag(1650667639u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeHealthRule::Check -Warning. {0}", ((SPPersistedObject)item).Name);
						stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
						{
							StringResourceManager.GetString("Health_MinCacheAgeRuleFailed"),
							((SPPersistedObject)item).Name
						}));
						num = checked(num + 1);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1650667640u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MinCacheAgeHealthRule::Check failed. {0}", ex.Message);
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
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667641u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MinCacheAgeHealthRule::Repair. Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (3 > configurationManager.ServiceSettings.MinDiagramCacheAge && 0 < configurationManager.ServiceSettings.MinDiagramCacheAge)
					{
						configurationManager.ServiceSettings.MinDiagramCacheAge = 5;
						configurationManager.SaveConfiguration();
						ULS.SendTraceTag(1650667642u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.High, "MinCacheAgeHealthRule::Repair. Set MinDiagramCacheAge back to default for service app {0}", ((SPPersistedObject)item).Name);
					}
				}
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1650667824u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MinCacheAgeHealthRule::Repair failed. {0}", ex.Message);
			result = (SPHealthRepairStatus)1;
		}
		return result;
	}
}
