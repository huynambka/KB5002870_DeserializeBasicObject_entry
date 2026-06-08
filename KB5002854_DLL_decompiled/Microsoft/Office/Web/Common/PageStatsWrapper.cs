using System;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class PageStatsWrapper : IDisposable
{
	protected string _name;

	protected BaseDocument _baseDoc;

	protected Measurement _measurement;

	protected PageStatsFlag _pageStatsFlags;

	private bool IsStatsOn => PageStats.IsOnForServer(_pageStatsFlags);

	public PageStatsWrapper()
	{
		_pageStatsFlags = PageStatsFlag.None;
		_measurement = null;
		_baseDoc = null;
	}

	public PageStatsWrapper(string name, PageStatsFlag pageStatsFlags)
	{
		_pageStatsFlags = pageStatsFlags;
		_baseDoc = null;
		BeginMeasurement(name);
	}

	public PageStatsWrapper(string name, BaseDocument baseDoc)
	{
		_pageStatsFlags = baseDoc.PageStatsFlags;
		_measurement = null;
		BeginMeasurement(name, baseDoc);
	}

	private void BeginMeasurement(string name)
	{
		if (IsStatsOn)
		{
			_name = name;
			_measurement = PageStats.BeginMeasurement(name);
		}
	}

	private void BeginMeasurement(string name, BaseDocument baseDoc)
	{
		if (IsStatsOn)
		{
			_name = name;
			_baseDoc = baseDoc;
			PageStats.BeginMeasurement(name, baseDoc);
		}
	}

	public string EndAndGeneratePerfTraceIfNecessary()
	{
		return EndMeasurement(consumeResults: true);
	}

	public string EndMeasurement()
	{
		return EndMeasurement(consumeResults: false);
	}

	private string EndMeasurement(bool consumeResults)
	{
		if (!IsStatsOn)
		{
			return string.Empty;
		}
		string xmlTrace = string.Empty;
		if (_baseDoc != null)
		{
			PageStats.EndMeasurement(_name, _baseDoc);
			if (consumeResults && _baseDoc.Measurements != null)
			{
				xmlTrace = _baseDoc.Measurements.GeneratePerfTraceIfNecessary();
			}
		}
		else
		{
			PageStats.EndMeasurement(_measurement);
			if (consumeResults)
			{
				_measurement.GeneratePerfTrace(PageStats.CheckFlag(_pageStatsFlags, PageStatsFlag.WriteToUls), PageStats.ShoudGenerateXmlTrace(_pageStatsFlags), out xmlTrace);
			}
		}
		_name = null;
		_baseDoc = null;
		_measurement = null;
		return xmlTrace;
	}

	public void AddHostPageStatsTraceIfNecessary(string hostPageStatsTrace)
	{
		if (IsStatsOn && !string.IsNullOrEmpty(hostPageStatsTrace))
		{
			if (_baseDoc != null)
			{
				PageStats.AddHostPageStatsTrace(hostPageStatsTrace, _baseDoc);
			}
			else if (_measurement != null)
			{
				PageStats.AddHostPageStatsTrace(hostPageStatsTrace, _measurement);
			}
		}
	}

	public virtual void Dispose()
	{
		if (!string.IsNullOrEmpty(_name))
		{
			EndMeasurement(consumeResults: false);
		}
		GC.SuppressFinalize(this);
	}
}
