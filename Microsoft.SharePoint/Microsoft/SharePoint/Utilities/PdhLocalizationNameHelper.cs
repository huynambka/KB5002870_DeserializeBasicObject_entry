using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002096 RID: 8342
	internal static class PdhLocalizationNameHelper
	{
		// Token: 0x060147F9 RID: 83961 RVA: 0x007EFDD0 File Offset: 0x007EDFD0
		private static IDictionary<int, string> LookupEnglishNamesFromIndices(int[] indices)
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			foreach (int num in indices)
			{
				dictionary.Add(num, null);
			}
			try
			{
				string[] array = null;
				using (RegistryKey performanceData = Registry.PerformanceData)
				{
					array = performanceData.GetValue("Counter 009") as string[];
				}
				if (array != null)
				{
					for (int j = 0; j < array.Length - 1; j += 2)
					{
						int num2;
						if (int.TryParse(array[j], out num2) && dictionary.ContainsKey(num2))
						{
							dictionary[num2] = array[j + 1];
						}
					}
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1714583672U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "IO Error when opening performance registry key. Error is {0} ", new object[] { ex.Message });
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(1714583673U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No registry rights when opening performance registry key. Error is {1} ", new object[] { ex2.Message });
			}
			catch (SecurityException ex3)
			{
				ULS.SendTraceTag(1714583674U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No permission when opening performance registry key. Error is {1} ", new object[] { ex3.Message });
			}
			return dictionary;
		}

		// Token: 0x060147FA RID: 83962 RVA: 0x007EFF30 File Offset: 0x007EE130
		private static IDictionary<string, List<int>> LookupIndexFromEnglishNames(string[] names)
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			foreach (string text in names)
			{
				dictionary[text.ToUpperInvariant()] = new List<int>();
			}
			try
			{
				string[] array = null;
				using (RegistryKey performanceData = Registry.PerformanceData)
				{
					array = performanceData.GetValue("Counter 009") as string[];
				}
				if (array != null)
				{
					for (int j = 0; j < array.Length - 1; j += 2)
					{
						int num;
						if (int.TryParse(array[j], out num))
						{
							string text2 = array[j + 1].ToUpperInvariant();
							if (dictionary.ContainsKey(text2))
							{
								dictionary[text2].Add(num);
							}
							else
							{
								dictionary[text2] = new List<int> { num };
							}
						}
					}
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1714583856U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "IO Error when opening performance registry key. Error is {0} ", new object[] { ex.Message });
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(1714583857U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No registry rights when opening performance registry key. Error is {1} ", new object[] { ex2.Message });
			}
			catch (SecurityException ex3)
			{
				ULS.SendTraceTag(1714583858U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No permission when opening performance registry key. Error is {1} ", new object[] { ex3.Message });
			}
			return dictionary;
		}

		// Token: 0x060147FB RID: 83963 RVA: 0x007F00C4 File Offset: 0x007EE2C4
		private static void InitializePredefinedCache()
		{
			IDictionary<string, List<int>> dictionary = PdhLocalizationNameHelper.LookupIndexFromEnglishNames(PdhLocalizationNameHelper.preDefinedStrings);
			foreach (KeyValuePair<string, List<int>> keyValuePair in dictionary)
			{
				PdhLocalizationNameHelper.englishEnglishNameCache[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x060147FC RID: 83964 RVA: 0x007F0128 File Offset: 0x007EE328
		public static int GetCurrentLangId()
		{
			if (PdhLocalizationNameHelper.s_CurrentLangId == -1)
			{
				PdhLocalizationNameHelper.s_CurrentLangId = CultureInfo.InstalledUICulture.Parent.LCID;
			}
			return PdhLocalizationNameHelper.s_CurrentLangId;
		}

		// Token: 0x060147FD RID: 83965 RVA: 0x007F014B File Offset: 0x007EE34B
		public static bool IsSystemUseEnglishName()
		{
			return 9 == PdhLocalizationNameHelper.GetCurrentLangId();
		}

		// Token: 0x060147FE RID: 83966 RVA: 0x007F0158 File Offset: 0x007EE358
		public static bool CheckIfNameExists(string name, out bool nameIsEnglish)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			bool flag = false;
			if (PdhLocalizationNameHelper.IsSystemUseEnglishName())
			{
				nameIsEnglish = true;
				try
				{
					PdhLocalizationNameHelper.GetIndexFromLocalizationName(name);
					return true;
				}
				catch (Win32Exception)
				{
					return flag;
				}
			}
			try
			{
				PdhLocalizationNameHelper.GetIndexFromLocalizationName(name);
				flag = true;
				nameIsEnglish = false;
			}
			catch (Win32Exception)
			{
				try
				{
					flag = null != PdhLocalizationNameHelper.EnglishNameToLocalizationName(name);
					nameIsEnglish = flag;
				}
				catch (Win32Exception)
				{
					nameIsEnglish = false;
				}
			}
			return flag;
		}

		// Token: 0x060147FF RID: 83967 RVA: 0x007F01E0 File Offset: 0x007EE3E0
		public static string EnglishNameToLocalizationName(string name)
		{
			string text = null;
			string text2 = name.ToUpperInvariant();
			if (PdhLocalizationNameHelper.englishEnglishNameCache.Keys.Length == 0)
			{
				PdhLocalizationNameHelper.InitializePredefinedCache();
			}
			List<int> list;
			if (PdhLocalizationNameHelper.englishEnglishNameCache.ContainsKey(text2))
			{
				list = PdhLocalizationNameHelper.englishEnglishNameCache[text2];
			}
			else
			{
				IDictionary<string, List<int>> dictionary = PdhLocalizationNameHelper.LookupIndexFromEnglishNames(new string[] { text2 });
				list = dictionary[text2];
			}
			if (list != null)
			{
				foreach (int num in list)
				{
					text = PdhLocalizationNameHelper.GetLocalizationNameFromIndex(num);
					if (!string.IsNullOrEmpty(text))
					{
						PdhLocalizationNameHelper.englishEnglishNameCache[text] = list;
						break;
					}
				}
			}
			return text;
		}

		// Token: 0x06014800 RID: 83968 RVA: 0x007F02A4 File Offset: 0x007EE4A4
		public static string LocalizationNameToEnglishName(string name)
		{
			int num = -1;
			string text = null;
			try
			{
				num = PdhLocalizationNameHelper.GetIndexFromLocalizationName(name);
			}
			catch (Win32Exception)
			{
			}
			if (num > 0)
			{
				IDictionary<int, string> dictionary = PdhLocalizationNameHelper.LookupEnglishNamesFromIndices(new int[] { num });
				text = dictionary[num];
			}
			return text;
		}

		// Token: 0x06014801 RID: 83969 RVA: 0x007F02F0 File Offset: 0x007EE4F0
		public static int GetIndexFromLocalizationName(string name)
		{
			int num = -1;
			string text = name.ToUpperInvariant();
			if (PdhLocalizationNameHelper.localizationNameCache.ContainsKey(text))
			{
				return PdhLocalizationNameHelper.localizationNameCache[text];
			}
			SPPdh.PDH_STATUS pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhLookupPerfIndexByName(null, name, ref num);
			SPPdh.CheckReturnValue(pdh_STATUS);
			return num;
		}

		// Token: 0x06014802 RID: 83970 RVA: 0x007F0330 File Offset: 0x007EE530
		public unsafe static string GetLocalizationNameFromIndex(int index)
		{
			foreach (string text in PdhLocalizationNameHelper.localizationNameCache.Keys)
			{
				if (PdhLocalizationNameHelper.localizationNameCache[text] == index)
				{
					return text;
				}
			}
			string text2 = null;
			int num = 0;
			SPPdh.PDH_STATUS pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhLookupPerfNameByIndex(null, index, null, ref num);
			if (pdh_STATUS == (SPPdh.PDH_STATUS)2147485650U)
			{
				char[] array = new char[num];
				fixed (char* ptr = array)
				{
					pdh_STATUS = SPPdh.UnsafeNativeMethods.PdhLookupPerfNameByIndex(null, index, ptr, ref num);
				}
				SPPdh.CheckReturnValue(pdh_STATUS);
				if (array != null && array.Length > 0)
				{
					text2 = new string(array, 0, array.Length - 1);
				}
			}
			return text2;
		}

		// Token: 0x0400D651 RID: 54865
		private static string[] preDefinedStrings = new string[]
		{
			"Processor", "% Processor Time", "Memory", "Available Mbytes", "ASP.NET", "Requests Queued", "Request Wait Time", "Process", "Private Bytes", "SharePoint Foundation",
			"Global Heap Size", "Native Heap Count", "Process ID"
		};

		// Token: 0x0400D652 RID: 54866
		private static SPVolatileCache<string, List<int>> englishEnglishNameCache = new SPVolatileCache<string, List<int>>();

		// Token: 0x0400D653 RID: 54867
		private static SPVolatileCache<string, int> localizationNameCache = new SPVolatileCache<string, int>();

		// Token: 0x0400D654 RID: 54868
		private static int s_CurrentLangId = -1;
	}
}
