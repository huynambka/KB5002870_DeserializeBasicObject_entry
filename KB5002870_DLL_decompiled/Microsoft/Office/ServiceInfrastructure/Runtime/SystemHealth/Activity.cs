using System;
using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal sealed class Activity : IActivity
{
	private ActivityDataPoint _dataPoint;

	private ISystemHealthLogger _healthLogger;

	private bool _completed;

	public ActivityDataPoint DataPoint => _dataPoint;

	public Activity(ActivityDataPoint activityDataPoint, ISystemHealthLogger healthLogger)
	{
		if (activityDataPoint == null)
		{
			throw new ArgumentNullException("activityDataPoint");
		}
		if (healthLogger == null)
		{
			throw new ArgumentNullException("healthLogger");
		}
		_dataPoint = activityDataPoint;
		_healthLogger = healthLogger;
		_healthLogger.LogInitialized(_dataPoint.Name);
	}

	public void Complete()
	{
		if (!_completed)
		{
			Dictionary<string, string> message = _dataPoint.Serialize();
			_healthLogger.LogSystemHealth(message);
			if (_healthLogger is ISystemHealthLogger2 systemHealthLogger)
			{
				systemHealthLogger.LogSystemHealth(_dataPoint.Name, (!_dataPoint.Success) ? SystemHealthCompletionType.Failed : SystemHealthCompletionType.Succeeded, _dataPoint.Duration, message);
			}
			_completed = true;
		}
	}

	public void Cancel()
	{
		if (!_completed)
		{
			Dictionary<string, string> message = _dataPoint.Serialize();
			_healthLogger.LogCanceled(_dataPoint.Name);
			if (_healthLogger is ISystemHealthLogger2 systemHealthLogger)
			{
				systemHealthLogger.LogSystemHealth(_dataPoint.Name, SystemHealthCompletionType.Canceled, _dataPoint.Duration, message);
			}
			_completed = true;
		}
	}
}
