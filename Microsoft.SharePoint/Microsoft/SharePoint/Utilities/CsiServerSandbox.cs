using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002034 RID: 8244
	internal class CsiServerSandbox : IDisposable
	{
		// Token: 0x17006180 RID: 24960
		// (get) Token: 0x060144CA RID: 83146 RVA: 0x007DB328 File Offset: 0x007D9528
		private static SecurityIdentifier WssWgpSid
		{
			get
			{
				if (CsiServerSandbox.s_wssWgpSid == null)
				{
					NTAccount ntaccount = new NTAccount(SPConstants.WorkerProcessGroupName);
					CsiServerSandbox.s_wssWgpSid = ntaccount.Translate(typeof(SecurityIdentifier)) as SecurityIdentifier;
				}
				return CsiServerSandbox.s_wssWgpSid;
			}
		}

		// Token: 0x17006181 RID: 24961
		// (get) Token: 0x060144CB RID: 83147 RVA: 0x007DB36C File Offset: 0x007D956C
		internal SandboxCommunicator Communicator
		{
			get
			{
				return this.m_communicator;
			}
		}

		// Token: 0x060144CC RID: 83148 RVA: 0x007DB374 File Offset: 0x007D9574
		internal static int ReadRegistryIntValue(string valueName, int defaultData)
		{
			int num = defaultData;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office\\Common\\Security"))
			{
				if (registryKey != null)
				{
					object value = registryKey.GetValue(valueName, defaultData);
					try
					{
						num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
					}
					catch (OverflowException)
					{
						ULS.SendTraceTag(873993U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Cannot convert the reg key for csi server sandboxing");
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(873994U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Wrong format, cannot convert the reg key for csi server sandboxing");
					}
					catch (InvalidCastException)
					{
						ULS.SendTraceTag(873995U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "Invalid cast, cannot convert the reg key for csi server sandboxing");
					}
				}
			}
			return num;
		}

		// Token: 0x060144CD RID: 83149 RVA: 0x007DB468 File Offset: 0x007D9668
		internal CsiServerSandbox()
		{
			this.m_startingTime = DateTime.Now;
			this.m_usageCount = 0;
			this.m_maxNumberOfUsage = CsiServerSandbox.ReadRegistryIntValue("SandBoxMaxUseCount", 32);
			this.m_maxLifeTimeInMinutes = CsiServerSandbox.ReadRegistryIntValue("SandBoxMaxLifeTimeInMinutes", 2);
			string dirForFiles = SPUtility.GetCurrentGenericSetupPath("bin");
			SecurityContext.RunAsProcess(delegate
			{
				this.InitSandbox(dirForFiles + "\\CsiSrvExe.exe");
			});
		}

		// Token: 0x060144CE RID: 83150 RVA: 0x007DB4E0 File Offset: 0x007D96E0
		private void InitSandbox(string exe)
		{
			this.m_communicator = new SandboxCommunicator();
			if (Sandbox.Log == null)
			{
				Sandbox.Log = new SandboxLog();
			}
			this.m_sandbox = new Sandbox(new SandboxConfig
			{
				EnabledUserSid = CsiServerSandbox.WssWgpSid,
				CapabilityList = new SecurityIdentifier[]
				{
					new SecurityIdentifier(SPDiagnosticsService.UlsCapSid)
				}
			});
			SandboxedProcessArgs sandboxedProcessArgs = new SandboxedProcessArgs();
			sandboxedProcessArgs.ExeName = exe;
			sandboxedProcessArgs.ExeCommandLine = this.m_communicator.PipePath;
			this.m_sandbox.CreateSandboxedProcess(sandboxedProcessArgs);
			this.m_sandboxProcess = this.m_sandbox.RunningProcess;
			this.m_sandbox.ResumeProcess();
			this.m_communicator.WaitForConnection(this.m_sandboxProcess.Id, this.m_sandboxProcess.Handle);
		}

		// Token: 0x060144CF RID: 83151 RVA: 0x007DB5A8 File Offset: 0x007D97A8
		private bool IsOld()
		{
			return (DateTime.Now - this.m_startingTime).TotalMinutes > (double)this.m_maxLifeTimeInMinutes;
		}

		// Token: 0x060144D0 RID: 83152 RVA: 0x007DB5D8 File Offset: 0x007D97D8
		private bool IsAlive()
		{
			try
			{
				this.m_communicator.StartSendMessage();
				this.m_communicator.MarshalSandboxMessageTypeStart(SandboxMessageType.SandboxIsAlive);
				MessageType messageType = this.m_communicator.StartGetMessage();
				if (messageType.type != SandboxMessageType.SandboxIsAlive || messageType.isStart)
				{
					ULS.SendTraceTag(873996U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox is failed to answer IsAlive request.");
					return false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(873997U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox is failed to answer IsAlive request with exception: {0}", new object[] { ex });
				return false;
			}
			return true;
		}

		// Token: 0x17006182 RID: 24962
		// (get) Token: 0x060144D1 RID: 83153 RVA: 0x007DB674 File Offset: 0x007D9874
		internal DateTime StartingTime
		{
			get
			{
				return this.m_startingTime;
			}
		}

		// Token: 0x17006183 RID: 24963
		// (get) Token: 0x060144D2 RID: 83154 RVA: 0x007DB67C File Offset: 0x007D987C
		internal bool IsUsable
		{
			get
			{
				return this.m_usageCount < this.m_maxNumberOfUsage && !this.IsOld() && this.IsAlive();
			}
		}

		// Token: 0x060144D3 RID: 83155 RVA: 0x007DB69C File Offset: 0x007D989C
		internal void IncreaseUsage()
		{
			this.m_usageCount++;
		}

		// Token: 0x060144D4 RID: 83156 RVA: 0x007DB6FC File Offset: 0x007D98FC
		public void Dispose()
		{
			try
			{
				if (this.Communicator != null)
				{
					ULS.SendTraceTag(873998U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Dispose is killing csi server sandbox on pipe {0}", new object[] { this.Communicator.PipePath });
				}
				if (this.m_sandboxProcess != null)
				{
					ULS.SendTraceTag(873999U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "csi server sandbox PeakPagedMemorySize64: {0}, PeakVirtualMemorySize64: {1}, PeakWorkingSet64: {2}, UserProcessorTime: {3}, PrivilegedProcessorTime: {4}, TotalProcessorTime: {5}", new object[]
					{
						this.m_sandboxProcess.PeakPagedMemorySize64,
						this.m_sandboxProcess.PeakVirtualMemorySize64,
						this.m_sandboxProcess.PeakWorkingSet64,
						this.m_sandboxProcess.UserProcessorTime,
						this.m_sandboxProcess.PrivilegedProcessorTime,
						this.m_sandboxProcess.TotalProcessorTime
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(874000U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Cannot get csi server sandbox information for memory/cpu usage : {0}", new object[] { ex });
			}
			if (this.m_communicator != null && this.m_sandbox != null)
			{
				SecurityContext.RunAsProcess(delegate
				{
					using (this.m_communicator)
					{
						using (this.m_sandbox)
						{
						}
					}
				});
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x060144D5 RID: 83157 RVA: 0x007DB840 File Offset: 0x007D9A40
		~CsiServerSandbox()
		{
			this.Dispose();
		}

		// Token: 0x0400D483 RID: 54403
		private const int MAX_SANDBOX_USAGE = 32;

		// Token: 0x0400D484 RID: 54404
		private const int MAXLIFETIMEINMINUTES = 2;

		// Token: 0x0400D485 RID: 54405
		private DateTime m_startingTime;

		// Token: 0x0400D486 RID: 54406
		private int m_usageCount;

		// Token: 0x0400D487 RID: 54407
		private int m_maxNumberOfUsage;

		// Token: 0x0400D488 RID: 54408
		private int m_maxLifeTimeInMinutes;

		// Token: 0x0400D489 RID: 54409
		private static SecurityIdentifier s_wssWgpSid;

		// Token: 0x0400D48A RID: 54410
		private SandboxCommunicator m_communicator;

		// Token: 0x0400D48B RID: 54411
		private Sandbox m_sandbox;

		// Token: 0x0400D48C RID: 54412
		private Process m_sandboxProcess;
	}
}
