using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AppServerDrivesAreNearlyFullWarning : SPHealthAnalysisRule
{
	private List<DriveInfo> m_FailingDrives = new List<DriveInfo>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_AppServerDrivesAreNearlyFullWarning", new object[0]);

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
			return SPResource.GetString("HealthRule_Explanation_AppServerDrivesAreNearlyFullWarning", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_AppServerDrivesAreNearlyFull", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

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

	public override SPHealthCheckStatus Check()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		ulong num = default(ulong);
		if (!SPKernel32.TotalPhysicalMemory(ref num))
		{
			ULS.SendTraceTag(1714895221u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Cannot get physical memory size. Using default");
			num = 10737418240uL;
		}
		ulong num2 = 1073741824uL;
		List<DriveInfo> drivesForValidation = AppServerDrivesAreNearlyFull.GetDrivesForValidation();
		foreach (DriveInfo item in drivesForValidation)
		{
			try
			{
				if (item.IsReady && item.DriveType == DriveType.Fixed && (ulong)item.TotalFreeSpace >= 4 * num2 && (ulong)item.TotalFreeSpace < 10 * num2)
				{
					ULS.SendTraceTag(24924899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Failing drive {0} at {1}", new object[2] { item.Name, item.RootDirectory });
					m_FailingDrives.Add(item);
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(24924928u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "IO Exception reading drive information: {0}", new object[1] { ex.ToString() });
			}
		}
		if (m_FailingDrives.Count != 0)
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}
}
