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

namespace Microsoft.SharePoint.Utilities;

internal static class PdhLocalizationNameHelper
{
	private static string[] preDefinedStrings = new string[13]
	{
		"Processor", "% Processor Time", "Memory", "Available Mbytes", "ASP.NET", "Requests Queued", "Request Wait Time", "Process", "Private Bytes", "SharePoint Foundation",
		"Global Heap Size", "Native Heap Count", "Process ID"
	};

	private static SPVolatileCache<string, List<int>> englishEnglishNameCache = new SPVolatileCache<string, List<int>>();

	private static SPVolatileCache<string, int> localizationNameCache = new SPVolatileCache<string, int>();

	private static int s_CurrentLangId = -1;

	private static IDictionary<int, string> LookupEnglishNamesFromIndices(int[] indices)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (int key in indices)
		{
			dictionary.Add(key, null);
		}
		try
		{
			string[] array = null;
			using (RegistryKey registryKey = Registry.PerformanceData)
			{
				array = registryKey.GetValue("Counter 009") as string[];
			}
			if (array != null)
			{
				for (int j = 0; j < array.Length - 1; j += 2)
				{
					if (int.TryParse(array[j], out var result) && dictionary.ContainsKey(result))
					{
						dictionary[result] = array[j + 1];
					}
				}
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(1714583672u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "IO Error when opening performance registry key. Error is {0} ", ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(1714583673u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No registry rights when opening performance registry key. Error is {1} ", ex2.Message);
		}
		catch (SecurityException ex3)
		{
			ULS.SendTraceTag(1714583674u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No permission when opening performance registry key. Error is {1} ", ex3.Message);
		}
		return dictionary;
	}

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
			using (RegistryKey registryKey = Registry.PerformanceData)
			{
				array = registryKey.GetValue("Counter 009") as string[];
			}
			if (array != null)
			{
				for (int j = 0; j < array.Length - 1; j += 2)
				{
					if (int.TryParse(array[j], out var result))
					{
						string key = array[j + 1].ToUpperInvariant();
						if (dictionary.ContainsKey(key))
						{
							dictionary[key].Add(result);
							continue;
						}
						dictionary[key] = new List<int> { result };
					}
				}
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(1714583856u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "IO Error when opening performance registry key. Error is {0} ", ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(1714583857u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No registry rights when opening performance registry key. Error is {1} ", ex2.Message);
		}
		catch (SecurityException ex3)
		{
			ULS.SendTraceTag(1714583858u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "No permission when opening performance registry key. Error is {1} ", ex3.Message);
		}
		return dictionary;
	}

	private static void InitializePredefinedCache()
	{
		IDictionary<string, List<int>> dictionary = LookupIndexFromEnglishNames(preDefinedStrings);
		foreach (KeyValuePair<string, List<int>> item in dictionary)
		{
			englishEnglishNameCache[item.Key] = item.Value;
		}
	}

	public static int GetCurrentLangId()
	{
		if (s_CurrentLangId == -1)
		{
			s_CurrentLangId = CultureInfo.InstalledUICulture.Parent.LCID;
		}
		return s_CurrentLangId;
	}

	public static bool IsSystemUseEnglishName()
	{
		return 9 == GetCurrentLangId();
	}

	public static bool CheckIfNameExists(string name, out bool nameIsEnglish)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		bool result = false;
		if (IsSystemUseEnglishName())
		{
			nameIsEnglish = true;
			try
			{
				GetIndexFromLocalizationName(name);
				result = true;
			}
			catch (Win32Exception)
			{
			}
		}
		else
		{
			try
			{
				GetIndexFromLocalizationName(name);
				result = true;
				nameIsEnglish = false;
			}
			catch (Win32Exception)
			{
				try
				{
					result = (nameIsEnglish = null != EnglishNameToLocalizationName(name));
				}
				catch (Win32Exception)
				{
					nameIsEnglish = false;
				}
			}
		}
		return result;
	}

	public static string EnglishNameToLocalizationName(string name)
	{
		string text = null;
		string text2 = name.ToUpperInvariant();
		if (englishEnglishNameCache.Keys.Length == 0)
		{
			InitializePredefinedCache();
		}
		List<int> list = null;
		if (englishEnglishNameCache.ContainsKey(text2))
		{
			list = englishEnglishNameCache[text2];
		}
		else
		{
			IDictionary<string, List<int>> dictionary = LookupIndexFromEnglishNames(new string[1] { text2 });
			list = dictionary[text2];
		}
		if (list != null)
		{
			foreach (int item in list)
			{
				text = GetLocalizationNameFromIndex(item);
				if (!string.IsNullOrEmpty(text))
				{
					englishEnglishNameCache[text] = list;
					break;
				}
			}
		}
		return text;
	}

	public static string LocalizationNameToEnglishName(string name)
	{
		int num = -1;
		string result = null;
		try
		{
			num = GetIndexFromLocalizationName(name);
		}
		catch (Win32Exception)
		{
		}
		if (num > 0)
		{
			IDictionary<int, string> dictionary = LookupEnglishNamesFromIndices(new int[1] { num });
			result = dictionary[num];
		}
		return result;
	}

	public static int GetIndexFromLocalizationName(string name)
	{
		int perfIndx = -1;
		string key = name.ToUpperInvariant();
		if (localizationNameCache.ContainsKey(key))
		{
			return localizationNameCache[key];
		}
		SPPdh.PDH_STATUS status = SPPdh.UnsafeNativeMethods.PdhLookupPerfIndexByName(null, name, ref perfIndx);
		SPPdh.CheckReturnValue(status);
		return perfIndx;
	}

	public unsafe static string GetLocalizationNameFromIndex(int index)
	{
		string[] keys = localizationNameCache.Keys;
		foreach (string text in keys)
		{
			if (localizationNameCache[text] == index)
			{
				return text;
			}
		}
		char[] array = null;
		string result = null;
		int pcchNameBufferSize = 0;
		SPPdh.PDH_STATUS pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhLookupPerfNameByIndex(null, index, null, ref pcchNameBufferSize);
		if (pDH_STATUS == SPPdh.PDH_STATUS.PDH_MORE_DATA)
		{
			array = new char[pcchNameBufferSize];
			fixed (char* szNameBuffer = array)
			{
				pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhLookupPerfNameByIndex(null, index, szNameBuffer, ref pcchNameBufferSize);
			}
			SPPdh.CheckReturnValue(pDH_STATUS);
			if (array != null && array.Length > 0)
			{
				result = new string(array, 0, array.Length - 1);
			}
		}
		return result;
	}
}
