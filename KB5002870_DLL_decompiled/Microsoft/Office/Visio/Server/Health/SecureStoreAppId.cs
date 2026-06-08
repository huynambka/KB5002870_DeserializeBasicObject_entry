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
public class SecureStoreAppId : SPHealthAnalysisRule
{
	private string failureLog = string.Empty;

	public override string Explanation => failureLog;

	public override string Remedy => StringResourceManager.GetString("Health_SecureStoreAppIdRuleRemedy");

	public override string Summary => StringResourceManager.GetString("Health_SecureStoreAppIdRuleSummary");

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

	public override SPHealthCategory Category => (SPHealthCategory)1;

	public override long KnowledgeBaseArticleId => 142617L;

	public override SPHealthCheckStatus Check()
	{
		ULS.SendTraceTag(1667970152u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "SecureStoreAppId::Check");
		failureLog = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(StringResourceManager.GetString("Health_SecureStoreAppIdRuleExplanation"));
		int num = 0;
		try
		{
			VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
			SPServiceApplicationCollection applications = ((SPService)value).Applications;
			if (applications != null)
			{
				foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
				{
					ULS.SendTraceTag(1667970153u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "SecureStoreAppId::Check. Checking service app {0}", ((SPPersistedObject)item).Name);
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)item).Name).ConfigurationManager;
					ULS.SendTraceTag(1701590116u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "SecureStoreAppId::Check. Received ConfigurationManager");
					string defaultSecureStoreTargetApplicationId = configurationManager.ServiceSettings.DefaultSecureStoreTargetApplicationId;
					if (string.IsNullOrEmpty(defaultSecureStoreTargetApplicationId))
					{
						ULS.SendTraceTag(1667970155u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Medium, "SecureStoreAppId::Check - Warning. Default secure store target application id doesn't exist for {0}", ((SPPersistedObject)item).Name);
						stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
						{
							StringResourceManager.GetString("Health_SecureStoreAppIdNotExistRuleFailed"),
							((SPPersistedObject)item).Name
						}));
						num = checked(num + 1);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667970156u, ULSCat.msoulscat_VSRV_Administration, ULSTraceLevel.Unexpected, "SecureStoreAppId::Check failed. {0}", ex.Message);
			throw;
		}
		if (num > 0)
		{
			failureLog = stringBuilder.ToString();
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}
}
