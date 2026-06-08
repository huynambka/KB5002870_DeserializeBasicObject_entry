using System;
using System.Diagnostics;
using System.Web;
using Microsoft.Office.ServiceInfrastructure;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class PageStats
{
	public static string Machine;

	public const string ShowPageStatsQueryParam = "showpagestats";

	public const string ShowPageStatsXHRHeader = "X-ShowPageStats";

	public const string ShowPageStatsResponseHeader = "X-PageStats";

	private static bool _isEnabledByCookie;

	private static readonly object _pageStatsLock;

	static PageStats()
	{
		Machine = "";
		_isEnabledByCookie = false;
		_pageStatsLock = new object();
		if (!Stopwatch.IsHighResolution)
		{
			Log.TraceTag(3515716u, (LogCategory)768, Log.Level.Info, "Stopwatch does not use high resolution timer, which might harm performance profiling.");
		}
	}

	public static PageStatsFlag GetPageStatsFlags(HttpRequest httpRequest)
	{
		return GetPageStatsFlags(new HttpRequestWrapper(httpRequest));
	}

	public static PageStatsFlag GetPageStatsFlags(HttpRequestBase httpRequest)
	{
		PageStatsFlag flags = PageStatsFlag.None;
		if (PlatformSettings.Instance.PageStatsDisabled.CurrentValue)
		{
			return flags;
		}
		bool flag = false;
		if (_isEnabledByCookie)
		{
			flag = true;
		}
		else
		{
			string text = httpRequest.QueryString["showpagestats"] ?? "";
			if (string.IsNullOrEmpty(text))
			{
				text = httpRequest.Headers["X-ShowPageStats"] ?? "";
			}
			if (text.Equals("1"))
			{
				Log.TraceTag(3225797u, (LogCategory)768, Log.Level.Info, "PageStats is turn on by user");
				flag = true;
			}
			else
			{
				flag = false;
			}
		}
		if (flag)
		{
			SetFlag(ref flags, PageStatsFlag.ShowOnClient);
			SetFlag(ref flags, PageStatsFlag.CollectOnClient);
			SetFlag(ref flags, PageStatsFlag.CollectOnServer);
			SetFlag(ref flags, PageStatsFlag.CollectFromHost);
		}
		if (!flag)
		{
			if (Config.GetValue("AlwaysCollectPageStatsOnServer", defaultValue: true))
			{
				SetFlag(ref flags, PageStatsFlag.CollectOnServer);
			}
			if (Config.GetValue("AlwaysCollectPageStatsFromHost", defaultValue: true))
			{
				SetFlag(ref flags, PageStatsFlag.CollectFromHost);
			}
		}
		if (Config.GetValue("WritePageStatsToULS", defaultValue: true))
		{
			SetFlag(ref flags, PageStatsFlag.WriteToUls);
		}
		if (CheckFlag(flags, PageStatsFlag.CollectOnServer))
		{
			Machine = ServiceInstanceFinder.MachineId;
		}
		return flags;
	}

	[Conditional("DEBUG")]
	private static void CheckCookie(HttpRequestBase httpRequest)
	{
		_isEnabledByCookie = false;
		string name = "showpagestats";
		if (httpRequest.Cookies != null && httpRequest.Cookies[name] != null)
		{
			_isEnabledByCookie = httpRequest.Cookies[name].Value.Equals("1");
		}
	}

	public static void AddHostPageStatsTrace(string hostPageStatsTrace, BaseDocument baseDoc)
	{
		if (IsOnForServer(baseDoc) && !string.IsNullOrEmpty(hostPageStatsTrace))
		{
			if (baseDoc.Measurements == null)
			{
				baseDoc.Measurements = new BaseDocumentMeasurements(baseDoc.PageStatsFlags);
			}
			baseDoc.Measurements.AddHostMeasurement(new Measurement(hostPageStatsTrace));
		}
	}

	internal static void AddHostPageStatsTrace(string hostPageStatsTrace, Measurement measurement)
	{
		lock (_pageStatsLock)
		{
			if (measurement != null)
			{
				Measurement child = new Measurement(hostPageStatsTrace);
				measurement.AddChild(child);
			}
		}
	}

	internal static Measurement BeginMeasurement(string name)
	{
		return new Measurement(name, DateTime.UtcNow);
	}

	internal static void EndMeasurement(Measurement measurement)
	{
		lock (_pageStatsLock)
		{
			measurement.End();
		}
	}

	public static void BeginMeasurement(string name, BaseDocument baseDoc)
	{
		BeginMeasurement(name, baseDoc, DateTime.UtcNow);
	}

	public static void BeginMeasurement(string name, BaseDocument baseDoc, DateTime beginTime)
	{
		if (IsOnForServer(baseDoc))
		{
			if (baseDoc.Measurements == null)
			{
				baseDoc.Measurements = new BaseDocumentMeasurements(baseDoc.PageStatsFlags);
			}
			if (beginTime == DateTime.MinValue)
			{
				beginTime = DateTime.UtcNow;
			}
			baseDoc.Measurements.BeginMeasure(new Measurement(name, beginTime));
		}
	}

	public static void EndMeasurement(string name, BaseDocument baseDoc)
	{
		if (IsOnForServer(baseDoc))
		{
			if (baseDoc.Measurements == null)
			{
				Log.TraceTag(3465564u, (LogCategory)768, Log.Level.Info, "When trying to end measurment, BaseDocument.TheMeasurement should not be null");
			}
			else
			{
				baseDoc.Measurements.EndMeasure(name);
			}
		}
	}

	public static void AddAttribute(string opName, string attrName, string attrValue, BaseDocument baseDoc)
	{
		if (IsOnForServer(baseDoc) && baseDoc.Measurements != null)
		{
			baseDoc.Measurements.AddAttribute(opName, attrName, attrValue);
		}
	}

	public static string GeneratePerfTraceIfNecessary(BaseDocument baseDoc)
	{
		if (baseDoc == null)
		{
			return string.Empty;
		}
		if (baseDoc.Measurements == null)
		{
			return string.Empty;
		}
		return baseDoc.Measurements.GeneratePerfTraceIfNecessary();
	}

	public static bool IsOnForServer(BaseDocument baseDoc)
	{
		if (baseDoc != null)
		{
			return IsOnForServer(baseDoc.PageStatsFlags);
		}
		return false;
	}

	public static bool IsOnForServer(PageStatsFlag pageStatsFlags)
	{
		return CheckFlag(pageStatsFlags, PageStatsFlag.CollectOnServer);
	}

	public static bool ShoudGenerateXmlTrace(PageStatsFlag pageStatsFlags)
	{
		if (!CheckFlag(pageStatsFlags, PageStatsFlag.ShowOnClient))
		{
			return CheckFlag(pageStatsFlags, PageStatsFlag.CollectOnClient);
		}
		return true;
	}

	public static bool CheckFlag(PageStatsFlag flags, PageStatsFlag flagToCheck)
	{
		return (flags & flagToCheck) != 0;
	}

	public static void SetFlag(ref PageStatsFlag flags, PageStatsFlag flagToSet)
	{
		flags |= flagToSet;
	}

	public static void ClearFlag(ref PageStatsFlag flags, PageStatsFlag flagToClear)
	{
		flags &= ~flagToClear;
	}

	public static void MoveMeasurements(BaseDocument srcBaseDoc, BaseDocument destBaseDoc)
	{
		if (srcBaseDoc.Measurements != null)
		{
			if (destBaseDoc.Measurements == null)
			{
				destBaseDoc.Measurements = srcBaseDoc.Measurements;
			}
			else
			{
				destBaseDoc.Measurements.AppendMeasurements(srcBaseDoc.Measurements);
			}
			srcBaseDoc.Measurements = null;
		}
	}

	public static void MoveMeasurement(Measurement measurement, BaseDocument destBaseDoc)
	{
		if (measurement != null)
		{
			BaseDocumentMeasurements baseDocumentMeasurements = new BaseDocumentMeasurements(destBaseDoc.PageStatsFlags);
			baseDocumentMeasurements.BeginMeasure(measurement);
			if (destBaseDoc.Measurements == null)
			{
				destBaseDoc.Measurements = baseDocumentMeasurements;
			}
			else
			{
				destBaseDoc.Measurements.AppendMeasurements(baseDocumentMeasurements);
			}
		}
	}

	public static void AddMeasurements(BaseDocumentMeasurements measurements, BaseDocument destBaseDoc)
	{
		if (measurements != null)
		{
			if (destBaseDoc.Measurements == null)
			{
				destBaseDoc.Measurements = measurements;
			}
			else
			{
				destBaseDoc.Measurements.AppendMeasurements(measurements);
			}
		}
	}
}
