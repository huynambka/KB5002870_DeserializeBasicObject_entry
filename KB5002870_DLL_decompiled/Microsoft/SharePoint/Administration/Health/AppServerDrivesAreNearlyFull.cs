using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AppServerDrivesAreNearlyFull : SPHealthAnalysisRule
{
	private List<DriveInfo> m_FailingDrives = new List<DriveInfo>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_AppServerDrivesAreNearlyFull", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DriveInfo failingDrife in m_FailingDrives)
			{
				stringBuilder.AppendFormat("{0} ({1} - {2}), ", failingDrife.VolumeLabel, Environment.MachineName, failingDrife.Name);
			}
			if (stringBuilder.Length > 2)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return SPResource.GetString("HealthRule_Explanation_AppServerDrivesAreNearlyFull", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_AppServerDrivesAreNearlyFull", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 142688L;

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
			return val;
		}
	}

	internal static List<DriveInfo> GetDrivesForValidation()
	{
		List<DriveInfo> list = new List<DriveInfo>();
		try
		{
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue("Software\\Microsoft\\Office Server\\16.0", "InstallPathRoot");
			DriveInfo item = new DriveInfo(Environment.ExpandEnvironmentVariables(localMachineRegistryValue));
			list.Add(item);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24924893u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Failure retrieving SharePoint installation path: {0}", new object[1] { ex.ToString() });
		}
		try
		{
			string localMachineRegistryValue2 = SPUtilityInternal.GetLocalMachineRegistryValue("Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "DataPath");
			DriveInfo dataPathDrive = new DriveInfo(Environment.ExpandEnvironmentVariables(localMachineRegistryValue2));
			if (!list.Exists((DriveInfo p) => p.Name == dataPathDrive.Name))
			{
				list.Add(dataPathDrive);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24924894u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Failure retrieving SharePoint data path: {0}", new object[1] { ex2.ToString() });
		}
		try
		{
			SPUsageManager child = ((SPPersistedObject)SPFarm.Local).GetChild<SPUsageManager>();
			string name = SPHttpUtility.NoEncode(child.UsageLogDir);
			DriveInfo usageLogsDrive = new DriveInfo(Environment.ExpandEnvironmentVariables(name));
			if (!list.Exists((DriveInfo p) => p.Name == usageLogsDrive.Name))
			{
				list.Add(usageLogsDrive);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(24924895u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Failure retrieving Usage Logs location: {0}", new object[1] { ex3.ToString() });
		}
		try
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			string name2 = SPHttpUtility.NoEncode(local.LogLocation);
			DriveInfo diagnosticLogsDrive = new DriveInfo(Environment.ExpandEnvironmentVariables(name2));
			if (!list.Exists((DriveInfo p) => p.Name == diagnosticLogsDrive.Name))
			{
				list.Add(diagnosticLogsDrive);
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(24924896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Failure retrieving Diagnostics Logs location: {0}", new object[1] { ex4.ToString() });
		}
		return list;
	}

	public override SPHealthCheckStatus Check()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		ulong num = default(ulong);
		if (!SPKernel32.TotalPhysicalMemory(ref num))
		{
			ULS.SendTraceTag(1714895219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Cannot get physical memory size. Using default");
			num = 10737418240uL;
		}
		ulong num2 = 1073741824uL;
		List<DriveInfo> drivesForValidation = GetDrivesForValidation();
		foreach (DriveInfo item in drivesForValidation)
		{
			try
			{
				if (item.IsReady && item.DriveType == DriveType.Fixed && (ulong)item.TotalFreeSpace < 4 * num2)
				{
					ULS.SendTraceTag(24924897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Failing drive {0} at {1}", new object[2] { item.Name, item.RootDirectory });
					m_FailingDrives.Add(item);
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(24924898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "IO Exception reading drive information: {0}", new object[1] { ex.ToString() });
			}
		}
		if (m_FailingDrives.Count != 0)
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}
}
