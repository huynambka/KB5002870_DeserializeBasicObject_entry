using System;
using System.IO;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal sealed class PcsOptions : IDisposable
{
	private const string m_schedulingEngineProcessExe = "schedengine.exe";

	private const string m_schedulingEngineProcessName = "schedengine";

	private PCSSettings m_currentPCSSettings = ProjectCalcService.DefaultPCSSettings;

	private ReaderWriterLockSlim m_settingsLock = new ReaderWriterLockSlim();

	private string m_localCacheStoreDirectory;

	private string m_diagnosticReplayDirectory;

	private string m_schedulingEngineProcessPath;

	private string m_schedulingEngineStableProcessPath;

	private int m_performanceCounterRefreshPeriodMillis;

	private int m_pingTimeoutInMilliseconds;

	private IRegisteredFarmChangeEvent m_registeredChangeEvent;

	private Guid m_calcServiceId;

	internal int MaximumWorkersCount => GetPCSSetting(PCSSettingKey.MaximumWorkersCount);

	internal int EditingSessionTimeout => GetPCSSetting(PCSSettingKey.EditingSessionTimeout);

	internal int MaximumSessionsPerUser => GetPCSSetting(PCSSettingKey.MaximumSessionsPerUser);

	internal int CachePersistence => GetPCSSetting(PCSSettingKey.CachePersistence);

	internal int MinimumMemoryRequired => GetPCSSetting(PCSSettingKey.MinimumMemoryRequired);

	internal int MaximumSessionLength => GetPCSSetting(PCSSettingKey.MaximumSessionLength);

	internal int RequestTimeLimits => GetPCSSetting(PCSSettingKey.RequestTimeLimits);

	internal int ResponseSizeLimits => GetPCSSetting(PCSSettingKey.ResponseSizeLimits);

	internal int MaximumProjectSize => GetPCSSetting(PCSSettingKey.MaximumProjectSize);

	internal string LocalCacheStoreDirectory => m_localCacheStoreDirectory;

	internal string DiagnosticReplayDirectory => m_diagnosticReplayDirectory;

	internal string SchedulingEngineProcessExe => "schedengine.exe";

	internal string SchedulingEngineProcessName => "schedengine";

	internal string SchedulingEngineProcessPath
	{
		get
		{
			Guid guid = new Guid("1B6A9729-D65F-4A1D-A5A5-B1EB46A77555");
			if (!SPKillSwitch.IsActivated(guid, "01/31/2018", "Project_ScheduleEngine"))
			{
				ULS.SendTraceTag(18416582u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "NewScheduleEngineKillSwitch is off, use new schedengine");
				return LatestSchedulingEngineProcessPath;
			}
			ULS.SendTraceTag(18416583u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "NewScheduleEngineKillSwitch is on, use stable schedengine");
			return StableSchedulingEngineProcessPath;
		}
	}

	internal string LatestSchedulingEngineProcessPath => m_schedulingEngineProcessPath;

	internal string StableSchedulingEngineProcessPath => m_schedulingEngineStableProcessPath;

	internal int PerformanceCounterRefreshPeriodMillis => m_performanceCounterRefreshPeriodMillis;

	internal int PingTimeoutInMilliseconds => m_pingTimeoutInMilliseconds;

	internal PcsOptions(ProjectCalcService calcService)
	{
		ULS.SendTraceTag(823896u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Creating the PCS Options");
		m_currentPCSSettings = calcService.Settings;
		m_localCacheStoreDirectory = GetLocalCacheStoreDirectory();
		m_diagnosticReplayDirectory = GetDiagnosticReplayDirectory();
		m_schedulingEngineProcessPath = GetBaseAddressPrefix();
		m_schedulingEngineStableProcessPath = Path.Combine(m_schedulingEngineProcessPath, "ProjectSchedEngineStable");
		m_performanceCounterRefreshPeriodMillis = 60000;
		m_pingTimeoutInMilliseconds = 1800000;
		m_calcServiceId = ((SPPersistedObject)calcService).Id;
		string name = "PCS Options";
		m_registeredChangeEvent = FarmChangeEvents.RegisterForObjectChanged(name, OnPCSSettingsChanged);
	}

	private string GetLocalCacheStoreDirectory()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
		string path = (string)registryKey.GetValue("InstallPath");
		return Path.Combine(path, "ProjectCalcService", "Data");
	}

	private string GetDiagnosticReplayDirectory()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
		string path = (string)registryKey.GetValue("InstallPath");
		return Path.Combine(path, "ProjectCalcService", "ReplayData");
	}

	private string GetBaseAddressPrefix()
	{
		string text = string.Empty;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
		{
			text = (string)registryKey.GetValue("BinPath");
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(823898u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "could not obtain bin path from the registry");
			}
		}
		return text;
	}

	private void OnPCSSettingsChanged(Guid objectId, SPPersistedObjectChangeEvent changeEvent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (!(objectId == m_calcServiceId) || (int)changeEvent != 1)
		{
			return;
		}
		using (new WriteLockWith(m_settingsLock))
		{
			PCSSettings settings = ProjectCalcService.Local.Settings;
			if (!m_currentPCSSettings.Equals(settings))
			{
				ULS.SendTraceTag(823899u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "pcs settings have changed");
				m_currentPCSSettings = settings;
				ULS.SendTraceTag(823900u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "pcs settings have been updated");
			}
		}
	}

	private int GetPCSSetting(PCSSettingKey settingKey)
	{
		int num = 0;
		using (new ReadLockWith(m_settingsLock))
		{
			return m_currentPCSSettings[settingKey.ToString()];
		}
	}

	public void Dispose()
	{
		if (m_registeredChangeEvent != null)
		{
			m_registeredChangeEvent.Unregister();
			m_registeredChangeEvent = null;
		}
		m_settingsLock.Dispose();
	}
}
