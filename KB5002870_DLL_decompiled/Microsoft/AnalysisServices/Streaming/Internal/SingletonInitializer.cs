using System;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal class SingletonInitializer
{
	private enum State
	{
		Uninitialized,
		Canceled,
		Initializing,
		Initialized
	}

	private Lazy<bool> isInitialized;

	private Action initializer;

	private int state;

	public bool IsInitialized => state == 3;

	public SingletonInitializer(Action initializer)
	{
		this.initializer = initializer;
		isInitialized = new Lazy<bool>(Initialize);
		state = 0;
	}

	public void Cancel()
	{
		SetState(State.Canceled, State.Uninitialized, out var oldState);
		if (oldState == State.Initializing)
		{
			EnsureInitialized();
		}
	}

	public void EnsureInitialized()
	{
		SetState(State.Initializing, State.Uninitialized, out var oldState);
		if (oldState == State.Uninitialized || oldState == State.Initializing)
		{
			_ = isInitialized.Value;
		}
	}

	private bool Initialize()
	{
		initializer();
		Thread.VolatileWrite(ref state, 3);
		return true;
	}

	private void SetState(State newState, State currentState, out State oldState)
	{
		int num = Interlocked.CompareExchange(ref state, (int)newState, (int)currentState);
		oldState = (State)num;
	}
}
