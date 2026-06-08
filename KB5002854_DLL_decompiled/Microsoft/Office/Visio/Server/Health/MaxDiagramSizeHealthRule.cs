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
public class MaxDiagramSizeHealthRule : SPRepairableHealthAnalysisRule
{
	private string failureLog = string.Empty;

	public override string Explanation => failureLog;

	public override string Remedy => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Health_MaxDiagramSizeRuleRemedy"), new object[1] { 25 });

	public override string Summary => StringResourceManager.GetString("Health_MaxDiagramSizeRuleSummary");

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

	public override long KnowledgeBaseArticleId => 142658L;

	public override SPHealthCheckStatus Check()
	{
		ULS.SendTraceTag(1650667630u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxDiagramSizeHealthRule::Check");
		failureLog = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Health_MaxDiagramSizeRuleExplanation"), new object[1] { 25 }));
		int num = 0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667631u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxDiagramSizeHealthRule: Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (26214400 < configurationManager.ServiceSettings.MaxDiagramSize)
					{
						ULS.SendTraceTag(1650667632u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxDiagramSizeHealthRule::Check -Warning. {0}", ((SPPersistedObject)item).Name);
						stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
						{
							StringResourceManager.GetString("Health_MaxDiagramSizeRuleFailed"),
							((SPPersistedObject)item).Name
						}));
						num = checked(num + 1);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1650667633u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MaxDiagramSizeHealthRule::Check failed. {0}", ex.Message);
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
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1650667634u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "MaxDiagramSizeHealthRule::Repair. Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					if (26214400 < configurationManager.ServiceSettings.MaxDiagramSize)
					{
						configurationManager.ServiceSettings.MaxDiagramSize = 26214400L;
						configurationManager.SaveConfiguration();
						ULS.SendTraceTag(1650667635u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.High, "MaxDiagramSizeHealthRule::Repair. Set MaxDiagramSize back to default for service app {0}", ((SPPersistedObject)item).Name);
					}
				}
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1650667636u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "MaxDiagramSizeHealthRule::Repair failed. {0}", ex.Message);
			result = (SPHealthRepairStatus)1;
		}
		return result;
	}
}
