using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Eventing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Diagnostics.Service;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BE3 RID: 11235
	internal static class ULS
	{
		// Token: 0x14000085 RID: 133
		// (add) Token: 0x0601B247 RID: 111175 RVA: 0x00956808 File Offset: 0x00954A08
		// (remove) Token: 0x0601B248 RID: 111176 RVA: 0x0095686C File Offset: 0x00954A6C
		public static event PreProcessTraceHandler OnPreProcessTrace
		{
			add
			{
				lock (ULS._onPreProcessTraceLock)
				{
					if (ULS._onPreProcessTrace == null || ULS._onPreProcessTrace.GetInvocationList().Length == 0)
					{
						ULS._onPreProcessTrace = (PreProcessTraceHandler)Delegate.Combine(ULS._onPreProcessTrace, value);
					}
				}
			}
			remove
			{
				lock (ULS._onPreProcessTraceLock)
				{
					ULS._onPreProcessTrace = (PreProcessTraceHandler)Delegate.Remove(ULS._onPreProcessTrace, value);
				}
			}
		}

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x0601B249 RID: 111177 RVA: 0x009568BC File Offset: 0x00954ABC
		// (remove) Token: 0x0601B24A RID: 111178 RVA: 0x009568F0 File Offset: 0x00954AF0
		public static event EventHandler NewSQMSession;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x0601B24B RID: 111179 RVA: 0x00956924 File Offset: 0x00954B24
		// (remove) Token: 0x0601B24C RID: 111180 RVA: 0x00956958 File Offset: 0x00954B58
		internal static event SendTraceHandler OnSendTrace;

		// Token: 0x0601B24D RID: 111181 RVA: 0x0095698C File Offset: 0x00954B8C
		private static IntPtr LoadDll(string fileName)
		{
			IntPtr intPtr = ULS.NativeDll.LoadLibraryEx(fileName, IntPtr.Zero, 2560U);
			if (intPtr == IntPtr.Zero)
			{
				throw new InvalidOperationException(string.Format("Error in loading the DLL {0}", fileName));
			}
			return intPtr;
		}

		// Token: 0x0601B24E RID: 111182 RVA: 0x009569C9 File Offset: 0x00954BC9
		public static void ConfigRefresh()
		{
		}

		// Token: 0x0601B24F RID: 111183 RVA: 0x009569CC File Offset: 0x00954BCC
		public static void TurnOnThreadCache()
		{
			if (!ULS.EnsureInitialized(false))
			{
				return;
			}
			ULS.s_cacheTrace = true;
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				correlationContext.CacheVerboseTrace = true;
			}
			try
			{
				ULS.NativeMethods.Call_TurnOnThreadCache();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(5595601U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B250 RID: 111184 RVA: 0x00956A24 File Offset: 0x00954C24
		public static void TurnOffThreadCache()
		{
			if (!ULS.EnsureInitialized(false))
			{
				return;
			}
			ULS.s_cacheTrace = false;
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				correlationContext.CacheVerboseTrace = false;
			}
			try
			{
				ULS.NativeMethods.Call_TurnOffThreadCache();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(5595602U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B251 RID: 111185 RVA: 0x00956A7C File Offset: 0x00954C7C
		public static void TraceCacheFlush()
		{
			if (!ULS.EnsureInitialized(false))
			{
				return;
			}
			if (ULS.s_needFlushTraceCache)
			{
				try
				{
					ULS.NativeMethods.Call_TraceCacheFlush();
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(5595603U, ULSCat.msoulscat_ULS, ex);
				}
			}
		}

		// Token: 0x0601B252 RID: 111186 RVA: 0x00956AC4 File Offset: 0x00954CC4
		public static void MarkNeedFlushTraceCacheOnError()
		{
			if (!ULS.EnsureInitialized(false))
			{
				return;
			}
			ULS.s_needFlushTraceCache = true;
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				correlationContext.NeedFlushTraceCache = true;
			}
		}

		// Token: 0x0601B253 RID: 111187 RVA: 0x00956AF0 File Offset: 0x00954CF0
		public static void UnMarkNeedFlushTraceCacheOnError()
		{
			if (!ULS.EnsureInitialized(false))
			{
				return;
			}
			ULS.s_needFlushTraceCache = false;
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				correlationContext.NeedFlushTraceCache = false;
			}
		}

		// Token: 0x0601B254 RID: 111188 RVA: 0x00956B5C File Offset: 0x00954D5C
		private static void DoInitialize()
		{
			try
			{
				ULSEventBase.s_SendFunction = new ULS.SendStronglyTypedEventFunction(ULS.SendStronglyTypedEvent);
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					lock (ULS._syncRoot)
					{
						ULS.DoInitializeImpl();
					}
				});
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309425U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B255 RID: 111189 RVA: 0x00956BC4 File Offset: 0x00954DC4
		public static void Initialize()
		{
		}

		// Token: 0x0601B256 RID: 111190 RVA: 0x00956BC8 File Offset: 0x00954DC8
		private static void DoInitializeImpl()
		{
			try
			{
				if (ULS.rgTraceEnabled == null)
				{
					ULS.StartInit();
					ULS.NativeMethods.Call_ULSInitialize(IntPtr.Zero);
					ULS.CompleteInit();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309426U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B257 RID: 111191 RVA: 0x00956C1C File Offset: 0x00954E1C
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read)]
		[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0")]
		private static void StartInit()
		{
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0", false))
				{
					if (registryKey != null)
					{
						string text = registryKey.GetValue("Location") as string;
						if (text != null)
						{
							if (!Directory.Exists(text) && File.Exists(text))
							{
								text = Path.GetDirectoryName(text);
							}
							if (ULS.hModule == IntPtr.Zero)
							{
								ULS.dllPath = Path.Combine(text, "\\Bin".Trim(new char[] { '\\' }), "onetnative.dll");
								ULS.hModule = ULS.LoadDll(ULS.dllPath);
								if (ULS.hModule == IntPtr.Zero)
								{
									throw new InvalidOperationException(string.Format("Error in loading the module {0}", ULS.dllPath));
								}
							}
							text += "\\Bin;";
							string text2 = Environment.GetEnvironmentVariable("PATH");
							if (text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) == -1)
							{
								text2 = text + ";" + text2;
								Environment.SetEnvironmentVariable("PATH", text2);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309427U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B258 RID: 111192 RVA: 0x00956D74 File Offset: 0x00954F74
		private static void CompleteInit()
		{
			try
			{
				SafeWaitHandle safeWaitHandle = new SafeWaitHandle(IntPtr.Zero, true);
				ULS.NativeMethods.Call_ULSGetConfig(ref ULS.rgTraceEnabled, ref ULS.rgEventEnabled);
				ULS.NativeMethods.Call_ULSGetInternalConfig(ref safeWaitHandle, ref ULS.pfEnableTraceCache, ref ULS.hTraceLevelOverride, ref ULS.hTraceLevelOverrideRegAPI);
				if (!safeWaitHandle.IsInvalid)
				{
					ULS.nativeSqmSessionEvent.SafeWaitHandle = safeWaitHandle;
					ThreadPool.RegisterWaitForSingleObject(ULS.nativeSqmSessionEvent, new WaitOrTimerCallback(ULS.OnNewSqmSession), null, -1, false);
				}
				string environmentVariable = Environment.GetEnvironmentVariable("_ULS_MAX_LOGGING_GAP_IN_MILLISECONDS_");
				int num;
				if (!string.IsNullOrEmpty(environmentVariable) && int.TryParse(environmentVariable, out num))
				{
					ULS.MaxLoggingGap = num;
				}
				string environmentVariable2 = Environment.GetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_MESSAGES_");
				bool flag;
				if (!string.IsNullOrEmpty(environmentVariable2) && bool.TryParse(environmentVariable2, out flag))
				{
					ULS.ExpandForcedLoggingMessages = flag;
				}
				string environmentVariable3 = Environment.GetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_CACHED_MESSAGES_");
				bool flag2;
				if (!string.IsNullOrEmpty(environmentVariable3) && bool.TryParse(environmentVariable3, out flag2))
				{
					ULS.ExpandForcedLoggingCachedMessages = flag2;
				}
				ULS.s_fULSInitialized = true;
				ULS.CollectSqmSession();
				try
				{
					ExWatsonSetup.Instance.RegisterWatson();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6641376U, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "RegisterWatson encountered an Error. {0}.", new object[] { ex.Message });
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(930309428U, ULSCat.msoulscat_ULS, ex2);
			}
		}

		// Token: 0x0601B259 RID: 111193 RVA: 0x00956EE0 File Offset: 0x009550E0
		public static bool WaitForInitialization(int timeoutMs)
		{
			if (ULS.EnsureInitialized(false))
			{
				return true;
			}
			if (ULS.s_InitializeAttemptCount >= 3)
			{
				return false;
			}
			DateTime utcNow = DateTime.UtcNow;
			while ((DateTime.UtcNow - utcNow).TotalMilliseconds < (double)timeoutMs)
			{
				Thread.Sleep(10);
				if (ULS.EnsureInitialized(false))
				{
					return true;
				}
				if (ULS.s_InitializeAttemptCount >= 3)
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x0601B25A RID: 111194 RVA: 0x00956F3C File Offset: 0x0095513C
		private static bool EnsureInitialized(bool fTracing)
		{
			if (!ULS.s_fULSInitialized)
			{
				if (ULS.s_InitializeAttemptCount >= 3)
				{
					return false;
				}
				if (Monitor.IsEntered(ULS._syncRoot))
				{
					return false;
				}
				if (!Monitor.TryEnter(ULS._syncRoot))
				{
					return false;
				}
				try
				{
					if (ULS.s_InitializeAttemptCount < 3)
					{
						Interlocked.Increment(ref ULS.s_InitializeAttemptCount);
						ULS.DoInitialize();
					}
				}
				finally
				{
					Monitor.Exit(ULS._syncRoot);
				}
				if (!ULS.s_fULSInitialized)
				{
					return false;
				}
			}
			if (!fTracing)
			{
				return true;
			}
			HttpContext httpContext = HttpContext.Current;
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null && correlationContext.ContextId != ULS.s_CurrentContextId)
			{
				Guid guid = ULS.s_CurrentContextId;
				ULS.s_CurrentContextId = correlationContext.ContextId;
				if (ULS.hTraceLevelOverride != 4294967295U)
				{
					ULS.NativeMethods.TlsSetValue(ULS.hTraceLevelOverride, (IntPtr)((long)correlationContext.TraceLevelOverride));
				}
				if (ULS.hTraceLevelOverrideRegAPI != 4294967295U)
				{
					ULS.NativeMethods.TlsSetValue(ULS.hTraceLevelOverrideRegAPI, (IntPtr)correlationContext.TraceLevelOverrideRegAPI);
				}
				ULS.s_cacheTrace = correlationContext.CacheVerboseTrace;
				ULS.s_needFlushTraceCache = correlationContext.NeedFlushTraceCache;
				if (correlationContext.CacheVerboseTrace)
				{
					ULS.NativeMethods.Call_TurnOnThreadCache();
				}
				else
				{
					ULS.NativeMethods.Call_TurnOffThreadCache();
				}
				Guid[] array = correlationContext.GuidStack.ToArray();
				ULS.NativeMethods.Call_ULSCorrelationSet(array, array.Length);
				ULS.EnsureManagedActivityId();
				if (guid != Guid.Empty && ULS.ShouldTrace(ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Thread change");
					stringBuilder.AppendFormat("; resetting trace level override to {0}", correlationContext.TraceLevelOverride);
					stringBuilder.Append("; resetting correlation to");
					if (array.Length == 0)
					{
						stringBuilder.Append(" empty list");
					}
					else
					{
						foreach (Guid guid2 in array)
						{
							stringBuilder.AppendFormat(" {0}", guid2);
						}
					}
					ULS.SendTraceTag(963076917U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose, stringBuilder.ToString());
				}
				if (correlationContext.GuidStack.Count == 0)
				{
					Guid correlationOverride = correlationContext.CorrelationOverride;
					if (correlationOverride != Guid.Empty)
					{
						EventProvider.SetActivityId(ref correlationOverride);
					}
				}
			}
			if (ULS._onPreProcessTrace != null)
			{
				if (ULS._preProcessTraceCallback == null)
				{
					ULS._preProcessTraceCallback = new ULS.NativeMethods.ULSPreProcessTraceCallback(ULS.PreProcessTrace);
				}
			}
			else
			{
				ULS._preProcessTraceCallback = null;
			}
			try
			{
				ULS.NativeMethods.Call_ULSSetPreProcessTraceCallback(ULS._preProcessTraceCallback);
			}
			catch (EntryPointNotFoundException)
			{
			}
			if (httpContext != null && httpContext.Trace.IsEnabled)
			{
				if (ULS._sendTraceCallback == null)
				{
					ULS._sendTraceCallback = new ULS.NativeMethods.ULSSendTraceCallback(ULS.SendTraceToHttpContext);
				}
				ULS.NativeMethods.Call_ULSSetSendTraceCallback(ULS._sendTraceCallback);
			}
			else
			{
				ULS._sendTraceCallback = null;
				ULS.NativeMethods.Call_ULSSetSendTraceCallback(ULS._sendTraceCallback);
			}
			return true;
		}

		// Token: 0x0601B25B RID: 111195 RVA: 0x009571E4 File Offset: 0x009553E4
		private static IntPtr PreProcessTrace(uint tagID, string category, ULSTraceLevel level, string output)
		{
			try
			{
				PreProcessTraceHandler onPreProcessTrace = ULS._onPreProcessTrace;
				if (onPreProcessTrace != null)
				{
					string text = onPreProcessTrace(ref tagID, ref category, ref level, ref output);
					if (text != null)
					{
						byte[] bytes = Encoding.Unicode.GetBytes(text + '\0');
						IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
						Marshal.Copy(bytes, 0, intPtr, bytes.Length);
						return intPtr;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1902401U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "ULSPreProcessTrace callback raised an exception: {0}", new object[] { ex });
			}
			return (IntPtr)0;
		}

		// Token: 0x0601B25C RID: 111196 RVA: 0x00957284 File Offset: 0x00955484
		private static void OnNewSqmSession(object state, bool timedOut)
		{
			try
			{
				lock (ULS._syncRoot)
				{
				}
				ULS.SendTraceTag(930309429U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Received SQM session notification");
				if (ULS.NewSQMSession != null)
				{
					ULS.NewSQMSession(typeof(ULS), new EventArgs());
				}
				ULS.CollectSqmSession();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1700882483U, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, ex.ToString());
			}
		}

		// Token: 0x0601B25D RID: 111197 RVA: 0x00957320 File Offset: 0x00955520
		private unsafe static byte GetThrottlingConfig(uint categoryID, byte* rgConfigEnabled)
		{
			if (rgConfigEnabled == null)
			{
				return 0;
			}
			if (categoryID == 0U)
			{
				return *rgConfigEnabled;
			}
			int num = 1;
			ushort num2 = (ushort)((categoryID & 268431360U) >> 12);
			while (rgConfigEnabled[num] != 0 || rgConfigEnabled[num + 1] != 0)
			{
				ushort num3 = (ushort)(((int)rgConfigEnabled[num + 1] << 8) + (int)rgConfigEnabled[num]);
				ushort num4 = (ushort)(((int)rgConfigEnabled[num + 3] << 8) + (int)rgConfigEnabled[num + 2]);
				if (num4 >= 4096)
				{
					return *rgConfigEnabled;
				}
				if (num2 == num3)
				{
					ushort num5 = (ushort)(categoryID & 4095U);
					if (num5 >= num4)
					{
						return *rgConfigEnabled;
					}
					return rgConfigEnabled[num + 4 + (int)num5];
				}
				else
				{
					num += (int)(4 + num4);
					if (num >= 2044)
					{
						return *rgConfigEnabled;
					}
				}
			}
			return *rgConfigEnabled;
		}

		// Token: 0x0601B25E RID: 111198 RVA: 0x009573B8 File Offset: 0x009555B8
		public static bool ShouldTrace(ULSCatBase categoryID, ULSTraceLevel level)
		{
			bool flag;
			return ULS.ShouldTrace(categoryID, level, false, out flag);
		}

		// Token: 0x0601B25F RID: 111199 RVA: 0x009573D0 File Offset: 0x009555D0
		private unsafe static bool ShouldTrace(ULSCatBase categoryID, ULSTraceLevel level, bool autoForceAfterMaxLoggingGap, out bool wasAutoForced)
		{
			wasAutoForced = false;
			if (!ULS.EnsureInitialized(false))
			{
				return false;
			}
			try
			{
				if (ULS.rgTraceEnabled == null)
				{
					return false;
				}
				if (ULS.pfEnableTraceCache != null && *ULS.pfEnableTraceCache && ULSTraceLevel.Verbose >= level)
				{
					return true;
				}
				if (categoryID == null)
				{
					categoryID = ULSCat.msoulscat_Unknown;
				}
				byte throttlingConfig = ULS.GetThrottlingConfig(categoryID.Id, ULS.rgTraceEnabled);
				if ((byte)level <= throttlingConfig)
				{
					return true;
				}
				ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
				if (correlationContext != null)
				{
					if (level <= correlationContext.TraceLevelOverride)
					{
						return true;
					}
					if (autoForceAfterMaxLoggingGap && correlationContext.LastTracedTime.AddMilliseconds((double)ULS.MaxLoggingGap) < DateTime.UtcNow)
					{
						wasAutoForced = true;
						return true;
					}
					return false;
				}
				else if (ULS.hTraceLevelOverride != 4294967295U)
				{
					int num = ULS.NativeMethods.TlsGetValue(ULS.hTraceLevelOverride).ToInt32();
					if (num > 0)
					{
						return level <= (ULSTraceLevel)num;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309432U, ULSCat.msoulscat_ULS, ex);
			}
			return false;
		}

		// Token: 0x0601B260 RID: 111200 RVA: 0x009574E0 File Offset: 0x009556E0
		public static bool ShouldEvent(ULSCatBase categoryID, ULSEventSeverity severity)
		{
			if (!ULS.EnsureInitialized(false))
			{
				return false;
			}
			bool flag;
			try
			{
				if (ULS.rgEventEnabled == null)
				{
					flag = false;
				}
				else
				{
					if (categoryID == null)
					{
						categoryID = ULSCat.msoulscat_Unknown;
					}
					byte throttlingConfig = ULS.GetThrottlingConfig(categoryID.Id, ULS.rgEventEnabled);
					flag = throttlingConfig >= (byte)severity;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309473U, ULSCat.msoulscat_ULS, ex);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601B261 RID: 111201 RVA: 0x00957550 File Offset: 0x00955750
		public static bool ShouldWatson()
		{
			bool flag;
			try
			{
				if (!ULS.EnsureInitialized(false))
				{
					flag = false;
				}
				else
				{
					flag = ULS.NativeMethods.Call_ULSShouldWatson() != 0;
				}
			}
			catch (Exception)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601B262 RID: 111202 RVA: 0x00957590 File Offset: 0x00955790
		public static void SendMappedEventTag(uint tagID, ULSEventBase eventID, params object[] data)
		{
			ULS.SendMappedEventImpl(false, tagID, eventID, data);
		}

		// Token: 0x0601B263 RID: 111203 RVA: 0x0095759B File Offset: 0x0095579B
		private static void SendStronglyTypedEvent(ULSEventBase eventID, params object[] data)
		{
			ULS.SendMappedEventImpl(true, 0U, eventID, data);
		}

		// Token: 0x0601B264 RID: 111204 RVA: 0x009575A8 File Offset: 0x009557A8
		private static void SendMappedEventImpl(bool fAllowBinaryTypes, uint tagID, ULSEventBase eventID, params object[] data)
		{
			GCHandle[] array = null;
			try
			{
				if (ULS.EnsureInitialized(true))
				{
					if (eventID == null)
					{
						ULS.SendTraceTag(963327032U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping SendMappedEvent because eventID is null");
					}
					else
					{
						byte[] array2;
						ULS.GetParamData(fAllowBinaryTypes, data, out array2, out array, null);
						ULS.NativeMethods.Call_DoMappedEventAp(tagID, eventID.Id, array2);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309475U, ULSCat.msoulscat_ULS, ex);
			}
			finally
			{
				ULS.FreeHandles(array);
			}
		}

		// Token: 0x0601B265 RID: 111205 RVA: 0x00957630 File Offset: 0x00955830
		public static int GetMappedEventId(ULSEventBase eventID)
		{
			try
			{
				if (!ULS.EnsureInitialized(false) || eventID == null)
				{
					return 0;
				}
				return ULS.NativeMethods.Call_ULSGetMappedEventId(eventID.Id);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309476U, ULSCat.msoulscat_ULS, ex);
			}
			return 0;
		}

		// Token: 0x0601B266 RID: 111206 RVA: 0x00957680 File Offset: 0x00955880
		public static void CorrelationCloseExistingAndStartNew(Guid guid)
		{
			try
			{
				if (ULS.EnsureInitialized(true))
				{
					ULS.SendTraceTag(2208077U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Clearing all existing correlation context from this thread");
					ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
					if (correlationContext != null)
					{
						lock (correlationContext.GuidStack)
						{
							correlationContext.GuidStack.Clear();
						}
					}
					Guid[] array = new Guid[0];
					ULS.NativeMethods.Call_ULSCorrelationSet(array, array.Length);
					ULS.CorrelationStart(guid);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2208078U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B267 RID: 111207 RVA: 0x00957728 File Offset: 0x00955928
		public static void CorrelationStart()
		{
			ULS.CorrelationStart(Guid.NewGuid());
		}

		// Token: 0x0601B268 RID: 111208 RVA: 0x00957734 File Offset: 0x00955934
		public static void CorrelationStart(Guid guid)
		{
			try
			{
				if (ULS.EnsureInitialized(true))
				{
					if (guid == Guid.Empty)
					{
						guid = Guid.NewGuid();
					}
					ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
					if (correlationContext != null)
					{
						lock (correlationContext.GuidStack)
						{
							if (correlationContext.GuidStack.Count + 1 >= 32)
							{
								ULS.SendTraceTag(2208080U, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "Correlation stack exceeded threshold, clearing the oldest items from the stack");
								Guid[] array = new Guid[16];
								for (int i = 0; i < array.Length; i++)
								{
									array[i] = correlationContext.GuidStack.Pop();
								}
								correlationContext.GuidStack.Clear();
								for (int j = array.Length - 1; j > 0; j--)
								{
									correlationContext.GuidStack.Push(array[j]);
								}
								Guid[] array2 = correlationContext.GuidStack.ToArray();
								ULS.NativeMethods.Call_ULSCorrelationSet(array2, array2.Length);
							}
							correlationContext.GuidStack.Push(guid);
							if (correlationContext.GuidStack.Count == 1)
							{
								correlationContext.CorrelationOverride = guid;
							}
						}
					}
					ULS.NativeMethods.Call_ULSCorrelationStart(ref guid);
					ULS.EnsureManagedActivityId();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309477U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B269 RID: 111209 RVA: 0x009578A8 File Offset: 0x00955AA8
		public static void CorrelationEnd()
		{
			try
			{
				if (ULS.EnsureInitialized(true))
				{
					ULS.NativeMethods.Call_ULSCorrelationEnd();
					ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
					if (correlationContext != null)
					{
						ULS.RefreshTraceOverrideInCorrelationContext(correlationContext);
						lock (correlationContext.GuidStack)
						{
							if (correlationContext.GuidStack.Count > 0)
							{
								correlationContext.GuidStack.Pop();
							}
							if (correlationContext.GuidStack.Count <= 0)
							{
								Guid empty = Guid.Empty;
							}
							else
							{
								correlationContext.GuidStack.Peek();
							}
							ULS.CorrelationGet();
							if (correlationContext.GuidStack.Count == 0)
							{
								Guid correlationOverride = correlationContext.CorrelationOverride;
								if (correlationOverride != Guid.Empty)
								{
									EventProvider.SetActivityId(ref correlationOverride);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309478U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B26A RID: 111210 RVA: 0x00957994 File Offset: 0x00955B94
		public static Guid CorrelationGet()
		{
			Guid empty = Guid.Empty;
			try
			{
				if (!ULS.EnsureInitialized(true))
				{
					return empty;
				}
				ULS.NativeMethods.Call_ULSCorrelationGet(ref empty);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(845901167U, ULSCat.msoulscat_ULS, ex);
			}
			return empty;
		}

		// Token: 0x0601B26B RID: 111211 RVA: 0x009579E4 File Offset: 0x00955BE4
		public static Guid CorrelationGetVisibleID()
		{
			Guid empty = Guid.Empty;
			try
			{
				if (!ULS.EnsureInitialized(true))
				{
					return empty;
				}
				ULS.NativeMethods.Call_ULSCorrelationGetVisibleID(ref empty);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1635282230U, ULSCat.msoulscat_ULS, ex);
			}
			return empty;
		}

		// Token: 0x0601B26C RID: 111212 RVA: 0x00957A34 File Offset: 0x00955C34
		private static void RefreshTraceOverrideInCorrelationContext(ULS.CorrelationContext correlationContext)
		{
			if (correlationContext != null)
			{
				if (ULS.hTraceLevelOverride != 4294967295U)
				{
					int num = ULS.NativeMethods.TlsGetValue(ULS.hTraceLevelOverride).ToInt32();
					correlationContext.TraceLevelOverride = (ULSTraceLevel)num;
				}
				if (ULS.hTraceLevelOverrideRegAPI != 4294967295U)
				{
					int num2 = ULS.NativeMethods.TlsGetValue(ULS.hTraceLevelOverrideRegAPI).ToInt32();
					correlationContext.TraceLevelOverrideRegAPI = num2;
				}
			}
		}

		// Token: 0x0601B26D RID: 111213 RVA: 0x00957A88 File Offset: 0x00955C88
		public static void CorrelationAdd(string key, string value)
		{
			try
			{
				if (ULS.EnsureInitialized(true))
				{
					ULS.NativeMethods.Call_ULSCorrelationAdd(key, value);
					ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
					ULS.RefreshTraceOverrideInCorrelationContext(correlationContext);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1836544869U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B26E RID: 111214 RVA: 0x00957AD8 File Offset: 0x00955CD8
		public static void TraceLevelOverrideStart(ULSTraceLevel level)
		{
			try
			{
				if (ULS.EnsureInitialized(true))
				{
					ULS.NativeMethods.Call_ULSTraceLevelOverrideStart(level);
					ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
					if (correlationContext != null)
					{
						correlationContext.TraceLevelOverride = level;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(846608487U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B26F RID: 111215 RVA: 0x00957B2C File Offset: 0x00955D2C
		public static bool GetOverrideTraceLevel(ref ULSTraceLevel level)
		{
			try
			{
				if (!ULS.EnsureInitialized(true))
				{
					return false;
				}
				ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
				if (correlationContext != null)
				{
					level = correlationContext.TraceLevelOverride;
					return true;
				}
				return ULS.NativeMethods.Call_ULSGetOverrideTraceLevel(ref level);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(291036U, ULSCat.msoulscat_ULS, ex);
			}
			return false;
		}

		// Token: 0x0601B270 RID: 111216 RVA: 0x00957B8C File Offset: 0x00955D8C
		public static void TraceLevelOverrideStop()
		{
			try
			{
				if (ULS.EnsureInitialized(true))
				{
					ULS.NativeMethods.Call_ULSTraceLevelOverrideStop();
					ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
					ULS.RefreshTraceOverrideInCorrelationContext(correlationContext);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(846608488U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B271 RID: 111217 RVA: 0x00957BDC File Offset: 0x00955DDC
		public static void FlushTrace()
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					ULS.NativeMethods.Call_ULSFlushTrace();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309479U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B272 RID: 111218 RVA: 0x00957C20 File Offset: 0x00955E20
		private static void CacheTraceGap(ULS.CorrelationContext context, uint tagID)
		{
			if (context != null)
			{
				Stopwatch lastCachedTraceTime = context.LastCachedTraceTime;
				List<Tuple<uint, uint, long>> largeGaps = context.LargeGaps;
				uint lastCachedTraceTagID = context.LastCachedTraceTagID;
				lock (lastCachedTraceTime)
				{
					long elapsedMilliseconds = lastCachedTraceTime.ElapsedMilliseconds;
					if (largeGaps.Count == 0 || largeGaps[0].Item3 < elapsedMilliseconds)
					{
						largeGaps.Clear();
						largeGaps.Add(Tuple.Create<uint, uint, long>(lastCachedTraceTagID, tagID, elapsedMilliseconds));
					}
					lastCachedTraceTime.Restart();
					context.LastCachedTraceTagID = tagID;
				}
			}
		}

		// Token: 0x0601B273 RID: 111219 RVA: 0x00957CB0 File Offset: 0x00955EB0
		private static void CacheMicroTrace(ULS.CorrelationContext context, uint tagID, ULSTraceLevel level)
		{
			if (context != null && (context.MicroTraceTags == null || context.MicroTraceTags.Length < 10000))
			{
				Stopwatch lastMicroTraceTime = context.LastMicroTraceTime;
				StringBuilder stringBuilder = context.MicroTraceTags;
				if (ULS.ShouldTrace(ULSCat.msoulscat_ULS_MicroTrace, level))
				{
					lock (lastMicroTraceTime)
					{
						long elapsedMilliseconds = lastMicroTraceTime.ElapsedMilliseconds;
						if (stringBuilder == null)
						{
							stringBuilder = (context.MicroTraceTags = new StringBuilder(4000));
						}
						else
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(elapsedMilliseconds);
						stringBuilder.Append(' ');
						stringBuilder.Append(TaggingUtilities.GetTagFromiTag(tagID));
						lastMicroTraceTime.Restart();
					}
				}
			}
		}

		// Token: 0x0601B274 RID: 111220 RVA: 0x00957D70 File Offset: 0x00955F70
		private static void CacheTraceId(uint tagID, ULSTraceLevel level)
		{
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			ULS.CacheTraceGap(correlationContext, tagID);
			ULS.CacheMicroTrace(correlationContext, tagID, level);
		}

		// Token: 0x0601B275 RID: 111221 RVA: 0x00957D94 File Offset: 0x00955F94
		private static void CacheSkippedTrace(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
		{
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				correlationContext.LastSkippedTraceTime = DateTime.UtcNow;
				correlationContext.LastSkippedTraceTagID = tagID;
				correlationContext.LastSkippedTraceCategoryID = categoryID.Id;
				correlationContext.LastSkippedTraceLevel = (int)level;
				correlationContext.LastSkippedTraceOutput = (ULS.ExpandForcedLoggingCachedMessages ? ULS.GetFormattedString(output, data) : output);
			}
		}

		// Token: 0x0601B276 RID: 111222 RVA: 0x00957DE8 File Offset: 0x00955FE8
		private static void HandleLoggingGaps()
		{
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				if (correlationContext.LastSkippedTraceTime != DateTime.MaxValue && correlationContext.LastTracedTime.AddMilliseconds((double)ULS.MaxLoggingGap) < DateTime.UtcNow)
				{
					string text = string.Concat(new object[]
					{
						"[Forced due to logging gap, cached @ ",
						correlationContext.LastSkippedTraceTime.ToLocalTime().ToString("MM/dd/yyyy HH:mm:ss.ff", CultureInfo.InvariantCulture),
						", Original Level: ",
						(ULSTraceLevel)correlationContext.LastSkippedTraceLevel,
						"] ",
						correlationContext.LastSkippedTraceOutput
					});
					ULS.SendTraceImpl(correlationContext.LastSkippedTraceTagID, new ULSCatBase(correlationContext.LastSkippedTraceCategoryID), ULSTraceLevel.High, text, null);
				}
				correlationContext.LastSkippedTraceTime = DateTime.MaxValue;
				correlationContext.LastTracedTime = DateTime.UtcNow;
			}
		}

		// Token: 0x0601B277 RID: 111223 RVA: 0x00957EC8 File Offset: 0x009560C8
		private static void SendTraceData(uint tagID, ULS.ULSProxyOriginData originData, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
		{
			ULS.CacheTraceId(tagID, level);
			bool flag = false;
			if ((originData == null || !originData.ForceTrace) && !ULS.ShouldTrace(categoryID, level, true, out flag))
			{
				ULS.CacheSkippedTrace(tagID, categoryID, level, output, data);
				return;
			}
			ULS.HandleLoggingGaps();
			if (flag)
			{
				output = string.Concat(new object[] { "[Forced due to logging gap, Original Level: ", level, "] ", output });
				level = ULSTraceLevel.High;
				if (!ULS.ExpandForcedLoggingMessages)
				{
					data = null;
				}
			}
			ULS.SendTraceImpl(tagID, originData, categoryID, level, output, data);
		}

		// Token: 0x0601B278 RID: 111224 RVA: 0x00957F58 File Offset: 0x00956158
		public static Tuple<uint, uint, long> GetLongestGapFromContext()
		{
			Tuple<uint, uint, long> tuple = new Tuple<uint, uint, long>(0U, 0U, 0L);
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				long num = -1L;
				for (int i = 0; i < correlationContext.LargeGaps.Count; i++)
				{
					Tuple<uint, uint, long> tuple2 = correlationContext.LargeGaps[i];
					if (tuple2.Item3 > num)
					{
						tuple = tuple2;
						num = tuple2.Item3;
					}
				}
			}
			return tuple;
		}

		// Token: 0x0601B279 RID: 111225 RVA: 0x00957FB8 File Offset: 0x009561B8
		public static string FlushMicroTrace()
		{
			string text = null;
			ULS.CorrelationContext correlationContext = ULS.CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				try
				{
					int num = 0;
					ULSTraceLevel[] array = new ULSTraceLevel[]
					{
						ULSTraceLevel.VerboseEx,
						ULSTraceLevel.Verbose,
						ULSTraceLevel.Medium,
						ULSTraceLevel.High,
						ULSTraceLevel.Monitorable
					};
					while (!ULS.ShouldTrace(ULSCat.msoulscat_ULS_MicroTrace, array[num]))
					{
						num++;
						if (num >= array.Length)
						{
							num = 2;
							break;
						}
					}
					lock (correlationContext.LastMicroTraceTime)
					{
						text = ((correlationContext.MicroTraceTags == null) ? "(none)" : correlationContext.MicroTraceTags.ToString());
						ULS.SendTraceImpl(ULS.MicroTraceiTag, ULSCat.msoulscat_ULS_MicroTrace, array[num], "Micro Trace Tags: " + text, null);
					}
				}
				catch
				{
					ULS.SendTraceImpl(ULS.MicroTraceiTag, ULSCat.msoulscat_ULS_MicroTrace, ULSTraceLevel.Medium, "Micro Trace Tags: (failed)", null);
				}
				finally
				{
					correlationContext.MicroTraceTags = null;
				}
			}
			return text;
		}

		// Token: 0x0601B27A RID: 111226 RVA: 0x009580CC File Offset: 0x009562CC
		public static void SendTraceTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level)
		{
			try
			{
				ULS.SendTraceData(tagID, null, categoryID, level, string.Empty, null);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309483U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B27B RID: 111227 RVA: 0x00958110 File Offset: 0x00956310
		public static void SendTraceTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output)
		{
			try
			{
				ULS.SendTraceData(tagID, null, categoryID, level, output, null);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(946682211U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B27C RID: 111228 RVA: 0x00958150 File Offset: 0x00956350
		public static void SendTraceTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
		{
			try
			{
				ULS.SendTraceData(tagID, null, categoryID, level, output, data);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309485U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B27D RID: 111229 RVA: 0x00958190 File Offset: 0x00956390
		public static void SendProxyTraceTag(uint tagID, string exeName, DateTime timestamp, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
		{
			try
			{
				ULS.SendTraceData(tagID, new ULS.ULSProxyOriginData
				{
					ExeName = exeName,
					Timestamp = timestamp
				}, categoryID, level, output, data);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(3784914U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B27E RID: 111230 RVA: 0x009581E4 File Offset: 0x009563E4
		private static void InitializeCriticalTraceMonitor()
		{
			SPCriticalTraceCounter.Initialize();
		}

		// Token: 0x0601B27F RID: 111231 RVA: 0x009581EB File Offset: 0x009563EB
		private static void InitializeCriticalTraceMonitor(uint tagID, ULSTraceLevel level)
		{
			SPCriticalTraceCounter.Initialize(tagID, (int)level);
		}

		// Token: 0x0601B280 RID: 111232 RVA: 0x009581F4 File Offset: 0x009563F4
		private static void SendTraceImpl(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, object[] data)
		{
			ULS.SendTraceImpl(tagID, null, categoryID, level, output, data);
		}

		// Token: 0x0601B281 RID: 111233 RVA: 0x00958204 File Offset: 0x00956404
		private static void SendTraceImpl(uint tagID, ULS.ULSProxyOriginData originData, ULSCatBase categoryID, ULSTraceLevel level, string output, object[] data)
		{
			try
			{
				ULS.s_threadInSendTrace++;
				if (ULS.s_threadInSendTrace <= 2)
				{
					if (ULS.OnSendTrace != null)
					{
						ULS.OnSendTrace(ref tagID, ref categoryID, ref level, ref output);
					}
					ULS.InitializeCriticalTraceMonitor(tagID, level);
					if (ULS.EnsureInitialized(true))
					{
						string formattedString = ULS.GetFormattedString(output, data);
						if (categoryID == null)
						{
							categoryID = ULSCat.msoulscat_Unknown;
						}
						if (originData != null)
						{
							ULS.NativeMethods.Call_ULSProxySendFormattedTrace(tagID, originData.ExeName, (ulong)(originData.Timestamp.Ticks - new DateTime(1601, 1, 1).Ticks), categoryID.Id, level, formattedString, false);
						}
						else
						{
							ULS.NativeMethods.Call_ULSSendFormattedTrace(tagID, categoryID.Id, level, formattedString, false);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(945906538U, ULSCat.msoulscat_ULS, ex);
			}
			finally
			{
				ULS.s_threadInSendTrace--;
			}
		}

		// Token: 0x0601B282 RID: 111234 RVA: 0x009582F4 File Offset: 0x009564F4
		internal static void __ULSSendCustomTrace(uint tagID, string categoryName, string areaName, ULSTraceLevel level, string formatString, params object[] data)
		{
			if (!ULS.EnsureInitialized(true))
			{
				return;
			}
			string formattedString = ULS.GetFormattedString(formatString, data);
			try
			{
				ULS.NativeMethods.Call_ULSSendCustomTrace(tagID, categoryName, areaName, level, formattedString);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1718104176U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B283 RID: 111235 RVA: 0x00958344 File Offset: 0x00956544
		public static void SendTraceWithCallStackTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level)
		{
			try
			{
				if (ULS.ShouldTrace(categoryID, level))
				{
					ULS.SendTraceWithCallstackImpl(tagID, categoryID, level, null, null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1630763365U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B284 RID: 111236 RVA: 0x0095838C File Offset: 0x0095658C
		public static void SendTraceWithCallStackTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output)
		{
			try
			{
				if (ULS.ShouldTrace(categoryID, level))
				{
					ULS.SendTraceWithCallstackImpl(tagID, categoryID, level, output, null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1630763366U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B285 RID: 111237 RVA: 0x009583D4 File Offset: 0x009565D4
		public static void SendTraceWithCallStackTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
		{
			try
			{
				if (ULS.ShouldTrace(categoryID, level))
				{
					ULS.SendTraceWithCallstackImpl(tagID, categoryID, level, output, data);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1630763367U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B286 RID: 111238 RVA: 0x0095841C File Offset: 0x0095661C
		private static void SendTraceWithCallstackImpl(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, object[] data)
		{
			try
			{
				StackTrace stackTrace = new StackTrace(2);
				string text = " StackTrace:" + stackTrace.ToString();
				text = text.Replace("{", "{{");
				text = text.Replace("}", "}}");
				if (string.IsNullOrEmpty(output))
				{
					output = text;
				}
				else
				{
					output += text;
				}
				ULS.SendTraceImpl(tagID, categoryID, level, output, data);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1630763368U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B287 RID: 111239 RVA: 0x009584AC File Offset: 0x009566AC
		private static void SendTraceToHttpContext(uint tagID, string category, ULSTraceLevel level, string output)
		{
			try
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					SPCriticalTraceCounter.AddDataToScope(tagID, category, (int)level, output);
					if (httpContext.Trace.IsEnabled)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "Tag({0}) {1}", new object[]
						{
							ULS.EventIdToString(tagID),
							output
						});
						if (level <= ULSTraceLevel.Unexpected)
						{
							httpContext.Trace.Warn(category, text);
						}
						else
						{
							httpContext.Trace.Write(category, text);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309486U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B288 RID: 111240 RVA: 0x00958544 File Offset: 0x00956744
		public static void SetErrorReportingAutomaticUpload(bool enabled)
		{
			if (!ULS.EnsureInitialized(false))
			{
				return;
			}
			try
			{
				ULS.NativeMethods.Call_ULSSetErrorReportingAutomaticUpload(enabled);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(946549615U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B289 RID: 111241 RVA: 0x009585B4 File Offset: 0x009567B4
		public static void SendWatsonOnExceptionTag(uint tagID, ULSCatBase categoryID, string output, bool fRethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock)
		{
			if (tryBlock == null)
			{
				return;
			}
			FirstChanceHandler.TryBlock tryBlock2 = (FirstChanceHandler.TryBlock)Delegate.CreateDelegate(typeof(FirstChanceHandler.TryBlock), tryBlock.Target, tryBlock.Method);
			FirstChanceHandler.CatchBlock catchBlock2 = null;
			if (catchBlock != null)
			{
				catchBlock2 = (FirstChanceHandler.CatchBlock)Delegate.CreateDelegate(typeof(FirstChanceHandler.CatchBlock), catchBlock.Target, catchBlock.Method);
			}
			FirstChanceHandler.FinallyBlock finallyBlock2 = null;
			if (finallyBlock != null)
			{
				finallyBlock2 = (FirstChanceHandler.FinallyBlock)Delegate.CreateDelegate(typeof(FirstChanceHandler.FinallyBlock), finallyBlock.Target, finallyBlock.Method);
			}
			FirstChanceHandler.ExceptionFilter(fRethrowException, tryBlock2, delegate(Exception ex)
			{
				ULS.SendExceptionTag(tagID, categoryID, ex, output, new object[0]);
				return true;
			}, catchBlock2, finallyBlock2);
		}

		// Token: 0x0601B28A RID: 111242 RVA: 0x0095866B File Offset: 0x0095686B
		private static void CopyStringToBucketParameter(out char[] parameter, string sourceString)
		{
			parameter = new char[255];
			sourceString.CopyTo(0, parameter, 0, Math.Min(255, sourceString.Length));
		}

		// Token: 0x0601B28B RID: 111243 RVA: 0x00958694 File Offset: 0x00956894
		private static uint GetTimestampForModule(Module module)
		{
			uint num = uint.MaxValue;
			IntPtr hinstance = Marshal.GetHINSTANCE(module);
			if (hinstance != IntPtr.Zero)
			{
				num = ULS.NativeMethods.GetTimestampForLoadedLibrary(hinstance);
			}
			return num;
		}

		// Token: 0x0601B28C RID: 111244 RVA: 0x009586C0 File Offset: 0x009568C0
		private static string GetCustomExceptionStringRepresentation(Exception ex)
		{
			string text = ex.GetType().Name;
			SPException ex2 = ex as SPException;
			if (ex2 != null)
			{
				uint errorCode = (uint)ex2.ErrorCode;
				text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					ex2.GetType().Name,
					errorCode.ToString("X8", CultureInfo.InvariantCulture)
				});
			}
			return text;
		}

		// Token: 0x0601B28D RID: 111245 RVA: 0x00958728 File Offset: 0x00956928
		private static void PopulateBucketParameters(uint tagID, Exception ex, out ULS.BucketParameters bucketParams)
		{
			bucketParams = default(ULS.BucketParameters);
			if (ex != null)
			{
				StackTrace stackTrace = new StackTrace(ex, false);
				StackFrame frame;
				if (stackTrace.FrameCount > 0 && (frame = stackTrace.GetFrame(0)) != null)
				{
					bool flag = frame.GetILOffset() != -1;
					bool flag2 = Marshal.GetExceptionPointers() != IntPtr.Zero;
					if (flag || !flag2)
					{
						MethodBase method;
						Module module;
						Assembly assembly;
						if (null != (method = frame.GetMethod()) && null != (module = method.Module) && null != (assembly = module.Assembly))
						{
							AssemblyName name = assembly.GetName();
							if (name == null)
							{
								bucketParams.dw3 = uint.MaxValue;
								bucketParams.dw4 = uint.MaxValue;
							}
							else
							{
								if (assembly.ManifestModule == module)
								{
									ULS.CopyStringToBucketParameter(out bucketParams.p3, name.Name);
								}
								else
								{
									ULS.CopyStringToBucketParameter(out bucketParams.p3, name.Name + "+" + module.Name);
								}
								FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
								if (versionInfo != null && versionInfo.FileVersion != null)
								{
									bucketParams.dw4 = (uint)((versionInfo.FileMajorPart << 24) | (versionInfo.FileMinorPart << 16) | versionInfo.FileBuildPart);
								}
								else
								{
									bucketParams.dw4 = uint.MaxValue;
								}
							}
							bucketParams.dw5 = ULS.GetTimestampForModule(module);
							bucketParams.dw6 = (uint)(method.MetadataToken & 16777215);
							bucketParams.dw7 = (uint)frame.GetILOffset();
						}
						string text = ex.GetType().Name;
						SqlException ex2;
						COMException ex3;
						if ((ex2 = ex as SqlException) != null)
						{
							text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[]
							{
								ex2.GetType().Name,
								ex2.Number,
								ex2.State
							});
						}
						else if ((ex3 = ex as COMException) != null)
						{
							uint errorCode = (uint)ex3.ErrorCode;
							text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
							{
								ex3.GetType().Name,
								errorCode.ToString("X8", CultureInfo.InvariantCulture)
							});
						}
						else
						{
							try
							{
								text = ULS.GetCustomExceptionStringRepresentation(ex);
							}
							catch (FileNotFoundException)
							{
								ULS.SendTraceTag(1647933553U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "use exception type name as P8 param because some dependency dlls cannot be found");
							}
						}
						ULS.CopyStringToBucketParameter(out bucketParams.p8, text);
					}
				}
			}
			bucketParams.dw9 = tagID;
			bucketParams.fInited = 1;
		}

		// Token: 0x0601B28E RID: 111246 RVA: 0x009589B4 File Offset: 0x00956BB4
		public static void SendExceptionTag(uint tagID, ULSCatBase categoryID, Exception ex)
		{
			ULS.SendExceptionExTag(tagID, categoryID, ex, null, string.Empty, new object[0]);
		}

		// Token: 0x0601B28F RID: 111247 RVA: 0x009589CA File Offset: 0x00956BCA
		public static void SendExceptionTag(uint tagID, ULSCatBase categoryID, Exception ex, string output, params object[] data)
		{
			ULS.SendExceptionExTag(tagID, categoryID, ex, null, output, data);
		}

		// Token: 0x0601B290 RID: 111248 RVA: 0x00958A08 File Offset: 0x00956C08
		public static void SendExceptionExTag(uint tagID, ULSCatBase categoryID, Exception ex, string files, string output, params object[] data)
		{
			try
			{
				ULS.s_threadInSendException++;
				if (ULS.s_threadInSendException <= 2)
				{
					if (!ULS.ShouldWatson())
					{
						try
						{
							ExWatsonSetup.Instance.SendWatsonReport(ex);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(6641377U, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "SendWatsonReport encountered an Error. {0}.", new object[] { ex2.Message });
						}
					}
					if (!ULS.CheckWatsonSuppression(tagID, categoryID, ex))
					{
						ULS.InitializeCriticalTraceMonitor();
						if (ULS.EnsureInitialized(true))
						{
							string dumpFileName = null;
							if (ULS.NativeMethods.Call_ULSShouldReportException() != 0)
							{
								dumpFileName = ULS.TextMiniDump(ex, tagID);
							}
							if (!string.IsNullOrEmpty(dumpFileName))
							{
								if (string.IsNullOrEmpty(files))
								{
									files = dumpFileName;
								}
								else
								{
									files = files + "|" + dumpFileName;
								}
							}
							string formattedString = ULS.GetFormattedString(output, data);
							ULS.ReportWatsonException(tagID, categoryID, files, formattedString, ex);
							Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
							{
								if (!string.IsNullOrEmpty(dumpFileName) && File.Exists(dumpFileName))
								{
									File.Delete(dumpFileName);
								}
							});
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(862546535U, ULSCat.msoulscat_ULS, ex3);
			}
			finally
			{
				ULS.s_threadInSendException--;
			}
		}

		// Token: 0x0601B291 RID: 111249 RVA: 0x00958B78 File Offset: 0x00956D78
		private static bool IsValidTimeframe(string text, int delay)
		{
			int hashCode = text.GetHashCode();
			if (ULS.buckets[hashCode] != null && ((DateTime)ULS.buckets[hashCode]).Add(new TimeSpan(delay / 60, delay % 60, 0)) > DateTime.Now)
			{
				return false;
			}
			ULS.buckets[hashCode] = DateTime.Now;
			return true;
		}

		// Token: 0x0601B292 RID: 111250 RVA: 0x00958BF4 File Offset: 0x00956DF4
		private static XmlReader GetReaderForXmlFragment(string fragment)
		{
			if (string.IsNullOrEmpty(fragment))
			{
				return null;
			}
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.CloseInput = true;
			return XmlReader.Create(new StringReader(fragment), xmlReaderSettings);
		}

		// Token: 0x0601B293 RID: 111251 RVA: 0x00958C34 File Offset: 0x00956E34
		private static void ParseClientInfo(string clientInfo, out string language, out string browserName, out string browserVersion)
		{
			language = null;
			browserName = null;
			browserVersion = null;
			using (XmlReader readerForXmlFragment = ULS.GetReaderForXmlFragment(clientInfo))
			{
				if (readerForXmlFragment == null)
				{
					return;
				}
				if (!readerForXmlFragment.IsStartElement("client"))
				{
					return;
				}
				bool flag = false;
				bool flag2 = false;
				while ((!flag || !flag2) && readerForXmlFragment.Read())
				{
					if (readerForXmlFragment.NodeType == XmlNodeType.Element)
					{
						if (!flag && readerForXmlFragment.Name == "language")
						{
							flag = true;
							language = readerForXmlFragment.ReadElementContentAsString();
						}
						if (!flag2 && readerForXmlFragment.Name == "browser")
						{
							flag2 = true;
							browserName = readerForXmlFragment.GetAttribute("name");
							browserVersion = readerForXmlFragment.GetAttribute("version");
						}
					}
				}
			}
			if ((string.IsNullOrEmpty(browserName) || string.IsNullOrEmpty(browserVersion)) && HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.Browser != null)
			{
				browserName = HttpContext.Current.Request.Browser.Browser;
				browserVersion = HttpContext.Current.Request.Browser.Version;
			}
			if ((string.IsNullOrEmpty(language) || (language.Length != 2 && (language.Length != 5 || language[2] != '-'))) && HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.UserLanguages != null && HttpContext.Current.Request.UserLanguages.Length > 0)
			{
				language = HttpContext.Current.Request.UserLanguages[0];
			}
		}

		// Token: 0x0601B294 RID: 111252 RVA: 0x00958DCC File Offset: 0x00956FCC
		private static void ParseCallstack(string callStack, out string functionName)
		{
			functionName = null;
			using (XmlReader readerForXmlFragment = ULS.GetReaderForXmlFragment(callStack))
			{
				if (readerForXmlFragment != null)
				{
					if (readerForXmlFragment.IsStartElement("stack"))
					{
						if (readerForXmlFragment.ReadToDescendant("function"))
						{
							if (!(readerForXmlFragment.GetAttribute("depth") != "0"))
							{
								functionName = readerForXmlFragment.GetAttribute("signature");
								if (!string.IsNullOrEmpty(functionName))
								{
									int num = functionName.IndexOf('(');
									if (num == 0)
									{
										functionName = "anonymous";
									}
									else if (num != -1)
									{
										functionName = functionName.Substring(0, num);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601B295 RID: 111253 RVA: 0x00958F08 File Offset: 0x00957108
		private static string SanitizeParameter(string input)
		{
			char[] array = new char[]
			{
				':', '\\', '/', '<', '>', '"', '|', '*', '?', '&',
				',', '%', ' ', '^', '`', '#'
			};
			string[] array2 = new string[]
			{
				"CON", "PRN", "AUX", "CLOCK$", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5",
				"COM6", "COM7", "COM8", "COM9", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6",
				"LPT7", "LPT8", "LPT9"
			};
			StringBuilder stringBuilder = new StringBuilder(input);
			if (Array.Exists<string>(array2, (string a) => input.StartsWith(a, StringComparison.OrdinalIgnoreCase) && (a.Length == input.Length || (input.Length > a.Length && input[a.Length] == '.'))))
			{
				stringBuilder[0] = 'X';
			}
			for (int i = 0; i < stringBuilder.Length; i++)
			{
				if (char.IsControl(stringBuilder[i]) || Array.IndexOf<char>(array, stringBuilder[i]) != -1)
				{
					stringBuilder[i] = '_';
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601B296 RID: 111254 RVA: 0x0095908C File Offset: 0x0095728C
		private static string[] GetParametersFromClientScriptException(ULS.ClientScriptExceptionParams cse)
		{
			if (cse.CallStack == null)
			{
				cse.CallStack = string.Empty;
			}
			if (cse.ClientInfo == null)
			{
				cse.ClientInfo = string.Empty;
			}
			if (cse.ErrorFile == null)
			{
				cse.ErrorFile = string.Empty;
			}
			if (cse.ErrorMessage == null)
			{
				cse.ErrorMessage = string.Empty;
			}
			if (cse.OriginalFileName == null)
			{
				cse.OriginalFileName = string.Empty;
			}
			if (cse.ProductName == null)
			{
				cse.ProductName = string.Empty;
			}
			if (cse.ProductVersion == null)
			{
				cse.ProductVersion = string.Empty;
			}
			if (cse.CallStack.Length + cse.ClientInfo.Length + cse.ErrorFile.Length + cse.ErrorMessage.Length + cse.OriginalFileName.Length + cse.ProductName.Length + cse.ProductVersion.Length > 6144)
			{
				ULS.SendTraceTag(1668641584U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "ULSClientScriptException14 ignored; incoming data size exceeded limit");
				return null;
			}
			string text;
			ULS.ParseCallstack(cse.CallStack, out text);
			string text2;
			string text3;
			string text4;
			ULS.ParseClientInfo(cse.ClientInfo, out text2, out text3, out text4);
			string text5 = cse.ProductVersion;
			if (!string.IsNullOrEmpty(text5))
			{
				string[] array = text5.Split(new char[] { '.' });
				if (array.Length > 3)
				{
					array[3] = "0";
					text5 = string.Join(".", array, 0, 4);
				}
			}
			string[] array2 = new string[]
			{
				cse.ProductName,
				text5,
				cse.ErrorLine.ToString(CultureInfo.InvariantCulture),
				(text2 != null && text2.StartsWith("en", StringComparison.OrdinalIgnoreCase)) ? cse.ErrorMessage : "NON-ENGLISH",
				text3,
				text4,
				null,
				cse.ErrorColumn.ToString(CultureInfo.InvariantCulture)
			};
			string text6 = null;
			if (!string.IsNullOrEmpty(cse.OriginalFileName))
			{
				text6 = cse.OriginalFileName;
			}
			else if (!string.IsNullOrEmpty(cse.ErrorFile) && (cse.ErrorFile.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || cse.ErrorFile.EndsWith(".axd", StringComparison.OrdinalIgnoreCase)))
			{
				text6 = cse.ErrorFile;
			}
			if (!string.IsNullOrEmpty(text6) && !string.IsNullOrEmpty(text))
			{
				array2[6] = text6 + " " + text;
			}
			else if (!string.IsNullOrEmpty(text6))
			{
				array2[6] = text6;
			}
			else if (!string.IsNullOrEmpty(text))
			{
				array2[6] = text;
			}
			if (string.IsNullOrEmpty(array2[6]))
			{
				array2[2] = null;
			}
			for (int i = 0; i < array2.Length; i++)
			{
				if (string.IsNullOrEmpty(array2[i]))
				{
					array2[i] = "MISSING";
				}
				else
				{
					array2[i] = ULS.SanitizeParameter(array2[i]);
				}
			}
			return array2;
		}

		// Token: 0x0601B297 RID: 111255 RVA: 0x00959588 File Offset: 0x00957788
		public static string[] SendClientScriptWatsonException(ULS.ClientScriptExceptionParams cse)
		{
			if (!ULS.ShouldWatson())
			{
				return null;
			}
			string[] parametersFromClientScriptException = ULS.GetParametersFromClientScriptException(cse);
			if (parametersFromClientScriptException == null)
			{
				return null;
			}
			string text = string.Join(";", parametersFromClientScriptException);
			ULS.SendTraceTag(2020631409U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "ULSClientScriptException14 parameters: {0}", new object[] { text });
			if (DateTime.Now - ULS.s_LastClientScriptReport < ULS.s_ClientScriptReportInterval || !Monitor.TryEnter(ULS.s_clientScriptSyncRoot))
			{
				ULS.SendTraceTag(1664627313U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "ULSClientScriptException14 ignored; incoming rate exceeded throttle");
				return null;
			}
			try
			{
				if (ULS.IsValidTimeframe(text, cse.Delay))
				{
					string tempFileName = null;
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						tempFileName = ULS.GetTempFileName();
						if (tempFileName != null)
						{
							XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
							xmlWriterSettings.Encoding = Encoding.UTF8;
							xmlWriterSettings.Indent = true;
							using (XmlWriter xmlWriter = XmlWriter.Create(tempFileName, xmlWriterSettings))
							{
								xmlWriter.WriteStartDocument();
								xmlWriter.WriteStartElement("exception");
								xmlWriter.WriteAttributeString("source", "javascript");
								xmlWriter.WriteAttributeString("version", "1.0");
								xmlWriter.WriteStartElement("message");
								xmlWriter.WriteString(cse.ErrorMessage);
								xmlWriter.WriteEndElement();
								xmlWriter.WriteStartElement("line");
								xmlWriter.WriteString(cse.ErrorLine.ToString(CultureInfo.InvariantCulture));
								xmlWriter.WriteEndElement();
								xmlWriter.WriteStartElement("file");
								xmlWriter.WriteString(cse.ErrorFile);
								xmlWriter.WriteEndElement();
								xmlWriter.WriteStartElement("productVersion");
								xmlWriter.WriteString(cse.ProductVersion);
								xmlWriter.WriteEndElement();
								xmlWriter.WriteStartElement("timestamp");
								xmlWriter.WriteString(DateTimeOffset.Now.ToString("o", CultureInfo.InvariantCulture));
								xmlWriter.WriteEndElement();
								using (XmlReader readerForXmlFragment = ULS.GetReaderForXmlFragment(cse.ClientInfo))
								{
									if (readerForXmlFragment != null)
									{
										xmlWriter.WriteNode(readerForXmlFragment, false);
									}
								}
								using (XmlReader readerForXmlFragment2 = ULS.GetReaderForXmlFragment(cse.CallStack))
								{
									if (readerForXmlFragment2 != null)
									{
										xmlWriter.WriteNode(readerForXmlFragment2, false);
									}
								}
								xmlWriter.WriteEndElement();
								xmlWriter.WriteEndDocument();
							}
						}
					});
					ULS.BucketParameters bucketParameters = default(ULS.BucketParameters);
					ULS.CopyStringToBucketParameter(out bucketParameters.eventTypeName, "ULSClientScriptException14");
					ULS.CopyStringToBucketParameter(out bucketParameters.p1, parametersFromClientScriptException[0]);
					ULS.CopyStringToBucketParameter(out bucketParameters.p2, parametersFromClientScriptException[1]);
					ULS.CopyStringToBucketParameter(out bucketParameters.p3, parametersFromClientScriptException[2]);
					ULS.CopyStringToBucketParameter(out bucketParameters.p4, parametersFromClientScriptException[3]);
					ULS.CopyStringToBucketParameter(out bucketParameters.p5, parametersFromClientScriptException[4]);
					ULS.CopyStringToBucketParameter(out bucketParameters.p6, parametersFromClientScriptException[5]);
					ULS.CopyStringToBucketParameter(out bucketParameters.p7, parametersFromClientScriptException[6]);
					ULS.CopyStringToBucketParameter(out bucketParameters.p8, parametersFromClientScriptException[7]);
					ULS.NativeMethods.Call_ULSSendWatsonBucket(ref bucketParameters, tempFileName);
					ULS.s_LastClientScriptReport = DateTime.Now;
				}
				else
				{
					ULS.SendTraceTag(2020631410U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Skipping sending of the same bucket because of timeframe");
				}
				return parametersFromClientScriptException;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(862352761U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Not reporting client exception due to a problem with the error report: {0}", new object[] { ex });
			}
			finally
			{
				Monitor.Exit(ULS.s_clientScriptSyncRoot);
			}
			return null;
		}

		// Token: 0x0601B298 RID: 111256 RVA: 0x009597A4 File Offset: 0x009579A4
		public static void ShipAssertTag(uint tagID, ULSCatBase categoryID, bool condition, string output, params object[] data)
		{
			ULS.AssertImpl(tagID, categoryID, condition, output, data);
		}

		// Token: 0x0601B299 RID: 111257 RVA: 0x009597B1 File Offset: 0x009579B1
		public static void ShipAssertTag(uint tagID, ULSCatBase categoryID, bool condition)
		{
			ULS.AssertImpl(tagID, categoryID, condition, null, null);
		}

		// Token: 0x0601B29A RID: 111258 RVA: 0x009597BD File Offset: 0x009579BD
		[Conditional("DEBUG")]
		public static void AssertTag(uint tagID, ULSCatBase categoryID, bool condition, string output, params object[] data)
		{
			ULS.AssertImpl(tagID, categoryID, condition, output, data);
		}

		// Token: 0x0601B29B RID: 111259 RVA: 0x009597CA File Offset: 0x009579CA
		[Conditional("DEBUG")]
		public static void AssertTag(uint tagID, ULSCatBase categoryID, bool condition)
		{
			ULS.AssertImpl(tagID, categoryID, condition, null, null);
		}

		// Token: 0x0601B29C RID: 111260 RVA: 0x009597D8 File Offset: 0x009579D8
		public static void PerfmonEvent(PCIDBase pcid)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					if (pcid == null)
					{
						ULS.SendTraceTag(963327033U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonEvent because pcid is null");
					}
					else
					{
						ULS.NativeMethods.Call_DoPerfmon(pcid.Id, 1L, ULS.PerfmonAction.Increment);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309489U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B29D RID: 111261 RVA: 0x00959840 File Offset: 0x00957A40
		public static void PerfmonSet(PCIDBase pcid, long value)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					if (pcid == null)
					{
						ULS.SendTraceTag(963327073U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonSet because pcid is null");
					}
					else
					{
						ULS.NativeMethods.Call_DoPerfmon(pcid.Id, value, ULS.PerfmonAction.Set);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309490U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B29E RID: 111262 RVA: 0x009598A4 File Offset: 0x00957AA4
		public static void PerfmonIncrement(PCIDBase pcid, long value)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					if (pcid == null)
					{
						ULS.SendTraceTag(963327074U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonIncrement because pcid is null");
					}
					else
					{
						ULS.NativeMethods.Call_DoPerfmon(pcid.Id, value, ULS.PerfmonAction.Increment);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309491U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B29F RID: 111263 RVA: 0x00959908 File Offset: 0x00957B08
		public static int PerfmonInstanceGetMaxNameLength()
		{
			int num;
			try
			{
				if (!ULS.EnsureInitialized(false))
				{
					num = 0;
				}
				else
				{
					num = ULS.NativeMethods.Call_ULSPerfmonInstanceGetMaxNameLength() - 1;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309494U, ULSCat.msoulscat_ULS, ex);
				num = 0;
			}
			return num;
		}

		// Token: 0x0601B2A0 RID: 111264 RVA: 0x0095998C File Offset: 0x00957B8C
		public static int PerfmonInstanceCreate(POIDBase poid, string name)
		{
			int num;
			try
			{
				if (!ULS.WaitForInitialization(30000))
				{
					num = 0;
				}
				else if (poid == null)
				{
					ULS.SendTraceTag(963327075U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceCreate because poid is null");
					num = 0;
				}
				else
				{
					int newInstance = 0;
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						newInstance = ULS.NativeMethods.Call_ULSPerfmonInstanceCreate(poid.Id, name);
					});
					num = newInstance;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309495U, ULSCat.msoulscat_ULS, ex);
				num = 0;
			}
			return num;
		}

		// Token: 0x0601B2A1 RID: 111265 RVA: 0x00959A34 File Offset: 0x00957C34
		public static void PerfmonInstanceEvent(int instanceHandle, PCIDBase pcid)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					if (pcid == null)
					{
						ULS.SendTraceTag(963327076U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceEvent because pcid is null");
					}
					else
					{
						ULS.NativeMethods.Call_DoPerfmonInstance(instanceHandle, pcid.Id, 1L, ULS.PerfmonAction.Increment);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309496U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B2A2 RID: 111266 RVA: 0x00959A9C File Offset: 0x00957C9C
		public static void PerfmonInstanceSet(int instanceHandle, PCIDBase pcid, long value)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					if (pcid == null)
					{
						ULS.SendTraceTag(963327077U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceSet because pcid is null");
					}
					else
					{
						ULS.NativeMethods.Call_DoPerfmonInstance(instanceHandle, pcid.Id, value, ULS.PerfmonAction.Set);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309497U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B2A3 RID: 111267 RVA: 0x00959B04 File Offset: 0x00957D04
		public static void PerfmonInstanceIncrement(int instanceHandle, PCIDBase pcid, long value)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					if (pcid == null)
					{
						ULS.SendTraceTag(963327078U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceIncrement because pcid is null");
					}
					else
					{
						ULS.NativeMethods.Call_DoPerfmonInstance(instanceHandle, pcid.Id, value, ULS.PerfmonAction.Increment);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309498U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B2A4 RID: 111268 RVA: 0x00959B6C File Offset: 0x00957D6C
		public static void PerfmonInstanceClose(int instanceHandle)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					ULS.NativeMethods.Call_ULSPerfmonInstanceClose(instanceHandle);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309682U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B2A5 RID: 111269 RVA: 0x00959BB0 File Offset: 0x00957DB0
		internal static ULS.PerfmonQueryHandle PerfmonOpenQuery(PCIDBase pcid, int instanceHandle)
		{
			ULS.PerfmonQueryHandle perfmonQueryHandle;
			try
			{
				if (!ULS.EnsureInitialized(false))
				{
					perfmonQueryHandle = null;
				}
				else if (pcid == null)
				{
					ULS.SendTraceTag(963862832U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonOpenQuery because pcid is null");
					perfmonQueryHandle = null;
				}
				else
				{
					perfmonQueryHandle = ULS.NativeMethods.Call_ULSPerfmonOpenQuery(pcid.Id, instanceHandle);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(963862833U, ULSCat.msoulscat_ULS, ex);
				perfmonQueryHandle = null;
			}
			return perfmonQueryHandle;
		}

		// Token: 0x0601B2A6 RID: 111270 RVA: 0x00959C1C File Offset: 0x00957E1C
		internal static void PerfmonCloseQuery(ULS.PerfmonQueryHandle hQueryHandle)
		{
			try
			{
				if (ULS.EnsureInitialized(false))
				{
					hQueryHandle.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(963862834U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B2A7 RID: 111271 RVA: 0x00959C60 File Offset: 0x00957E60
		internal static bool PerfmonGetLongValue(ULS.PerfmonQueryHandle hQueryHandle, out long value)
		{
			value = 0L;
			bool flag;
			try
			{
				if (!ULS.EnsureInitialized(false))
				{
					flag = false;
				}
				else if (hQueryHandle == null || hQueryHandle.IsInvalid)
				{
					flag = false;
				}
				else
				{
					flag = ULS.NativeMethods.Call_ULSPerfmonGetLongLongValue(hQueryHandle, out value);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(963862835U, ULSCat.msoulscat_ULS, ex);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601B2A8 RID: 111272 RVA: 0x00959CBC File Offset: 0x00957EBC
		internal static bool PerfmonGetDoubleValue(ULS.PerfmonQueryHandle hQueryHandle, out double value)
		{
			value = 0.0;
			bool flag;
			try
			{
				if (!ULS.EnsureInitialized(false))
				{
					flag = false;
				}
				else if (hQueryHandle == null || hQueryHandle.IsInvalid)
				{
					flag = false;
				}
				else
				{
					flag = ULS.NativeMethods.Call_ULSPerfmonGetDoubleValue(hQueryHandle, out value);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(963862836U, ULSCat.msoulscat_ULS, ex);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601B2A9 RID: 111273 RVA: 0x00959D20 File Offset: 0x00957F20
		public unsafe static string DumpConfig()
		{
			if (!ULS.EnsureInitialized(false))
			{
				return "";
			}
			string text;
			try
			{
				if (ULS.rgEventEnabled == null || ULS.rgTraceEnabled == null)
				{
					text = string.Empty;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("\t id:0 event:{0} trace:{1}\r\n", *ULS.rgEventEnabled, *ULS.rgTraceEnabled);
					int num = 1;
					while (ULS.rgEventEnabled[num] != 0 && ULS.rgTraceEnabled[num] != 0)
					{
						uint num2 = (uint)((ushort)(((int)ULS.rgEventEnabled[num + 1] << 8) + (int)ULS.rgEventEnabled[num]));
						ushort num3 = (ushort)(((int)ULS.rgEventEnabled[num + 3] << 8) + (int)ULS.rgEventEnabled[num + 2]);
						num += 4;
						for (ushort num4 = 0; num4 < num3; num4 += 1)
						{
							uint num5 = (num2 << 12) + (uint)num4;
							stringBuilder.AppendFormat("\t id:0x{0:X} event:{1} trace:{2}\r\n", num5, ULS.rgEventEnabled[num], ULS.rgTraceEnabled[num]);
							num++;
						}
					}
					text = stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309683U, ULSCat.msoulscat_ULS, ex);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0601B2AA RID: 111274 RVA: 0x00959E54 File Offset: 0x00958054
		private static void EnsureManagedActivityId()
		{
			if (!ULS.EnsureInitialized(true))
			{
				return;
			}
			Guid empty = Guid.Empty;
			ULS.NativeMethods.Call_ULSCorrelationGetVisibleID(ref empty);
			Trace.CorrelationManager.ActivityId = empty;
		}

		// Token: 0x0601B2AB RID: 111275 RVA: 0x00959EF4 File Offset: 0x009580F4
		private static void AssertImpl(uint tagID, ULSCatBase categoryID, bool condition, string output, params object[] data)
		{
			ULS.<>c__DisplayClass21 CS$<>8__locals1 = new ULS.<>c__DisplayClass21();
			CS$<>8__locals1.tagID = tagID;
			CS$<>8__locals1.categoryID = categoryID;
			if (condition)
			{
				return;
			}
			try
			{
				ULS.<>c__DisplayClass23 CS$<>8__locals2 = new ULS.<>c__DisplayClass23();
				CS$<>8__locals2.CS$<>8__locals22 = CS$<>8__locals1;
				ULS.s_threadInAssert++;
				if (ULS.s_threadInAssert <= 2)
				{
					ULS.InitializeCriticalTraceMonitor();
					if (ULS.EnsureInitialized(true))
					{
						StackTrace stackTrace = new StackTrace(2);
						string text = " StackTrace:" + stackTrace.ToString();
						CS$<>8__locals2.formatted = ULS.GetFormattedString(output, data);
						ULS.<>c__DisplayClass23 CS$<>8__locals3 = CS$<>8__locals2;
						CS$<>8__locals3.formatted += text;
						if (CS$<>8__locals1.categoryID == null)
						{
							CS$<>8__locals1.categoryID = ULSCat.msoulscat_Unknown;
						}
						ULS.NativeMethods.Call_ULSSendFormattedTrace(CS$<>8__locals1.tagID, CS$<>8__locals1.categoryID.Id, (ULSTraceLevel)6, CS$<>8__locals2.formatted, false);
						byte b = ULS.NativeMethods.Call_ULSCheckWIL(CS$<>8__locals1.tagID);
						CS$<>8__locals2.fileName = null;
						if (b != 0)
						{
							CS$<>8__locals2.fileName = ULS.TextMiniDump(null, CS$<>8__locals1.tagID);
						}
						Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
						{
							ULS.NativeMethods.Call_ULSReportWatsonAssert(CS$<>8__locals2.CS$<>8__locals22.tagID, CS$<>8__locals2.CS$<>8__locals22.categoryID.Id, CS$<>8__locals2.formatted, CS$<>8__locals2.fileName);
							if (!string.IsNullOrEmpty(CS$<>8__locals2.fileName) && File.Exists(CS$<>8__locals2.fileName))
							{
								File.Delete(CS$<>8__locals2.fileName);
							}
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309684U, ULSCat.msoulscat_ULS, ex);
			}
			finally
			{
				ULS.s_threadInAssert--;
			}
		}

		// Token: 0x0601B2AC RID: 111276 RVA: 0x0095A044 File Offset: 0x00958244
		private static void FreeHandles(GCHandle[] handles)
		{
			try
			{
				if (handles != null)
				{
					for (int i = 0; i < handles.Length; i++)
					{
						if (handles[i].IsAllocated)
						{
							handles[i].Free();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309685U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B2AD RID: 111277 RVA: 0x0095A0A4 File Offset: 0x009582A4
		private static string GetFormattedString(string formatString, object[] data)
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(formatString))
			{
				text = string.Empty;
			}
			else if (data == null || data.Length == 0)
			{
				text = formatString;
			}
			else
			{
				try
				{
					text = string.Format(CultureInfo.InvariantCulture, formatString, data);
				}
				catch (FormatException)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (object obj in data)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[] { obj.ToString() });
					}
					formatString = string.Format(CultureInfo.InvariantCulture, "{0}.  Available parameters: {1}.", new object[]
					{
						formatString,
						stringBuilder.ToString()
					});
					text = formatString;
				}
				catch (ArgumentNullException)
				{
					for (int j = 0; j < data.Length; j++)
					{
						if (data[j] == null)
						{
							data[j] = string.Empty;
						}
					}
					text = string.Format(CultureInfo.InvariantCulture, formatString, data);
				}
			}
			text = text.Replace('\0', ' ');
			if (text.Length > 95999)
			{
				text = text.Substring(0, 95999);
			}
			return text;
		}

		// Token: 0x0601B2AE RID: 111278 RVA: 0x0095A1D0 File Offset: 0x009583D0
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		private static void GetParamData(bool fAllowBinaryTypes, object[] paramData, out byte[] result, out GCHandle[] handles, string additionalData)
		{
			result = null;
			handles = null;
			try
			{
				if (paramData == null)
				{
					if (additionalData == null)
					{
						result = new byte[IntPtr.Size];
						for (int i = 0; i < result.Length; i++)
						{
							result[i] = 0;
						}
						handles = new GCHandle[0];
						return;
					}
					paramData = new object[0];
				}
				MemoryStream memoryStream = new MemoryStream((paramData.Length + 1) * 8);
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				handles = new GCHandle[paramData.Length + 1];
				bool flag = IntPtr.Size == 4;
				for (int j = 0; j < paramData.Length; j++)
				{
					object obj = paramData[j];
					if (obj == null)
					{
						if (flag)
						{
							binaryWriter.Write(IntPtr.Zero.ToInt32());
						}
						else
						{
							binaryWriter.Write(IntPtr.Zero.ToInt64());
						}
					}
					else
					{
						switch ((obj is Enum) ? TypeCode.String : Type.GetTypeCode(obj.GetType()))
						{
						case TypeCode.Empty:
						case TypeCode.Boolean:
						case TypeCode.Char:
						case TypeCode.SByte:
						case TypeCode.Byte:
						case TypeCode.Int16:
						case TypeCode.UInt16:
						case TypeCode.Int32:
						{
							if (flag)
							{
								int num = Convert.ToInt32(obj, NumberFormatInfo.InvariantInfo);
								binaryWriter.Write(num);
								goto IL_02E6;
							}
							long num2 = Convert.ToInt64(obj, NumberFormatInfo.InvariantInfo);
							binaryWriter.Write(num2);
							goto IL_02E6;
						}
						case TypeCode.DBNull:
						{
							if (flag)
							{
								int num3 = 0;
								binaryWriter.Write(num3);
								goto IL_02E6;
							}
							long num4 = 0L;
							binaryWriter.Write(num4);
							goto IL_02E6;
						}
						case TypeCode.UInt32:
						{
							if (flag)
							{
								uint num5 = Convert.ToUInt32(obj, NumberFormatInfo.InvariantInfo);
								binaryWriter.Write(num5);
								goto IL_02E6;
							}
							ulong num6 = Convert.ToUInt64(obj, NumberFormatInfo.InvariantInfo);
							binaryWriter.Write(num6);
							goto IL_02E6;
						}
						case TypeCode.Int64:
						{
							long num7 = Convert.ToInt64(obj, NumberFormatInfo.InvariantInfo);
							binaryWriter.Write(num7);
							goto IL_02E6;
						}
						case TypeCode.UInt64:
						{
							ulong num8 = Convert.ToUInt64(obj, NumberFormatInfo.InvariantInfo);
							binaryWriter.Write(num8);
							goto IL_02E6;
						}
						case TypeCode.Single:
						case TypeCode.Double:
						case TypeCode.Decimal:
						{
							double num9 = Convert.ToDouble(obj, NumberFormatInfo.InvariantInfo);
							binaryWriter.Write(num9);
							goto IL_02E6;
						}
						}
						if (fAllowBinaryTypes)
						{
							if (!(obj is Guid))
							{
								if (obj is DateTime)
								{
									DateTime dateTime = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Unspecified);
									if (dateTime < ULS.FILETIMEMIN)
									{
										ULS.SendTraceTag(1664692594U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Input date time is out of range. Using the lowest possible value {0} instead.", new object[] { ULS.FILETIMEMIN.ToString() });
										dateTime = ULS.FILETIMEMIN;
									}
									binaryWriter.Write(dateTime.ToFileTimeUtc());
									goto IL_02E6;
								}
								obj = obj.ToString();
							}
						}
						else
						{
							obj = obj.ToString();
						}
						GCHandle gchandle = GCHandle.Alloc(obj, GCHandleType.Pinned);
						IntPtr intPtr = gchandle.AddrOfPinnedObject();
						handles[j] = gchandle;
						if (flag)
						{
							binaryWriter.Write(intPtr.ToInt32());
						}
						else
						{
							binaryWriter.Write(intPtr.ToInt64());
						}
					}
					IL_02E6:;
				}
				if (additionalData != null)
				{
					GCHandle gchandle2 = GCHandle.Alloc(additionalData, GCHandleType.Pinned);
					IntPtr intPtr2 = gchandle2.AddrOfPinnedObject();
					handles[paramData.Length] = gchandle2;
					if (flag)
					{
						binaryWriter.Write(intPtr2.ToInt32());
					}
					else
					{
						binaryWriter.Write(intPtr2.ToInt64());
					}
				}
				result = memoryStream.GetBuffer();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309687U, ULSCat.msoulscat_ULS, ex);
			}
		}

		// Token: 0x0601B2AF RID: 111279 RVA: 0x0095A558 File Offset: 0x00958758
		private static ULSTraceLevel EventSeverityToTraceSeverity(ULSEventSeverity severity)
		{
			if (severity <= ULSEventSeverity.Error)
			{
				if (severity == ULSEventSeverity.Critical || severity == ULSEventSeverity.Error)
				{
					return (ULSTraceLevel)1;
				}
			}
			else
			{
				if (severity == ULSEventSeverity.Warning)
				{
					return (ULSTraceLevel)8;
				}
				if (severity == ULSEventSeverity.Informational)
				{
					return (ULSTraceLevel)18;
				}
				if (severity == ULSEventSeverity.Verbose)
				{
					return ULSTraceLevel.Verbose;
				}
			}
			return (ULSTraceLevel)18;
		}

		// Token: 0x0601B2B0 RID: 111280 RVA: 0x0095A598 File Offset: 0x00958798
		private static string GetTempFileName()
		{
			string tempPath = Path.GetTempPath();
			int id = Process.GetCurrentProcess().Id;
			int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			for (uint num = 0U; num < 32U; num += 1U)
			{
				uint num2 = (uint)DateTime.Now.Ticks + num;
				string text = string.Format(CultureInfo.InvariantCulture, "callstack-{0}-{1}-{2}.txt", new object[]
				{
					num2.ToString("x", CultureInfo.InvariantCulture),
					id.ToString("x", CultureInfo.InvariantCulture),
					managedThreadId.ToString("x", CultureInfo.InvariantCulture)
				});
				text = Path.Combine(tempPath, text);
				if (!File.Exists(text))
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x0601B2B1 RID: 111281 RVA: 0x0095A8F0 File Offset: 0x00958AF0
		private static string TextMiniDump(Exception e, uint tagId)
		{
			string fileName = null;
			try
			{
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					fileName = ULS.GetTempFileName();
					if (fileName != null)
					{
						XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
						xmlWriterSettings.Indent = true;
						using (XmlWriter xmlWriter = XmlWriter.Create(fileName, xmlWriterSettings))
						{
							StackTrace stackTrace = new StackTrace();
							xmlWriter.WriteStartElement("exception");
							xmlWriter.WriteAttributeString("source", "managed");
							xmlWriter.WriteAttributeString("version", "1.0");
							xmlWriter.WriteElementString("tag", ULS.EventIdToString(tagId));
							if (e != null)
							{
								xmlWriter.WriteElementString("message", e.Message);
								xmlWriter.WriteElementString("source", e.Source);
								xmlWriter.WriteElementString("tostring", e.ToString());
								if (e.HelpLink != null)
								{
									xmlWriter.WriteElementString("helplink", e.HelpLink);
								}
								if (e.InnerException != null)
								{
									xmlWriter.WriteElementString("innerexception", e.InnerException.ToString());
								}
								xmlWriter.WriteElementString("stacktrace", e.StackTrace);
								if (e.TargetSite != null)
								{
									xmlWriter.WriteElementString("targetsite", e.TargetSite.ToString());
								}
							}
							xmlWriter.WriteStartElement("stack");
							for (int i = 0; i < stackTrace.FrameCount; i++)
							{
								StackFrame frame = stackTrace.GetFrame(i);
								xmlWriter.WriteStartElement("function");
								xmlWriter.WriteAttributeString("depth", i.ToString());
								xmlWriter.WriteAttributeString("signature", frame.GetMethod().ToString());
								if (!string.IsNullOrEmpty(frame.GetFileName()))
								{
									xmlWriter.WriteAttributeString("file", frame.GetFileName());
								}
								if (frame.GetFileLineNumber() > 0)
								{
									xmlWriter.WriteAttributeString("line", frame.GetFileLineNumber().ToString());
								}
								if (frame.GetFileColumnNumber() > 0)
								{
									xmlWriter.WriteAttributeString("column", frame.GetFileColumnNumber().ToString());
								}
								if (frame.GetILOffset() > 0)
								{
									xmlWriter.WriteAttributeString("offset", frame.GetILOffset().ToString());
								}
								xmlWriter.WriteEndElement();
							}
							xmlWriter.WriteEndElement();
							xmlWriter.WriteEndElement();
							xmlWriter.Close();
						}
					}
				});
			}
			catch (DirectoryNotFoundException ex)
			{
				ULS.SendTraceTag(3445636U, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "TextMiniDump threw exception: {0}", new object[] { ex });
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(930309688U, ULSCat.msoulscat_ULS, ex2);
			}
			return fileName;
		}

		// Token: 0x0601B2B2 RID: 111282 RVA: 0x0095AB4C File Offset: 0x00958D4C
		private static void ReportWatsonException(uint tagID, ULSCatBase categoryID, string fileName, string formattedString, Exception ex)
		{
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				GCHandle[] array = null;
				try
				{
					if (ex is HttpUnhandledException && ex.InnerException != null)
					{
						ex = ex.InnerException;
					}
					ULS.BucketParameters bucketParameters;
					ULS.PopulateBucketParameters(tagID, ex, out bucketParameters);
					if (categoryID == null)
					{
						categoryID = ULSCat.msoulscat_Unknown;
					}
					string text = string.Empty;
					if (ex != null)
					{
						text = ex.ToString();
					}
					if (ex is SqlException)
					{
						SqlException ex2 = ex as SqlException;
						StringBuilder stringBuilder = new StringBuilder(text);
						if (!string.IsNullOrEmpty(ex2.Source))
						{
							stringBuilder.Append(" Source: " + ex2.Source);
						}
						if (!string.IsNullOrEmpty(ex2.Server))
						{
							stringBuilder.Append(" Server: " + ex2.Server);
						}
						if (!string.IsNullOrEmpty(ex2.Procedure))
						{
							stringBuilder.Append(" Procedure: " + ex2.Procedure);
						}
						if (ex2.LineNumber != 0)
						{
							stringBuilder.Append(" LineNumber: " + ex2.LineNumber.ToString());
						}
						text = stringBuilder.ToString();
					}
					byte[] array2;
					ULS.GetParamData(false, null, out array2, out array, formattedString + " " + text);
					ULS.NativeMethods.Call_ULSSendExceptionVTag(tagID, categoryID.Id, Marshal.GetExceptionPointers(), ref bucketParameters, fileName, "%s", array2);
				}
				finally
				{
					ULS.FreeHandles(array);
				}
			});
		}

		// Token: 0x0601B2B3 RID: 111283 RVA: 0x0095AB94 File Offset: 0x00958D94
		private static bool CheckWatsonSuppression(uint tagID, ULSCatBase categoryID, Exception ex)
		{
			bool flag = ULS.ShouldSuppressWatsonReporting(tagID, categoryID, ex);
			if (flag)
			{
				ULS.SendTraceTag(tagID, categoryID, (ULSTraceLevel)4, "(Watson Reporting Cancelled) {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x0601B2B4 RID: 111284 RVA: 0x0095ABD0 File Offset: 0x00958DD0
		internal static string EventIdToString(uint tagId)
		{
			string text;
			try
			{
				if (tagId <= 65535U)
				{
					text = tagId.ToString("0000", CultureInfo.InvariantCulture);
				}
				else
				{
					text = TaggingUtilities.GetTagFromiTag(tagId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930309689U, ULSCat.msoulscat_ULS, ex);
				text = tagId.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x0601B2B5 RID: 111285 RVA: 0x0095AC34 File Offset: 0x00958E34
		private static bool ShouldSuppressWatsonReporting(uint tagID, ULSCatBase categoryID, Exception ex)
		{
			return ex is ThreadAbortException;
		}

		// Token: 0x0601B2B6 RID: 111286 RVA: 0x0095AC41 File Offset: 0x00958E41
		private static void CollectSqmSession()
		{
		}

		// Token: 0x04011E4F RID: 73295
		private const ULSTraceLevel ULSTraceLevelCriticalEvent = (ULSTraceLevel)1;

		// Token: 0x04011E50 RID: 73296
		private const ULSTraceLevel ULSTraceLevelException = (ULSTraceLevel)4;

		// Token: 0x04011E51 RID: 73297
		private const ULSTraceLevel ULSTraceLevelAssert = (ULSTraceLevel)6;

		// Token: 0x04011E52 RID: 73298
		private const ULSTraceLevel ULSTraceLevelWarningEvent = (ULSTraceLevel)8;

		// Token: 0x04011E53 RID: 73299
		private const ULSTraceLevel ULSTraceLevelInformationalEvent = (ULSTraceLevel)18;

		// Token: 0x04011E54 RID: 73300
		private const int MAX_CORRELATION_NESTINGLEVEL = 32;

		// Token: 0x04011E55 RID: 73301
		private const int InitializeAttemptCountMax = 3;

		// Token: 0x04011E56 RID: 73302
		private const int MAX_CLIENT_SCRIPT_REPORT_SIZE = 6144;

		// Token: 0x04011E57 RID: 73303
		private const int MAX_THROTTLING_CONFIG_SIZE = 2048;

		// Token: 0x04011E58 RID: 73304
		private const int MAX_CATEGORY_COUNT_PER_PROVIDER = 4096;

		// Token: 0x04011E59 RID: 73305
		private const int MAX_MESSAGE_STRING_LENGTH = 96000;

		// Token: 0x04011E5A RID: 73306
		private const int BUCKET_STRING_LENGTH = 255;

		// Token: 0x04011E5B RID: 73307
		private const string _nativeDll = "onetnative.dll";

		// Token: 0x04011E5C RID: 73308
		private const string _regPath = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0";

		// Token: 0x04011E5D RID: 73309
		private const string _regName = "Location";

		// Token: 0x04011E5E RID: 73310
		private const string _pathAppend = "\\Bin";

		// Token: 0x04011E5F RID: 73311
		private static readonly object _syncRoot = new object();

		// Token: 0x04011E60 RID: 73312
		private static IntPtr hModule = IntPtr.Zero;

		// Token: 0x04011E61 RID: 73313
		private static string dllPath = string.Empty;

		// Token: 0x04011E62 RID: 73314
		private static PreProcessTraceHandler _onPreProcessTrace;

		// Token: 0x04011E63 RID: 73315
		private static readonly object _onPreProcessTraceLock = new object();

		// Token: 0x04011E64 RID: 73316
		[ThreadStatic]
		private static ULS.NativeMethods.ULSPreProcessTraceCallback _preProcessTraceCallback;

		// Token: 0x04011E67 RID: 73319
		private static int s_InitializeAttemptCount;

		// Token: 0x04011E68 RID: 73320
		[ThreadStatic]
		private static int s_threadInSendException;

		// Token: 0x04011E69 RID: 73321
		[ThreadStatic]
		private static int s_threadInAssert;

		// Token: 0x04011E6A RID: 73322
		[ThreadStatic]
		private static int s_threadInSendTrace;

		// Token: 0x04011E6B RID: 73323
		[ThreadStatic]
		private static bool s_cacheTrace = false;

		// Token: 0x04011E6C RID: 73324
		[ThreadStatic]
		private static bool s_needFlushTraceCache = false;

		// Token: 0x04011E6D RID: 73325
		[ThreadStatic]
		private static Guid s_CurrentContextId;

		// Token: 0x04011E6E RID: 73326
		private static bool s_fULSInitialized;

		// Token: 0x04011E6F RID: 73327
		private static DateTime s_LastClientScriptReport = DateTime.MinValue;

		// Token: 0x04011E70 RID: 73328
		private static readonly TimeSpan s_ClientScriptReportInterval = TimeSpan.FromMinutes(1.0);

		// Token: 0x04011E71 RID: 73329
		private static object s_clientScriptSyncRoot = new object();

		// Token: 0x04011E72 RID: 73330
		private unsafe static byte* rgTraceEnabled = null;

		// Token: 0x04011E73 RID: 73331
		private unsafe static byte* rgEventEnabled = null;

		// Token: 0x04011E74 RID: 73332
		private unsafe static bool* pfEnableTraceCache = null;

		// Token: 0x04011E75 RID: 73333
		private static uint hTraceLevelOverride = uint.MaxValue;

		// Token: 0x04011E76 RID: 73334
		private static uint hTraceLevelOverrideRegAPI = uint.MaxValue;

		// Token: 0x04011E77 RID: 73335
		private static readonly AutoResetEvent nativeSqmSessionEvent = new AutoResetEvent(false);

		// Token: 0x04011E78 RID: 73336
		private static DateTime FILETIMEMIN = new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x04011E79 RID: 73337
		private static int MaxLoggingGap = 50;

		// Token: 0x04011E7A RID: 73338
		private static bool ExpandForcedLoggingMessages = false;

		// Token: 0x04011E7B RID: 73339
		private static bool ExpandForcedLoggingCachedMessages = false;

		// Token: 0x04011E7C RID: 73340
		private static uint MicroTraceiTag = TaggingUtilities.GetiTagFromTag("uls4");

		// Token: 0x04011E7D RID: 73341
		[ThreadStatic]
		private static ULS.NativeMethods.ULSSendTraceCallback _sendTraceCallback;

		// Token: 0x04011E7E RID: 73342
		private static Hashtable buckets = new Hashtable(256);

		// Token: 0x02002BE4 RID: 11236
		// (Invoke) Token: 0x0601B2BA RID: 111290
		internal delegate void SendStronglyTypedEventFunction(ULSEventBase eventID, params object[] data);

		// Token: 0x02002BE5 RID: 11237
		internal class CorrelationContext
		{
			// Token: 0x0601B2BD RID: 111293 RVA: 0x0095AD20 File Offset: 0x00958F20
			private CorrelationContext()
			{
				this.Items = new object[18];
				this.ContextId = Guid.NewGuid();
				this.GuidStack = new Stack<Guid>();
				this.TraceLevelOverride = (ULSTraceLevel)0;
				this.TraceLevelOverrideRegAPI = 0;
				this.LastTracedTime = DateTime.UtcNow;
				this.LastSkippedTraceTime = DateTime.MaxValue;
				this.LastSkippedTraceTagID = 0U;
				this.LastSkippedTraceCategoryID = ULSCatBase.msoulscat_Unknown.Id;
				this.LastSkippedTraceLevel = 200;
				this.LastSkippedTraceOutput = null;
				this.CorrelationOverride = Guid.Empty;
				this.MicroTraceTags = null;
				this.LastMicroTraceTime = new Stopwatch();
				this.LastCachedTraceTagID = 0U;
				this.LastCachedTraceTime = new Stopwatch();
				this.LargeGaps = new List<Tuple<uint, uint, long>>();
				this.CacheVerboseTrace = false;
				this.NeedFlushTraceCache = false;
			}

			// Token: 0x0601B2BE RID: 111294 RVA: 0x0095ADEB File Offset: 0x00958FEB
			private CorrelationContext(object[] items)
			{
				ULS.ShipAssertTag(963917929U, ULSCat.msoulscat_ULS, items.Length >= 18);
				this.Items = items;
			}

			// Token: 0x0601B2BF RID: 111295 RVA: 0x0095AE14 File Offset: 0x00959014
			private void ValidateItems()
			{
				if (this.Items.Length < 18 || !(this.Items[0] is Guid) || !(this.Items[1] is Stack<Guid>) || !(this.Items[2] is int) || !(this.Items[3] is int) || !(this.Items[4] is DateTime) || !(this.Items[5] is DateTime) || !(this.Items[6] is uint) || !(this.Items[7] is uint) || !(this.Items[8] is int) || (this.Items[9] != null && !(this.Items[9] is string)) || (!(this.Items[10] is Guid) || (this.Items[11] != null && !(this.Items[11] is StringBuilder))) || !(this.Items[12] is Stopwatch) || !(this.Items[13] is uint) || !(this.Items[14] is Stopwatch) || !(this.Items[15] is List<Tuple<uint, uint, long>>) || !(this.Items[16] is bool) || !(this.Items[17] is bool))
				{
					this.ContextId = Guid.NewGuid();
					this.GuidStack = new Stack<Guid>();
					this.TraceLevelOverride = (ULSTraceLevel)0;
					this.TraceLevelOverrideRegAPI = 0;
					this.LastTracedTime = DateTime.UtcNow;
					this.LastSkippedTraceTime = DateTime.MaxValue;
					this.LastSkippedTraceTagID = 0U;
					this.LastSkippedTraceCategoryID = ULSCatBase.msoulscat_Unknown.Id;
					this.LastSkippedTraceLevel = 200;
					this.LastSkippedTraceOutput = null;
					this.CorrelationOverride = Guid.Empty;
					this.MicroTraceTags = null;
					this.LastMicroTraceTime = new Stopwatch();
					this.LastCachedTraceTagID = 0U;
					this.LastCachedTraceTime = new Stopwatch();
					this.LargeGaps = new List<Tuple<uint, uint, long>>();
					this.CacheVerboseTrace = false;
					this.NeedFlushTraceCache = false;
				}
			}

			// Token: 0x0601B2C0 RID: 111296 RVA: 0x0095B02C File Offset: 0x0095922C
			public static ULS.CorrelationContext FromCurrentContext()
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					return ULS.CorrelationContext.FromHttpContext(httpContext);
				}
				OperationContext operationContext = OperationContext.Current;
				if (operationContext != null)
				{
					SPServiceDiagnosticsContext spserviceDiagnosticsContext = operationContext.Extensions.Find<SPServiceDiagnosticsContext>();
					if (spserviceDiagnosticsContext != null)
					{
						return ULS.CorrelationContext.FromSPServiceDiagnosticsContext(spserviceDiagnosticsContext);
					}
				}
				return null;
			}

			// Token: 0x0601B2C1 RID: 111297 RVA: 0x0095B06C File Offset: 0x0095926C
			private static ULS.CorrelationContext FromHttpContext(HttpContext context)
			{
				ULS.CorrelationContext correlationContext = null;
				if (context != null)
				{
					object[] array = context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] as object[];
					if (array == null || array.Length < 18)
					{
						correlationContext = new ULS.CorrelationContext();
						context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] = correlationContext.Items;
					}
					else
					{
						correlationContext = new ULS.CorrelationContext(array);
					}
				}
				return correlationContext;
			}

			// Token: 0x0601B2C2 RID: 111298 RVA: 0x0095B0C4 File Offset: 0x009592C4
			private static ULS.CorrelationContext FromSPServiceDiagnosticsContext(SPServiceDiagnosticsContext context)
			{
				ULS.CorrelationContext correlationContext = null;
				if (context != null)
				{
					object[] array = context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] as object[];
					if (array == null || array.Length < 18)
					{
						correlationContext = new ULS.CorrelationContext();
						context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] = correlationContext.Items;
					}
					else
					{
						correlationContext = new ULS.CorrelationContext(array);
					}
				}
				return correlationContext;
			}

			// Token: 0x17008A48 RID: 35400
			// (get) Token: 0x0601B2C3 RID: 111299 RVA: 0x0095B11C File Offset: 0x0095931C
			// (set) Token: 0x0601B2C4 RID: 111300 RVA: 0x0095B131 File Offset: 0x00959331
			public Guid ContextId
			{
				get
				{
					this.ValidateItems();
					return (Guid)this.Items[0];
				}
				private set
				{
					this.Items[0] = value;
				}
			}

			// Token: 0x17008A49 RID: 35401
			// (get) Token: 0x0601B2C5 RID: 111301 RVA: 0x0095B141 File Offset: 0x00959341
			// (set) Token: 0x0601B2C6 RID: 111302 RVA: 0x0095B156 File Offset: 0x00959356
			public Stack<Guid> GuidStack
			{
				get
				{
					this.ValidateItems();
					return (Stack<Guid>)this.Items[1];
				}
				private set
				{
					this.Items[1] = value;
				}
			}

			// Token: 0x17008A4A RID: 35402
			// (get) Token: 0x0601B2C7 RID: 111303 RVA: 0x0095B161 File Offset: 0x00959361
			// (set) Token: 0x0601B2C8 RID: 111304 RVA: 0x0095B176 File Offset: 0x00959376
			public ULSTraceLevel TraceLevelOverride
			{
				get
				{
					this.ValidateItems();
					return (ULSTraceLevel)this.Items[2];
				}
				set
				{
					this.Items[2] = (int)value;
				}
			}

			// Token: 0x17008A4B RID: 35403
			// (get) Token: 0x0601B2C9 RID: 111305 RVA: 0x0095B186 File Offset: 0x00959386
			// (set) Token: 0x0601B2CA RID: 111306 RVA: 0x0095B19B File Offset: 0x0095939B
			public int TraceLevelOverrideRegAPI
			{
				get
				{
					this.ValidateItems();
					return (int)this.Items[3];
				}
				set
				{
					this.Items[3] = value;
				}
			}

			// Token: 0x17008A4C RID: 35404
			// (get) Token: 0x0601B2CB RID: 111307 RVA: 0x0095B1AB File Offset: 0x009593AB
			// (set) Token: 0x0601B2CC RID: 111308 RVA: 0x0095B1C0 File Offset: 0x009593C0
			public DateTime LastTracedTime
			{
				get
				{
					this.ValidateItems();
					return (DateTime)this.Items[4];
				}
				set
				{
					this.Items[4] = value;
				}
			}

			// Token: 0x17008A4D RID: 35405
			// (get) Token: 0x0601B2CD RID: 111309 RVA: 0x0095B1D0 File Offset: 0x009593D0
			// (set) Token: 0x0601B2CE RID: 111310 RVA: 0x0095B1E5 File Offset: 0x009593E5
			public DateTime LastSkippedTraceTime
			{
				get
				{
					this.ValidateItems();
					return (DateTime)this.Items[5];
				}
				set
				{
					this.Items[5] = value;
				}
			}

			// Token: 0x17008A4E RID: 35406
			// (get) Token: 0x0601B2CF RID: 111311 RVA: 0x0095B1F5 File Offset: 0x009593F5
			// (set) Token: 0x0601B2D0 RID: 111312 RVA: 0x0095B20A File Offset: 0x0095940A
			public uint LastSkippedTraceTagID
			{
				get
				{
					this.ValidateItems();
					return (uint)this.Items[6];
				}
				set
				{
					this.Items[6] = value;
				}
			}

			// Token: 0x17008A4F RID: 35407
			// (get) Token: 0x0601B2D1 RID: 111313 RVA: 0x0095B21A File Offset: 0x0095941A
			// (set) Token: 0x0601B2D2 RID: 111314 RVA: 0x0095B22F File Offset: 0x0095942F
			public uint LastSkippedTraceCategoryID
			{
				get
				{
					this.ValidateItems();
					return (uint)this.Items[7];
				}
				set
				{
					this.Items[7] = value;
				}
			}

			// Token: 0x17008A50 RID: 35408
			// (get) Token: 0x0601B2D3 RID: 111315 RVA: 0x0095B23F File Offset: 0x0095943F
			// (set) Token: 0x0601B2D4 RID: 111316 RVA: 0x0095B254 File Offset: 0x00959454
			public int LastSkippedTraceLevel
			{
				get
				{
					this.ValidateItems();
					return (int)this.Items[8];
				}
				set
				{
					this.Items[8] = value;
				}
			}

			// Token: 0x17008A51 RID: 35409
			// (get) Token: 0x0601B2D5 RID: 111317 RVA: 0x0095B264 File Offset: 0x00959464
			// (set) Token: 0x0601B2D6 RID: 111318 RVA: 0x0095B27A File Offset: 0x0095947A
			public string LastSkippedTraceOutput
			{
				get
				{
					this.ValidateItems();
					return (string)this.Items[9];
				}
				set
				{
					this.Items[9] = value;
				}
			}

			// Token: 0x17008A52 RID: 35410
			// (get) Token: 0x0601B2D7 RID: 111319 RVA: 0x0095B286 File Offset: 0x00959486
			// (set) Token: 0x0601B2D8 RID: 111320 RVA: 0x0095B29C File Offset: 0x0095949C
			public Guid CorrelationOverride
			{
				get
				{
					this.ValidateItems();
					return (Guid)this.Items[10];
				}
				set
				{
					this.Items[10] = value;
				}
			}

			// Token: 0x17008A53 RID: 35411
			// (get) Token: 0x0601B2D9 RID: 111321 RVA: 0x0095B2AD File Offset: 0x009594AD
			// (set) Token: 0x0601B2DA RID: 111322 RVA: 0x0095B2C3 File Offset: 0x009594C3
			public StringBuilder MicroTraceTags
			{
				get
				{
					this.ValidateItems();
					return (StringBuilder)this.Items[11];
				}
				set
				{
					this.Items[11] = value;
				}
			}

			// Token: 0x17008A54 RID: 35412
			// (get) Token: 0x0601B2DB RID: 111323 RVA: 0x0095B2CF File Offset: 0x009594CF
			// (set) Token: 0x0601B2DC RID: 111324 RVA: 0x0095B2E5 File Offset: 0x009594E5
			public Stopwatch LastMicroTraceTime
			{
				get
				{
					this.ValidateItems();
					return (Stopwatch)this.Items[12];
				}
				set
				{
					this.Items[12] = value;
				}
			}

			// Token: 0x17008A55 RID: 35413
			// (get) Token: 0x0601B2DD RID: 111325 RVA: 0x0095B2F1 File Offset: 0x009594F1
			// (set) Token: 0x0601B2DE RID: 111326 RVA: 0x0095B307 File Offset: 0x00959507
			public uint LastCachedTraceTagID
			{
				get
				{
					this.ValidateItems();
					return (uint)this.Items[13];
				}
				set
				{
					this.Items[13] = value;
				}
			}

			// Token: 0x17008A56 RID: 35414
			// (get) Token: 0x0601B2DF RID: 111327 RVA: 0x0095B318 File Offset: 0x00959518
			// (set) Token: 0x0601B2E0 RID: 111328 RVA: 0x0095B32E File Offset: 0x0095952E
			public Stopwatch LastCachedTraceTime
			{
				get
				{
					this.ValidateItems();
					return (Stopwatch)this.Items[14];
				}
				set
				{
					this.Items[14] = value;
				}
			}

			// Token: 0x17008A57 RID: 35415
			// (get) Token: 0x0601B2E1 RID: 111329 RVA: 0x0095B33A File Offset: 0x0095953A
			// (set) Token: 0x0601B2E2 RID: 111330 RVA: 0x0095B350 File Offset: 0x00959550
			public List<Tuple<uint, uint, long>> LargeGaps
			{
				get
				{
					this.ValidateItems();
					return (List<Tuple<uint, uint, long>>)this.Items[15];
				}
				set
				{
					this.Items[15] = value;
				}
			}

			// Token: 0x17008A58 RID: 35416
			// (get) Token: 0x0601B2E3 RID: 111331 RVA: 0x0095B35C File Offset: 0x0095955C
			// (set) Token: 0x0601B2E4 RID: 111332 RVA: 0x0095B372 File Offset: 0x00959572
			public bool CacheVerboseTrace
			{
				get
				{
					this.ValidateItems();
					return (bool)this.Items[16];
				}
				set
				{
					this.Items[16] = value;
				}
			}

			// Token: 0x17008A59 RID: 35417
			// (get) Token: 0x0601B2E5 RID: 111333 RVA: 0x0095B383 File Offset: 0x00959583
			// (set) Token: 0x0601B2E6 RID: 111334 RVA: 0x0095B399 File Offset: 0x00959599
			public bool NeedFlushTraceCache
			{
				get
				{
					this.ValidateItems();
					return (bool)this.Items[17];
				}
				set
				{
					this.Items[17] = value;
				}
			}

			// Token: 0x04011E80 RID: 73344
			private const int ItemCount = 18;

			// Token: 0x04011E81 RID: 73345
			private readonly object[] Items;
		}

		// Token: 0x02002BE6 RID: 11238
		private enum PerfmonAction
		{
			// Token: 0x04011E83 RID: 73347
			Set,
			// Token: 0x04011E84 RID: 73348
			Increment
		}

		// Token: 0x02002BE7 RID: 11239
		internal class PerfmonQueryHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x0601B2E7 RID: 111335 RVA: 0x0095B3AA File Offset: 0x009595AA
			internal PerfmonQueryHandle()
				: base(true)
			{
			}

			// Token: 0x0601B2E8 RID: 111336 RVA: 0x0095B3B3 File Offset: 0x009595B3
			protected override bool ReleaseHandle()
			{
				if (!ULS.EnsureInitialized(false))
				{
					return false;
				}
				if (this.handle != IntPtr.Zero)
				{
					ULS.NativeMethods.Call_ULSPerfmonCloseQuery(this.handle);
					this.handle = IntPtr.Zero;
					return true;
				}
				return false;
			}
		}

		// Token: 0x02002BE8 RID: 11240
		[SuppressUnmanagedCodeSecurity]
		private static class NativeDll
		{
			// Token: 0x0601B2E9 RID: 111337
			[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, ThrowOnUnmappableChar = true)]
			internal static extern IntPtr LoadLibraryEx(string dllFilePath, IntPtr file, uint flags);

			// Token: 0x0601B2EA RID: 111338
			[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, ThrowOnUnmappableChar = true)]
			public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

			// Token: 0x0601B2EB RID: 111339
			[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
			[return: MarshalAs(UnmanagedType.Bool)]
			public static extern bool FreeLibrary(IntPtr hModule);

			// Token: 0x0601B2EC RID: 111340
			[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
			public static extern uint GetLastError();
		}

		// Token: 0x02002BE9 RID: 11241
		[SuppressUnmanagedCodeSecurity]
		private static class NativeMethods
		{
			// Token: 0x0601B2ED RID: 111341 RVA: 0x0095B3EC File Offset: 0x009595EC
			private static Delegate GetDelegate(string name, Type delegateType)
			{
				Delegate delegateForFunctionPointer;
				if (!ULS.NativeMethods.delegates.TryGetValue(name, out delegateForFunctionPointer))
				{
					IntPtr procAddress = ULS.NativeDll.GetProcAddress(ULS.hModule, name);
					if (procAddress == IntPtr.Zero)
					{
						uint lastError = ULS.NativeDll.GetLastError();
						throw new InvalidOperationException(string.Format("Error in loading the function {0}, error: {1}", name, lastError));
					}
					delegateForFunctionPointer = Marshal.GetDelegateForFunctionPointer(procAddress, delegateType);
					ULS.NativeMethods.delegates.Add(name, delegateForFunctionPointer);
				}
				return delegateForFunctionPointer;
			}

			// Token: 0x0601B2EE RID: 111342 RVA: 0x0095B454 File Offset: 0x00959654
			internal static void Call_ULSSendFormattedTrace(uint tagID, uint categoryID, ULSTraceLevel level, string output, bool forceTrace)
			{
				ULS.NativeMethods.Delegate_ULSSendFormattedTrace delegate_ULSSendFormattedTrace = (ULS.NativeMethods.Delegate_ULSSendFormattedTrace)ULS.NativeMethods.GetDelegate("ULSSendFormattedTrace", typeof(ULS.NativeMethods.Delegate_ULSSendFormattedTrace));
				delegate_ULSSendFormattedTrace(tagID, categoryID, level, output, forceTrace);
			}

			// Token: 0x0601B2EF RID: 111343 RVA: 0x0095B488 File Offset: 0x00959688
			internal static void Call_ULSProxySendFormattedTrace(uint tagID, string proxyExeName, ulong originTimestamp, uint categoryID, ULSTraceLevel level, string output, bool forceTrace)
			{
				ULS.NativeMethods.Delegate_ULSProxySendFormattedTrace delegate_ULSProxySendFormattedTrace = (ULS.NativeMethods.Delegate_ULSProxySendFormattedTrace)ULS.NativeMethods.GetDelegate("ULSProxySendFormattedTrace", typeof(ULS.NativeMethods.Delegate_ULSProxySendFormattedTrace));
				delegate_ULSProxySendFormattedTrace(tagID, proxyExeName, originTimestamp, categoryID, level, output, forceTrace);
			}

			// Token: 0x0601B2F0 RID: 111344 RVA: 0x0095B4C0 File Offset: 0x009596C0
			internal static void Call_TraceCacheFlush()
			{
				ULS.NativeMethods.Delegate_TraceCacheFlush delegate_TraceCacheFlush = (ULS.NativeMethods.Delegate_TraceCacheFlush)ULS.NativeMethods.GetDelegate("TraceCacheFlush", typeof(ULS.NativeMethods.Delegate_TraceCacheFlush));
				delegate_TraceCacheFlush();
			}

			// Token: 0x0601B2F1 RID: 111345 RVA: 0x0095B4F0 File Offset: 0x009596F0
			internal static void Call_TurnOnThreadCache()
			{
				ULS.NativeMethods.Delegate_TurnOnThreadCache delegate_TurnOnThreadCache = (ULS.NativeMethods.Delegate_TurnOnThreadCache)ULS.NativeMethods.GetDelegate("TurnOnThreadCache", typeof(ULS.NativeMethods.Delegate_TurnOnThreadCache));
				delegate_TurnOnThreadCache();
			}

			// Token: 0x0601B2F2 RID: 111346 RVA: 0x0095B520 File Offset: 0x00959720
			internal static void Call_TurnOffThreadCache()
			{
				ULS.NativeMethods.Delegate_TurnOffThreadCache delegate_TurnOffThreadCache = (ULS.NativeMethods.Delegate_TurnOffThreadCache)ULS.NativeMethods.GetDelegate("TurnOffThreadCache", typeof(ULS.NativeMethods.Delegate_TurnOffThreadCache));
				delegate_TurnOffThreadCache();
			}

			// Token: 0x0601B2F3 RID: 111347 RVA: 0x0095B550 File Offset: 0x00959750
			internal static void Call_ULSSendCustomTrace(uint tag, string category, string area, ULSTraceLevel level, string output)
			{
				ULS.NativeMethods.Delegate_ULSSendCustomTrace delegate_ULSSendCustomTrace = (ULS.NativeMethods.Delegate_ULSSendCustomTrace)ULS.NativeMethods.GetDelegate("ULSSendCustomTrace", typeof(ULS.NativeMethods.Delegate_ULSSendCustomTrace));
				delegate_ULSSendCustomTrace(tag, category, area, level, output);
			}

			// Token: 0x0601B2F4 RID: 111348 RVA: 0x0095B584 File Offset: 0x00959784
			internal static void Call_DoMappedEventAp(uint tagID, uint eventID, byte[] args)
			{
				ULS.NativeMethods.Delegate_DoMappedEventAp delegate_DoMappedEventAp = (ULS.NativeMethods.Delegate_DoMappedEventAp)ULS.NativeMethods.GetDelegate("DoMappedEventAp", typeof(ULS.NativeMethods.Delegate_DoMappedEventAp));
				delegate_DoMappedEventAp(tagID, eventID, args);
			}

			// Token: 0x0601B2F5 RID: 111349 RVA: 0x0095B5B4 File Offset: 0x009597B4
			internal static int Call_ULSGetMappedEventId(uint eventID)
			{
				ULS.NativeMethods.Delegate_ULSGetMappedEventId delegate_ULSGetMappedEventId = (ULS.NativeMethods.Delegate_ULSGetMappedEventId)ULS.NativeMethods.GetDelegate("ULSGetMappedEventId", typeof(ULS.NativeMethods.Delegate_ULSGetMappedEventId));
				return delegate_ULSGetMappedEventId(eventID);
			}

			// Token: 0x0601B2F6 RID: 111350 RVA: 0x0095B5E4 File Offset: 0x009597E4
			internal static void Call_ULSFlushTrace()
			{
				ULS.NativeMethods.Delegate_ULSFlushTrace delegate_ULSFlushTrace = (ULS.NativeMethods.Delegate_ULSFlushTrace)ULS.NativeMethods.GetDelegate("ULSFlushTrace", typeof(ULS.NativeMethods.Delegate_ULSFlushTrace));
				delegate_ULSFlushTrace();
			}

			// Token: 0x0601B2F7 RID: 111351 RVA: 0x0095B614 File Offset: 0x00959814
			internal static void Call_ULSSendExceptionVTag(uint tagID, uint categoryID, IntPtr pep, ref ULS.BucketParameters pBucketParameters, string wzExtraFiles, string output, byte[] args)
			{
				ULS.NativeMethods.Delegate_ULSSendExceptionVTag delegate_ULSSendExceptionVTag = (ULS.NativeMethods.Delegate_ULSSendExceptionVTag)ULS.NativeMethods.GetDelegate("ULSSendExceptionVTag", typeof(ULS.NativeMethods.Delegate_ULSSendExceptionVTag));
				delegate_ULSSendExceptionVTag(tagID, categoryID, pep, ref pBucketParameters, wzExtraFiles, output, args);
			}

			// Token: 0x0601B2F8 RID: 111352 RVA: 0x0095B64C File Offset: 0x0095984C
			internal static bool Call_ULSSendWatsonBucket(ref ULS.BucketParameters pBucketParameters, string wzExtraFiles)
			{
				ULS.NativeMethods.Delegate_ULSSendWatsonBucket delegate_ULSSendWatsonBucket = (ULS.NativeMethods.Delegate_ULSSendWatsonBucket)ULS.NativeMethods.GetDelegate("ULSSendWatsonBucket", typeof(ULS.NativeMethods.Delegate_ULSSendWatsonBucket));
				return delegate_ULSSendWatsonBucket(ref pBucketParameters, wzExtraFiles);
			}

			// Token: 0x0601B2F9 RID: 111353 RVA: 0x0095B67C File Offset: 0x0095987C
			internal static byte Call_ULSShouldWatson()
			{
				ULS.NativeMethods.Delegate_ULSShouldWatson delegate_ULSShouldWatson = (ULS.NativeMethods.Delegate_ULSShouldWatson)ULS.NativeMethods.GetDelegate("ULSShouldWatson", typeof(ULS.NativeMethods.Delegate_ULSShouldWatson));
				return delegate_ULSShouldWatson();
			}

			// Token: 0x0601B2FA RID: 111354 RVA: 0x0095B6AC File Offset: 0x009598AC
			internal static byte Call_ULSCheckWIL(uint tagID)
			{
				ULS.NativeMethods.Delegate_ULSCheckWIL delegate_ULSCheckWIL = (ULS.NativeMethods.Delegate_ULSCheckWIL)ULS.NativeMethods.GetDelegate("ULSCheckWIL", typeof(ULS.NativeMethods.Delegate_ULSCheckWIL));
				return delegate_ULSCheckWIL(tagID);
			}

			// Token: 0x0601B2FB RID: 111355 RVA: 0x0095B6DC File Offset: 0x009598DC
			internal static byte Call_ULSShouldReportException()
			{
				ULS.NativeMethods.Delegate_ULSShouldReportException ex = (ULS.NativeMethods.Delegate_ULSShouldReportException)ULS.NativeMethods.GetDelegate("ULSShouldReportException", typeof(ULS.NativeMethods.Delegate_ULSShouldReportException));
				return ex();
			}

			// Token: 0x0601B2FC RID: 111356 RVA: 0x0095B70C File Offset: 0x0095990C
			internal static void Call_ULSReportWatsonAssert(uint tagID, uint categoryID, string formatted, string additionalFiles)
			{
				ULS.NativeMethods.Delegate_ULSReportWatsonAssert delegate_ULSReportWatsonAssert = (ULS.NativeMethods.Delegate_ULSReportWatsonAssert)ULS.NativeMethods.GetDelegate("ULSReportWatsonAssert", typeof(ULS.NativeMethods.Delegate_ULSReportWatsonAssert));
				delegate_ULSReportWatsonAssert(tagID, categoryID, formatted, additionalFiles);
			}

			// Token: 0x0601B2FD RID: 111357 RVA: 0x0095B740 File Offset: 0x00959940
			internal static void Call_ULSSetErrorReportingAutomaticUpload(bool enabled)
			{
				ULS.NativeMethods.Delegate_ULSSetErrorReportingAutomaticUpload delegate_ULSSetErrorReportingAutomaticUpload = (ULS.NativeMethods.Delegate_ULSSetErrorReportingAutomaticUpload)ULS.NativeMethods.GetDelegate("ULSSetErrorReportingAutomaticUpload", typeof(ULS.NativeMethods.Delegate_ULSSetErrorReportingAutomaticUpload));
				delegate_ULSSetErrorReportingAutomaticUpload(enabled);
			}

			// Token: 0x0601B2FE RID: 111358 RVA: 0x0095B770 File Offset: 0x00959970
			internal static void Call_ULSInitialize(IntPtr unused)
			{
				ULS.NativeMethods.Delegate_ULSInitialize delegate_ULSInitialize = (ULS.NativeMethods.Delegate_ULSInitialize)ULS.NativeMethods.GetDelegate("ULSInitialize", typeof(ULS.NativeMethods.Delegate_ULSInitialize));
				delegate_ULSInitialize(unused);
			}

			// Token: 0x0601B2FF RID: 111359 RVA: 0x0095B7A0 File Offset: 0x009599A0
			internal static void Call_ULSSetPreProcessTraceCallback(ULS.NativeMethods.ULSPreProcessTraceCallback callback)
			{
				ULS.NativeMethods.Delegate_ULSSetPreProcessTraceCallback delegate_ULSSetPreProcessTraceCallback = (ULS.NativeMethods.Delegate_ULSSetPreProcessTraceCallback)ULS.NativeMethods.GetDelegate("ULSSetPreProcessTraceCallback", typeof(ULS.NativeMethods.Delegate_ULSSetPreProcessTraceCallback));
				delegate_ULSSetPreProcessTraceCallback(callback);
			}

			// Token: 0x0601B300 RID: 111360 RVA: 0x0095B7D0 File Offset: 0x009599D0
			internal static void Call_ULSSetSendTraceCallback(ULS.NativeMethods.ULSSendTraceCallback callback)
			{
				ULS.NativeMethods.Delegate_ULSSetSendTraceCallback delegate_ULSSetSendTraceCallback = (ULS.NativeMethods.Delegate_ULSSetSendTraceCallback)ULS.NativeMethods.GetDelegate("ULSSetSendTraceCallback", typeof(ULS.NativeMethods.Delegate_ULSSetSendTraceCallback));
				delegate_ULSSetSendTraceCallback(callback);
			}

			// Token: 0x0601B301 RID: 111361 RVA: 0x0095B800 File Offset: 0x00959A00
			internal unsafe static bool Call_ULSGetConfig(ref byte* traceThrottles, ref byte* eventThrottles)
			{
				ULS.NativeMethods.Delegate_ULSGetConfig delegate_ULSGetConfig = (ULS.NativeMethods.Delegate_ULSGetConfig)ULS.NativeMethods.GetDelegate("ULSGetConfig", typeof(ULS.NativeMethods.Delegate_ULSGetConfig));
				return delegate_ULSGetConfig(ref traceThrottles, ref eventThrottles);
			}

			// Token: 0x0601B302 RID: 111362 RVA: 0x0095B830 File Offset: 0x00959A30
			internal unsafe static bool Call_ULSGetInternalConfig(ref SafeWaitHandle sqmSessionEvent, ref bool* enableTraceCache, ref uint hTraceLevelOverride, ref uint hTraceLevelOverrideRegAPI)
			{
				ULS.NativeMethods.Delegate_ULSGetInternalConfig delegate_ULSGetInternalConfig = (ULS.NativeMethods.Delegate_ULSGetInternalConfig)ULS.NativeMethods.GetDelegate("ULSGetInternalConfig", typeof(ULS.NativeMethods.Delegate_ULSGetInternalConfig));
				return delegate_ULSGetInternalConfig(ref sqmSessionEvent, ref enableTraceCache, ref hTraceLevelOverride, ref hTraceLevelOverrideRegAPI);
			}

			// Token: 0x0601B303 RID: 111363 RVA: 0x0095B864 File Offset: 0x00959A64
			internal static int Call_ULSPerfmonInstanceCreate(uint poid, string name)
			{
				ULS.NativeMethods.Delegate_ULSPerfmonInstanceCreate delegate_ULSPerfmonInstanceCreate = (ULS.NativeMethods.Delegate_ULSPerfmonInstanceCreate)ULS.NativeMethods.GetDelegate("ULSPerfmonInstanceCreate", typeof(ULS.NativeMethods.Delegate_ULSPerfmonInstanceCreate));
				return delegate_ULSPerfmonInstanceCreate(poid, name);
			}

			// Token: 0x0601B304 RID: 111364 RVA: 0x0095B894 File Offset: 0x00959A94
			internal static void Call_DoPerfmon(uint pcid, long lValue, ULS.PerfmonAction pcvo)
			{
				ULS.NativeMethods.Delegate_DoPerfmon delegate_DoPerfmon = (ULS.NativeMethods.Delegate_DoPerfmon)ULS.NativeMethods.GetDelegate("DoPerfmon", typeof(ULS.NativeMethods.Delegate_DoPerfmon));
				delegate_DoPerfmon(pcid, lValue, pcvo);
			}

			// Token: 0x0601B305 RID: 111365 RVA: 0x0095B8C4 File Offset: 0x00959AC4
			internal static void Call_ULSPerfmonInstanceClose(int instanceHandle)
			{
				ULS.NativeMethods.Delegate_ULSPerfmonInstanceClose delegate_ULSPerfmonInstanceClose = (ULS.NativeMethods.Delegate_ULSPerfmonInstanceClose)ULS.NativeMethods.GetDelegate("ULSPerfmonInstanceClose", typeof(ULS.NativeMethods.Delegate_ULSPerfmonInstanceClose));
				delegate_ULSPerfmonInstanceClose(instanceHandle);
			}

			// Token: 0x0601B306 RID: 111366 RVA: 0x0095B8F4 File Offset: 0x00959AF4
			internal static int Call_ULSPerfmonInstanceGetMaxNameLength()
			{
				ULS.NativeMethods.Delegate_ULSPerfmonInstanceGetMaxNameLength delegate_ULSPerfmonInstanceGetMaxNameLength = (ULS.NativeMethods.Delegate_ULSPerfmonInstanceGetMaxNameLength)ULS.NativeMethods.GetDelegate("ULSPerfmonInstanceGetMaxNameLength", typeof(ULS.NativeMethods.Delegate_ULSPerfmonInstanceGetMaxNameLength));
				return delegate_ULSPerfmonInstanceGetMaxNameLength();
			}

			// Token: 0x0601B307 RID: 111367 RVA: 0x0095B924 File Offset: 0x00959B24
			internal static void Call_DoPerfmonInstance(int instanceHandle, uint pcid, long lValue, ULS.PerfmonAction pcvo)
			{
				ULS.NativeMethods.Delegate_DoPerfmonInstance delegate_DoPerfmonInstance = (ULS.NativeMethods.Delegate_DoPerfmonInstance)ULS.NativeMethods.GetDelegate("DoPerfmonInstance", typeof(ULS.NativeMethods.Delegate_DoPerfmonInstance));
				delegate_DoPerfmonInstance(instanceHandle, pcid, lValue, pcvo);
			}

			// Token: 0x0601B308 RID: 111368 RVA: 0x0095B958 File Offset: 0x00959B58
			internal static ULS.PerfmonQueryHandle Call_ULSPerfmonOpenQuery(uint pcid, int instanceHandle)
			{
				ULS.NativeMethods.Delegate_ULSPerfmonOpenQuery delegate_ULSPerfmonOpenQuery = (ULS.NativeMethods.Delegate_ULSPerfmonOpenQuery)ULS.NativeMethods.GetDelegate("ULSPerfmonOpenQuery", typeof(ULS.NativeMethods.Delegate_ULSPerfmonOpenQuery));
				return delegate_ULSPerfmonOpenQuery(pcid, instanceHandle);
			}

			// Token: 0x0601B309 RID: 111369 RVA: 0x0095B988 File Offset: 0x00959B88
			internal static void Call_ULSPerfmonCloseQuery(IntPtr hQueryHandle)
			{
				ULS.NativeMethods.Delegate_ULSPerfmonCloseQuery delegate_ULSPerfmonCloseQuery = (ULS.NativeMethods.Delegate_ULSPerfmonCloseQuery)ULS.NativeMethods.GetDelegate("ULSPerfmonCloseQuery", typeof(ULS.NativeMethods.Delegate_ULSPerfmonCloseQuery));
				delegate_ULSPerfmonCloseQuery(hQueryHandle);
			}

			// Token: 0x0601B30A RID: 111370 RVA: 0x0095B9B8 File Offset: 0x00959BB8
			internal static bool Call_ULSPerfmonGetLongLongValue(ULS.PerfmonQueryHandle hQueryHandle, out long value)
			{
				ULS.NativeMethods.Delegate_ULSPerfmonGetLongLongValue delegate_ULSPerfmonGetLongLongValue = (ULS.NativeMethods.Delegate_ULSPerfmonGetLongLongValue)ULS.NativeMethods.GetDelegate("ULSPerfmonGetLongLongValue", typeof(ULS.NativeMethods.Delegate_ULSPerfmonGetLongLongValue));
				return delegate_ULSPerfmonGetLongLongValue(hQueryHandle, out value);
			}

			// Token: 0x0601B30B RID: 111371 RVA: 0x0095B9E8 File Offset: 0x00959BE8
			internal static bool Call_ULSPerfmonGetDoubleValue(ULS.PerfmonQueryHandle hQueryHandle, out double value)
			{
				ULS.NativeMethods.Delegate_ULSPerfmonGetDoubleValue delegate_ULSPerfmonGetDoubleValue = (ULS.NativeMethods.Delegate_ULSPerfmonGetDoubleValue)ULS.NativeMethods.GetDelegate("ULSPerfmonGetDoubleValue", typeof(ULS.NativeMethods.Delegate_ULSPerfmonGetDoubleValue));
				return delegate_ULSPerfmonGetDoubleValue(hQueryHandle, out value);
			}

			// Token: 0x0601B30C RID: 111372 RVA: 0x0095BA18 File Offset: 0x00959C18
			internal static void Call_ULSCorrelationStart(ref Guid pguid)
			{
				ULS.NativeMethods.Delegate_ULSCorrelationStart delegate_ULSCorrelationStart = (ULS.NativeMethods.Delegate_ULSCorrelationStart)ULS.NativeMethods.GetDelegate("ULSCorrelationStart", typeof(ULS.NativeMethods.Delegate_ULSCorrelationStart));
				delegate_ULSCorrelationStart(ref pguid);
			}

			// Token: 0x0601B30D RID: 111373 RVA: 0x0095BA48 File Offset: 0x00959C48
			internal static void Call_ULSCorrelationEnd()
			{
				ULS.NativeMethods.Delegate_ULSCorrelationEnd delegate_ULSCorrelationEnd = (ULS.NativeMethods.Delegate_ULSCorrelationEnd)ULS.NativeMethods.GetDelegate("ULSCorrelationEnd", typeof(ULS.NativeMethods.Delegate_ULSCorrelationEnd));
				delegate_ULSCorrelationEnd();
			}

			// Token: 0x0601B30E RID: 111374 RVA: 0x0095BA78 File Offset: 0x00959C78
			internal static void Call_ULSCorrelationGet(ref Guid pguid)
			{
				ULS.NativeMethods.Delegate_ULSCorrelationGet delegate_ULSCorrelationGet = (ULS.NativeMethods.Delegate_ULSCorrelationGet)ULS.NativeMethods.GetDelegate("ULSCorrelationGet", typeof(ULS.NativeMethods.Delegate_ULSCorrelationGet));
				delegate_ULSCorrelationGet(ref pguid);
			}

			// Token: 0x0601B30F RID: 111375 RVA: 0x0095BAA8 File Offset: 0x00959CA8
			internal static void Call_ULSCorrelationGetVisibleID(ref Guid pguid)
			{
				ULS.NativeMethods.Delegate_ULSCorrelationGetVisibleID delegate_ULSCorrelationGetVisibleID = (ULS.NativeMethods.Delegate_ULSCorrelationGetVisibleID)ULS.NativeMethods.GetDelegate("ULSCorrelationGetVisibleID", typeof(ULS.NativeMethods.Delegate_ULSCorrelationGetVisibleID));
				delegate_ULSCorrelationGetVisibleID(ref pguid);
			}

			// Token: 0x0601B310 RID: 111376 RVA: 0x0095BAD8 File Offset: 0x00959CD8
			internal static void Call_ULSCorrelationSet(Guid[] guids, int count)
			{
				ULS.NativeMethods.Delegate_ULSCorrelationSet delegate_ULSCorrelationSet = (ULS.NativeMethods.Delegate_ULSCorrelationSet)ULS.NativeMethods.GetDelegate("ULSCorrelationSet", typeof(ULS.NativeMethods.Delegate_ULSCorrelationSet));
				delegate_ULSCorrelationSet(guids, count);
			}

			// Token: 0x0601B311 RID: 111377 RVA: 0x0095BB08 File Offset: 0x00959D08
			internal static void Call_ULSCorrelationAdd(string key, string value)
			{
				ULS.NativeMethods.Delegate_ULSCorrelationAdd delegate_ULSCorrelationAdd = (ULS.NativeMethods.Delegate_ULSCorrelationAdd)ULS.NativeMethods.GetDelegate("ULSCorrelationAdd", typeof(ULS.NativeMethods.Delegate_ULSCorrelationAdd));
				delegate_ULSCorrelationAdd(key, value);
			}

			// Token: 0x0601B312 RID: 111378 RVA: 0x0095BB38 File Offset: 0x00959D38
			internal static void Call_ULSTraceLevelOverrideStart(ULSTraceLevel level)
			{
				ULS.NativeMethods.Delegate_ULSTraceLevelOverrideStart delegate_ULSTraceLevelOverrideStart = (ULS.NativeMethods.Delegate_ULSTraceLevelOverrideStart)ULS.NativeMethods.GetDelegate("ULSTraceLevelOverrideStart", typeof(ULS.NativeMethods.Delegate_ULSTraceLevelOverrideStart));
				delegate_ULSTraceLevelOverrideStart(level);
			}

			// Token: 0x0601B313 RID: 111379 RVA: 0x0095BB68 File Offset: 0x00959D68
			internal static bool Call_ULSGetOverrideTraceLevel(ref ULSTraceLevel level)
			{
				ULS.NativeMethods.Delegate_ULSGetOverrideTraceLevel delegate_ULSGetOverrideTraceLevel = (ULS.NativeMethods.Delegate_ULSGetOverrideTraceLevel)ULS.NativeMethods.GetDelegate("ULSGetOverrideTraceLevel", typeof(ULS.NativeMethods.Delegate_ULSGetOverrideTraceLevel));
				return delegate_ULSGetOverrideTraceLevel(ref level);
			}

			// Token: 0x0601B314 RID: 111380 RVA: 0x0095BB98 File Offset: 0x00959D98
			internal static void Call_ULSTraceLevelOverrideStop()
			{
				ULS.NativeMethods.Delegate_ULSTraceLevelOverrideStop delegate_ULSTraceLevelOverrideStop = (ULS.NativeMethods.Delegate_ULSTraceLevelOverrideStop)ULS.NativeMethods.GetDelegate("ULSTraceLevelOverrideStop", typeof(ULS.NativeMethods.Delegate_ULSTraceLevelOverrideStop));
				delegate_ULSTraceLevelOverrideStop();
			}

			// Token: 0x0601B315 RID: 111381
			[DllImport("Dbghelp.dll", CharSet = CharSet.Unicode)]
			internal static extern uint GetTimestampForLoadedLibrary(IntPtr hModule);

			// Token: 0x0601B316 RID: 111382
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
			internal static extern IntPtr TlsGetValue(uint dwTlsIndex);

			// Token: 0x0601B317 RID: 111383
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
			internal static extern uint TlsSetValue(uint dwTlsIndex, IntPtr value);

			// Token: 0x04011E85 RID: 73349
			internal const uint TLS_OUT_OF_INDEXES = 4294967295U;

			// Token: 0x04011E86 RID: 73350
			private static Dictionary<string, Delegate> delegates = new Dictionary<string, Delegate>();

			// Token: 0x02002BEA RID: 11242
			// (Invoke) Token: 0x0601B31A RID: 111386
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSSendFormattedTrace(uint tagID, uint categoryID, ULSTraceLevel level, string output, bool forceTrace);

			// Token: 0x02002BEB RID: 11243
			// (Invoke) Token: 0x0601B31E RID: 111390
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSProxySendFormattedTrace(uint tagID, string proxyExeName, ulong originTimestamp, uint categoryID, ULSTraceLevel level, string output, bool forceTrace);

			// Token: 0x02002BEC RID: 11244
			// (Invoke) Token: 0x0601B322 RID: 111394
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_TraceCacheFlush();

			// Token: 0x02002BED RID: 11245
			// (Invoke) Token: 0x0601B326 RID: 111398
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_TurnOnThreadCache();

			// Token: 0x02002BEE RID: 11246
			// (Invoke) Token: 0x0601B32A RID: 111402
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_TurnOffThreadCache();

			// Token: 0x02002BEF RID: 11247
			// (Invoke) Token: 0x0601B32E RID: 111406
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSSendCustomTrace(uint tag, string category, string area, ULSTraceLevel level, string output);

			// Token: 0x02002BF0 RID: 11248
			// (Invoke) Token: 0x0601B332 RID: 111410
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_DoMappedEventAp(uint tagID, uint eventID, byte[] args);

			// Token: 0x02002BF1 RID: 11249
			// (Invoke) Token: 0x0601B336 RID: 111414
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate int Delegate_ULSGetMappedEventId(uint eventID);

			// Token: 0x02002BF2 RID: 11250
			// (Invoke) Token: 0x0601B33A RID: 111418
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSFlushTrace();

			// Token: 0x02002BF3 RID: 11251
			// (Invoke) Token: 0x0601B33E RID: 111422
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSSendExceptionVTag(uint tagID, uint categoryID, IntPtr pep, ref ULS.BucketParameters pBucketParameters, string wzExtraFiles, string output, byte[] args);

			// Token: 0x02002BF4 RID: 11252
			// (Invoke) Token: 0x0601B342 RID: 111426
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate bool Delegate_ULSSendWatsonBucket(ref ULS.BucketParameters pBucketParameters, string wzExtraFiles);

			// Token: 0x02002BF5 RID: 11253
			// (Invoke) Token: 0x0601B346 RID: 111430
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate byte Delegate_ULSShouldWatson();

			// Token: 0x02002BF6 RID: 11254
			// (Invoke) Token: 0x0601B34A RID: 111434
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate byte Delegate_ULSCheckWIL(uint tagID);

			// Token: 0x02002BF7 RID: 11255
			// (Invoke) Token: 0x0601B34E RID: 111438
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate byte Delegate_ULSShouldReportException();

			// Token: 0x02002BF8 RID: 11256
			// (Invoke) Token: 0x0601B352 RID: 111442
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSReportWatsonAssert(uint tagID, uint categoryID, string formatted, string additionalFiles);

			// Token: 0x02002BF9 RID: 11257
			// (Invoke) Token: 0x0601B356 RID: 111446
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSSetErrorReportingAutomaticUpload(bool enabled);

			// Token: 0x02002BFA RID: 11258
			// (Invoke) Token: 0x0601B35A RID: 111450
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSInitialize(IntPtr unused);

			// Token: 0x02002BFB RID: 11259
			// (Invoke) Token: 0x0601B35E RID: 111454
			public delegate IntPtr ULSPreProcessTraceCallback([MarshalAs(UnmanagedType.U4)] uint tagID, [MarshalAs(UnmanagedType.LPWStr)] string category, [MarshalAs(UnmanagedType.U4)] ULSTraceLevel level, [MarshalAs(UnmanagedType.LPWStr)] string output);

			// Token: 0x02002BFC RID: 11260
			// (Invoke) Token: 0x0601B362 RID: 111458
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSSetPreProcessTraceCallback(ULS.NativeMethods.ULSPreProcessTraceCallback callback);

			// Token: 0x02002BFD RID: 11261
			// (Invoke) Token: 0x0601B366 RID: 111462
			public delegate void ULSSendTraceCallback([MarshalAs(UnmanagedType.U4)] uint tagID, [MarshalAs(UnmanagedType.LPWStr)] string category, [MarshalAs(UnmanagedType.U4)] ULSTraceLevel level, [MarshalAs(UnmanagedType.LPWStr)] string output);

			// Token: 0x02002BFE RID: 11262
			// (Invoke) Token: 0x0601B36A RID: 111466
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSSetSendTraceCallback(ULS.NativeMethods.ULSSendTraceCallback callback);

			// Token: 0x02002BFF RID: 11263
			// (Invoke) Token: 0x0601B36E RID: 111470
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal unsafe delegate bool Delegate_ULSGetConfig(ref byte* traceThrottles, ref byte* eventThrottles);

			// Token: 0x02002C00 RID: 11264
			// (Invoke) Token: 0x0601B372 RID: 111474
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal unsafe delegate bool Delegate_ULSGetInternalConfig(ref SafeWaitHandle sqmSessionEvent, ref bool* enableTraceCache, ref uint hTraceLevelOverride, ref uint hTraceLevelOverrideRegAPI);

			// Token: 0x02002C01 RID: 11265
			// (Invoke) Token: 0x0601B376 RID: 111478
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate int Delegate_ULSPerfmonInstanceCreate(uint poid, string name);

			// Token: 0x02002C02 RID: 11266
			// (Invoke) Token: 0x0601B37A RID: 111482
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_DoPerfmon(uint pcid, long lValue, ULS.PerfmonAction pcvo);

			// Token: 0x02002C03 RID: 11267
			// (Invoke) Token: 0x0601B37E RID: 111486
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSPerfmonInstanceClose(int instanceHandle);

			// Token: 0x02002C04 RID: 11268
			// (Invoke) Token: 0x0601B382 RID: 111490
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate int Delegate_ULSPerfmonInstanceGetMaxNameLength();

			// Token: 0x02002C05 RID: 11269
			// (Invoke) Token: 0x0601B386 RID: 111494
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_DoPerfmonInstance(int instanceHandle, uint pcid, long lValue, ULS.PerfmonAction pcvo);

			// Token: 0x02002C06 RID: 11270
			// (Invoke) Token: 0x0601B38A RID: 111498
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate ULS.PerfmonQueryHandle Delegate_ULSPerfmonOpenQuery(uint pcid, int instanceHandle);

			// Token: 0x02002C07 RID: 11271
			// (Invoke) Token: 0x0601B38E RID: 111502
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSPerfmonCloseQuery(IntPtr hQueryHandle);

			// Token: 0x02002C08 RID: 11272
			// (Invoke) Token: 0x0601B392 RID: 111506
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate bool Delegate_ULSPerfmonGetLongLongValue(ULS.PerfmonQueryHandle hQueryHandle, out long value);

			// Token: 0x02002C09 RID: 11273
			// (Invoke) Token: 0x0601B396 RID: 111510
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate bool Delegate_ULSPerfmonGetDoubleValue(ULS.PerfmonQueryHandle hQueryHandle, out double value);

			// Token: 0x02002C0A RID: 11274
			// (Invoke) Token: 0x0601B39A RID: 111514
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSCorrelationStart(ref Guid pguid);

			// Token: 0x02002C0B RID: 11275
			// (Invoke) Token: 0x0601B39E RID: 111518
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSCorrelationEnd();

			// Token: 0x02002C0C RID: 11276
			// (Invoke) Token: 0x0601B3A2 RID: 111522
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSCorrelationGet(ref Guid pguid);

			// Token: 0x02002C0D RID: 11277
			// (Invoke) Token: 0x0601B3A6 RID: 111526
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSCorrelationGetVisibleID(ref Guid pguid);

			// Token: 0x02002C0E RID: 11278
			// (Invoke) Token: 0x0601B3AA RID: 111530
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSCorrelationSet(Guid[] guids, int count);

			// Token: 0x02002C0F RID: 11279
			// (Invoke) Token: 0x0601B3AE RID: 111534
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSCorrelationAdd(string key, string value);

			// Token: 0x02002C10 RID: 11280
			// (Invoke) Token: 0x0601B3B2 RID: 111538
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSTraceLevelOverrideStart(ULSTraceLevel level);

			// Token: 0x02002C11 RID: 11281
			// (Invoke) Token: 0x0601B3B6 RID: 111542
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate bool Delegate_ULSGetOverrideTraceLevel(ref ULSTraceLevel level);

			// Token: 0x02002C12 RID: 11282
			// (Invoke) Token: 0x0601B3BA RID: 111546
			[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
			internal delegate void Delegate_ULSTraceLevelOverrideStop();
		}

		// Token: 0x02002C13 RID: 11283
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct BucketParameters
		{
			// Token: 0x04011E87 RID: 73351
			public int fInited;

			// Token: 0x04011E88 RID: 73352
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] eventTypeName;

			// Token: 0x04011E89 RID: 73353
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p1;

			// Token: 0x04011E8A RID: 73354
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p2;

			// Token: 0x04011E8B RID: 73355
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p3;

			// Token: 0x04011E8C RID: 73356
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p4;

			// Token: 0x04011E8D RID: 73357
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p5;

			// Token: 0x04011E8E RID: 73358
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p6;

			// Token: 0x04011E8F RID: 73359
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p7;

			// Token: 0x04011E90 RID: 73360
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p8;

			// Token: 0x04011E91 RID: 73361
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] p9;

			// Token: 0x04011E92 RID: 73362
			public uint dw1;

			// Token: 0x04011E93 RID: 73363
			public uint dw2;

			// Token: 0x04011E94 RID: 73364
			public uint dw3;

			// Token: 0x04011E95 RID: 73365
			public uint dw4;

			// Token: 0x04011E96 RID: 73366
			public uint dw5;

			// Token: 0x04011E97 RID: 73367
			public uint dw6;

			// Token: 0x04011E98 RID: 73368
			public uint dw7;

			// Token: 0x04011E99 RID: 73369
			public uint dw8;

			// Token: 0x04011E9A RID: 73370
			public uint dw9;
		}

		// Token: 0x02002C14 RID: 11284
		internal sealed class ULSProxyOriginData
		{
			// Token: 0x04011E9B RID: 73371
			public string ExeName;

			// Token: 0x04011E9C RID: 73372
			public DateTime Timestamp;

			// Token: 0x04011E9D RID: 73373
			public bool ForceTrace = true;
		}

		// Token: 0x02002C15 RID: 11285
		public struct ClientScriptExceptionParams
		{
			// Token: 0x04011E9E RID: 73374
			public string ProductName;

			// Token: 0x04011E9F RID: 73375
			public string ProductVersion;

			// Token: 0x04011EA0 RID: 73376
			public string ErrorMessage;

			// Token: 0x04011EA1 RID: 73377
			public string ErrorFile;

			// Token: 0x04011EA2 RID: 73378
			public int ErrorLine;

			// Token: 0x04011EA3 RID: 73379
			public int ErrorColumn;

			// Token: 0x04011EA4 RID: 73380
			public string ClientInfo;

			// Token: 0x04011EA5 RID: 73381
			public string CallStack;

			// Token: 0x04011EA6 RID: 73382
			public int Delay;

			// Token: 0x04011EA7 RID: 73383
			public string OriginalFileName;
		}
	}
}
