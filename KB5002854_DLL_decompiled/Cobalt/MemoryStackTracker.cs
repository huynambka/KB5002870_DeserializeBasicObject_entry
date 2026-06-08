using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt;

public sealed class MemoryStackTracker
{
	public enum Result
	{
		DisableUntilAllStackFramesRemoved,
		DisableCompletely,
		ContinueTracking
	}

	public delegate void Callback(int entryCount, IList<object[]> values, out Result result);

	private sealed class StackContext : PushToCallContext<StackContext>
	{
		private readonly MemoryStackTracker _tracker;

		private readonly int _entryCount;

		private Result _state = Result.ContinueTracking;

		private readonly object[] _data;

		public StackContext(MemoryStackTracker tracker, object[] data)
		{
			_tracker = tracker;
			if (_tracker._disabled || (base.Previous != null && base.Previous._state == Result.DisableUntilAllStackFramesRemoved))
			{
				_state = ((base.Previous == null) ? Result.DisableCompletely : base.Previous._state);
				return;
			}
			_data = data;
			_state = ((base.Previous != null) ? base.Previous._state : Result.ContinueTracking);
			_entryCount = ((base.Previous == null) ? 1 : checked(base.Previous._entryCount + 1));
		}

		private StackContext(MemoryStackTracker tracker, object[] data, int entryCount, Result state)
		{
			_tracker = tracker;
			_data = data;
			_entryCount = entryCount;
			_state = state;
		}

		private void DisableUntilCallStackEmpty()
		{
			_state = Result.DisableUntilAllStackFramesRemoved;
			StackContext previous = base.Previous;
			while (previous != null && previous._state != Result.DisableUntilAllStackFramesRemoved)
			{
				previous._state = Result.DisableUntilAllStackFramesRemoved;
				previous = previous.Previous;
			}
		}

		public void CheckCondition()
		{
			if (_tracker._disabled || (base.Previous != null && base.Previous._state == Result.DisableUntilAllStackFramesRemoved) || _entryCount < _tracker._maxEntries)
			{
				return;
			}
			Result result = Result.DisableUntilAllStackFramesRemoved;
			IList<object[]> listOfValues = GetListOfValues();
			try
			{
				_tracker._callback(_entryCount, listOfValues, out result);
			}
			finally
			{
				switch (result)
				{
				case Result.DisableUntilAllStackFramesRemoved:
					DisableUntilCallStackEmpty();
					break;
				case Result.DisableCompletely:
					_tracker._disabled = true;
					break;
				}
				_state = result;
			}
		}

		public override StackItem<StackContext> Clone(ItemManagedStack<StackContext> stack)
		{
			return new StackContext(_tracker, _data, _entryCount, _state);
		}

		private IList<object[]> GetListOfValues()
		{
			List<object[]> list = new List<object[]>();
			for (StackContext stackContext = this; stackContext != null; stackContext = stackContext.Previous)
			{
				list.Add(stackContext._data);
			}
			list.Reverse();
			return list;
		}
	}

	private readonly Callback _callback;

	private readonly int _maxEntries;

	private volatile bool _disabled;

	public MemoryStackTracker(int maxEntries, Callback callback)
	{
		_callback = callback;
		_maxEntries = maxEntries;
	}

	public IDisposable TrackFrame()
	{
		return new StackContext(this, new object[0]);
	}

	public IDisposable TrackFrame(params object[] values)
	{
		return new StackContext(this, values);
	}

	public void CheckCondition()
	{
		CallContext.Current?.GetStack<StackContext>().Top?.CheckCondition();
	}
}
