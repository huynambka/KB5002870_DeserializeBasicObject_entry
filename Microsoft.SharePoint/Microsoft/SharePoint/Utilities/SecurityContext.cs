using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002C41 RID: 11329
	internal sealed class SecurityContext : IDisposable
	{
		// Token: 0x0601B494 RID: 111764 RVA: 0x00960A53 File Offset: 0x0095EC53
		private SecurityContext(IntPtr priorToken)
		{
			this.m_hPriorToken = priorToken;
			this.m_ThreadId = SecurityContext.NativeMethods.GetCurrentThreadId();
		}

		// Token: 0x0601B495 RID: 111765 RVA: 0x00960A70 File Offset: 0x0095EC70
		protected override void Finalize()
		{
			try
			{
				if (IntPtr.Zero != this.m_hPriorToken)
				{
					IntPtr hPriorToken = this.m_hPriorToken;
					this.m_hPriorToken = IntPtr.Zero;
					SecurityContext.NativeMethods.CloseHandle(hPriorToken);
				}
				if (this.m_IsAlive)
				{
					this.m_IsAlive = false;
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x0601B496 RID: 111766 RVA: 0x00960AD0 File Offset: 0x0095ECD0
		public static SecurityContext RevertToSelf()
		{
			return SecurityContext.SaveThreadTokenAndRevertToSelf();
		}

		// Token: 0x0601B497 RID: 111767 RVA: 0x00960AD8 File Offset: 0x0095ECD8
		public static void RunAsProcess(SecurityContext.CodeToRunElevated secureCode)
		{
			if (secureCode == null)
			{
				throw new ArgumentNullException("secureCode");
			}
			try
			{
				using (SecurityContext.SaveThreadTokenAndRevertToSelf())
				{
					secureCode();
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x0601B498 RID: 111768 RVA: 0x00960B2C File Offset: 0x0095ED2C
		[SuppressUnmanagedCodeSecurity]
		public static SecurityContext Impersonate(IntPtr userToken)
		{
			SecurityContext securityContext = null;
			try
			{
				securityContext = SecurityContext.SaveThreadTokenAndRevertToSelf();
				if (IntPtr.Zero != userToken && !SecurityContext.NativeMethods.ImpersonateLoggedOnUser(userToken))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					throw new Win32Exception(lastWin32Error);
				}
			}
			catch
			{
				if (securityContext != null)
				{
					securityContext.Dispose();
					securityContext = null;
				}
				throw;
			}
			return securityContext;
		}

		// Token: 0x0601B499 RID: 111769 RVA: 0x00960B84 File Offset: 0x0095ED84
		public static SecurityContext Impersonate(IntPtr userToken, bool duplicateToken)
		{
			IntPtr intPtr = userToken;
			if (duplicateToken)
			{
				SecurityContext.NativeMethods.DuplicateToken(userToken, SecurityContext.SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation, out intPtr);
			}
			return SecurityContext.Impersonate(intPtr);
		}

		// Token: 0x0601B49A RID: 111770 RVA: 0x00960BA8 File Offset: 0x0095EDA8
		[SuppressUnmanagedCodeSecurity]
		private static SecurityContext SaveThreadTokenAndRevertToSelf()
		{
			IntPtr intPtr = IntPtr.Zero;
			SecurityContext securityContext = null;
			try
			{
				IntPtr currentThread = SecurityContext.NativeMethods.GetCurrentThread();
				if (SecurityContext.NativeMethods.OpenThreadToken(currentThread, SecurityContext.TokenAccessRights.TOKEN_IMPERSONATE, true, out intPtr))
				{
					if (!SecurityContext.NativeMethods.Win32RevertToSelf())
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						ULS.SendTraceTag(19226783U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to revert to process token!  error: {0}", new object[] { lastWin32Error });
						throw new Win32Exception(lastWin32Error);
					}
				}
				else
				{
					intPtr = IntPtr.Zero;
					int lastWin32Error2 = Marshal.GetLastWin32Error();
					if (1008 != lastWin32Error2)
					{
						if (!SecurityContext.checkingKillswitchEntered)
						{
							SecurityContext.checkingKillswitchEntered = true;
							bool flag = SPKillSwitch.IsActivated(new Guid("06309063-84A1-4EF5-AAEF-ED1F2D2EA286"), "08/22/2017", "Do Not RevertToSelf if Current Process is Timer Service");
							SecurityContext.checkingKillswitchEntered = false;
							if (!flag && SPSecurity.CurrentProcessIsTimerService())
							{
								ULS.SendTraceTag(23422914U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Current Process is Timer Service so will not revert");
								return null;
							}
						}
						ULS.SendTraceTag(19226784U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to open thread token!  error: {0}", new object[] { lastWin32Error2 });
						throw new Win32Exception(lastWin32Error2);
					}
				}
				try
				{
					securityContext = new SecurityContext(intPtr);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1634761082U, ULSCat.msoulscat_WSS_Topology, ex, "Exception constructing SecurityContext!", new object[0]);
					throw;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1634761315U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception occurred in SaveThreadTokenAndRevertToSelf!  {0}", new object[] { ex2.ToString() });
				if (IntPtr.Zero != intPtr)
				{
					SecurityContext.NativeMethods.CloseHandle(intPtr);
					intPtr = IntPtr.Zero;
				}
				throw;
			}
			securityContext.m_IsAlive = true;
			if (SecurityContext.DiagnosticSettings.Disabled != SecurityContext.s_DiagnosticSettings)
			{
				if (SecurityContext.s_DiagnosticSettings == SecurityContext.DiagnosticSettings.Uninitialized)
				{
					SecurityContext.InitializeDiagnosticSettings();
				}
				if (SecurityContext.DiagnosticSettings.CaptureStackTrace == SecurityContext.s_DiagnosticSettings)
				{
					try
					{
						securityContext.m_StackTrace = new StackTrace();
					}
					catch
					{
					}
				}
			}
			return securityContext;
		}

		// Token: 0x0601B49B RID: 111771 RVA: 0x00960DB0 File Offset: 0x0095EFB0
		private static void InitializeDiagnosticSettings()
		{
			lock (SecurityContext.s_DiagnosticsInitializationLock)
			{
				if (SecurityContext.s_DiagnosticSettings == SecurityContext.DiagnosticSettings.Uninitialized)
				{
					try
					{
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\Diagnostics"))
						{
							if (registryKey != null)
							{
								bool flag2 = 0 != (int)registryKey.GetValue("SecurityContextStackTrace", 0);
								if (flag2)
								{
									SecurityContext.s_DiagnosticSettings |= SecurityContext.DiagnosticSettings.CaptureStackTrace;
								}
							}
						}
						if (SecurityContext.s_DiagnosticSettings == SecurityContext.DiagnosticSettings.Uninitialized)
						{
							SecurityContext.s_DiagnosticSettings = SecurityContext.DiagnosticSettings.Disabled;
						}
					}
					catch
					{
						SecurityContext.s_DiagnosticSettings = SecurityContext.DiagnosticSettings.Disabled;
					}
					ULS.SendTraceTag(1634761326U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Diagnostics settings: {0}", new object[] { (int)SecurityContext.s_DiagnosticSettings });
				}
			}
		}

		// Token: 0x0601B49C RID: 111772 RVA: 0x00960EA4 File Offset: 0x0095F0A4
		[SuppressUnmanagedCodeSecurity]
		public void Dispose()
		{
			if (this.m_IsAlive)
			{
				int num = -1;
				try
				{
					num = SecurityContext.NativeMethods.GetCurrentThreadId();
					if (num != this.m_ThreadId)
					{
						ULS.SendTraceTag(1634761328U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Disposing security context on a different thread!  this: {0} ThreadId: {1} CurrentId: {2} this: {3} Caller: {4}", new object[]
						{
							this.ToString(),
							this.m_ThreadId,
							num,
							(this.m_StackTrace == null) ? "(null)" : this.m_StackTrace.ToString()
						});
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SecurityContext must be disposed on original calling thread (ID: {0} CurrentID: {1}).", new object[] { this.m_ThreadId, num }));
					}
					this.m_IsAlive = false;
					GC.SuppressFinalize(this);
					if (IntPtr.Zero == this.m_hPriorToken)
					{
						if (!SecurityContext.NativeMethods.Win32RevertToSelf())
						{
							int lastWin32Error = Marshal.GetLastWin32Error();
							ULS.SendTraceTag(1634761329U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Dispose unable to revert to process token!  this: {0} Error: {1} Caller: {2}", new object[]
							{
								this.ToString(),
								lastWin32Error,
								(this.m_StackTrace == null) ? "(null)" : this.m_StackTrace.ToString()
							});
							throw new Win32Exception(lastWin32Error);
						}
					}
					else if (!SecurityContext.NativeMethods.SetThreadToken(IntPtr.Zero, this.m_hPriorToken))
					{
						int lastWin32Error2 = Marshal.GetLastWin32Error();
						ULS.SendTraceTag(1634761334U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to restore thread identity!  this: {0} Error: {1} Caller: {2})", new object[]
						{
							this.ToString(),
							lastWin32Error2,
							(this.m_StackTrace == null) ? "(null)" : this.m_StackTrace.ToString()
						});
						throw new Win32Exception(lastWin32Error2);
					}
				}
				catch (Exception ex)
				{
					ULS.ShipAssertTag(1634761338U, ULSCat.msoulscat_WSS_Topology, false, "Exception occurred in SecurityContext.Dispose!  this: {0} CurrentThreadId: {1} Exception: {2} CallerThreadId: {3} Caller: {4}", new object[]
					{
						this.ToString(),
						num,
						ex.ToString(),
						this.m_ThreadId,
						(this.m_StackTrace == null) ? "(null)" : this.m_StackTrace.ToString()
					});
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlThread);
					securityPermission.Assert();
					Thread.CurrentThread.Abort(ex);
				}
				finally
				{
					if (IntPtr.Zero != this.m_hPriorToken)
					{
						IntPtr hPriorToken = this.m_hPriorToken;
						this.m_hPriorToken = IntPtr.Zero;
						SecurityContext.NativeMethods.CloseHandle(hPriorToken);
					}
				}
				GC.KeepAlive(this);
			}
		}

		// Token: 0x04011F8B RID: 73611
		private const int ERROR_NO_TOKEN = 1008;

		// Token: 0x04011F8C RID: 73612
		private const string Kernel = "kernel32.dll";

		// Token: 0x04011F8D RID: 73613
		private const string AdvApi = "advapi32.dll";

		// Token: 0x04011F8E RID: 73614
		private static object s_DiagnosticsInitializationLock = new object();

		// Token: 0x04011F8F RID: 73615
		private static SecurityContext.DiagnosticSettings s_DiagnosticSettings = SecurityContext.DiagnosticSettings.Uninitialized;

		// Token: 0x04011F90 RID: 73616
		private IntPtr m_hPriorToken;

		// Token: 0x04011F91 RID: 73617
		private bool m_IsAlive;

		// Token: 0x04011F92 RID: 73618
		private int m_ThreadId;

		// Token: 0x04011F93 RID: 73619
		private StackTrace m_StackTrace;

		// Token: 0x04011F94 RID: 73620
		[ThreadStatic]
		private static bool checkingKillswitchEntered;

		// Token: 0x02002C42 RID: 11330
		[Flags]
		private enum DiagnosticSettings
		{
			// Token: 0x04011F96 RID: 73622
			Disabled = 32768,
			// Token: 0x04011F97 RID: 73623
			Uninitialized = 0,
			// Token: 0x04011F98 RID: 73624
			CaptureStackTrace = 1
		}

		// Token: 0x02002C43 RID: 11331
		[Flags]
		private enum TokenAccessRights
		{
			// Token: 0x04011F9A RID: 73626
			TOKEN_ASSIGN_PRIMARY = 1,
			// Token: 0x04011F9B RID: 73627
			TOKEN_DUPLICATE = 2,
			// Token: 0x04011F9C RID: 73628
			TOKEN_IMPERSONATE = 4,
			// Token: 0x04011F9D RID: 73629
			TOKEN_QUERY = 8,
			// Token: 0x04011F9E RID: 73630
			TOKEN_QUERY_SOURCE = 16,
			// Token: 0x04011F9F RID: 73631
			TOKEN_ADJUST_PRIVILEGES = 32,
			// Token: 0x04011FA0 RID: 73632
			TOKEN_ADJUST_GROUPS = 64,
			// Token: 0x04011FA1 RID: 73633
			TOKEN_ADJUST_DEFAULT = 128,
			// Token: 0x04011FA2 RID: 73634
			TOKEN_ADJUST_SESSIONID = 256
		}

		// Token: 0x02002C44 RID: 11332
		private enum SECURITY_IMPERSONATION_LEVEL
		{
			// Token: 0x04011FA4 RID: 73636
			SecurityAnonymous,
			// Token: 0x04011FA5 RID: 73637
			SecurityIdentification,
			// Token: 0x04011FA6 RID: 73638
			SecurityImpersonation,
			// Token: 0x04011FA7 RID: 73639
			SecurityDelegation
		}

		// Token: 0x02002C45 RID: 11333
		[SuppressUnmanagedCodeSecurity]
		private static class NativeMethods
		{
			// Token: 0x0601B49E RID: 111774
			[SuppressUnmanagedCodeSecurity]
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern IntPtr GetCurrentThread();

			// Token: 0x0601B49F RID: 111775
			[SuppressUnmanagedCodeSecurity]
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern int GetCurrentThreadId();

			// Token: 0x0601B4A0 RID: 111776
			[SuppressUnmanagedCodeSecurity]
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CloseHandle(IntPtr hObject);

			// Token: 0x0601B4A1 RID: 111777
			[SuppressUnmanagedCodeSecurity]
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "RevertToSelf", SetLastError = true)]
			internal static extern bool Win32RevertToSelf();

			// Token: 0x0601B4A2 RID: 111778
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool DuplicateToken(IntPtr ExistingTokenHandle, SecurityContext.SECURITY_IMPERSONATION_LEVEL ImpersonationLevel, out IntPtr DuplicateTokenHandle);

			// Token: 0x0601B4A3 RID: 111779
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

			// Token: 0x0601B4A4 RID: 111780
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool SetThreadToken(IntPtr Thread, IntPtr Token);

			// Token: 0x0601B4A5 RID: 111781
			[SuppressUnmanagedCodeSecurity]
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool OpenThreadToken(IntPtr ThreadHandle, SecurityContext.TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle);
		}

		// Token: 0x02002C46 RID: 11334
		// (Invoke) Token: 0x0601B4A7 RID: 111783
		public delegate void CodeToRunElevated();
	}
}
