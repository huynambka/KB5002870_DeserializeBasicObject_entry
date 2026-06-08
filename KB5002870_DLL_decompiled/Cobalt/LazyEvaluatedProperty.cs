using System;
using System.Threading;

namespace Cobalt;

public class LazyEvaluatedProperty<T> where T : new()
{
	private class Data
	{
		public long TicksOfLastEvaluation { get; set; }

		public T Value { get; set; }
	}

	private Data _data;

	private Func<T> _expression;

	private TimeSpan _expirationTime;

	public T Value
	{
		get
		{
			long ticks = DateTime.UtcNow.Ticks;
			Data data = _data;
			if (checked(ticks - data.TicksOfLastEvaluation) < _expirationTime.Ticks)
			{
				return data.Value;
			}
			T val = _expression();
			Interlocked.Exchange(ref _data, new Data
			{
				Value = val,
				TicksOfLastEvaluation = ticks
			});
			return val;
		}
	}

	public LazyEvaluatedProperty(Func<T> expression, TimeSpan expirationTime)
	{
		_expression = expression;
		_expirationTime = expirationTime;
		_data = new Data
		{
			Value = new T(),
			TicksOfLastEvaluation = 0L
		};
	}
}
