using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Library;

public sealed class OnDisposeActionManager : IDisposable
{
	private List<Action> _actionsToPerformOnDispose;

	public OnDisposeActionManager(params Action[] actions)
	{
		_actionsToPerformOnDispose = new List<Action>(actions);
	}

	public void Add(Action onDisposeAction)
	{
		_actionsToPerformOnDispose.Add(onDisposeAction);
	}

	public void Add(IDisposable disposable)
	{
		Add(delegate
		{
			disposable.Dispose();
		});
	}

	public void Dispose()
	{
		if (_actionsToPerformOnDispose.Count == 1)
		{
			try
			{
				_actionsToPerformOnDispose[0]();
				return;
			}
			finally
			{
				_actionsToPerformOnDispose.Clear();
			}
		}
		try
		{
			List<Exception> list = new List<Exception>();
			foreach (Action item2 in _actionsToPerformOnDispose)
			{
				try
				{
					item2();
				}
				catch (Exception item)
				{
					list.Add(item);
				}
			}
			if (list.Count == 1)
			{
				throw list.First();
			}
			if (list.Count > 1)
			{
				throw new AggregateException(list);
			}
		}
		finally
		{
			_actionsToPerformOnDispose.Clear();
		}
	}
}
