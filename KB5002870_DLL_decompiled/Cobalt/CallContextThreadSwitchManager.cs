using System;

namespace Cobalt;

public struct CallContextThreadSwitchManager : IDisposable
{
	private CallContext.Slot.PausedSlot _pausedSlot;

	public CallContext CallContext => _pausedSlot.CallContext;

	public static CallContextThreadSwitchManager Create()
	{
		CallContext.Slot.PausedSlot pausedSlot = CallContext.Slot.Current.Pause();
		return new CallContextThreadSwitchManager
		{
			_pausedSlot = pausedSlot
		};
	}

	public void Dispose()
	{
		CallContext.Slot.Current.Reset(_pausedSlot);
		_pausedSlot = CallContext.Slot.PausedSlot.Empty;
	}
}
