using System;
using System.Linq;

namespace Cobalt.Base;

public sealed class DisposablesManager : IDisposable
{
	private class DisposeAndRecreator : IDisposable
	{
		private DisposablesManager _disposablesManager;

		public DisposeAndRecreator(DisposablesManager disposablesManager)
		{
			_disposablesManager = disposablesManager;
			_disposablesManager.DisposeDisposables();
		}

		public void Dispose()
		{
			if (_disposablesManager != null)
			{
				_disposablesManager.CreateDisposables();
			}
			_disposablesManager = null;
		}
	}

	private readonly Func<IDisposable>[] _disposableCreators;

	private IDisposable[] _disposables;

	public DisposablesManager(params Func<IDisposable>[] disposableCreators)
	{
		_disposableCreators = disposableCreators;
		CreateDisposables();
	}

	public IDisposable DisposeAndRecreate()
	{
		return new DisposeAndRecreator(this);
	}

	public void Dispose()
	{
		DisposeDisposables();
	}

	private void CreateDisposables()
	{
		_disposables = _disposableCreators.Select((Func<IDisposable> x) => x()).ToArray();
	}

	private void DisposeDisposables()
	{
		if (_disposables != null)
		{
			IDisposable[] disposables = _disposables;
			foreach (IDisposable disposable in disposables)
			{
				disposable.Dispose();
			}
			_disposables = null;
		}
	}
}
