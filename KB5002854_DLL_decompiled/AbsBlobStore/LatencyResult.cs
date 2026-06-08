using System;
using System.Globalization;

namespace AbsBlobStore;

public class LatencyResult
{
	public long LatencyInMilliseconds { get; set; }

	public Exception Exception { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[Latency={0} ms][Error={1}]", new object[2]
		{
			LatencyInMilliseconds,
			(Exception == null) ? string.Empty : Exception.Message
		});
	}
}
