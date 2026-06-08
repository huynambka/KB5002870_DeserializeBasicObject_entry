using System;
using System.Runtime.Serialization;
using System.Threading;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class MaxConcurrentCounterMetric : AEntityMetricWithLock, IMaxConcurrentCounterMetric, IEntityMetric
{
	[DataContract]
	internal class MaxConcurrentCounterData
	{
		[DataMember]
		private long _counter;

		[DataMember]
		private readonly long _maxCounter;

		[DataMember]
		private readonly Guid _dataContext;

		internal long Counter => _counter;

		internal long MaxCounter => _maxCounter;

		internal Guid DataContext => _dataContext;

		public MaxConcurrentCounterData(Guid dataContext, long maxCounter = 0L, long counter = 0L)
		{
			_maxCounter = maxCounter;
			_counter = counter;
			_dataContext = dataContext;
		}

		internal void DecrementCounter(Guid context)
		{
			if (context.Equals(DataContext))
			{
				Interlocked.Decrement(ref _counter);
			}
		}
	}

	[DataMember]
	internal MaxConcurrentCounterData Data { get; private set; }

	public override string Type => "MaxConcurrentOperationsCounter";

	public MaxConcurrentCounterMetric(string name)
		: base(name)
	{
		Data = new MaxConcurrentCounterData(Guid.NewGuid(), 0L, 0L);
	}

	public override object GetValueAndReset()
	{
		return ExecuteFunctionInLock(delegate
		{
			long maxCounter = Data.MaxCounter;
			Data = new MaxConcurrentCounterData(Guid.NewGuid(), 0L, 0L);
			return maxCounter;
		});
	}

	public Guid IncrementCounter()
	{
		return ExecuteFunctionInLock(delegate
		{
			long num = checked(Data.Counter + 1);
			long maxCounter = Math.Max(num, Data.MaxCounter);
			Data = new MaxConcurrentCounterData(Data.DataContext, maxCounter, num);
			return Data.DataContext;
		});
	}

	public void DecrementCounter(Guid context)
	{
		ExecuteActionInLock(delegate
		{
			Data.DecrementCounter(context);
		});
	}
}
