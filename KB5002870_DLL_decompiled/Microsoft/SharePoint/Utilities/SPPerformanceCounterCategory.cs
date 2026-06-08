using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPPerformanceCounterCategory
{
	private string m_CategoryName;

	private string m_MachineName;

	private List<string> m_CounterNames;

	private List<string> m_InstanceNames;

	public string CategoryName
	{
		get
		{
			return m_CategoryName;
		}
		set
		{
			m_CategoryName = value;
		}
	}

	public PerformanceCounterCategoryType CategoryType
	{
		get
		{
			InitializeInstancesAndCounters();
			if (m_InstanceNames.Count > 0)
			{
				return PerformanceCounterCategoryType.MultiInstance;
			}
			return PerformanceCounterCategoryType.SingleInstance;
		}
	}

	public string MachineName => m_MachineName;

	public SPPerformanceCounterCategory()
		: this(null)
	{
	}

	public SPPerformanceCounterCategory(string categoryName)
		: this(categoryName, null)
	{
	}

	public SPPerformanceCounterCategory(string categoryName, string machineName)
	{
		m_CategoryName = categoryName;
		m_MachineName = machineName;
	}

	public static IList<SPPerformanceCounterCategory> GetCategories()
	{
		return GetCategories(null);
	}

	public unsafe static IList<SPPerformanceCounterCategory> GetCategories(string machineName)
	{
		List<SPPerformanceCounterCategory> list = new List<SPPerformanceCounterCategory>();
		int pcchBufferLength = 0;
		char[] array = null;
		SPPdh.PDH_STATUS pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjects(null, machineName, null, ref pcchBufferLength, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, bRefresh: true);
		if (pDH_STATUS == SPPdh.PDH_STATUS.PDH_MORE_DATA)
		{
			array = new char[pcchBufferLength];
			fixed (char* buf = array)
			{
				pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjects(null, machineName, buf, ref pcchBufferLength, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, bRefresh: true);
			}
		}
		SPPdh.CheckReturnValue(pDH_STATUS);
		IList<string> list2 = SplitNullDelimitedCharArray(array, pcchBufferLength);
		foreach (string item in list2)
		{
			string categoryName = (PdhLocalizationNameHelper.IsSystemUseEnglishName() ? item : PdhLocalizationNameHelper.LocalizationNameToEnglishName(item));
			list.Add(new SPPerformanceCounterCategory(categoryName, machineName));
		}
		return list;
	}

	public IList<string> GetInstanceNames()
	{
		InitializeInstancesAndCounters();
		return m_InstanceNames;
	}

	public IList<string> GetCounterNames()
	{
		InitializeInstancesAndCounters();
		return m_CounterNames;
	}

	public bool CounterExists(string counterName)
	{
		InitializeInstancesAndCounters();
		return m_CounterNames.Exists((string element) => 0 == string.Compare(counterName, element, StringComparison.OrdinalIgnoreCase));
	}

	public bool InstanceExists(string instanceName)
	{
		InitializeInstancesAndCounters();
		return m_InstanceNames.Exists((string element) => 0 == string.Compare(instanceName, element, StringComparison.OrdinalIgnoreCase));
	}

	private unsafe void InitializeInstancesAndCounters()
	{
		if (m_InstanceNames != null && m_CounterNames != null)
		{
			return;
		}
		int pcchCounterListLength = 0;
		char[] array = null;
		int pcchInstanceListLength = 0;
		char[] array2 = null;
		SPPdh.PDH_STATUS pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjectItems(null, m_MachineName, m_CategoryName, null, ref pcchCounterListLength, null, ref pcchInstanceListLength, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, 0);
		if (pDH_STATUS == SPPdh.PDH_STATUS.PDH_MORE_DATA)
		{
			array = new char[pcchCounterListLength];
			array2 = new char[pcchInstanceListLength];
			fixed (char* mszCounterList = array)
			{
				fixed (char* mszInstanceList = array2)
				{
					pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhEnumObjectItems(null, m_MachineName, m_CategoryName, mszCounterList, ref pcchCounterListLength, mszInstanceList, ref pcchInstanceListLength, SPPdh.PERF_DETAIL_LEVEL.PERF_DETAIL_WIZARD, 0);
				}
			}
		}
		SPPdh.CheckReturnValue(pDH_STATUS);
		m_CounterNames = SplitNullDelimitedCharArray(array, pcchCounterListLength);
		if (pcchInstanceListLength == 0 || pcchInstanceListLength == 2)
		{
			m_InstanceNames = new List<string>();
		}
		else
		{
			m_InstanceNames = AppendSuffix(SplitNullDelimitedCharArray(array2, pcchInstanceListLength));
		}
	}

	internal static List<string> AppendSuffix(List<string> instanceNames)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string instanceName in instanceNames)
		{
			stringBuilder.Append(instanceName);
			if (dictionary.ContainsKey(instanceName))
			{
				int num = dictionary[instanceName];
				stringBuilder.Append("#");
				stringBuilder.Append(num);
				dictionary[instanceName] = num + 1;
			}
			else
			{
				dictionary[instanceName] = 1;
			}
			list.Add(stringBuilder.ToString());
			stringBuilder.Remove(0, stringBuilder.Length);
		}
		return list;
	}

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
}
