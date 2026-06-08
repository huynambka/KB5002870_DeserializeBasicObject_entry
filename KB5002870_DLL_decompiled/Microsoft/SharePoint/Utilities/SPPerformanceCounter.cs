using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPPerformanceCounter : IDisposable
{
	public const int MAX_COUNTER_NAME = 1024;

	public const int MAX_CATEGORY_NAME = 1024;

	public const int MAX_INSTANCE_NAME = 1024;

	public const int MAX_COUNTER_PATH = 2048;

	private SPPdh.PDH_COUNTER_PATH_ELEMENTS m_Elements = new SPPdh.PDH_COUNTER_PATH_ELEMENTS();

	private SPPdh.SPPerformanceCounterQuerySafeHandle m_Query;

	private List<SPPdh.SPPerformanceCounterSafeHandle> m_Counters = new List<SPPdh.SPPerformanceCounterSafeHandle>();

	private bool m_FinalizeSuppressed;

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

	public string FullPath => string.Format(CultureInfo.InvariantCulture, "\\{0}\\{1}\\{2}\\{3}", MachineName, CategoryName, InstanceName, CounterName);

	public SPPerformanceCounter()
		: this(null, null)
	{
	}

	public SPPerformanceCounter(string categoryName, string counterName)
		: this(categoryName, counterName, null)
	{
	}

	public SPPerformanceCounter(string categoryName, string counterName, string instanceName)
		: this(categoryName, counterName, instanceName, null)
	{
	}

	public SPPerformanceCounter(string categoryName, string counterName, string instanceName, string machineName)
	{
		CategoryName = categoryName;
		CounterName = counterName;
		InstanceName = instanceName;
		MachineName = machineName;
	}

	internal float NextValue(int retry, int retryInterval)
	{
		Initialize();
		SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query));
		int lpdwType;
		SPPdh.PDH_FMT_COUNTERVALUE pValue;
		SPPdh.PDH_STATUS pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwType, out pValue);
		while (pDH_STATUS != SPPdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA && 0 < retry--)
		{
			Thread.Sleep(retryInterval);
			SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query));
			pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwType, out pValue);
		}
		SPPdh.CheckReturnValue(pDH_STATUS);
		return (float)pValue.Value.doubleValue;
	}

	public float NextValue()
	{
		return NextValue(0, 0);
	}

	public SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] NextValues(int retry, int retryInterval)
	{
		Initialize();
		SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] counterItems;
		SPPdh.PDH_STATUS valueArray = getValueArray(out counterItems);
		while (valueArray != SPPdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA && 0 < retry--)
		{
			Thread.Sleep(retryInterval);
			valueArray = getValueArray(out counterItems);
		}
		SPPdh.CheckReturnValue(valueArray);
		List<string> list = new List<string>(counterItems.Length);
		SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] array = counterItems;
		for (int i = 0; i < array.Length; i++)
		{
			SPPdh.PDH_FMT_COUNTERVALUE_ITEM pDH_FMT_COUNTERVALUE_ITEM = array[i];
			list.Add(pDH_FMT_COUNTERVALUE_ITEM.szName);
		}
		list = SPPerformanceCounterCategory.AppendSuffix(list);
		for (int j = 0; j < list.Count; j++)
		{
			counterItems[j].szName = list[j];
		}
		return counterItems;
	}

	private SPPdh.PDH_STATUS getValueArray(out SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] counterItems)
	{
		SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query));
		int lpdwBufferSize = 0;
		int lpdwBufferCount = 0;
		counterItems = new SPPdh.PDH_FMT_COUNTERVALUE_ITEM[0];
		SPPdh.PDH_STATUS pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterArray(m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwBufferSize, out lpdwBufferCount, IntPtr.Zero);
		if (pDH_STATUS == SPPdh.PDH_STATUS.PDH_MORE_DATA)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(lpdwBufferSize);
			try
			{
				pDH_STATUS = SPPdh.UnsafeNativeMethods.PdhGetFormattedCounterArray(m_Counters[0], SPPdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOSCALE | SPPdh.PDH_FMT_TYPE.PDH_FMT_NOCAP100, out lpdwBufferSize, out lpdwBufferCount, intPtr);
				if (pDH_STATUS == SPPdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA)
				{
					counterItems = new SPPdh.PDH_FMT_COUNTERVALUE_ITEM[lpdwBufferCount];
					for (int i = 0; i < lpdwBufferCount; i++)
					{
						IntPtr ptr = new IntPtr(intPtr.ToInt64() + i * Marshal.SizeOf(typeof(SPPdh.PDH_FMT_COUNTERVALUE_ITEM)));
						ref SPPdh.PDH_FMT_COUNTERVALUE_ITEM reference = ref counterItems[i];
						reference = (SPPdh.PDH_FMT_COUNTERVALUE_ITEM)Marshal.PtrToStructure(ptr, typeof(SPPdh.PDH_FMT_COUNTERVALUE_ITEM));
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
		if (m_Counters != null)
		{
			foreach (SPPdh.SPPerformanceCounterSafeHandle counter in m_Counters)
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
		GC.SuppressFinalize(this);
		m_FinalizeSuppressed = true;
	}

	public void Close()
	{
		Dispose();
	}

	~SPPerformanceCounter()
	{
		Close();
		ULS.SendTraceTag(942963049u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An SPPerformanceCounter was not properly disposed.  This could cause excessive memory use.");
	}

	private void Initialize()
	{
		if (m_Query == null)
		{
			SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhOpenQuery(null, 0, out m_Query));
			int pcchBufferSize = 2048;
			StringBuilder stringBuilder = new StringBuilder(pcchBufferSize);
			SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhMakeCounterPath(m_Elements, stringBuilder, ref pcchBufferSize, 0));
			SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhAddEnglishCounter(m_Query, stringBuilder.ToString(), 0, out var phCounter));
			m_Counters.Add(phCounter);
			SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCollectQueryData(m_Query), throwOnError: false);
			if (m_FinalizeSuppressed)
			{
				GC.ReRegisterForFinalize(this);
			}
		}
	}
}
