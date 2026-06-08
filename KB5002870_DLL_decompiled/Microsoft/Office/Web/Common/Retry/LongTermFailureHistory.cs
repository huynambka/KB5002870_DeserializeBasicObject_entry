using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common.Retry;

public class LongTermFailureHistory<TImmutableFailure> : IFailureHistory<TImmutableFailure>, IInternalFailureHistoryShared, IReadOnlyFailureHistory<TImmutableFailure>, IReadOnlyFailureHistory, IReadOnlyLongTermFailureHistory, IReadOnlyLongTermFailureHistory<TImmutableFailure> where TImmutableFailure : class
{
	private class TimedFailure : ITimedFailue<TImmutableFailure>
	{
		public TImmutableFailure Failure { get; }

		public IReadOnlyTimeStamp TimeStamp { get; }

		public TimedFailure(TImmutableFailure failure, IReadOnlyTimeStamp timeStamp)
		{
			Failure = failure;
			TimeStamp = timeStamp;
		}
	}

	protected readonly object _syncObject = new object();

	private readonly FailureHistory<TImmutableFailure> _failureHistory;

	private readonly Queue<TimedFailure> _consecutiveFailuresInPeriod = new Queue<TimedFailure>();

	private readonly TimeSpan _periodToRecord;

	public bool LastOperationSucceeded
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory.ConsecutiveFailuresCount == 0;
			}
		}
	}

	public TImmutableFailure LastFailure
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory.LastFailure;
			}
		}
	}

	public IEnumerable<ITimedFailue<TImmutableFailure>> ConsecutiveFailuresInPeriod
	{
		get
		{
			lock (_syncObject)
			{
				return _consecutiveFailuresInPeriod.ToArray();
			}
		}
	}

	IEnumerable<IReadOnlyTimeStamp> IReadOnlyLongTermFailureHistory.ConsecutiveFailureTimeStampsInPeriod => ConsecutiveFailuresInPeriod.Select((ITimedFailue<TImmutableFailure> timedFailure) => timedFailure.TimeStamp);

	public int ConsecutiveFailuresCount
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory.ConsecutiveFailuresCount;
			}
		}
	}

	public int ConsecutiveFailuresCountInPeriod
	{
		get
		{
			lock (_syncObject)
			{
				return _consecutiveFailuresInPeriod.Count;
			}
		}
	}

	public IReadOnlyTimeStamp LastOperationTimeStamp
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory.LastOperationTimeStamp;
			}
		}
	}

	public IReadOnlyTimeStamp LastSuccessTimeStamp
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory.LastSuccessTimeStamp;
			}
		}
	}

	public IReadOnlyTimeStamp LastFailureTimeStamp
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory.LastFailureTimeStamp;
			}
		}
	}

	public Guid LastFailedCorrelation
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory.LastFailedCorrelation;
			}
		}
	}

	public LongTermFailureHistory(TimeSpan periodToRecord, ITimeStampFactory timeStampFactory)
		: this(periodToRecord, new FailureHistory<TImmutableFailure>(timeStampFactory))
	{
	}

	private LongTermFailureHistory(TimeSpan periodToRecord, FailureHistory<TImmutableFailure> failureHistory)
	{
		if (failureHistory == null)
		{
			throw new ArgumentNullException("failureHistory");
		}
		_periodToRecord = periodToRecord;
		_failureHistory = failureHistory;
	}

	public static LongTermFailureHistory<TImmutableFailure> TestOnly_CreateInjectedInstance(TimeSpan periodToRecord, FailureHistory<TImmutableFailure> failureHistory)
	{
		return new LongTermFailureHistory<TImmutableFailure>(periodToRecord, failureHistory);
	}

	public void NotifySuccess()
	{
		lock (_syncObject)
		{
			_failureHistory.NotifySuccess();
			_consecutiveFailuresInPeriod.Clear();
		}
	}

	public void NotifyFailure(TImmutableFailure failure)
	{
		lock (_syncObject)
		{
			_failureHistory.NotifyFailure(failure);
			_consecutiveFailuresInPeriod.Enqueue(new TimedFailure(failure, _failureHistory.LastFailureTimeStamp.CloneAsReadOnly()));
			TrimStaleFailureTimeStamps();
		}
	}

	public void NotifyInconclusive()
	{
		lock (_syncObject)
		{
			_failureHistory.NotifyInconclusive();
			TrimStaleFailureTimeStamps();
		}
	}

	public void Reset()
	{
		lock (_syncObject)
		{
			_failureHistory.Reset();
			_consecutiveFailuresInPeriod.Clear();
		}
	}

	public void ValidateState()
	{
		lock (_syncObject)
		{
			_failureHistory.ValidateState();
		}
	}

	public override string ToString()
	{
		lock (_syncObject)
		{
			return new
			{
				FailureHistory = _failureHistory,
				ConsecutiveFailuresCountInPeriod = ConsecutiveFailuresCountInPeriod
			}.ToString();
		}
	}

	private void TrimStaleFailureTimeStamps()
	{
		lock (_syncObject)
		{
			while (_consecutiveFailuresInPeriod.Count > 0 && _consecutiveFailuresInPeriod.Peek().TimeStamp.HasExpiredMs(checked((int)_periodToRecord.TotalMilliseconds)))
			{
				_consecutiveFailuresInPeriod.Dequeue();
			}
		}
	}
}
