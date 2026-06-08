using System;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002099 RID: 8345
	internal sealed class SPPerformanceCounterMonitorInternal
	{
		// Token: 0x06014829 RID: 84009 RVA: 0x007F0D58 File Offset: 0x007EEF58
		private void UpdateValue()
		{
			SPPerformanceCounter systemCounter = this.m_SystemCounter;
			if (systemCounter == null)
			{
				return;
			}
			if (this.Instance == "*")
			{
				this.m_AllInstancesValueCache.Clear();
				SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] array = systemCounter.NextValues(3, 50);
				ULS.SendTraceTag(1718444598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Batch Read on counter {0} get {1} instances", new object[] { systemCounter.FullPath, array.Length });
				foreach (SPPdh.PDH_FMT_COUNTERVALUE_ITEM pdh_FMT_COUNTERVALUE_ITEM in array)
				{
					if (!string.IsNullOrEmpty(pdh_FMT_COUNTERVALUE_ITEM.szName) && pdh_FMT_COUNTERVALUE_ITEM.FmtValue.CStatus == 0U)
					{
						this.m_AllInstancesValueCache[pdh_FMT_COUNTERVALUE_ITEM.szName.ToUpperInvariant()] = (float)pdh_FMT_COUNTERVALUE_ITEM.FmtValue.Value.doubleValue;
					}
				}
			}
			else
			{
				this.m_CachedValue = systemCounter.NextValue(3, 50);
			}
			this.m_UpdateTime = DateTime.Now;
		}

		// Token: 0x0601482A RID: 84010 RVA: 0x007F0E58 File Offset: 0x007EF058
		private static string ConvertName(string computer)
		{
			string text = computer;
			if (SPServer.IsLocalAddress(computer, true))
			{
				text = Environment.MachineName;
			}
			else
			{
				try
				{
					IPHostEntry hostEntry = Dns.GetHostEntry(text);
					if (!string.IsNullOrEmpty(hostEntry.HostName))
					{
						text = hostEntry.HostName;
					}
				}
				catch (SocketException ex)
				{
					ULS.SendTraceTag(892744314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fail to resolve the IP address {0} since {1}", new object[] { text, ex.Message });
				}
			}
			return text;
		}

		// Token: 0x0601482B RID: 84011 RVA: 0x007F0ED4 File Offset: 0x007EF0D4
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0601482C RID: 84012 RVA: 0x007F0EDD File Offset: 0x007EF0DD
		private void Dispose(bool disposing)
		{
			if (disposing && this.m_SystemCounter != null)
			{
				this.m_SystemCounter.Dispose();
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x0601482D RID: 84013 RVA: 0x007F0EFC File Offset: 0x007EF0FC
		~SPPerformanceCounterMonitorInternal()
		{
			this.Dispose(false);
		}

		// Token: 0x0601482E RID: 84014 RVA: 0x007F0F2C File Offset: 0x007EF12C
		private static string GenerateKey(string computer, string category, string counter, string instance)
		{
			string text = string.Empty;
			computer = SPPerformanceCounterMonitorInternal.ConvertName(computer).ToLowerInvariant();
			category = category.ToLowerInvariant();
			counter = counter.ToLowerInvariant();
			instance = instance.ToLowerInvariant();
			if (!string.IsNullOrEmpty(instance))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", new object[]
				{
					SPPerformanceCounterMonitorInternal.ConvertName(computer).ToLowerInvariant(),
					category.ToLowerInvariant(),
					counter.ToLowerInvariant(),
					"*"
				});
			}
			if (SPPerformanceCounterMonitorInternal.m_CachedMonitors.ContainsKey(text))
			{
				ULS.SendTraceTag(1718444599U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Batch Read counter {0} exists, use the batch read one", new object[] { text });
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", new object[]
				{
					SPPerformanceCounterMonitorInternal.ConvertName(computer).ToLowerInvariant(),
					category.ToLowerInvariant(),
					counter.ToLowerInvariant(),
					instance.ToLowerInvariant()
				});
			}
			return text;
		}

		// Token: 0x0601482F RID: 84015 RVA: 0x007F1020 File Offset: 0x007EF220
		internal static void ClearAndDisposeCachedCounters()
		{
			SPPerformanceCounterMonitorInternal[] allValuesAndClear = SPPerformanceCounterMonitorInternal.m_CachedMonitors.GetAllValuesAndClear();
			foreach (SPPerformanceCounterMonitorInternal spperformanceCounterMonitorInternal in allValuesAndClear)
			{
				if (spperformanceCounterMonitorInternal != null)
				{
					spperformanceCounterMonitorInternal.Dispose();
				}
			}
		}

		// Token: 0x06014830 RID: 84016 RVA: 0x007F1058 File Offset: 0x007EF258
		static SPPerformanceCounterMonitorInternal()
		{
			AppDomain.CurrentDomain.DomainUnload += SPPerformanceCounterMonitorInternal.CurrentDomain_DomainUnload;
			AppDomain.CurrentDomain.ProcessExit += SPPerformanceCounterMonitorInternal.CurrentDomain_ProcessExit;
		}

		// Token: 0x06014831 RID: 84017 RVA: 0x007F10AC File Offset: 0x007EF2AC
		private SPPerformanceCounterMonitorInternal(string computer, string category, string counter, string instance)
		{
			if (string.IsNullOrEmpty(instance))
			{
				instance = null;
			}
			this.m_SystemCounter = new SPPerformanceCounter(category, counter, instance, computer);
		}

		// Token: 0x06014832 RID: 84018 RVA: 0x007F1104 File Offset: 0x007EF304
		public static SPPerformanceCounterMonitorInternal Create(string computer, string category, string counter, string instance)
		{
			SPPerformanceCounterMonitorInternal spperformanceCounterMonitorInternal = null;
			string text = SPPerformanceCounterMonitorInternal.GenerateKey(computer, category, counter, instance);
			if (SPPerformanceCounterMonitorInternal.m_CachedMonitors.TryGetValue(text, out spperformanceCounterMonitorInternal))
			{
				if (spperformanceCounterMonitorInternal != null)
				{
					return spperformanceCounterMonitorInternal;
				}
			}
			try
			{
				spperformanceCounterMonitorInternal = new SPPerformanceCounterMonitorInternal(computer, category, counter, instance);
				spperformanceCounterMonitorInternal.UpdateValue();
				spperformanceCounterMonitorInternal.m_Identifier = text;
				if (!SPPerformanceCounterMonitorInternal.m_CachedMonitors.FindAndAddValue(text, spperformanceCounterMonitorInternal))
				{
					spperformanceCounterMonitorInternal.Dispose();
					SPPerformanceCounterMonitorInternal.m_CachedMonitors.TryGetValue(text, out spperformanceCounterMonitorInternal);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892744545U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to create system performance counter {0}.  The following exception was thrown: {1}", new object[]
				{
					string.Concat(new string[] { computer, "\\", category, "\\", counter, "\\", instance }),
					ex.ToString()
				});
				if (spperformanceCounterMonitorInternal != null)
				{
					spperformanceCounterMonitorInternal.Dispose();
				}
				throw;
			}
			return spperformanceCounterMonitorInternal;
		}

		// Token: 0x06014833 RID: 84019 RVA: 0x007F11F4 File Offset: 0x007EF3F4
		private static void CurrentDomain_DomainUnload(object sender, EventArgs e)
		{
			try
			{
				SPPerformanceCounterMonitorInternal.ClearAndDisposeCachedCounters();
			}
			catch
			{
			}
		}

		// Token: 0x06014834 RID: 84020 RVA: 0x007F121C File Offset: 0x007EF41C
		private static void CurrentDomain_ProcessExit(object sender, EventArgs e)
		{
			try
			{
				SPPerformanceCounterMonitorInternal.ClearAndDisposeCachedCounters();
			}
			catch
			{
			}
		}

		// Token: 0x17006253 RID: 25171
		// (get) Token: 0x06014835 RID: 84021 RVA: 0x007F1244 File Offset: 0x007EF444
		// (set) Token: 0x06014836 RID: 84022 RVA: 0x007F124B File Offset: 0x007EF44B
		internal static long CachedLifeTime
		{
			get
			{
				return SPPerformanceCounterMonitorInternal.m_CachedLifeTime;
			}
			set
			{
				if (value >= 0L)
				{
					SPPerformanceCounterMonitorInternal.m_CachedLifeTime = value;
					return;
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x17006254 RID: 25172
		// (get) Token: 0x06014837 RID: 84023 RVA: 0x007F125E File Offset: 0x007EF45E
		internal static int NumberOfCachedMonitors
		{
			get
			{
				return SPPerformanceCounterMonitorInternal.m_CachedMonitors.Keys.Length;
			}
		}

		// Token: 0x17006255 RID: 25173
		// (get) Token: 0x06014838 RID: 84024 RVA: 0x007F126C File Offset: 0x007EF46C
		internal string Identifier
		{
			get
			{
				return this.m_Identifier;
			}
		}

		// Token: 0x17006256 RID: 25174
		// (get) Token: 0x06014839 RID: 84025 RVA: 0x007F1274 File Offset: 0x007EF474
		public string Instance
		{
			get
			{
				return this.m_SystemCounter.InstanceName;
			}
		}

		// Token: 0x17006257 RID: 25175
		// (get) Token: 0x0601483A RID: 84026 RVA: 0x007F1281 File Offset: 0x007EF481
		public DateTime UpdateTime
		{
			get
			{
				return this.m_UpdateTime;
			}
		}

		// Token: 0x17006258 RID: 25176
		// (get) Token: 0x0601483B RID: 84027 RVA: 0x007F128C File Offset: 0x007EF48C
		public object NextValue
		{
			get
			{
				long num = (DateTime.Now.Ticks - this.m_UpdateTime.Ticks) * 100L / 1000000L;
				if (num > SPPerformanceCounterMonitorInternal.m_CachedLifeTime)
				{
					this.UpdateValue();
				}
				return this.m_CachedValue;
			}
		}

		// Token: 0x0601483C RID: 84028 RVA: 0x007F12D4 File Offset: 0x007EF4D4
		public object GetValueForSpecificInstance(string instance)
		{
			long num = (DateTime.Now.Ticks - this.m_UpdateTime.Ticks) * 100L / 1000000L;
			if (num > SPPerformanceCounterMonitorInternal.m_CachedLifeTime)
			{
				this.UpdateValue();
			}
			if (!this.m_AllInstancesValueCache.ContainsKey(instance))
			{
				string[] keys = this.m_AllInstancesValueCache.Keys;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in keys)
				{
					stringBuilder.Append(text);
				}
				ULS.SendTraceTag(1718444600U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Batch Read failed for instance {0}. The existing instances are {1}", new object[]
				{
					instance,
					stringBuilder.ToString()
				});
				throw new Win32Exception(Convert.ToInt32((SPPdh.PDH_STATUS)2147485649U));
			}
			return this.m_AllInstancesValueCache[instance];
		}

		// Token: 0x0400D661 RID: 54881
		private const long NANOPERMILL = 1000000L;

		// Token: 0x0400D662 RID: 54882
		private static SPVolatileCache<string, SPPerformanceCounterMonitorInternal> m_CachedMonitors = new SPVolatileCache<string, SPPerformanceCounterMonitorInternal>("Performance counter cache");

		// Token: 0x0400D663 RID: 54883
		private SPPerformanceCounter m_SystemCounter;

		// Token: 0x0400D664 RID: 54884
		private static long m_CachedLifeTime = 1000L;

		// Token: 0x0400D665 RID: 54885
		private object m_CachedValue;

		// Token: 0x0400D666 RID: 54886
		private DateTime m_UpdateTime = DateTime.MinValue;

		// Token: 0x0400D667 RID: 54887
		private string m_Identifier = string.Empty;

		// Token: 0x0400D668 RID: 54888
		private SPVolatileCache<string, float> m_AllInstancesValueCache = new SPVolatileCache<string, float>("Performance Counter Value cache for all instances");
	}
}
