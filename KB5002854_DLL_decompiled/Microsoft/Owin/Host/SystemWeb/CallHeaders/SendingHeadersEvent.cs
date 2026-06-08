using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Owin.Host.SystemWeb.CallHeaders;

internal class SendingHeadersEvent
{
	private IList<Tuple<Action<object>, object>> _callbacks = new List<Tuple<Action<object>, object>>();

	internal void Register(Action<object> callback, object state)
	{
		if (_callbacks == null)
		{
			throw new InvalidOperationException(Resources.Exception_CannotRegisterAfterHeadersSent);
		}
		_callbacks.Add(new Tuple<Action<object>, object>(callback, state));
	}

	internal void Fire()
	{
		IList<Tuple<Action<object>, object>> list = Interlocked.Exchange(ref _callbacks, null);
		if (list != null)
		{
			int count = list.Count;
			for (int i = 0; i != count; i++)
			{
				Tuple<Action<object>, object> tuple = list[count - i - 1];
				tuple.Item1(tuple.Item2);
			}
		}
	}
}
