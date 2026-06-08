using System;

namespace Cobalt;

public sealed class DisposalCallBack : IDisposable
{
	private Action _onDispose;

	public DisposalCallBack(Action onDispose)
	{
		_onDispose = onDispose;
	}

	public void Dispose()
	{
		if (_onDispose != null)
		{
			_onDispose();
		}
		_onDispose = null;
	}
}
