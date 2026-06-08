using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Timers;

namespace Microsoft.Office.Web.Common.Telemetry;

public sealed class AvailabilityMonitor : IAvailabilityMonitor, IDisposable
{
	private const int _defaultIntervalInSeconds = 300;

	private ConcurrentDictionary<string, IAvailabilityAnalyser> _analysers = new ConcurrentDictionary<string, IAvailabilityAnalyser>();

	private Timer _reportingTimer;

	private Func<long> reportingPeriodSeconds;

	public static IAvailabilityMonitor CreateInstance(IAvailabilityMonitorSettings settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		return new AvailabilityMonitor(() => settings.ReportingIntervalSeconds);
	}

	private AvailabilityMonitor(Func<long> ReportingPeriodSeconds)
	{
		reportingPeriodSeconds = ReportingPeriodSeconds;
		try
		{
			_reportingTimer = new Timer(checked(reportingPeriodSeconds() * 1000));
		}
		catch (ArgumentException)
		{
			Log.TraceTag(25028420u, (LogCategory)913, Log.Level.Error, "Availability monitor reporting interval must be positive number smaller than Int32.Max.");
			_reportingTimer = new Timer(300000.0);
		}
		_reportingTimer.AutoReset = true;
		_reportingTimer.Elapsed += Report;
		_reportingTimer.Enabled = true;
	}

	private void Report(object source, ElapsedEventArgs e)
	{
		Log.TraceTag(25028421u, (LogCategory)913, Log.Level.Info, $"Availability monitor timer triggered at {e.SignalTime.ToUniversalTime()}");
		try
		{
			using (new CorrelationStarter(Guid.NewGuid()))
			{
				foreach (KeyValuePair<string, IAvailabilityAnalyser> analyser in _analysers)
				{
					try
					{
						if (analyser.Value.Enabled)
						{
							Log.TraceTag(25028422u, (LogCategory)913, Log.Level.Info, DataMiningLoggingUtils.FormatValues("Starting availability analysis", new Dictionary<string, object> { 
							{
								"AnalyserId",
								analyser.Value.Id
							} }));
							analyser.Value.AnalyzeAndRecordAvailability(e.SignalTime.ToUniversalTime());
							Log.TraceTag(25028423u, (LogCategory)913, Log.Level.Info, DataMiningLoggingUtils.FormatValues("Finished availability analysis", new Dictionary<string, object> { 
							{
								"AnalyserId",
								analyser.Value.Id
							} }));
						}
						else
						{
							Log.TraceTag(25028424u, (LogCategory)913, Log.Level.Info, DataMiningLoggingUtils.FormatValues("Skipping availability analysis due to disabled analyser", new Dictionary<string, object> { 
							{
								"AnalyserId",
								analyser.Value.Id
							} }));
						}
					}
					catch (Exception arg)
					{
						Log.TraceTag(25028425u, (LogCategory)913, Log.Level.Error, $"Availability analysis encountered an error for analyser {analyser.Value.Id} : {arg}");
					}
				}
			}
		}
		finally
		{
			try
			{
				_reportingTimer.Interval = checked(reportingPeriodSeconds() * 1000);
			}
			catch (ArgumentException)
			{
				Log.TraceTag(25028426u, (LogCategory)913, Log.Level.Error, "Availability monitor reporting interval must be positive number smaller than Int32.Max.");
				_reportingTimer.Interval = 300000.0;
			}
		}
	}

	bool IAvailabilityMonitor.Register(IAvailabilityAnalyser analyser)
	{
		if (analyser == null)
		{
			throw new ArgumentNullException("analyser");
		}
		if (analyser.Id == null)
		{
			throw new ArgumentNullException("Id");
		}
		Log.TraceTag(25028427u, (LogCategory)913, Log.Level.Info, $"Registering analyser {analyser.Id}");
		return _analysers.TryAdd(analyser.Id, analyser);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && _reportingTimer != null)
		{
			_reportingTimer.Dispose();
			_reportingTimer = null;
		}
	}
}
