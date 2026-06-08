namespace Microsoft.Office.Web.Common;

public static class CapacityLog
{
	private static CapacityHelper _helper;

	private static PerfTracker _perfTracker;

	private static object _trackerLock;

	private static bool _enabled;

	static CapacityLog()
	{
		_trackerLock = new object();
		_enabled = Config.GetClusterSpecificValueWithFallback("CapacityLogEnabled", defaultValue: false);
		if (_enabled)
		{
			_helper = new CapacityHelper(Config.GetValue("CapacityLoggingInterval", 145));
		}
	}

	public static void Note(string capacityMeasure, int percentFull)
	{
		if (_enabled)
		{
			Note(capacityMeasure, percentFull, string.Empty);
		}
	}

	public static void Note(string capacityMeasure, int percentFull, string message)
	{
		if (_enabled)
		{
			_helper.Note(capacityMeasure, percentFull, message);
		}
	}

	public static void NoteNofM(string capacityMeasure, int current, int max)
	{
		if (_enabled)
		{
			int percentFull = ((max < 1) ? 100 : ((current >= 1) ? ((current > max) ? 100 : ((current < 21474836) ? (checked(current * 100) / max) : (current / (max / 100)))) : 0));
			Note(capacityMeasure, percentFull, $"({current})/{max})");
		}
	}

	private static void EnsurePerfTracker()
	{
		if (_perfTracker != null)
		{
			return;
		}
		lock (_trackerLock)
		{
			if (_perfTracker == null)
			{
				_perfTracker = new PerfTracker(Config.GetValue("CapacityPerfCounterInterval", 30));
			}
		}
	}

	public static void TrackCPU(string capacityMeasure, float capacityCeiling)
	{
		if (_enabled)
		{
			EnsurePerfTracker();
			_perfTracker.TrackCPU(capacityMeasure, capacityCeiling);
		}
	}

	public static void TrackMemory(string capacityMeasure, float capacityCeiling)
	{
		if (_enabled)
		{
			EnsurePerfTracker();
			_perfTracker.TrackMemory(capacityMeasure, capacityCeiling);
		}
	}

	public static void TrackDisk(string capacityMeasure)
	{
		if (_enabled)
		{
			EnsurePerfTracker();
			_perfTracker.TrackDisk(capacityMeasure, 100f);
		}
	}
}
