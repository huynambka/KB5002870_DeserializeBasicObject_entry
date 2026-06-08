using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("6E6CD7A0-736B-437B-A1CA-DCF0EAEA84D0")]
internal sealed class SPIisWebServiceSettingsJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPIisWebServiceSettings m_IisWebServiceSettings;

	private static readonly object s_SynchronizationLock = new object();

	public override string DisplayName => SPResource.GetString("WebSvc_IisWebServiceSettingsJobTitle");

	public override string Description => SPResource.GetString("WebSvc_IisWebServiceSettingsJobDescription");

	public SPIisWebServiceSettingsJobDefinition()
	{
	}

	private SPIisWebServiceSettingsJobDefinition(string name, SPService parentService, SPIisWebServiceSettings iisWebServiceSettings)
		: base(name, parentService, null, SPJobLockType.None)
	{
		if (null == iisWebServiceSettings)
		{
			throw new ArgumentNullException("iisWebServiceSettings");
		}
		m_IisWebServiceSettings = iisWebServiceSettings;
	}

	public static void ScheduleNowAndWait(SPIisWebServiceSettings iisWebServiceSettings)
	{
		ULS.SendTraceTag(1718039668u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling iis web service settings provisioning job.");
		SPJobDefinition sPJobDefinition = ScheduleNow(iisWebServiceSettings);
		if (null != sPJobDefinition && !SPManager.PeekIsUpgradeRunning())
		{
			ULS.SendTraceTag(1718039669u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Waiting for iis web service settings provisioning job to complete.");
			sPJobDefinition.WaitForCompletion(TimeSpan.FromMinutes(30.0));
			ULS.SendTraceTag(1718039670u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for the iis web service settings provisioning job to complete.");
		}
	}

	public static SPJobDefinition ScheduleNow(SPIisWebServiceSettings iisWebServiceSettings)
	{
		if (null == iisWebServiceSettings)
		{
			throw new ArgumentNullException("iisWebServiceSettings");
		}
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			return null;
		}
		SPService timerService = local.TimerService;
		if (null == timerService)
		{
			return null;
		}
		string jobName = GetJobName(iisWebServiceSettings);
		SPIisWebServiceSettingsJobDefinition value = timerService.JobDefinitions.GetValue<SPIisWebServiceSettingsJobDefinition>(jobName);
		if (null != value)
		{
			try
			{
				value.Delete();
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1681078113u, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior IIS Web Service Settings job '{0}'", jobName);
			}
		}
		value = new SPIisWebServiceSettingsJobDefinition(jobName, timerService, iisWebServiceSettings);
		value.Schedule = new SPOneTimeSchedule(DateTime.Now);
		value.Update(ensure: true);
		return value;
	}

	private static string GetJobName(SPIisWebServiceSettings iisWebServiceSettings)
	{
		if (null == iisWebServiceSettings)
		{
			throw new ArgumentNullException("iisWebServiceSettings");
		}
		return iisWebServiceSettings.Id.ToString();
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			ExecuteLocal(m_IisWebServiceSettings);
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSSJobExecutionFailed.Send(DisplayName, base.Id.ToString(), ex.Message);
			ULS.SendExceptionTag(1681078116u, ULSCat.msoulscat_WSS_Topology, ex);
			throw;
		}
	}

	internal static void ExecuteLocal(SPIisWebServiceSettings settings)
	{
		ULS.SendTraceTag(1681078114u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating local IIS web service site settings");
		lock (s_SynchronizationLock)
		{
			settings.UpdateLocal();
		}
	}
}
