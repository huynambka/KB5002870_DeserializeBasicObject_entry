using System;

namespace Microsoft.Office.Web.Common.Retry;

public class FailureHistory<TImmutableFailure> : IFailureHistory<TImmutableFailure>, IInternalFailureHistoryShared, IReadOnlyFailureHistory<TImmutableFailure>, IReadOnlyFailureHistory where TImmutableFailure : class
{
	protected readonly object _syncObject = new object();

	private readonly ITimeStamp _lastSuccessTimeStamp;

	private readonly ITimeStamp _lastFailureTimeStamp;

	private int _consecutiveFailuresCount;

	private Guid _lastFailedCorrelation;

	private TImmutableFailure _lastFailure;

	public bool LastOperationSucceeded
	{
		get
		{
			lock (_syncObject)
			{
				return _consecutiveFailuresCount == 0;
			}
		}
	}

	public TImmutableFailure LastFailure
	{
		get
		{
			lock (_syncObject)
			{
				return _lastFailure;
			}
		}
	}

	public int ConsecutiveFailuresCount
	{
		get
		{
			lock (_syncObject)
			{
				return _consecutiveFailuresCount;
			}
		}
	}

	public IReadOnlyTimeStamp LastOperationTimeStamp
	{
		get
		{
			lock (_syncObject)
			{
				return UnsafeLastOperationTimeStamp;
			}
		}
	}

	public IReadOnlyTimeStamp LastSuccessTimeStamp
	{
		get
		{
			lock (_syncObject)
			{
				return _lastSuccessTimeStamp;
			}
		}
	}

	public IReadOnlyTimeStamp LastFailureTimeStamp
	{
		get
		{
			lock (_syncObject)
			{
				return _lastFailureTimeStamp;
			}
		}
	}

	public Guid LastFailedCorrelation
	{
		get
		{
			lock (_syncObject)
			{
				return _lastFailedCorrelation;
			}
		}
	}

	private ITimeStamp UnsafeLastOperationTimeStamp
	{
		get
		{
			if (_lastFailureTimeStamp.Stamped)
			{
				return _lastFailureTimeStamp;
			}
			return _lastSuccessTimeStamp;
		}
	}

	public FailureHistory(ITimeStampFactory timeStampFactory)
		: this(timeStampFactory.CreateTimeStamp(), timeStampFactory.CreateTimeStamp())
	{
	}

	private FailureHistory(ITimeStamp lastSuccessTimeStamp, ITimeStamp lastFailureTimeStamp)
	{
		if (lastSuccessTimeStamp == null)
		{
			throw new ArgumentNullException("lastSuccessTimeStamp");
		}
		if (lastFailureTimeStamp == null)
		{
			throw new ArgumentNullException("lastFailureTimeStamp");
		}
		_lastSuccessTimeStamp = lastSuccessTimeStamp;
		_lastFailureTimeStamp = lastFailureTimeStamp;
	}

	public static FailureHistory<TImmutableFailure> TestOnly_CreateInjectedInstance(ITimeStamp lastSuccessTimeStamp, ITimeStamp lastFailureTimeStamp, int consecutiveFailures = 0)
	{
		return new FailureHistory<TImmutableFailure>(lastSuccessTimeStamp, lastFailureTimeStamp)
		{
			_consecutiveFailuresCount = consecutiveFailures
		};
	}

	public void NotifySuccess()
	{
		lock (_syncObject)
		{
			_consecutiveFailuresCount = 0;
			_lastFailure = null;
			_lastSuccessTimeStamp.Stamp();
			_lastFailureTimeStamp.Reset();
			_lastFailedCorrelation = Guid.Empty;
		}
	}

	public void NotifyFailure(TImmutableFailure failure)
	{
		checked
		{
			lock (_syncObject)
			{
				if (_consecutiveFailuresCount < int.MaxValue)
				{
					_consecutiveFailuresCount++;
				}
				_lastFailure = failure;
				_lastFailureTimeStamp.Stamp();
				_lastFailedCorrelation = Log.CorrelationGet();
				if (!_lastSuccessTimeStamp.Stamped)
				{
					_lastSuccessTimeStamp.Stamp();
				}
			}
		}
	}

	public void NotifyInconclusive()
	{
		lock (_syncObject)
		{
			UnsafeLastOperationTimeStamp.Stamp();
		}
	}

	public void Reset()
	{
		lock (_syncObject)
		{
			_consecutiveFailuresCount = 0;
			_lastFailure = null;
			_lastSuccessTimeStamp.Reset();
			_lastFailureTimeStamp.Reset();
			_lastFailedCorrelation = Guid.Empty;
		}
	}

	public void ValidateState()
	{
		lock (_syncObject)
		{
			if (_consecutiveFailuresCount == 0 && !_lastFailureTimeStamp.Stamped)
			{
				_ = 1;
			}
			else if (_consecutiveFailuresCount > 0)
			{
				_ = _lastFailureTimeStamp.Stamped;
			}
			else
				_ = 0;
		}
	}

	public override string ToString()
	{
		lock (_syncObject)
		{
			return new
			{
				ConsecutiveFailures = _consecutiveFailuresCount,
				LastSuccessTimeStamp = _lastSuccessTimeStamp,
				LastFailureTimeStamp = _lastFailureTimeStamp
			}.ToString();
		}
	}
}
public class FailureHistory : IFailureHistory<object>, IInternalFailureHistoryShared, IReadOnlyFailureHistory<object>, IReadOnlyFailureHistory
{
	private readonly FailureHistory<object> _failureHistory;

	public bool LastOperationSucceeded => _failureHistory.LastOperationSucceeded;

	object IReadOnlyFailureHistory<object>.LastFailure => null;

	public int ConsecutiveFailuresCount => _failureHistory.ConsecutiveFailuresCount;

	public IReadOnlyTimeStamp LastOperationTimeStamp => _failureHistory.LastOperationTimeStamp;

	public IReadOnlyTimeStamp LastSuccessTimeStamp => _failureHistory.LastSuccessTimeStamp;

	public IReadOnlyTimeStamp LastFailureTimeStamp => _failureHistory.LastFailureTimeStamp;

	public Guid LastFailedCorrelation => _failureHistory.LastFailedCorrelation;

	public FailureHistory(ITimeStampFactory timeStampFactory)
		: this(new FailureHistory<object>(timeStampFactory))
	{
	}

	private FailureHistory(FailureHistory<object> failureHistory)
	{
		_failureHistory = failureHistory;
	}

	public static FailureHistory TestOnly_CreateInjectedInstance(ITimeStamp lastSuccessTimeStamp, ITimeStamp lastFailureTimeStamp, int consecutiveFailures = 0)
	{
		return new FailureHistory(FailureHistory<object>.TestOnly_CreateInjectedInstance(lastSuccessTimeStamp, lastFailureTimeStamp, consecutiveFailures));
	}

	public void NotifyFailure()
	{
		_failureHistory.NotifyFailure(null);
	}

	void IFailureHistory<object>.NotifyFailure(object failure)
	{
		_failureHistory.NotifyFailure(failure);
	}

	public void NotifyInconclusive()
	{
		_failureHistory.NotifyInconclusive();
	}

	public void NotifySuccess()
	{
		_failureHistory.NotifySuccess();
	}

	public void Reset()
	{
		_failureHistory.Reset();
	}

	public void ValidateState()
	{
		_failureHistory.ValidateState();
	}

	public override string ToString()
	{
		return _failureHistory.ToString();
	}
}
