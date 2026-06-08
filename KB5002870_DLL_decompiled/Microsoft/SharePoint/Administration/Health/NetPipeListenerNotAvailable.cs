using System.Globalization;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Health;

internal sealed class NetPipeListenerNotAvailable : SPRepairableHealthAnalysisRule
{
	private readonly string serviceName = "NetPipeActivator";

	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "NetPipeHealthCheck_Summary", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "NetPipeHealthCheck_Explanation", new object[0]);

	public override string Remedy => SPResource.GetString(CultureInfo.CurrentCulture, "NetPipeHealthCheck_Remedy", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 623758L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			val.RepairAutomatically = true;
			if (SPGlobal.IsSPO)
			{
				val.Schedule = (SPHealthCheckSchedule)4;
			}
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		SPHealthCheckStatus val = (SPHealthCheckStatus)1;
		bool flag = default(bool);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			flag = SPAdvApi32.IsServiceRunning(serviceName);
		}
		else
		{
			administrationOperation.DoIsWindowsServiceRunning(serviceName, ref flag);
		}
		if (flag)
		{
			ULS.SendTraceTag(9244930u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)200, "The NetPipeActivator service is already running.");
			return (SPHealthCheckStatus)0;
		}
		ULS.SendTraceTag(9244931u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "The NetPipeActivator service is not running.");
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		SPHealthRepairStatus val = (SPHealthRepairStatus)1;
		bool flag = false;
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdvApi32.StartService(serviceName);
			flag = SPAdvApi32.IsServiceRunning(serviceName);
		}
		else
		{
			administrationOperation.DoStartWindowsService(serviceName);
			administrationOperation.DoIsWindowsServiceRunning(serviceName, ref flag);
		}
		if (flag)
		{
			ULS.SendTraceTag(9244932u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Successfully started the NetPipeActivator service.");
			return (SPHealthRepairStatus)0;
		}
		ULS.SendTraceTag(9244933u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Unable to start the NetPipeActivator service.");
		return (SPHealthRepairStatus)1;
	}
}
