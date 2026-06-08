using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Performance;

internal static class PdhLocalizationNameHelper
{
	private static string[] preDefinedStrings = new string[13]
	{
		"Processor", "% Processor Time", "Memory", "Available Mbytes", "ASP.NET", "Requests Queued", "Request Wait Time", "Process", "Private Bytes", "SharePoint Foundation",
		"Global Heap Size", "Native Heap Count", "Process ID"
	};

	private static ConcurrentDictionary<string, int> englishEnglishNameCache = new ConcurrentDictionary<string, int>();

	private static ConcurrentDictionary<string, int> localizationNameCache = new ConcurrentDictionary<string, int>();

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
			ULS.SendTraceTag(2122586u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "IO Error when opening performance registry key. Error is {0}", ex.GetType());
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(2122587u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No registry rights when opening performance registry key. Error is {0}", ex2.GetType());
		}
		catch (SecurityException ex3)
		{
			ULS.SendTraceTag(2122588u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No permission when opening performance registry key. Error is {0}", ex3.GetType());
		}
		return dictionary;
	}

	private static IDictionary<string, int> LookupIndexFromEnglishNames(string[] names)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string text in names)
		{
			dictionary[text.ToUpperInvariant()] = -1;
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
							dictionary[key] = result;
						}
					}
				}
			}
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(2122589u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "IO Error when opening performance registry key. Error is {0}", ex.GetType());
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(2122590u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No registry rights when opening performance registry key. Error is {0}", ex2.GetType());
		}
		catch (SecurityException ex3)
		{
			ULS.SendTraceTag(2122591u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No permission when opening performance registry key. Error is {0}", ex3.GetType());
		}
		return dictionary;
	}

	private static void InitializePredefinedCache()
	{
		IDictionary<string, int> dictionary = LookupIndexFromEnglishNames(preDefinedStrings);
		foreach (KeyValuePair<string, int> item in dictionary)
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
		if (englishEnglishNameCache.Keys.Count == 0)
		{
			InitializePredefinedCache();
		}
		int num = -1;
		if (englishEnglishNameCache.ContainsKey(text2))
		{
			num = englishEnglishNameCache[text2];
		}
		else
		{
			IDictionary<string, int> dictionary = LookupIndexFromEnglishNames(new string[1] { text2 });
			num = dictionary[text2];
		}
		if (num > 0)
		{
			text = GetLocalizationNameFromIndex(num);
			if (!string.IsNullOrEmpty(text))
			{
				englishEnglishNameCache[text] = num;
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
		Pdh.PDH_STATUS status = Pdh.UnsafeNativeMethods.PdhLookupPerfIndexByName(null, name, ref perfIndx);
		Pdh.CheckReturnValue(status);
		return perfIndx;
	}

	public unsafe static string GetLocalizationNameFromIndex(int index)
	{
		foreach (string key in localizationNameCache.Keys)
		{
			if (localizationNameCache[key] == index)
			{
				return key;
			}
		}
		char[] array = null;
		string result = null;
		int pcchNameBufferSize = 0;
		Pdh.PDH_STATUS pDH_STATUS = Pdh.UnsafeNativeMethods.PdhLookupPerfNameByIndex(null, index, null, ref pcchNameBufferSize);
		if (pDH_STATUS == Pdh.PDH_STATUS.PDH_MORE_DATA)
		{
			array = new char[pcchNameBufferSize];
			fixed (char* szNameBuffer = array)
			{
				pDH_STATUS = Pdh.UnsafeNativeMethods.PdhLookupPerfNameByIndex(null, index, szNameBuffer, ref pcchNameBufferSize);
			}
			Pdh.CheckReturnValue(pDH_STATUS);
			if (array != null && array.Length > 0)
			{
				result = new string(array, 0, array.Length - 1);
			}
		}
		return result;
	}
}
