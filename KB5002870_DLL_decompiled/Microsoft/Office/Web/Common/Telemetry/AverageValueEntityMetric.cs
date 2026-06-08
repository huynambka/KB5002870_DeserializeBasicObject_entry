using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class AverageValueEntityMetric : AEntityMetricWithLock
{
	[DataContract]
	private class AverageValueData
	{
		[DataMember]
		private readonly double _sum;

		[DataMember]
		private readonly long _count;

		internal double Value
		{
			get
			{
				if (_count != 0L)
				{
					return _sum / (double)_count;
				}
				return 0.0;
			}
		}

		internal AverageValueData(double sum = 0.0, long count = 0L)
		{
			_sum = sum;
			_count = count;
		}

		internal AverageValueData AddValue(double value)
		{
			return new AverageValueData(_sum + value, checked(_count + 1));
		}
	}

	[DataMember]
	private AverageValueData _data = new AverageValueData(0.0, 0L);

	public override string Type => "AverageValue";

	public double Value => _data.Value;

	public AverageValueEntityMetric(string name)
		: base(name)
	{
	}

	public virtual void AddValue(long value)
	{
		ExecuteActionInLock(delegate
		{
			_data = _data.AddValue(value);
		});
	}

	public override object GetValueAndReset()
	{
		double result = 0.0;
		ExecuteActionInLock(delegate
		{
			result = Value;
			_data = new AverageValueData(0.0, 0L);
		});
		return result;
	}
}
