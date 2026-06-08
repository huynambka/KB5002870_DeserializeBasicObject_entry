using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPWebPartEventTimeCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, IFlexibleMonitor
{
	public class Event
	{
		private string m_Name;

		private double m_ElapsedTime;

		public string Name => m_Name;

		public double ElapsedTime => m_ElapsedTime;

		public Event(string name, double elapsedTime)
		{
			m_Name = name;
			m_ElapsedTime = elapsedTime;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}\t+{1:0.00} ms", new object[2] { Name, ElapsedTime });
		}
	}

	private Stopwatch m_Stopwatch = new Stopwatch();

	private List<Event> m_Events = new List<Event>();

	internal static double s_TicksPerMillisecond = (double)Stopwatch.Frequency / 1000.0;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPWebPartEventOffsetSectionName");

	public string Name => s_Name;

	public object Value => m_Events.Count;

	public string ValueFieldName => "WebPartEventCount";

	public TimeSpan ElapsedTime => m_Stopwatch.Elapsed;

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPWebPartEventTimeCounterDescription");

	public bool ValueIsExcessive => false;

	public SPWebPartEventTimeCounter()
	{
		m_Stopwatch.Start();
	}

	public void Dispose()
	{
		m_Stopwatch.Stop();
	}

	public string RenderValueForLog()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Event @event in m_Events)
		{
			stringBuilder.AppendLine(@event.ToString());
		}
		return stringBuilder.ToString();
	}

	public void RecordEvent(string name)
	{
		m_Events.Add(new Event(name, (double)m_Stopwatch.ElapsedTicks / s_TicksPerMillisecond));
	}

	public void Reset()
	{
		m_Stopwatch.Reset();
		m_Stopwatch.Start();
	}

	public string RenderValueForWeb()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<table>");
		foreach (Event @event in m_Events)
		{
			stringBuilder.Append("<tr><td>");
			stringBuilder.Append(SPEncode.HtmlEncode(@event.Name));
			stringBuilder.Append("</td><td>");
			stringBuilder.Append(SPEncode.HtmlEncode(string.Format(SPGlobal.ServerCulture, "+{0:0.00} ms", new object[1] { @event.ElapsedTime })));
			stringBuilder.Append("</td></tr>");
		}
		stringBuilder.Append("</table>");
		return stringBuilder.ToString();
	}

	public static SPWebPartEventTimeCounter FindWebPartsEventTimeCounter()
	{
		SPWebPartEventTimeCounter sPWebPartEventTimeCounter = null;
		for (SPMonitoredScope sPMonitoredScope = SPMonitoredScope.Current; sPMonitoredScope != null; sPMonitoredScope = sPMonitoredScope.Parent)
		{
			sPWebPartEventTimeCounter = sPMonitoredScope.GetMonitor<SPWebPartEventTimeCounter>();
			if (sPWebPartEventTimeCounter != null)
			{
				break;
			}
		}
		return sPWebPartEventTimeCounter;
	}
}
