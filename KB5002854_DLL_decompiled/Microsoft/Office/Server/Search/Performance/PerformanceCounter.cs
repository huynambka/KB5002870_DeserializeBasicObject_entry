using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Performance;

internal sealed class PerformanceCounter : IDisposable
{
	public const int MAX_COUNTER_NAME = 1024;

	public const int MAX_CATEGORY_NAME = 1024;

	public const int MAX_INSTANCE_NAME = 1024;

	public const int MAX_COUNTER_PATH = 2048;

	private Pdh.PDH_COUNTER_PATH_ELEMENTS m_Elements = new Pdh.PDH_COUNTER_PATH_ELEMENTS();

	private Pdh.PerformanceCounterQuerySafeHandle m_Query;

	private List<Pdh.PerformanceCounterSafeHandle> m_Counters = new List<Pdh.PerformanceCounterSafeHandle>();

	private bool m_FinalizeSuppressed;

	private bool m_IsInitializationSuccessful;

	private string m_fullPath;

	public string CategoryName
	{
		get
		{
			return m_Elements.szObjectName;
		}
		set
		{
			m_Elements.szObjectName = value;
		}
	}

	public bool IsInitializationSuccessful => m_IsInitializationSuccessful;

	public string CounterName
	{
		get
		{
			return m_Elements.szCounterName;
		}
		set
		{
			m_Elements.szCounterName = value;
		}
	}

	public string InstanceName
	{
		get
		{
			return m_Elements.szInstanceName;
		}
		set
		{
			m_Elements.szInstanceName = value;
		}
	}

	public string MachineName
	{
		get
		{
			if (m_Elements.szMachineName != null)
			{
				return m_Elements.szMachineName;
			}
			return Environment.MachineName;
		}
		set
		{
			m_Elements.szMachineName = value;
		}
	}

	public string FullPath
	{
		get
		{
			if (m_fullPath == null)
			{
				m_fullPath = string.Format(CultureInfo.InvariantCulture, "\\{0}\\{1}\\{2}\\{3}", MachineName, CategoryName, InstanceName, CounterName);
			}
			return m_fullPath;
		}
	}

	public PerformanceCounter()
		: this(null, null)
	{
	}

	public PerformanceCounter(string categoryName, string counterName)
		: this(categoryName, counterName, null)
	{
	}

	public PerformanceCounter(string categoryName, string counterName, string instanceName)
		: this(categoryName, counterName, instanceName, null)
	{
	}

	public PerformanceCounter(string categoryName, string counterName, string instanceName, string machineName)
	{
		CategoryName = categoryName;
		CounterName = counterName;
		InstanceName = instanceName;
		MachineName = machineName;
	}

	internal float NextValue(int retry, int retryInterval)
	{
		return NextValue(retry, retryInterval, initialize: true);
	}

	internal float NextValue(int retry, int retryInterval, bool initialize)
	{
		if (initialize)
		{
			Initialize();
		}
		Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query));
		int lpdwType;
		Pdh.PDH_FMT_COUNTERVALUE pValue;
		Pdh.PDH_STATUS pDH_STATUS = Pdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(m_Counters[0], Pdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwType, out pValue);
		while (pDH_STATUS != Pdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA && 0 < retry--)
		{
			Thread.Sleep(retryInterval);
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query));
			pDH_STATUS = Pdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(m_Counters[0], Pdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwType, out pValue);
		}
		Pdh.CheckReturnValue(pDH_STATUS);
		return (float)pValue.Value.doubleValue;
	}

	public float NextValue()
	{
		return NextValue(0, 0);
	}

	public Pdh.PDH_FMT_COUNTERVALUE_ITEM[] NextValues(int retry, int retryInterval)
	{
		Initialize();
		Pdh.PDH_FMT_COUNTERVALUE_ITEM[] counterItems;
		Pdh.PDH_STATUS valueArray = getValueArray(out counterItems);
		while (valueArray != Pdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA && 0 < retry--)
		{
			Thread.Sleep(retryInterval);
			valueArray = getValueArray(out counterItems);
		}
		Pdh.CheckReturnValue(valueArray);
		List<string> list = new List<string>(counterItems.Length);
		Pdh.PDH_FMT_COUNTERVALUE_ITEM[] array = counterItems;
		for (int i = 0; i < array.Length; i++)
		{
			Pdh.PDH_FMT_COUNTERVALUE_ITEM pDH_FMT_COUNTERVALUE_ITEM = array[i];
			list.Add(pDH_FMT_COUNTERVALUE_ITEM.szName);
		}
		list = PerformanceCounterCategory.AppendSuffix(list);
		for (int j = 0; j < list.Count; j++)
		{
			counterItems[j].szName = list[j];
		}
		return counterItems;
	}

	private Pdh.PDH_STATUS getValueArray(out Pdh.PDH_FMT_COUNTERVALUE_ITEM[] counterItems)
	{
		Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query));
		int lpdwBufferSize = 0;
		int lpdwBufferCount = 0;
		counterItems = new Pdh.PDH_FMT_COUNTERVALUE_ITEM[0];
		Pdh.PDH_STATUS pDH_STATUS = Pdh.UnsafeNativeMethods.PdhGetFormattedCounterArray(m_Counters[0], Pdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwBufferSize, out lpdwBufferCount, IntPtr.Zero);
		if (pDH_STATUS == Pdh.PDH_STATUS.PDH_MORE_DATA)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(lpdwBufferSize);
			try
			{
				pDH_STATUS = Pdh.UnsafeNativeMethods.PdhGetFormattedCounterArray(m_Counters[0], Pdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | Pdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwBufferSize, out lpdwBufferCount, intPtr);
				if (pDH_STATUS == Pdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA)
				{
					counterItems = new Pdh.PDH_FMT_COUNTERVALUE_ITEM[lpdwBufferCount];
					for (int i = 0; i < lpdwBufferCount; i++)
					{
						IntPtr ptr = new IntPtr(intPtr.ToInt64() + i * Marshal.SizeOf(typeof(Pdh.PDH_FMT_COUNTERVALUE_ITEM)));
						ref Pdh.PDH_FMT_COUNTERVALUE_ITEM reference = ref counterItems[i];
						reference = (Pdh.PDH_FMT_COUNTERVALUE_ITEM)Marshal.PtrToStructure(ptr, typeof(Pdh.PDH_FMT_COUNTERVALUE_ITEM));
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		return pDH_STATUS;
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
		m_FinalizeSuppressed = true;
	}

	private void Dispose(bool userRequested)
	{
		if (m_Counters != null)
		{
			foreach (Pdh.PerformanceCounterSafeHandle counter in m_Counters)
			{
				counter.Dispose();
			}
			m_Counters.Clear();
		}
		if (m_Query != null)
		{
			m_Query.Dispose();
			m_Query = null;
		}
	}

	public void Close()
	{
		Dispose();
	}

	~PerformanceCounter()
	{
		ULS.SendTraceTag(2122583u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PerformanceCounter {0} was not properly disposed.  This could cause excessive memory use.", CounterName);
		Close();
	}

	public bool Initialize()
	{
		return Initialize(checkForNoData: false);
	}

	public bool Initialize(bool checkForNoData)
	{
		m_IsInitializationSuccessful = false;
		if (m_Query == null)
		{
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhOpenQuery(null, 0, out m_Query));
			int pcchBufferSize = 2048;
			StringBuilder stringBuilder = new StringBuilder(pcchBufferSize);
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhMakeCounterPath(m_Elements, stringBuilder, ref pcchBufferSize, 0));
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhAddEnglishCounter(m_Query, stringBuilder.ToString(), 0, out var phCounter));
			m_Counters.Add(phCounter);
			Pdh.PDH_STATUS status = Pdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query);
			Pdh.CheckReturnValue(status, throwOnError: false);
			if (checkForNoData && Pdh.NoDataFound(status))
			{
				return false;
			}
			if (m_FinalizeSuppressed)
			{
				GC.ReRegisterForFinalize(this);
			}
		}
		m_IsInitializationSuccessful = true;
		return true;
	}
}
