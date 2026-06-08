using System;
using System.Collections.Generic;
using System.Threading;

namespace Cobalt.ProgressReporting;

public class ProgressBase : Progress
{
	private string _name = string.Empty;

	private string _descriptiveProgress = string.Empty;

	private ProgressState _state;

	private volatile uint _absoluteWorkDone;

	private ProgressBase _parent;

	private readonly uint _childWork;

	private uint _childWorkDone;

	private readonly List<ProgressBase> _childProgresses = new List<ProgressBase>();

	private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	public override ProgressState State => _state;

	public override string Name => _name;

	public override string DescriptiveProgress
	{
		get
		{
			return _descriptiveProgress;
		}
		set
		{
			_descriptiveProgress = value;
			OnDescriptiveProgressChange(this);
		}
	}

	public override IWorkValue WorkDone
	{
		get
		{
			return new AbsoluteWorkValue(_absoluteWorkDone);
		}
		set
		{
			EnsureStarted();
			try
			{
				_lock.EnterWriteLock();
				SetAbsoluteWorkDone(value.GetAbsoluteValue());
			}
			finally
			{
				_lock.ExitWriteLock();
			}
			OnWorkDoneChange(this);
		}
	}

	public override Progress Parent => _parent;

	public override IEnumerable<Progress> Children
	{
		get
		{
			try
			{
				_lock.EnterReadLock();
				return _childProgresses.ToArray();
			}
			finally
			{
				_lock.ExitReadLock();
			}
		}
	}

	public override int CountOfChildren
	{
		get
		{
			try
			{
				_lock.EnterReadLock();
				return _childProgresses.Count;
			}
			finally
			{
				_lock.ExitReadLock();
			}
		}
	}

	public override void SetName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentOutOfRangeException("name", "Name cannot be blank");
		}
		if (_state == ProgressState.NotStarted && string.IsNullOrWhiteSpace(_name))
		{
			_name = name;
		}
	}

	public override void AddWorkDone(IWorkValue work)
	{
		EnsureStarted();
		checked
		{
			try
			{
				_lock.EnterWriteLock();
				if (unchecked((ulong)_absoluteWorkDone) + unchecked((ulong)work.GetAbsoluteValue()) > uint.MaxValue)
				{
					SetAbsoluteWorkDone(uint.MaxValue);
				}
				else
				{
					SetAbsoluteWorkDone(_absoluteWorkDone + work.GetAbsoluteValue());
				}
			}
			finally
			{
				_lock.ExitWriteLock();
			}
			OnWorkDoneChange(this);
		}
	}

	public override void Tickle()
	{
		if (_state != ProgressState.Done)
		{
			EnsureStarted();
		}
	}

	public override void Done()
	{
		if (_state == ProgressState.Done)
		{
			return;
		}
		EnsureStarted();
		ProgressBase progressBase = null;
		try
		{
			_lock.EnterWriteLock();
			SetAbsoluteWorkDone(uint.MaxValue);
			_state = ProgressState.Done;
			if (_parent != null)
			{
				if (!_parent._childProgresses.Contains(this))
				{
					throw new InvalidOperationException("Parent/child nesting error");
				}
				_parent._childProgresses.Remove(this);
				progressBase = _parent;
				_parent = null;
			}
		}
		finally
		{
			_lock.ExitWriteLock();
		}
		OnWorkDoneChange(this);
		OnDone(this);
		progressBase?.OnChildHierarchyChange(this);
	}

	public override Progress CreateChildProgress(IWorkValue childWork, string childName = null)
	{
		EnsureStarted();
		ProgressBase progressBase;
		try
		{
			_lock.EnterWriteLock();
			progressBase = CreateChildInternal(this, childWork);
			progressBase.CancellationToken = base.CancellationToken;
			if (childName != null)
			{
				progressBase.SetName(childName);
			}
		}
		finally
		{
			_lock.ExitWriteLock();
		}
		OnChildHierarchyChange(this);
		return progressBase;
	}

	protected override void OnStart(Progress sender)
	{
		base.OnStart(sender);
	}

	protected override void OnWorkDoneChange(Progress sender)
	{
		base.OnWorkDoneChange(sender);
	}

	protected override void OnDescriptiveProgressChange(Progress sender)
	{
		base.OnDescriptiveProgressChange(sender);
	}

	protected override void OnChildHierarchyChange(Progress sender)
	{
		base.OnChildHierarchyChange(sender);
	}

	protected override void OnDone(Progress sender)
	{
		base.OnDone(sender);
	}

	protected virtual ProgressBase CreateChildInternal(ProgressBase parent, IWorkValue childWork)
	{
		return new ProgressBase(parent, childWork);
	}

	public ProgressBase(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentOutOfRangeException("name", "Name cannot be blank");
		}
		_name = name;
	}

	protected ProgressBase(ProgressBase parent, IWorkValue childWork)
	{
		if (parent == null)
		{
			throw new ArgumentNullException();
		}
		if (parent._childProgresses.Contains(this))
		{
			throw new InvalidOperationException("Parent should not yet have been added parent's child list");
		}
		_parent = parent;
		_parent._childProgresses.Add(this);
		_childWork = childWork.GetAbsoluteValue();
		_childWorkDone = 0u;
		_state = ProgressState.NotStarted;
	}

	private void EnsureStarted()
	{
		if (_state == ProgressState.NotStarted)
		{
			_state = ProgressState.Started;
			OnStart(this);
		}
	}

	private void SetAbsoluteWorkDone(uint value)
	{
		if (_state == ProgressState.Done)
		{
			throw new InvalidOperationException("Progress has finished");
		}
		if (value <= _absoluteWorkDone)
		{
			return;
		}
		_state = ProgressState.Started;
		_absoluteWorkDone = value;
		checked
		{
			if (_parent != null)
			{
				uint num = (uint)unchecked(checked(unchecked((ulong)_absoluteWorkDone) * unchecked((ulong)_childWork)) / uint.MaxValue);
				if (num > _childWorkDone)
				{
					_parent.AddWorkDone(new AbsoluteWorkValue(num - _childWorkDone));
					_childWorkDone = num;
				}
			}
		}
	}
}
