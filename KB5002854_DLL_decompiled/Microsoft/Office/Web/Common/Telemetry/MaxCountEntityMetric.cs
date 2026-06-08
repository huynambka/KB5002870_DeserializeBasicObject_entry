using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class MaxCountEntityMetric : AEntityMetricWithLock, IEntityMetric
{
	[DataContract]
	private class MaxCounterData
	{
		[DataMember]
		private long _count;

		[DataMember]
		private long _max;

		internal long Value => _max;

		internal MaxCounterData(long count = 0L, long max = 0L)
		{
			_max = max;
			_count = count;
		}

		internal MaxCounterData IncrementCounter()
		{
			checked
			{
				_count++;
				_max = Math.Max(_max, _count);
				return new MaxCounterData(_count, _max);
			}
		}

		internal MaxCounterData DecrementCounter()
		{
			checked
			{
				if (_count > 0)
				{
					_count--;
				}
				return new MaxCounterData(_count, _max);
			}
		}
	}

	[DataMember]
	private MaxCounterData _data = new MaxCounterData(0L, 0L);

	public long Value => _data.Value;

	public override string Type => "MaxCounter";

	public MaxCountEntityMetric(string name)
		: base(name)
	{
		_data = new MaxCounterData(0L, 0L);
	}

	public void IncrementCount()
	{
		ExecuteActionInLock(delegate
		{
			_data.IncrementCounter();
		});
	}

	public void DecrementCount()
	{
		ExecuteActionInLock(delegate
		{
			_data.DecrementCounter();
		});
	}

	public void ResetCount()
	{
		ExecuteActionInLock(delegate
		{
			_data = new MaxCounterData(0L, _data.Value);
		});
	}

	public override object GetValueAndReset()
	{
		long value = _data.Value;
		_data = new MaxCounterData(0L, 0L);
		return value;
	}
}
