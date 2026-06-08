using System;

namespace Cobalt;

public struct CallContextForCurrentThreadEnsurer : IDisposable
{
	private bool _isSet;

	private CallContext _callContext;

	private bool _wasFirst;

	public static CallContextForCurrentThreadEnsurer Create(CallContext callContext)
	{
		CallContextForCurrentThreadEnsurer result = default(CallContextForCurrentThreadEnsurer);
		Tuple<CallContext, bool> tuple = CallContext.Slot.Current.SetCallContext(callContext);
		result._callContext = tuple.Item1;
		result._wasFirst = tuple.Item2;
		result._isSet = true;
		if (result._wasFirst)
		{
			Context.Global.HostServices.OnBeginCallContext(result._callContext);
		}
		return result;
	}

	public void Dispose()
	{
		if (_isSet)
		{
			if (_wasFirst)
			{
				Context.Global.HostServices.OnEndCallContext(_callContext);
			}
			CallContext.Slot.Current.UnsetCallContext(_callContext);
			_callContext = null;
			_isSet = false;
		}
	}
}
