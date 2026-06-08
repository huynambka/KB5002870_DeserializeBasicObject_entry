using System.Runtime.Serialization;
using System.Threading;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class RawCountEntityMetric : AEntityMetric
{
	[DataMember]
	private long _count;

	public long Count => _count;

	public override string Type => "Counter";

	public RawCountEntityMetric(string name)
		: base(name)
	{
	}

	public void IncrementCount()
	{
		Interlocked.Increment(ref _count);
	}

	public override object GetValueAndReset()
	{
		return Interlocked.Exchange(ref _count, 0L);
	}
}
