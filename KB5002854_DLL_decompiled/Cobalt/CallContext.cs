using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt;

public class CallContext
{
	public abstract class Slot
	{
		public struct PausedSlot
		{
			public static readonly PausedSlot Empty = new PausedSlot(null, 0);

			private readonly CallContext _callContext;

			private readonly int _activeEnsurersCount;

			public CallContext CallContext => _callContext;

			public int ActiveEnsurersCount => _activeEnsurersCount;

			public PausedSlot(CallContext callContext, int activeEnsurersCount)
			{
				_callContext = callContext;
				_activeEnsurersCount = activeEnsurersCount;
			}
		}

		public class Chain : Slot
		{
			private readonly Slot _firstSlot;

			private readonly Slot _secondSlot;

			public override bool IsAvailable
			{
				get
				{
					throw new InvalidOperationException("Calling IsAvailable on a Chain Slot? There shouldn't be a need for nested chains.");
				}
			}

			public override bool IsInUse
			{
				get
				{
					throw new InvalidOperationException("Calling IsInUse on a Chain Slot? There shouldn't be a need to do this.");
				}
			}

			protected override object Id => FirstAvailableSlot.Id;

			protected override int ActiveEnsurersCount
			{
				get
				{
					return FirstAvailableSlot.ActiveEnsurersCount;
				}
				set
				{
					FirstAvailableSlot.ActiveEnsurersCount = value;
				}
			}

			private Slot FirstAvailableSlot
			{
				get
				{
					if (_firstSlot.IsInUse)
					{
						return _firstSlot;
					}
					if (_secondSlot.IsInUse)
					{
						return _secondSlot;
					}
					if (_firstSlot.IsAvailable)
					{
						return _firstSlot;
					}
					if (_secondSlot.IsAvailable)
					{
						return _secondSlot;
					}
					throw new InvalidOperationException("No Slots available in the the Chain.");
				}
			}

			public static Chain Create(Slot first, Slot second)
			{
				return new Chain(first, second);
			}

			private Chain(Slot first, Slot second)
			{
				_firstSlot = first;
				_secondSlot = second;
			}

			protected override void OnSetCallContext(CallContext callContext)
			{
				FirstAvailableSlot.OnSetCallContext(callContext);
			}

			protected override void OnClearCallContext(CallContext callContext)
			{
				FirstAvailableSlot.OnClearCallContext(callContext);
			}

			public override CallContext GetCallContext()
			{
				return FirstAvailableSlot.GetCallContext();
			}

			public override string ToString()
			{
				return FirstAvailableSlot.ToString();
			}
		}

		private static Slot _current = new DefaultSlot();

		public static Slot Current
		{
			get
			{
				return _current;
			}
			set
			{
				_current = value;
			}
		}

		public abstract bool IsAvailable { get; }

		public abstract bool IsInUse { get; }

		protected abstract object Id { get; }

		protected abstract int ActiveEnsurersCount { get; set; }

		public Tuple<CallContext, bool> SetCallContext(CallContext callContext)
		{
			CallContext callContext2 = GetCallContext();
			int activeEnsurersCount = ActiveEnsurersCount;
			if (activeEnsurersCount == 0)
			{
				if (callContext2 != null)
				{
					throw new CatastrophicBugException("CallContextForCurrentThreadEnsurer ref count failure. Expected null.");
				}
				callContext = callContext ?? new CallContext();
				if (callContext._associatedSlotId != null)
				{
					throw new InvalidOperationException($"The specified CallContext is already associated with a Slot, token {callContext._associatedSlotId}. A CallContext cannot be associated with more than one Slot. Are you missing a call to Fork()?");
				}
				OnSetCallContext(callContext);
				callContext.OnSetInSlot(Id);
			}
			else
			{
				if (callContext2 == null)
				{
					throw new CatastrophicBugException("CallContextForCurrentThreadEnsurer ref count failure. Expected non-null.");
				}
				callContext = callContext ?? callContext2;
				if (!object.ReferenceEquals(callContext2, callContext))
				{
					throw new InvalidOperationException("Thread already has a context");
				}
			}
			ActiveEnsurersCount = checked(activeEnsurersCount + 1);
			return new Tuple<CallContext, bool>(callContext, ActiveEnsurersCount == 1);
		}

		public void UnsetCallContext(CallContext callContext)
		{
			if (callContext == null)
			{
				throw new ArgumentNullException("callContext");
			}
			CallContext callContext2 = GetCallContext();
			int activeEnsurersCount = ActiveEnsurersCount;
			if (!object.ReferenceEquals(callContext2, callContext))
			{
				throw new InvalidOperationException("CallContextForCurrentThreadEnsurer was not managed across thread transitions");
			}
			switch (activeEnsurersCount)
			{
			case 0:
				throw new CatastrophicBugException("CallContextForCurrentThreadEnsurer ref count failure (0 on CallContextForCurrentThreadEnsurer.Dispose)");
			case 1:
				ClearCallContext(callContext2);
				break;
			}
			ActiveEnsurersCount = checked(activeEnsurersCount - 1);
		}

		public PausedSlot Pause()
		{
			CallContext callContext = GetCallContext();
			int activeEnsurersCount = ActiveEnsurersCount;
			if (callContext == null && activeEnsurersCount > 0)
			{
				throw new InvalidOperationException($"Invalid CallContext.Slot state: CallContext is null, yet ActiveEnsurersCount is {activeEnsurersCount}");
			}
			PausedSlot result = new PausedSlot(callContext, activeEnsurersCount);
			if (callContext != null)
			{
				ClearCallContext(callContext);
			}
			ActiveEnsurersCount = 0;
			return result;
		}

		public void Reset(PausedSlot pausedSlot)
		{
			if (pausedSlot.CallContext != null)
			{
				if (GetCallContext() != null || ActiveEnsurersCount != 0)
				{
					throw new InvalidOperationException("CallContext was not managed across thread transitions");
				}
				SetCallContext(pausedSlot.CallContext);
				ActiveEnsurersCount = pausedSlot.ActiveEnsurersCount;
			}
		}

		protected abstract void OnSetCallContext(CallContext callContext);

		protected abstract void OnClearCallContext(CallContext callContext);

		public abstract CallContext GetCallContext();

		private void ClearCallContext(CallContext callContext)
		{
			if (!Id.Equals(callContext._associatedSlotId))
			{
				throw new InvalidOperationException($"The specified CallContext is associated with Slot {callContext._associatedSlotId}, not the current Slot {Id}.");
			}
			OnClearCallContext(callContext);
			callContext.OnClearedFromSlot();
		}
	}

	private readonly Dictionary<Type, ItemManagedStack> _stacks;

	private readonly ItemManagedStack<ComponentTracer> _componentTracer;

	private readonly ItemManagedStack<DateTimeNowOverride> _dateTimeNowOverride;

	private readonly ItemManagedStack<LogScope> _logScope;

	private readonly ItemManagedStack<PushContext> _pushContext;

	private readonly ItemManagedStack<PushExtendedGuidAllocator> _pushExtendedGuidAllocator;

	private readonly ItemManagedStack<PushGlobalGuidTable> _pushGlobalGuidTable;

	private readonly ItemManagedStack<PushIdNamespace> _pushIdNamespace;

	private readonly ItemManagedStack<PushLocalGuidTable> _pushLocalGuidTable;

	private readonly ItemManagedStack<ThreadTracer> _threadTracer;

	private readonly ItemManagedStack<ResourceMonitor> _resourceMonitor;

	private readonly ItemManagedStack<PushInstrumentationScope> _pushInstrumentationScope;

	private PropertyBagMultiplexer _propertyBagMultiplexer;

	private readonly Dictionary<Type, object> _objects;

	private readonly Dictionary<string, object> _dictionary;

	private object _associatedSlotId;

	public static CallContext Current => Slot.Current.GetCallContext();

	public static IDisposable Ensure()
	{
		return CallContextForCurrentThreadEnsurer.Create(null);
	}

	public static IDisposable Set(CallContext callContext)
	{
		return CallContextForCurrentThreadEnsurer.Create(callContext);
	}

	public static IDisposable Set(AsyncArgs asyncArgs)
	{
		if (asyncArgs == null || asyncArgs.CallContext == null)
		{
			return null;
		}
		return CallContextForCurrentThreadEnsurer.Create(asyncArgs.CallContext);
	}

	public static CallContextThreadSwitchManager PauseForThreadSwitch()
	{
		return CallContextThreadSwitchManager.Create();
	}

	public CallContext()
	{
		_stacks = new Dictionary<Type, ItemManagedStack>();
		_objects = new Dictionary<Type, object>();
		_dictionary = new Dictionary<string, object>();
		_componentTracer = new ItemManagedStack<ComponentTracer>();
		_dateTimeNowOverride = new ItemManagedStack<DateTimeNowOverride>();
		_logScope = new ItemManagedStack<LogScope>();
		_pushContext = new ItemManagedStack<PushContext>();
		_pushExtendedGuidAllocator = new ItemManagedStack<PushExtendedGuidAllocator>();
		_pushGlobalGuidTable = new ItemManagedStack<PushGlobalGuidTable>();
		_pushIdNamespace = new ItemManagedStack<PushIdNamespace>();
		_pushLocalGuidTable = new ItemManagedStack<PushLocalGuidTable>();
		_threadTracer = new ItemManagedStack<ThreadTracer>();
		_resourceMonitor = new ItemManagedStack<ResourceMonitor>();
		_pushInstrumentationScope = new ItemManagedStack<PushInstrumentationScope>();
	}

	public CallContext Fork()
	{
		return new CallContext(this);
	}

	public ItemManagedStack<T> GetStack<T>() where T : StackItem<T>
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(ComponentTracer))
		{
			return (ItemManagedStack<T>)(object)_componentTracer;
		}
		if (typeFromHandle == typeof(DateTimeNowOverride))
		{
			return (ItemManagedStack<T>)(object)_dateTimeNowOverride;
		}
		if (typeFromHandle == typeof(LogScope))
		{
			return (ItemManagedStack<T>)(object)_logScope;
		}
		if (typeFromHandle == typeof(PushContext))
		{
			return (ItemManagedStack<T>)(object)_pushContext;
		}
		if (typeFromHandle == typeof(PushExtendedGuidAllocator))
		{
			return (ItemManagedStack<T>)(object)_pushExtendedGuidAllocator;
		}
		if (typeFromHandle == typeof(PushGlobalGuidTable))
		{
			return (ItemManagedStack<T>)(object)_pushGlobalGuidTable;
		}
		if (typeFromHandle == typeof(PushIdNamespace))
		{
			return (ItemManagedStack<T>)(object)_pushIdNamespace;
		}
		if (typeFromHandle == typeof(PushLocalGuidTable))
		{
			return (ItemManagedStack<T>)(object)_pushLocalGuidTable;
		}
		if (typeFromHandle == typeof(ThreadTracer))
		{
			return (ItemManagedStack<T>)(object)_threadTracer;
		}
		if (typeFromHandle == typeof(ResourceMonitor))
		{
			return (ItemManagedStack<T>)(object)_resourceMonitor;
		}
		if (typeFromHandle == typeof(PushInstrumentationScope))
		{
			return (ItemManagedStack<T>)(object)_pushInstrumentationScope;
		}
		if (!_stacks.TryGetValue(typeFromHandle, out var value))
		{
			value = new ItemManagedStack<T>();
			_stacks.Add(typeof(T), value);
		}
		return (ItemManagedStack<T>)value;
	}

	public T GetObject<T>() where T : class
	{
		if (typeof(T) == typeof(PropertyBagMultiplexer))
		{
			return (T)(object)_propertyBagMultiplexer;
		}
		if (_objects.TryGetValue(typeof(T), out var value))
		{
			if (!(value is T result))
			{
				throw new ShipAssertFailedException();
			}
			return result;
		}
		return null;
	}

	public void SetObject(string key, object obj)
	{
		_dictionary[key] = obj;
	}

	public T GetObject<T>(string key)
	{
		if (!_dictionary.TryGetValue(key, out var value))
		{
			return default(T);
		}
		if (!(value is T))
		{
			throw new ShipAssertFailedException();
		}
		return (T)value;
	}

	public void SetObject<T>(T t) where T : class
	{
		if (t is PropertyBagMultiplexer propertyBagMultiplexer)
		{
			_propertyBagMultiplexer = propertyBagMultiplexer;
		}
		else
		{
			_objects[typeof(T)] = t;
		}
	}

	public void DisposeObject(string key)
	{
		if (_dictionary.TryGetValue(key, out var value))
		{
			if (value is IDisposable disposable)
			{
				disposable.Dispose();
			}
			_dictionary.Remove(key);
		}
	}

	private CallContext(CallContext source)
	{
		_stacks = source._stacks.ToDictionary((KeyValuePair<Type, ItemManagedStack> kv) => kv.Key, (KeyValuePair<Type, ItemManagedStack> kv) => (ItemManagedStack)kv.Value.Clone());
		_objects = new Dictionary<Type, object>();
		_dictionary = new Dictionary<string, object>();
		_componentTracer = source._componentTracer.CloneStack();
		_dateTimeNowOverride = source._dateTimeNowOverride.CloneStack();
		_logScope = source._logScope.CloneStack();
		_pushContext = source._pushContext.CloneStack();
		_pushExtendedGuidAllocator = source._pushExtendedGuidAllocator.CloneStack();
		_pushGlobalGuidTable = source._pushGlobalGuidTable.CloneStack();
		_pushIdNamespace = source._pushIdNamespace.CloneStack();
		_pushLocalGuidTable = source._pushLocalGuidTable.CloneStack();
		_threadTracer = source._threadTracer.CloneStack();
		_resourceMonitor = source._resourceMonitor.CloneStack();
		_pushInstrumentationScope = source._pushInstrumentationScope.CloneStack();
	}

	private void OnClearedFromSlot()
	{
		_associatedSlotId = null;
		foreach (ResourceMonitor item in _resourceMonitor)
		{
			item.PauseForThreadSwitch();
		}
	}

	private void OnSetInSlot(object slotId)
	{
		_associatedSlotId = slotId;
		foreach (ResourceMonitor item in _resourceMonitor)
		{
			item.ResumeAfterThreadSwitch();
		}
	}
}
