using System;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPPerformanceCounterMonitorInternal
{
	private const long NANOPERMILL = 1000000L;

	private static SPVolatileCache<string, SPPerformanceCounterMonitorInternal> m_CachedMonitors;

	private SPPerformanceCounter m_SystemCounter;

	private static long m_CachedLifeTime;

	private object m_CachedValue;

	private DateTime m_UpdateTime = DateTime.MinValue;

	private string m_Identifier = string.Empty;

	private SPVolatileCache<string, float> m_AllInstancesValueCache = new SPVolatileCache<string, float>("Performance Counter Value cache for all instances");

	internal static long CachedLifeTime
	{
		get
		{
			return m_CachedLifeTime;
		}
		set
		{
			if (value >= 0)
			{
				m_CachedLifeTime = value;
				return;
			}
			throw new ArgumentException();
		}
	}

	internal static int NumberOfCachedMonitors => m_CachedMonitors.Keys.Length;

	internal string Identifier => m_Identifier;

	public string Instance => m_SystemCounter.InstanceName;

	public DateTime UpdateTime => m_UpdateTime;

	public object NextValue
	{
		get
		{
			long num = (DateTime.Now.Ticks - m_UpdateTime.Ticks) * 100 / 1000000;
			if (num > m_CachedLifeTime)
			{
				UpdateValue();
			}
			return m_CachedValue;
		}
	}

	private void UpdateValue()
	{
		SPPerformanceCounter systemCounter = m_SystemCounter;
		if (systemCounter == null)
		{
			return;
		}
		if (Instance == "*")
		{
			m_AllInstancesValueCache.Clear();
			SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] array = systemCounter.NextValues(3, 50);
			ULS.SendTraceTag(1718444598u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Batch Read on counter {0} get {1} instances", systemCounter.FullPath, array.Length);
			SPPdh.PDH_FMT_COUNTERVALUE_ITEM[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				SPPdh.PDH_FMT_COUNTERVALUE_ITEM pDH_FMT_COUNTERVALUE_ITEM = array2[i];
				if (!string.IsNullOrEmpty(pDH_FMT_COUNTERVALUE_ITEM.szName) && pDH_FMT_COUNTERVALUE_ITEM.FmtValue.CStatus == 0)
				{
					m_AllInstancesValueCache[pDH_FMT_COUNTERVALUE_ITEM.szName.ToUpperInvariant()] = (float)pDH_FMT_COUNTERVALUE_ITEM.FmtValue.Value.doubleValue;
				}
			}
		}
		else
		{
			m_CachedValue = systemCounter.NextValue(3, 50);
		}
		m_UpdateTime = DateTime.Now;
	}

	private static string ConvertName(string computer)
	{
		string text = computer;
		if (SPServer.IsLocalAddress(computer))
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
				ULS.SendTraceTag(892744314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fail to resolve the IP address {0} since {1}", text, ex.Message);
			}
		}
		return text;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && m_SystemCounter != null)
		{
			m_SystemCounter.Dispose();
		}
		GC.SuppressFinalize(this);
	}

	~SPPerformanceCounterMonitorInternal()
	{
		Dispose(disposing: false);
	}

	private static string GenerateKey(string computer, string category, string counter, string instance)
	{
		string text = string.Empty;
		computer = ConvertName(computer).ToLowerInvariant();
		category = category.ToLowerInvariant();
		counter = counter.ToLowerInvariant();
		instance = instance.ToLowerInvariant();
		if (!string.IsNullOrEmpty(instance))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", ConvertName(computer).ToLowerInvariant(), category.ToLowerInvariant(), counter.ToLowerInvariant(), "*");
		}
		if (m_CachedMonitors.ContainsKey(text))
		{
			ULS.SendTraceTag(1718444599u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Batch Read counter {0} exists, use the batch read one", text);
		}
		else
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", ConvertName(computer).ToLowerInvariant(), category.ToLowerInvariant(), counter.ToLowerInvariant(), instance.ToLowerInvariant());
		}
		return text;
	}

	internal static void ClearAndDisposeCachedCounters()
	{
		SPPerformanceCounterMonitorInternal[] allValuesAndClear = m_CachedMonitors.GetAllValuesAndClear();
		SPPerformanceCounterMonitorInternal[] array = allValuesAndClear;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.Dispose();
		}
	}

	static SPPerformanceCounterMonitorInternal()
	{
		m_CachedMonitors = new SPVolatileCache<string, SPPerformanceCounterMonitorInternal>("Performance counter cache");
		m_CachedLifeTime = 1000L;
		AppDomain.CurrentDomain.DomainUnload += CurrentDomain_DomainUnload;
		AppDomain.CurrentDomain.ProcessExit += CurrentDomain_ProcessExit;
	}

	private SPPerformanceCounterMonitorInternal(string computer, string category, string counter, string instance)
	{
		if (string.IsNullOrEmpty(instance))
		{
			instance = null;
		}
		m_SystemCounter = new SPPerformanceCounter(category, counter, instance, computer);
	}

	public static SPPerformanceCounterMonitorInternal Create(string computer, string category, string counter, string instance)
	{
		SPPerformanceCounterMonitorInternal retval = null;
		string text = GenerateKey(computer, category, counter, instance);
		if (!m_CachedMonitors.TryGetValue(text, out retval) || retval == null)
		{
			try
			{
				retval = new SPPerformanceCounterMonitorInternal(computer, category, counter, instance);
				retval.UpdateValue();
				retval.m_Identifier = text;
				if (!m_CachedMonitors.FindAndAddValue(text, retval))
				{
					retval.Dispose();
					m_CachedMonitors.TryGetValue(text, out retval);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892744545u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to create system performance counter {0}.  The following exception was thrown: {1}", computer + "\\" + category + "\\" + counter + "\\" + instance, ex.ToString());
				retval?.Dispose();
				throw;
			}
		}
		return retval;
	}

	private static void CurrentDomain_DomainUnload(object sender, EventArgs e)
	{
		try
		{
			ClearAndDisposeCachedCounters();
		}
		catch
		{
		}
	}

	private static void CurrentDomain_ProcessExit(object sender, EventArgs e)
	{
		try
		{
			ClearAndDisposeCachedCounters();
		}
		catch
		{
		}
	}

	public object GetValueForSpecificInstance(string instance)
	{
		long num = (DateTime.Now.Ticks - m_UpdateTime.Ticks) * 100 / 1000000;
		if (num > m_CachedLifeTime)
		{
			UpdateValue();
		}
		if (!m_AllInstancesValueCache.ContainsKey(instance))
		{
			string[] keys = m_AllInstancesValueCache.Keys;
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = keys;
			foreach (string value in array)
			{
				stringBuilder.Append(value);
			}
			ULS.SendTraceTag(1718444600u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Batch Read failed for instance {0}. The existing instances are {1}", instance, stringBuilder.ToString());
			throw new Win32Exception(Convert.ToInt32(SPPdh.PDH_STATUS.PDH_CSTATUS_NO_INSTANCE));
		}
		return m_AllInstancesValueCache[instance];
	}
}
