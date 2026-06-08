using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002098 RID: 8344
	internal sealed class SPPerformanceCounterCategory
	{
		// Token: 0x17006250 RID: 25168
		// (get) Token: 0x06014819 RID: 83993 RVA: 0x007F094C File Offset: 0x007EEB4C
		// (set) Token: 0x0601481A RID: 83994 RVA: 0x007F0954 File Offset: 0x007EEB54
		public string CategoryName
		{
			get
			{
				return this.m_CategoryName;
			}
			set
			{
				this.m_CategoryName = value;
			}
		}

		// Token: 0x17006251 RID: 25169
		// (get) Token: 0x0601481B RID: 83995 RVA: 0x007F095D File Offset: 0x007EEB5D
		public PerformanceCounterCategoryType CategoryType
		{
			get
			{
				this.InitializeInstancesAndCounters();
				if (this.m_InstanceNames.Count > 0)
				{
					return PerformanceCounterCategoryType.MultiInstance;
				}
				return PerformanceCounterCategoryType.SingleInstance;
			}
		}

		// Token: 0x17006252 RID: 25170
		// (get) Token: 0x0601481C RID: 83996 RVA: 0x007F0976 File Offset: 0x007EEB76
		public string MachineName
		{
			get
			{
				return this.m_MachineName;
			}
		}

		// Token: 0x0601481D RID: 83997 RVA: 0x007F097E File Offset: 0x007EEB7E
		public SPPerformanceCounterCategory()
			: this(null)
		{
		}

		// Token: 0x0601481E RID: 83998 RVA: 0x007F0987 File Offset: 0x007EEB87
		public SPPerformanceCounterCategory(string categoryName)
			: this(categoryName, null)
		{
		}

		// Token: 0x0601481F RID: 83999 RVA: 0x007F0991 File Offset: 0x007EEB91
		public SPPerformanceCounterCategory(string categoryName, string machineName)
		{
			this.m_CategoryName = categoryName;
			this.m_MachineName = machineName;
		}

		// Token: 0x06014820 RID: 84000 RVA: 0x007F09A7 File Offset: 0x007EEBA7
		public static IList<SPPerformanceCounterCategory> GetCategories()
		{
			return SPPerformanceCounterCategory.GetCategories(null);
		}

		// Token: 0x06014821 RID: 84001 RVA: 0x007F09B0 File Offset: 0x007EEBB0
		public unsafe static IList<SPPerformanceCounterCategory> GetCategories(string machineName)
		{
			List<SPPerformanceCounterCategory> list = new List<SPPerformanceCounterCategory>();
			int num = 0;
			char[] array = null;
			SPPdh.PDH_STATUS pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjects(null, machineName, null, ref num, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, true);
			if (pdh_STATUS == (SPPdh.PDH_STATUS)2147485650U)
			{
				array = new char[num];
				fixed (char* ptr = array)
				{
					pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjects(null, machineName, ptr, ref num, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, true);
				}
			}
			SPPdh.CheckReturnValue(pdh_STATUS);
			IList<string> list2 = SPPerformanceCounterCategory.SplitNullDelimitedCharArray(array, num);
			foreach (string text in list2)
			{
				string text2 = (PdhLocalizationNameHelper.IsSystemUseEnglishName() ? text : PdhLocalizationNameHelper.LocalizationNameToEnglishName(text));
				list.Add(new SPPerformanceCounterCategory(text2, machineName));
			}
			return list;
		}

		// Token: 0x06014822 RID: 84002 RVA: 0x007F0A88 File Offset: 0x007EEC88
		public IList<string> GetInstanceNames()
		{
			this.InitializeInstancesAndCounters();
			return this.m_InstanceNames;
		}

		// Token: 0x06014823 RID: 84003 RVA: 0x007F0A96 File Offset: 0x007EEC96
		public IList<string> GetCounterNames()
		{
			this.InitializeInstancesAndCounters();
			return this.m_CounterNames;
		}

		// Token: 0x06014824 RID: 84004 RVA: 0x007F0AC0 File Offset: 0x007EECC0
		public bool CounterExists(string counterName)
		{
			this.InitializeInstancesAndCounters();
			return this.m_CounterNames.Exists((string element) => 0 == string.Compare(counterName, element, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x06014825 RID: 84005 RVA: 0x007F0B14 File Offset: 0x007EED14
		public bool InstanceExists(string instanceName)
		{
			this.InitializeInstancesAndCounters();
			return this.m_InstanceNames.Exists((string element) => 0 == string.Compare(instanceName, element, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x06014826 RID: 84006 RVA: 0x007F0B4C File Offset: 0x007EED4C
		private unsafe void InitializeInstancesAndCounters()
		{
			if (this.m_InstanceNames != null && this.m_CounterNames != null)
			{
				return;
			}
			int num = 0;
			char[] array = null;
			int num2 = 0;
			char[] array2 = null;
			SPPdh.PDH_STATUS pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjectItems(null, this.m_MachineName, this.m_CategoryName, null, ref num, null, ref num2, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, 0);
			if (pdh_STATUS == (SPPdh.PDH_STATUS)2147485650U)
			{
				array = new char[num];
				array2 = new char[num2];
				fixed (char* ptr = array)
				{
					fixed (char* ptr2 = array2)
					{
						pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjectItems(null, this.m_MachineName, this.m_CategoryName, ptr, ref num, ptr2, ref num2, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, 0);
					}
				}
			}
			SPPdh.CheckReturnValue(pdh_STATUS);
			this.m_CounterNames = SPPerformanceCounterCategory.SplitNullDelimitedCharArray(array, num);
			if (num2 == 0 || num2 == 2)
			{
				this.m_InstanceNames = new List<string>();
				return;
			}
			this.m_InstanceNames = SPPerformanceCounterCategory.AppendSuffix(SPPerformanceCounterCategory.SplitNullDelimitedCharArray(array2, num2));
		}

		// Token: 0x06014827 RID: 84007 RVA: 0x007F0C48 File Offset: 0x007EEE48
		internal static List<string> AppendSuffix(List<string> instanceNames)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in instanceNames)
			{
				stringBuilder.Append(text);
				if (dictionary.ContainsKey(text))
				{
					int num = dictionary[text];
					stringBuilder.Append("#");
					stringBuilder.Append(num);
					dictionary[text] = num + 1;
				}
				else
				{
					dictionary[text] = 1;
				}
				list.Add(stringBuilder.ToString());
				stringBuilder.Remove(0, stringBuilder.Length);
			}
			return list;
		}

		// Token: 0x06014828 RID: 84008 RVA: 0x007F0D04 File Offset: 0x007EEF04
		private static List<string> SplitNullDelimitedCharArray(char[] buf, int bufLen)
		{
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < bufLen; i++)
			{
				if (buf[i] == '\0')
				{
					if (stringBuilder.Length != 0)
					{
						list.Add(stringBuilder.ToString());
						stringBuilder = new StringBuilder();
					}
				}
				else
				{
					stringBuilder.Append(buf[i]);
				}
			}
			return list;
		}

		// Token: 0x0400D65D RID: 54877
		private string m_CategoryName;

		// Token: 0x0400D65E RID: 54878
		private string m_MachineName;

		// Token: 0x0400D65F RID: 54879
		private List<string> m_CounterNames;

		// Token: 0x0400D660 RID: 54880
		private List<string> m_InstanceNames;
	}
}
