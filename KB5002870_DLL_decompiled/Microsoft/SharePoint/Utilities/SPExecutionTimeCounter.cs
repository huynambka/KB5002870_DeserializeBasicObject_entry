using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExecutionTimeCounter : ISPRTScopedPerformanceMonitor, ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
{
	private uint m_MaxValue;

	private Stopwatch m_Stopwatch = new Stopwatch();

	private DateTime m_StartTime;

	internal static double s_TicksPerMillisecond = (double)Stopwatch.Frequency / 1000.0;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPExecutionTimeCounterName");

	public string Name => s_Name;

	public object Value => (double)m_Stopwatch.ElapsedTicks / s_TicksPerMillisecond;

	public TimeSpan ElapsedTime => m_Stopwatch.Elapsed;

	public DateTime StartTime => m_StartTime.ToLocalTime();

	public DateTime EndTime => m_StartTime + ElapsedTime;

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPExecutionTimeCounterDescription");

	public bool ValueIsExcessive => m_Stopwatch.ElapsedMilliseconds > m_MaxValue;

	bool ISPRTScopedPerformanceMonitor.ValueIsEgregious => m_Stopwatch.ElapsedMilliseconds > Math.Max(250u, m_MaxValue * 5);

	public uint MaximumValue
	{
		get
		{
			return m_MaxValue;
		}
		set
		{
			m_MaxValue = value;
		}
	}

	public string Namespace => "ExecutionTime";

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(Namespace, Value));
			return list;
		}
	}

	public SPExecutionTimeCounter()
		: this(50u)
	{
	}

	public SPExecutionTimeCounter(uint maxValue)
	{
		m_MaxValue = maxValue;
		m_StartTime = DateTime.UtcNow;
		m_Stopwatch.Start();
	}

	public void Dispose()
	{
		m_Stopwatch.Stop();
	}

	public string RenderValueForLog()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:0.00} ms", new object[1] { Value });
	}

	public string RenderValueForWeb()
	{
		return SPEncode.ScriptEncode(SPEncode.HtmlEncode(RenderValueForLog()));
	}
}
