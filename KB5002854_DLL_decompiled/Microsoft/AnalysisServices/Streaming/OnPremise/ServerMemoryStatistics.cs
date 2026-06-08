using System;
using System.Globalization;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public class ServerMemoryStatistics
{
	private long highLimit;

	private long lowLimit;

	private long shrinkable;

	private DateTime timestamp;

	private long usage;

	public long AvailableHighLimit => highLimit - usage;

	public long AvailableLowLimit => lowLimit - usage;

	public long HighLimit
	{
		get
		{
			return highLimit;
		}
		internal set
		{
			highLimit = value;
		}
	}

	public long LowLimit
	{
		get
		{
			return lowLimit;
		}
		internal set
		{
			lowLimit = value;
		}
	}

	public long Shrinkable
	{
		get
		{
			return shrinkable;
		}
		internal set
		{
			shrinkable = value;
		}
	}

	public DateTime Timestamp
	{
		get
		{
			return timestamp;
		}
		internal set
		{
			timestamp = value;
		}
	}

	public long Usage
	{
		get
		{
			return usage;
		}
		internal set
		{
			usage = value;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "AvailableLimit: {0}/{1}; Limit: {2}/{3}; Shrinkable: {4}; Usage: {5}; Timestamp: {6}", AvailableLowLimit, AvailableHighLimit, LowLimit, HighLimit, Shrinkable, Usage, timestamp);
	}
}
