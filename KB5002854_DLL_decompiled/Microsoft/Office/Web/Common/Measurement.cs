using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

[Serializable]
public class Measurement
{
	internal bool IsFromHost;

	internal string Name { get; set; }

	internal DateTime BeginTime { get; set; }

	internal long BeginTicks { get; set; }

	internal long EndTicks { get; set; }

	internal string HostPageStatsTrace { get; set; }

	internal bool IsEndedUnexpectedly { get; set; }

	internal List<Measurement> Children { get; private set; }

	internal Measurement Parent { get; set; }

	internal bool ShouldTimeStamp { get; set; }

	internal Dictionary<string, string> Attributes { get; private set; }

	internal Measurement(string name, DateTime begintime)
	{
		Name = name;
		BeginTime = begintime;
		BeginTicks = Stopwatch.GetTimestamp();
		EndTicks = 0L;
		IsFromHost = false;
		Children = new List<Measurement>();
	}

	internal Measurement(string hostPageStatsTrace)
	{
		BeginTime = DateTime.MinValue;
		BeginTicks = 0L;
		EndTicks = 0L;
		IsFromHost = true;
		HostPageStatsTrace = hostPageStatsTrace;
	}

	internal void AddChild(Measurement child)
	{
		Children.Add(child);
		child.Parent = this;
	}

	internal void RemoveChild(Measurement child)
	{
		if (Children.Contains(child))
		{
			Children.Remove(child);
		}
	}

	internal void AddAttribte(string attrName, string attrValue)
	{
		if (Attributes == null)
		{
			Attributes = new Dictionary<string, string>();
		}
		Attributes[attrName] = attrValue;
	}

	internal void End()
	{
		if (!IsFromHost)
		{
			if (EndTicks == 0L)
			{
				EndTicks = Stopwatch.GetTimestamp();
			}
			else
			{
				Log.TraceTag(3465563u, (LogCategory)784, Log.Level.Info, "Operation {0} has been ended.", Name);
				IsEndedUnexpectedly = true;
			}
			ForceEndAllChildren();
		}
	}

	private void EndSelfWithForce()
	{
		if (!IsFromHost && EndTicks <= 0)
		{
			Log.TraceTag(3515715u, (LogCategory)784, Log.Level.Info, "Operation {0} was forced to end.", Name);
			IsEndedUnexpectedly = true;
		}
	}

	internal void ForceEndAllChildren()
	{
		if (Children == null)
		{
			return;
		}
		for (int i = 0; i < Children.Count; i = checked(i + 1))
		{
			if (Children[i] != null)
			{
				Children[i].EndSelfWithForce();
				Children[i].ForceEndAllChildren();
			}
		}
	}

	internal void GeneratePerfTrace(bool forUlsTrace, bool forXmlTrace, out string xmlTrace)
	{
		xmlTrace = string.Empty;
		EndSelfWithForce();
		ForceEndAllChildren();
		if (forUlsTrace)
		{
			GenerateUlsTrace();
		}
		if (forXmlTrace)
		{
			xmlTrace = GenerateXmlTrace(DateTime.MinValue);
		}
	}

	private static string ToFormattedTimeString(DateTime dateTime)
	{
		return dateTime.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
	}

	private void GenerateUlsTrace()
	{
		GenerateUlsTrace(this);
		if (Children != null && Children.Count > 0)
		{
			for (int i = 0; i < Children.Count; i = checked(i + 1))
			{
				GenerateUlsTrace(Children[i]);
			}
		}
	}

	private static void GenerateUlsTrace(Measurement measurement)
	{
		if (measurement != null && !measurement.IsFromHost)
		{
			long elapsedMilliseconds = DateUtil.StopwatchTicksToMilliSeconds((measurement.EndTicks > measurement.BeginTicks) ? checked(measurement.EndTicks - measurement.BeginTicks) : 0);
			PerfLogger.TraceOperation(Log.Level.Info, measurement.Name, !measurement.IsEndedUnexpectedly, null, measurement.BeginTime, elapsedMilliseconds, 0L);
		}
	}

	private string GenerateXmlTrace(DateTime baseTime)
	{
		if (IsFromHost)
		{
			return HostPageStatsTrace;
		}
		DateTime beginTime = BeginTime;
		checked
		{
			long num = ((EndTicks > BeginTicks) ? ((long)Math.Round((double)(EndTicks - BeginTicks) / 10000.0)) : 0);
			DateTime dateTime = baseTime;
			if (baseTime == DateTime.MinValue)
			{
				dateTime = BeginTime;
			}
			long num2 = (long)Math.Round(beginTime.Subtract(dateTime).TotalMilliseconds);
			TextWriter textWriter = null;
			TextWriter textWriter2 = null;
			try
			{
				textWriter = new StringWriter(CultureInfo.InvariantCulture);
				XmlTextWriter xmlTextWriter = new XmlTextWriter(textWriter);
				xmlTextWriter.WriteStartElement("o");
				xmlTextWriter.WriteAttributeString("n", Name);
				xmlTextWriter.WriteAttributeString("t", num2.ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("d", num.ToString(CultureInfo.InvariantCulture));
				if (baseTime == DateTime.MinValue)
				{
					if (!string.IsNullOrEmpty(PageStats.Machine))
					{
						xmlTextWriter.WriteAttributeString("m", PageStats.Machine);
					}
					xmlTextWriter.WriteAttributeString("ts", ToFormattedTimeString(dateTime));
				}
				if (Attributes != null && Attributes.Count > 0)
				{
					foreach (KeyValuePair<string, string> attribute in Attributes)
					{
						xmlTextWriter.WriteAttributeString(attribute.Key, attribute.Value);
					}
				}
				string text = "";
				if (Children != null && Children.Count > 0)
				{
					for (int i = 0; i < Children.Count; i++)
					{
						text += Children[i].GenerateXmlTrace(dateTime);
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					xmlTextWriter.WriteRaw(text);
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.Close();
				textWriter2 = textWriter;
				textWriter = null;
			}
			finally
			{
				textWriter?.Dispose();
			}
			return textWriter2.ToString();
		}
	}
}
