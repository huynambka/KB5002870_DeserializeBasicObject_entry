using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002097 RID: 8343
	internal sealed class SPPerformanceCounter : IDisposable
	{
		// Token: 0x1700624B RID: 25163
		// (get) Token: 0x06014804 RID: 83972 RVA: 0x007F0489 File Offset: 0x007EE689
		// (set) Token: 0x06014805 RID: 83973 RVA: 0x007F0496 File Offset: 0x007EE696
		public string CategoryName
		{
			get
			{
				return this.m_Elements.szObjectName;
			}
			set
			{
				this.m_Elements.szObjectName = value;
			}
		}

		// Token: 0x1700624C RID: 25164
		// (get) Token: 0x06014806 RID: 83974 RVA: 0x007F04A4 File Offset: 0x007EE6A4
		// (set) Token: 0x06014807 RID: 83975 RVA: 0x007F04B1 File Offset: 0x007EE6B1
		public string CounterName
		{
			get
			{
				return this.m_Elements.szCounterName;
			}
			set
			{
				this.m_Elements.szCounterName = value;
			}
		}

		// Token: 0x1700624D RID: 25165
		// (get) Token: 0x06014808 RID: 83976 RVA: 0x007F04BF File Offset: 0x007EE6BF
		// (set) Token: 0x06014809 RID: 83977 RVA: 0x007F04CC File Offset: 0x007EE6CC
		public string InstanceName
		{
			get
			{
				return this.m_Elements.szInstanceName;
			}
			set
			{
				this.m_Elements.szInstanceName = value;
			}
		}

		// Token: 0x1700624E RID: 25166
		// (get) Token: 0x0601480A RID: 83978 RVA: 0x007F04DA File Offset: 0x007EE6DA
		// (set) Token: 0x0601480B RID: 83979 RVA: 0x007F04FA File Offset: 0x007EE6FA
		public string MachineName
		{
			get
			{
				if (this.m_Elements.szMachineName != null)
				{
					return this.m_Elements.szMachineName;
				}
				return Environment.MachineName;
			}
			set
			{
				this.m_Elements.szMachineName = value;
			}
		}

		// Token: 0x1700624F RID: 25167
		// (get) Token: 0x0601480C RID: 83980 RVA: 0x007F0508 File Offset: 0x007EE708
		public string FullPath
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "\\{0}\\{1}\\{2}\\{3}", new object[] { this.MachineName, this.CategoryName, this.InstanceName, this.CounterName });
			}
		}

		// Token: 0x0601480D RID: 83981 RVA: 0x007F0550 File Offset: 0x007EE750
		public SPPerformanceCounter()
			: this(null, null)
		{
		}

		// Token: 0x0601480E RID: 83982 RVA: 0x007F055A File Offset: 0x007EE75A
		public SPPerformanceCounter(string categoryName, string counterName)
			: this(categoryName, counterName, null)
		{
		}

		// Token: 0x0601480F RID: 83983 RVA: 0x007F0565 File Offset: 0x007EE765
		public SPPerformanceCounter(string categoryName, string counterName, string instanceName)
			: this(categoryName, counterName, instanceName, null)
		{
		}

		// Token: 0x06014810 RID: 83984 RVA: 0x007F0571 File Offset: 0x007EE771
		public SPPerformanceCounter(string categoryName, string counterName, string instanceName, string machineName)
		{
			this.CategoryName = categoryName;
			this.CounterName = counterName;
			this.InstanceName = instanceName;
			this.MachineName = machineName;
		}

		// Token: 0x06014811 RID: 83985 RVA: 0x007F05AC File Offset: 0x007EE7AC
		internal float NextValue(int retry, int retryInterval)
		{
			this.Initialize();
			SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(this.m_Query));
			int num;
			SPPdh.PDH_FMT_COUNTERVALUE pdh_FMT_COUNTERVALUE;
			SPPdh.PDH_STATUS pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(this.m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out num, out pdh_FMT_COUNTERVALUE);
			while (pdh_STATUS != SPPdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA && 0 < retry--)
			{
				Thread.Sleep(retryInterval);
				SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(this.m_Query));
				pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(this.m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out num, out pdh_FMT_COUNTERVALUE);
			}
			SPPdh.CheckReturnValue(pdh_STATUS);
			return (float)pdh_FMT_COUNTERVALUE.Value.doubleValue;
		}

		// Token: 0x06014812 RID: 83986 RVA: 0x007F063C File Offset: 0x007EE83C
		public float NextValue()
		{
			return this.NextValue(0, 0);
		}

		// Token: 0x06014813 RID: 83987 RVA: 0x007F0648 File Offset: 0x007EE848
		public SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] NextValues(int retry, int retryInterval)
		{
			this.Initialize();
			SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] array;
			SPPdh.PDH_STATUS pdh_STATUS = this.getValueArray(out array);
			while (pdh_STATUS != SPPdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA && 0 < retry--)
			{
				Thread.Sleep(retryInterval);
				pdh_STATUS = this.getValueArray(out array);
			}
			SPPdh.CheckReturnValue(pdh_STATUS);
			List<string> list = new List<string>(array.Length);
			foreach (SPPdh.PDH_FMT_COUNTERVALUE_ITEM pdh_FMT_COUNTERVALUE_ITEM in array)
			{
				list.Add(pdh_FMT_COUNTERVALUE_ITEM.szName);
			}
			list = SPPerformanceCounterCategory.AppendSuffix(list);
			for (int j = 0; j < list.Count; j++)
			{
				array[j].szName = list[j];
			}
			return array;
		}

		// Token: 0x06014814 RID: 83988 RVA: 0x007F06F4 File Offset: 0x007EE8F4
		private SPPdh.PDH_STATUS getValueArray(out SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] counterItems)
		{
			SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(this.m_Query));
			int num = 0;
			int num2 = 0;
			counterItems = new SPPdh.PDH_FMT_COUNTERVALUE_ITEM[0];
			SPPdh.PDH_STATUS pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterArray(this.m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out num, out num2, IntPtr.Zero);
			if (pdh_STATUS == (SPPdh.PDH_STATUS)2147485650U)
			{
				IntPtr intPtr = Marshal.AllocHGlobal(num);
				try
				{
					pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterArray(this.m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out num, out num2, intPtr);
					if (pdh_STATUS == SPPdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA)
					{
						counterItems = new SPPdh.PDH_FMT_COUNTERVALUE_ITEM[num2];
						for (int i = 0; i < num2; i++)
						{
							IntPtr intPtr2 = new IntPtr(intPtr.ToInt64() + (long)(i * Marshal.SizeOf(typeof(SPPdh.PDH_FMT_COUNTERVALUE_ITEM))));
							counterItems[i] = (SPPdh.PDH_FMT_COUNTERVALUE_ITEM)Marshal.PtrToStructure(intPtr2, typeof(SPPdh.PDH_FMT_COUNTERVALUE_ITEM));
						}
					}
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			return pdh_STATUS;
		}

		// Token: 0x06014815 RID: 83989 RVA: 0x007F07E8 File Offset: 0x007EE9E8
		public void Dispose()
		{
			if (this.m_Counters != null)
			{
				foreach (SPPdh.SPPerformanceCounterSafeHandle spperformanceCounterSafeHandle in this.m_Counters)
				{
					spperformanceCounterSafeHandle.Dispose();
				}
				this.m_Counters.Clear();
			}
			if (this.m_Query != null)
			{
				this.m_Query.Dispose();
				this.m_Query = null;
			}
			GC.SuppressFinalize(this);
			this.m_FinalizeSuppressed = true;
		}

		// Token: 0x06014816 RID: 83990 RVA: 0x007F0874 File Offset: 0x007EEA74
		public void Close()
		{
			this.Dispose();
		}

		// Token: 0x06014817 RID: 83991 RVA: 0x007F087C File Offset: 0x007EEA7C
		~SPPerformanceCounter()
		{
			this.Close();
			ULS.SendTraceTag(942963049U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An SPPerformanceCounter was not properly disposed.  This could cause excessive memory use.");
		}

		// Token: 0x06014818 RID: 83992 RVA: 0x007F08C0 File Offset: 0x007EEAC0
		private void Initialize()
		{
			if (this.m_Query == null)
			{
				SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhOpenQuery(null, 0, out this.m_Query));
				int num = 2048;
				StringBuilder stringBuilder = new StringBuilder(num);
				SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhMakeCounterPath(this.m_Elements, stringBuilder, ref num, 0));
				SPPdh.SPPerformanceCounterSafeHandle spperformanceCounterSafeHandle;
				SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhAddEnglishCounter(this.m_Query, stringBuilder.ToString(), 0, out spperformanceCounterSafeHandle));
				this.m_Counters.Add(spperformanceCounterSafeHandle);
				SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(this.m_Query), false);
				if (this.m_FinalizeSuppressed)
				{
					GC.ReRegisterForFinalize(this);
				}
			}
		}

		// Token: 0x0400D655 RID: 54869
		public const int MAX_COUNTER_NAME = 1024;

		// Token: 0x0400D656 RID: 54870
		public const int MAX_CATEGORY_NAME = 1024;

		// Token: 0x0400D657 RID: 54871
		public const int MAX_INSTANCE_NAME = 1024;

		// Token: 0x0400D658 RID: 54872
		public const int MAX_COUNTER_PATH = 2048;

		// Token: 0x0400D659 RID: 54873
		private SPPdh.PDH_COUNTER_PATH_ELEMENTS m_Elements = new SPPdh.PDH_COUNTER_PATH_ELEMENTS();

		// Token: 0x0400D65A RID: 54874
		private SPPdh.SPPerformanceCounterQuerySafeHandle m_Query;

		// Token: 0x0400D65B RID: 54875
		private List<SPPdh.SPPerformanceCounterSafeHandle> m_Counters = new List<SPPdh.SPPerformanceCounterSafeHandle>();

		// Token: 0x0400D65C RID: 54876
		private bool m_FinalizeSuppressed;
	}
}
