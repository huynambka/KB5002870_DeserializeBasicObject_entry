using System;

namespace Microsoft.Office.Web.Common.Retry;

public class FailureTracker<TImmutableFailure, TFailureEventArgs, TFailureHistory, TReadOnlyFailureHistory> where TFailureEventArgs : EventArgs where TFailureHistory : IFailureHistory<TImmutableFailure>, TReadOnlyFailureHistory where TReadOnlyFailureHistory : IReadOnlyFailureHistory
{
	private readonly object _syncObject = new object();

	private readonly string _nameForLogging;

	private readonly IPermanentFailureConditions<TReadOnlyFailureHistory> _permanentFailureConditions;

	private readonly TFailureHistory _failureHistory;

	private bool _failedPermanently;

	public bool FailedPermanently
	{
		get
		{
			lock (_syncObject)
			{
				return _failedPermanently;
			}
		}
	}

	public IReadOnlyFailureHistory<TImmutableFailure> FailureHistory
	{
		get
		{
			lock (_syncObject)
			{
				return _failureHistory;
			}
		}
	}

	public event EventHandler<TFailureEventArgs> OnPermanentFailure;

	public FailureTracker(IPermanentFailureConditions<TReadOnlyFailureHistory> permanentFailureConditions, TFailureHistory failureHistory, string nameForLogging = null)
	{
		if (permanentFailureConditions == null)
		{
			throw new ArgumentNullException("permanentFailureConditions");
		}
		if (failureHistory == null)
		{
			throw new ArgumentNullException("failureHistory");
		}
		_permanentFailureConditions = permanentFailureConditions;
		_failureHistory = failureHistory;
		_nameForLogging = nameForLogging ?? "FailureTracker";
	}

	public bool ShouldAttempt(IRetryPolicy<TReadOnlyFailureHistory> retryPolicy)
	{
		if (retryPolicy == null)
		{
			throw new ArgumentNullException("retryPolicy");
		}
		lock (_syncObject)
		{
			_failureHistory.ValidateState();
			bool flag = retryPolicy.ShouldAttempt((TReadOnlyFailureHistory)(object)_failureHistory);
			if (Log.ShouldTrace((LogCategory)385, Log.Level.Spam))
			{
				Log.TraceTag(37758177u, (LogCategory)385, Log.Level.Spam, $"{_nameForLogging}::ShouldAttempt called. State is: {this}. Returned {flag}.");
			}
			return flag;
		}
	}

	public void NotifySuccess()
	{
		lock (_syncObject)
		{
			_failureHistory.NotifySuccess();
			_failedPermanently = false;
			if (Log.ShouldTrace((LogCategory)385, Log.Level.Verbose))
			{
				Log.TraceTag(37758178u, (LogCategory)385, Log.Level.Verbose, $"{_nameForLogging}::NotifySuccess called. State is: {this}.");
			}
		}
	}

	public void NotifyFailure(TImmutableFailure failure, TFailureEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		lock (_syncObject)
		{
			_failureHistory.NotifyFailure(failure);
			_failedPermanently |= _permanentFailureConditions.IsFailurePermanent((TReadOnlyFailureHistory)(object)_failureHistory);
			Log.TraceTag(37823125u, (LogCategory)385, Log.Level.Info, $"{_nameForLogging}::NotifyFailure called. State is: {this}.");
		}
		if (_failedPermanently)
		{
			RaisePermanentFailure(args);
		}
	}

	public void NotifyInconclusive()
	{
		lock (_syncObject)
		{
			_failureHistory.NotifyInconclusive();
			if (Log.ShouldTrace((LogCategory)385, Log.Level.Verbose))
			{
				Log.TraceTag(37758208u, (LogCategory)385, Log.Level.Verbose, $"{_nameForLogging}::NotifyInconclusive called. State is: {this}.");
			}
		}
	}

	public void Reset()
	{
		lock (_syncObject)
		{
			_failureHistory.Reset();
			_failedPermanently = false;
		}
	}

	public override string ToString()
	{
		lock (_syncObject)
		{
			return new
			{
				FailureHistory = _failureHistory,
				FailedPermanently = _failedPermanently
			}.ToString();
		}
	}

	private void RaisePermanentFailure(TFailureEventArgs args)
	{
		Log.TraceTag(37758209u, (LogCategory)385, Log.Level.Warning, $"{_nameForLogging}::RaisePermanentFailure: State is: {this}.");
		this.OnPermanentFailure?.Invoke(this, args);
	}
}
public class FailureTracker<TImmutableFailure, TFailureEventArgs> : FailureTracker<TImmutableFailure, TFailureEventArgs, IFailureHistory<TImmutableFailure>, IReadOnlyFailureHistory<TImmutableFailure>> where TImmutableFailure : class where TFailureEventArgs : EventArgs
{
	public FailureTracker(IPermanentFailureConditions<IReadOnlyFailureHistory<TImmutableFailure>> permanentFailureConditions, ITimeStampFactory timeStampFactory)
		: this(permanentFailureConditions, (IFailureHistory<TImmutableFailure>)new FailureHistory<TImmutableFailure>(timeStampFactory))
	{
	}

	public FailureTracker(IPermanentFailureConditions<IReadOnlyFailureHistory<TImmutableFailure>> permanentFailureConditions, IFailureHistory<TImmutableFailure> failureHistory)
		: base(permanentFailureConditions, failureHistory, (string)null)
	{
	}
}
public class FailureTracker<TImmutableFailure> : FailureTracker<TImmutableFailure, EventArgs, IFailureHistory<TImmutableFailure>, IReadOnlyFailureHistory<TImmutableFailure>> where TImmutableFailure : class
{
	public FailureTracker(IPermanentFailureConditions<IReadOnlyFailureHistory<TImmutableFailure>> permanentFailureConditions, ITimeStampFactory timeStampFactory)
		: this(permanentFailureConditions, (IFailureHistory<TImmutableFailure>)new FailureHistory<TImmutableFailure>(timeStampFactory))
	{
	}

	public FailureTracker(IPermanentFailureConditions<IReadOnlyFailureHistory<TImmutableFailure>> permanentFailureConditions, IFailureHistory<TImmutableFailure> failureHistory)
		: base(permanentFailureConditions, failureHistory, (string)null)
	{
	}

	public static FailureTracker<TImmutableFailure> TestOnly_CreateInjectedInstance(IPermanentFailureConditions<IReadOnlyFailureHistory<TImmutableFailure>> permanentFailureConditions, ITimeStamp lastSuccessTimeStamp, ITimeStamp lastFailureTimeStamp)
	{
		return new FailureTracker<TImmutableFailure>(permanentFailureConditions, FailureHistory<TImmutableFailure>.TestOnly_CreateInjectedInstance(lastSuccessTimeStamp, lastFailureTimeStamp));
	}

	public void NotifyFailure(TImmutableFailure failure)
	{
		NotifyFailure(failure, EventArgs.Empty);
	}
}
public sealed class FailureTracker
{
	private sealed class PermanentFailureConditionsAdapter : IPermanentFailureConditions<IReadOnlyFailureHistory<object>>
	{
		private readonly IPermanentFailureConditions _permanentFailureConditions;

		public PermanentFailureConditionsAdapter(IPermanentFailureConditions permanentFailureConditions)
		{
			_permanentFailureConditions = permanentFailureConditions;
		}

		public bool IsFailurePermanent(IReadOnlyFailureHistory<object> failureHistory)
		{
			return _permanentFailureConditions.IsFailurePermanent(failureHistory);
		}
	}

	private class RetryPolicyAdapter : IRetryPolicy<IReadOnlyFailureHistory<object>>
	{
		private readonly IRetryPolicy _retryPolicy;

		public RetryPolicyAdapter(IRetryPolicy retryPolicy)
		{
			_retryPolicy = retryPolicy;
		}

		public bool ShouldAttempt(IReadOnlyFailureHistory<object> failureHistory)
		{
			return _retryPolicy.ShouldAttempt(failureHistory);
		}
	}

	private sealed class FailureHistoryAdapter : IFailureHistory<object>, IInternalFailureHistoryShared, IReadOnlyFailureHistory<object>, IReadOnlyFailureHistory
	{
		private readonly IFailureHistory _failureHistory;

		public bool LastOperationSucceeded => _failureHistory.LastOperationSucceeded;

		public object LastFailure => null;

		public int ConsecutiveFailuresCount => _failureHistory.ConsecutiveFailuresCount;

		public IReadOnlyTimeStamp LastOperationTimeStamp => _failureHistory.LastOperationTimeStamp;

		public IReadOnlyTimeStamp LastSuccessTimeStamp => _failureHistory.LastSuccessTimeStamp;

		public IReadOnlyTimeStamp LastFailureTimeStamp => _failureHistory.LastFailureTimeStamp;

		public Guid LastFailedCorrelation => _failureHistory.LastFailedCorrelation;

		public FailureHistoryAdapter(IFailureHistory failureHistory)
		{
			_failureHistory = failureHistory;
		}

		public void NotifyFailure(object failure)
		{
			_failureHistory.NotifyFailure();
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

	private readonly FailureTracker<object, EventArgs, IFailureHistory<object>, IReadOnlyFailureHistory<object>> _failureTracker;

	public bool FailedPermanently => _failureTracker.FailedPermanently;

	public IReadOnlyFailureHistory FailureHistory => _failureTracker.FailureHistory;

	public event EventHandler OnPermanentFailure;

	public FailureTracker(IPermanentFailureConditions permanentFailureConditions, ITimeStampFactory timeStampFactory)
		: this(permanentFailureConditions, new FailureHistory(timeStampFactory))
	{
	}

	public FailureTracker(IPermanentFailureConditions permanentFailureConditions, IFailureHistory failureHistory)
		: this(permanentFailureConditions, new FailureHistoryAdapter(failureHistory))
	{
	}

	private FailureTracker(IPermanentFailureConditions permanentFailureConditions, IFailureHistory<object> failureHistory)
		: this(new FailureTracker<object, EventArgs, IFailureHistory<object>, IReadOnlyFailureHistory<object>>((IPermanentFailureConditions<IReadOnlyFailureHistory<object>>)(((object)permanentFailureConditions) ?? ((object)new PermanentFailureConditionsAdapter(permanentFailureConditions))), failureHistory))
	{
	}

	private FailureTracker(FailureTracker<object, EventArgs, IFailureHistory<object>, IReadOnlyFailureHistory<object>> failureTracker)
	{
		_failureTracker = failureTracker;
		_failureTracker.OnPermanentFailure += delegate(object sender, EventArgs e)
		{
			this.OnPermanentFailure?.Invoke(sender, e);
		};
	}

	public static FailureTracker TestOnly_CreateInjectedInstance(IPermanentFailureConditions permanentFailureConditions, ITimeStamp lastSuccessTimeStamp, ITimeStamp lastFailureTimeStamp)
	{
		return new FailureTracker(permanentFailureConditions, FailureHistory<object>.TestOnly_CreateInjectedInstance(lastSuccessTimeStamp, lastFailureTimeStamp));
	}

	public bool ShouldAttempt(IRetryPolicy retryPolicy)
	{
		return _failureTracker.ShouldAttempt((IRetryPolicy<IReadOnlyFailureHistory<object>>)(((object)retryPolicy) ?? ((object)new RetryPolicyAdapter(retryPolicy))));
	}

	public void NotifySuccess()
	{
		_failureTracker.NotifySuccess();
	}

	public void NotifyFailure()
	{
		_failureTracker.NotifyFailure(null, EventArgs.Empty);
	}

	public void NotifyInconclusive()
	{
		_failureTracker.NotifyInconclusive();
	}

	public void Reset()
	{
		_failureTracker.Reset();
	}

	public override string ToString()
	{
		return _failureTracker.ToString();
	}
}
