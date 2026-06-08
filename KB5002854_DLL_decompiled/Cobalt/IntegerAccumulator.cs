namespace Cobalt;

public struct IntegerAccumulator
{
	private ulong _startedAt;

	private ulong _accumulated;

	private bool _isInvalid;

	public void StartAt(ulong startingValue)
	{
		if (!_isInvalid)
		{
			_startedAt = startingValue;
		}
	}

	public void AccumulateUntil(ulong endingValue)
	{
		checked
		{
			if (!_isInvalid)
			{
				if (endingValue < _startedAt)
				{
					_isInvalid = true;
					Log.WriteTag(23734364u, ComponentId.PerformanceTracing, Log.Level.Error, "Ending value {0} cannot be less than starting value {1}.", endingValue, _startedAt);
				}
				else
				{
					_accumulated += endingValue - _startedAt;
					_startedAt = endingValue;
				}
			}
		}
	}

	public ulong GetValueUntil(ulong endingValue)
	{
		if (_isInvalid)
		{
			return 0uL;
		}
		if (endingValue < _startedAt)
		{
			_isInvalid = true;
			Log.WriteTag(23734365u, ComponentId.PerformanceTracing, Log.Level.Error, "Ending value {0} cannot be less than starting value {1}.", endingValue, _startedAt);
			return 0uL;
		}
		return checked(_accumulated + (endingValue - _startedAt));
	}
}
