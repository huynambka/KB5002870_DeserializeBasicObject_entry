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
public class MaxCacheAgeHealthRule : SPRepairableHealthAnalysisRule
{
	private string failureLog = string.Empty;

	public override string Explanation => failureLog;

	public override string Remedy => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Health_MaxCacheAgeRuleRemedy"), new object[1] { 60 });

	public override string Summary => StringResourceManager.GetString("Health_MaxCacheAgeRuleSummary");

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

	public override long KnowledgeBaseArticleId => 142660L;

	public override SPHealthCheckStatus Check()
	{
		ULS.SendTraceTag(1650667623u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxCacheAgeHealthRule::Check");
		failureLog = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Health_MaxCacheAgeRuleExplanation"), new object[1] { 60 }));
		int num = 0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667624u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxCacheAgeHealthRule: Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (60 < configurationManager.ServiceSettings.MaxDiagramCacheAge)
					{
						ULS.SendTraceTag(1650667625u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxCacheAgeHealthRule::Check - Warning. {0}", ((SPPersistedObject)item).Name);
						stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
						{
							StringResourceManager.GetString("Health_MaxCacheAgeRuleFailed"),
							((SPPersistedObject)item).Name
						}));
						num = checked(num + 1);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1650667626u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MaxCacheAgeHealthRule::Check failed. {0}", ex.Message);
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
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667627u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxCacheAgeHealthRule::Repair. Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (60 < configurationManager.ServiceSettings.MaxDiagramCacheAge)
					{
						configurationManager.ServiceSettings.MaxDiagramCacheAge = 60;
						configurationManager.SaveConfiguration();
						ULS.SendTraceTag(1650667628u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.High, "MaxCacheAgeHealthRule::Repair. Set MinDiagramCacheAge back to default for service app {0}", ((SPPersistedObject)item).Name);
					}
				}
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1650667629u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MaxCacheAgeHealthRule::Repair failed. {0}", ex.Message);
			result = (SPHealthRepairStatus)1;
		}
		return result;
	}
}
