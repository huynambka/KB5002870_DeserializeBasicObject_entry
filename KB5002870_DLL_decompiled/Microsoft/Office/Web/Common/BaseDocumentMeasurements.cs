using System;

namespace Microsoft.Office.Web.Common;

[Serializable]
public class BaseDocumentMeasurements
{
	private Measurement _rootMeasurement;

	private int _currentMeasurementNumber;

	private PageStatsFlag _pageStatsFlags;

	private static readonly object _measurementLock = new object();

	private const int MaxMeasurementsNumber = 100;

	internal Measurement InprogressMeasurement { get; set; }

	internal Measurement RootMeasurement => _rootMeasurement;

	public BaseDocumentMeasurements(PageStatsFlag pageStatsFlags)
	{
		_currentMeasurementNumber = 0;
		_pageStatsFlags = pageStatsFlags;
	}

	internal void BeginMeasure(Measurement measurement)
	{
		Log.TraceTag(3973466u, (LogCategory)768, Log.Level.Verbose, "Try to begin measure {0}", measurement.Name);
		checked
		{
			lock (_measurementLock)
			{
				if (_currentMeasurementNumber >= 100)
				{
					Log.TraceTag(3225754u, (LogCategory)768, Log.Level.Warning, "Maximum measurement size {0} reached for BaseDocument.", 100);
					return;
				}
				if (InprogressMeasurement != null)
				{
					InprogressMeasurement.AddChild(measurement);
				}
				else
				{
					_rootMeasurement = measurement;
				}
				InprogressMeasurement = measurement;
				_currentMeasurementNumber++;
			}
		}
	}

	internal void AddHostMeasurement(Measurement measurement)
	{
		checked
		{
			lock (_measurementLock)
			{
				if (_rootMeasurement == null || InprogressMeasurement == null)
				{
					Log.TraceTag(3225755u, (LogCategory)768, Log.Level.Info, "Should not add host pagestats measurement when there is no progressing measurement. Write HostPageStatsTrace instead.");
				}
				else if (_currentMeasurementNumber >= 100)
				{
					Log.TraceTag(3225756u, (LogCategory)768, Log.Level.Warning, "Maximum measurement size {0} reached for BaseDocument.", 100);
				}
				else
				{
					InprogressMeasurement.AddChild(measurement);
					_currentMeasurementNumber++;
				}
			}
		}
	}

	internal void EndMeasure(string name)
	{
		Log.TraceTag(3973467u, (LogCategory)768, Log.Level.Verbose, "Try to end measure {0}", name);
		lock (_measurementLock)
		{
			if (InprogressMeasurement == null)
			{
				Log.TraceTag(3973468u, (LogCategory)768, Log.Level.Info, "When trying to end measurement, BaseDocument progressing measurement should not be null");
				return;
			}
			if (!name.Equals(InprogressMeasurement.Name))
			{
				Log.TraceTag(3973469u, (LogCategory)768, Log.Level.Verbose, "Try to end a measurement whose name {0} does not match {1}", name, InprogressMeasurement.Name);
				Measurement parent = InprogressMeasurement.Parent;
				while (parent != null && !parent.Name.Equals(name))
				{
					parent = parent.Parent;
				}
				if (parent == null)
				{
					Log.TraceTag(3973470u, (LogCategory)768, Log.Level.Info, "Try to end a measurement with name {0} but cannot find matched measurement.", name);
					return;
				}
				InprogressMeasurement = parent;
			}
			if (!InprogressMeasurement.Name.Equals(name))
			{
				Log.TraceTag(3225758u, (LogCategory)768, Log.Level.Warning, "EndMeasure name {0} does not match progressing measurement name {1}", name, InprogressMeasurement.Name);
				return;
			}
			InprogressMeasurement.End();
			if (InprogressMeasurement.Parent != null)
			{
				InprogressMeasurement = InprogressMeasurement.Parent;
			}
			else
			{
				InprogressMeasurement = null;
			}
		}
	}

	internal void AddAttribute(string opName, string attrName, string attrValue)
	{
		Log.TraceTag(3973471u, (LogCategory)768, Log.Level.Verbose, "Try to add attribute {0} to measurement {1}", attrName, opName);
		lock (_measurementLock)
		{
			if (InprogressMeasurement == null)
			{
				Log.TraceTag(3225761u, (LogCategory)768, Log.Level.Info, "Try to add attibute {0}={1} but there is no inprogress measurement.", attrName, attrValue);
			}
			else if (!InprogressMeasurement.Name.Equals(opName))
			{
				Log.TraceTag(3465561u, (LogCategory)768, Log.Level.Info, "Try to add attibute {0}={1} but the inprogress measurement name {2} does not match with {3}.", attrName, attrValue, InprogressMeasurement.Name, opName);
			}
			else
			{
				InprogressMeasurement.AddAttribte(attrName, attrValue);
			}
		}
	}

	internal void AppendMeasurements(BaseDocumentMeasurements srcMeasurements)
	{
		lock (_measurementLock)
		{
			if (InprogressMeasurement != null)
			{
				InprogressMeasurement.AddChild(srcMeasurements.RootMeasurement);
			}
			else
			{
				_rootMeasurement = srcMeasurements.RootMeasurement;
			}
		}
	}

	internal string GeneratePerfTraceIfNecessary()
	{
		lock (_measurementLock)
		{
			if (RootMeasurement == null)
			{
				return string.Empty;
			}
			RootMeasurement.GeneratePerfTrace(PageStats.CheckFlag(_pageStatsFlags, PageStatsFlag.WriteToUls), PageStats.ShoudGenerateXmlTrace(_pageStatsFlags), out var xmlTrace);
			return xmlTrace;
		}
	}
}
