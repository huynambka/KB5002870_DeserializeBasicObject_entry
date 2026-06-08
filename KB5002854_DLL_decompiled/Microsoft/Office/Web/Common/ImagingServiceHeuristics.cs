using System;
using System.Globalization;

namespace Microsoft.Office.Web.Common;

internal sealed class ImagingServiceHeuristics : IDisposable
{
	private class MethodHeuristics
	{
		private readonly string _name;

		private int _start;

		private int _success;

		private int _fail;

		private int _running;

		public MethodHeuristics(string name)
		{
			_name = name;
		}

		public void Start()
		{
			checked
			{
				_start++;
				_running++;
			}
		}

		public void FinishSuccess()
		{
			checked
			{
				_success++;
				_running--;
			}
		}

		public void FinishFailure()
		{
			checked
			{
				_fail++;
				_running--;
			}
		}

		public void Reset()
		{
			_start = 0;
			_success = 0;
			_fail = 0;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[{0} - Start:{1} Success:{2} Fail:{3} Running:{4}]", _name, _start, _success, _fail, _running);
		}
	}

	private readonly MethodHeuristics _processImage = new MethodHeuristics("ProcessImage");

	private readonly MethodHeuristics _getValidatedImage = new MethodHeuristics("GetValidatedImage");

	private readonly MethodHeuristics _transformImage = new MethodHeuristics("TransformImage");

	private readonly MethodHeuristics _totals = new MethodHeuristics("Totals");

	private readonly object _lock = new object();

	private bool _isDisposed;

	private readonly PeriodicTimer _periodicTimer;

	public ImagingServiceHeuristics()
	{
		_periodicTimer = new PeriodicTimer(LogHeuristics, "ImagingServiceHeuristicsIntervalInMs", PeriodicTimerSettingType.Milliseconds);
		_periodicTimer.StartNow();
	}

	private void LogHeuristics()
	{
		string text;
		string text2;
		string text3;
		string text4;
		lock (_lock)
		{
			text = _processImage.ToString();
			text2 = _getValidatedImage.ToString();
			text3 = _transformImage.ToString();
			text4 = _totals.ToString();
			_processImage.Reset();
			_getValidatedImage.Reset();
			_transformImage.Reset();
			_totals.Reset();
		}
		Log.TraceTag(5906454u, (LogCategory)699, Log.Level.Info, "ImagingServiceHeuristics: Approximate changes since the last log. {0} {1} {2} {3}", text, text2, text3, text4);
	}

	private MethodHeuristics GetMethodFromOperation(ImagingServiceOperation operation)
	{
		switch (operation)
		{
		case ImagingServiceOperation.GetValidatedImage:
			return _getValidatedImage;
		case ImagingServiceOperation.ProcessImage:
			return _processImage;
		case ImagingServiceOperation.TransformImage:
			return _transformImage;
		default:
			Log.ShipAssertTag(5906455u, (LogCategory)699, false, "ImagingServiceMetrics.GetMethodFromOperation Unrecognized [operation: {0}] not tracking the work.", operation);
			return null;
		}
	}

	public void Record(ImagingServiceOperation operation, ImagingServiceEvent serviceEvent, string logId)
	{
		MethodHeuristics methodFromOperation = GetMethodFromOperation(operation);
		if (methodFromOperation == null)
		{
			return;
		}
		lock (_lock)
		{
			switch (serviceEvent)
			{
			case ImagingServiceEvent.Start:
				methodFromOperation.Start();
				_totals.Start();
				break;
			case ImagingServiceEvent.FinishSuccess:
				methodFromOperation.FinishSuccess();
				_totals.FinishSuccess();
				break;
			case ImagingServiceEvent.FinishFailure:
				methodFromOperation.FinishFailure();
				_totals.FinishFailure();
				break;
			default:
				Log.ShipAssertTag(5906456u, (LogCategory)699, false, "[LogId: {0}] ImagingServiceMetrics.Record Unrecognized [serviceEvent: {1}] not tracking the work.", logId, serviceEvent);
				break;
			}
		}
	}

	public void Dispose()
	{
		if (_isDisposed)
		{
			return;
		}
		lock (_lock)
		{
			if (!_isDisposed)
			{
				_isDisposed = true;
				if (_periodicTimer != null)
				{
					_periodicTimer.Dispose();
				}
				LogHeuristics();
			}
		}
	}
}
