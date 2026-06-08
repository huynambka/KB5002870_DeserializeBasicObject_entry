using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Security.SandboxLogging;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities;

internal class CsiServerSandbox : IDisposable
{
	private const int MAX_SANDBOX_USAGE = 32;

	private const int MAXLIFETIMEINMINUTES = 2;

	private DateTime m_startingTime;

	private int m_usageCount;

	private int m_maxNumberOfUsage;

	private int m_maxLifeTimeInMinutes;

	private static SecurityIdentifier s_wssWgpSid;

	private SandboxCommunicator m_communicator;

	private Sandbox m_sandbox;

	private Process m_sandboxProcess;

	private static SecurityIdentifier WssWgpSid
	{
		get
		{
			if (s_wssWgpSid == null)
			{
				NTAccount nTAccount = new NTAccount(SPConstants.WorkerProcessGroupName);
				s_wssWgpSid = nTAccount.Translate(typeof(SecurityIdentifier)) as SecurityIdentifier;
			}
			return s_wssWgpSid;
		}
	}

	internal SandboxCommunicator Communicator => m_communicator;

	internal DateTime StartingTime => m_startingTime;

	internal bool IsUsable
	{
		get
		{
			if (m_usageCount < m_maxNumberOfUsage && !IsOld())
			{
				return IsAlive();
			}
			return false;
		}
	}

	internal static int ReadRegistryIntValue(string valueName, int defaultData)
	{
		int result = defaultData;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office\\Common\\Security"))
		{
			if (registryKey != null)
			{
				object value = registryKey.GetValue(valueName, defaultData);
				try
				{
					result = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				}
				catch (OverflowException)
				{
					ULS.SendTraceTag(873993u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Cannot convert the reg key for csi server sandboxing");
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(873994u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Wrong format, cannot convert the reg key for csi server sandboxing");
				}
				catch (InvalidCastException)
				{
					ULS.SendTraceTag(873995u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Invalid cast, cannot convert the reg key for csi server sandboxing");
				}
			}
		}
		return result;
	}

	internal CsiServerSandbox()
	{
		m_startingTime = DateTime.Now;
		m_usageCount = 0;
		m_maxNumberOfUsage = ReadRegistryIntValue("SandBoxMaxUseCount", 32);
		m_maxLifeTimeInMinutes = ReadRegistryIntValue("SandBoxMaxLifeTimeInMinutes", 2);
		string dirForFiles = SPUtility.GetCurrentGenericSetupPath("bin");
		SecurityContext.RunAsProcess(delegate
		{
			InitSandbox(dirForFiles + "\\CsiSrvExe.exe");
		});
	}

	private void InitSandbox(string exe)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		m_communicator = new SandboxCommunicator();
		if (Sandbox.Log == null)
		{
			Sandbox.Log = (ILog)(object)new SandboxLog();
		}
		SandboxConfig val = new SandboxConfig();
		val.EnabledUserSid = WssWgpSid;
		val.CapabilityList = new SecurityIdentifier[1]
		{
			new SecurityIdentifier(SPDiagnosticsService.UlsCapSid)
		};
		m_sandbox = new Sandbox(val);
		SandboxedProcessArgs val2 = new SandboxedProcessArgs();
		val2.ExeName = exe;
		val2.ExeCommandLine = m_communicator.PipePath;
		m_sandbox.CreateSandboxedProcess(val2);
		m_sandboxProcess = m_sandbox.RunningProcess;
		m_sandbox.ResumeProcess();
		m_communicator.WaitForConnection(m_sandboxProcess.Id, m_sandboxProcess.Handle);
	}

	private bool IsOld()
	{
		return (DateTime.Now - m_startingTime).TotalMinutes > (double)m_maxLifeTimeInMinutes;
	}

	private bool IsAlive()
	{
		try
		{
			m_communicator.StartSendMessage();
			m_communicator.MarshalSandboxMessageTypeStart(SandboxMessageType.SandboxIsAlive);
			MessageType messageType = m_communicator.StartGetMessage();
			if (messageType.type != SandboxMessageType.SandboxIsAlive || messageType.isStart)
			{
				ULS.SendTraceTag(873996u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox is failed to answer IsAlive request.");
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(873997u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox is failed to answer IsAlive request with exception: {0}", ex);
			return false;
		}
		return true;
	}

	internal void IncreaseUsage()
	{
		m_usageCount++;
	}

	public void Dispose()
	{
		try
		{
			if (Communicator != null)
			{
				ULS.SendTraceTag(873998u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Dispose is killing csi server sandbox on pipe {0}", Communicator.PipePath);
			}
			if (m_sandboxProcess != null)
			{
				ULS.SendTraceTag(873999u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "csi server sandbox PeakPagedMemorySize64: {0}, PeakVirtualMemorySize64: {1}, PeakWorkingSet64: {2}, UserProcessorTime: {3}, PrivilegedProcessorTime: {4}, TotalProcessorTime: {5}", m_sandboxProcess.PeakPagedMemorySize64, m_sandboxProcess.PeakVirtualMemorySize64, m_sandboxProcess.PeakWorkingSet64, m_sandboxProcess.UserProcessorTime, m_sandboxProcess.PrivilegedProcessorTime, m_sandboxProcess.TotalProcessorTime);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(874000u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Cannot get csi server sandbox information for memory/cpu usage : {0}", ex);
		}
		if (m_communicator != null && m_sandbox != null)
		{
			SecurityContext.RunAsProcess(delegate
			{
				using (m_communicator)
				{
					Sandbox sandbox = m_sandbox;
					try
					{
					}
					finally
					{
						((IDisposable)sandbox)?.Dispose();
					}
				}
			});
		}
		GC.SuppressFinalize(this);
	}

	~CsiServerSandbox()
	{
		Dispose();
	}
}
