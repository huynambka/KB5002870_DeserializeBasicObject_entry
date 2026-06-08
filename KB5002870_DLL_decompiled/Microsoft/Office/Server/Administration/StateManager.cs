using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

internal class StateManager : IDisposable
{
	private static readonly object StateManagerKey = typeof(StateManager);

	private HttpContext _context;

	private Dictionary<StateKey, StateData> _items = new Dictionary<StateKey, StateData>();

	private bool disposed;

	internal static StateManager Current => GetManager(HttpContext.Current);

	internal static bool CanIssueNewSession
	{
		get
		{
			StateService service = StateService.GetService(SPFarm.Local);
			if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1718891831u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.CanIssueNewSession() Unable to find StateService");
				return false;
			}
			StateServiceApplicationProxy defaultProxy = StateServiceApplicationProxy.GetDefaultProxy();
			if ((SPPersistedObject)(object)defaultProxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1651323000u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.CanIssueNewSession() Unable to find proxy");
				return false;
			}
			return defaultProxy.CanIssueNewSession;
		}
	}

	internal static StateManager GetManager(HttpContext context)
	{
		if (context == null)
		{
			ULS.SendTraceTag(1651322981u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateManager.GetManager() No context");
			throw new ArgumentNullException("context");
		}
		if (!HasManager(context))
		{
			context.Items[StateManagerKey] = new StateManager(context);
		}
		return (StateManager)context.Items[StateManagerKey];
	}

	internal static bool HasManager(HttpContext context)
	{
		if (context.Items.Contains(StateManagerKey))
		{
			return !((StateManager)context.Items[StateManagerKey]).disposed;
		}
		return false;
	}

	private StateManager(HttpContext context)
	{
		_context = context;
	}

	internal void CreateState(StateKey key, byte[] state, int timeout)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322982u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.CreateState() No key");
			throw new ArgumentNullException("key");
		}
		if (state == null)
		{
			ULS.SendTraceTag(1651322983u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.CreateState() No state ({0}", key.ToString());
			throw new ArgumentNullException("state");
		}
		if (timeout < 1)
		{
			ULS.SendTraceTag(1651322984u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.CreateState() Invalid timeout {0} ({1})", timeout, key.ToString());
			throw new ArgumentException("timeout");
		}
		if (_items.ContainsKey(key))
		{
			ULS.SendTraceTag(1651322985u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.CreateState() State already exists ({0}", key.ToString());
			throw new StateServiceLocalizedException();
		}
		StateSqlSession.SetAndReleaseItemBytesExclusive(key, state, timeout, 0, newItem: true);
	}

	internal void UpdateState(StateKey key, byte[] state, int timeout)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322986u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.UpdateState() No key");
			throw new ArgumentNullException("key");
		}
		if (state == null)
		{
			ULS.SendTraceTag(1651322987u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.UpdateState() No state ({0}", key.ToString());
			throw new ArgumentNullException("state");
		}
		if (timeout < 1)
		{
			ULS.SendTraceTag(1651322988u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.UpdateState() Invalid timeout {0} ({1})", timeout, key.ToString());
			throw new ArgumentException("timeout");
		}
		if (!_items.TryGetValue(key, out var value))
		{
			ULS.SendTraceTag(946562666u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "Key {0} is being updated without a previous get; this requires an extraneous sproc call.", key.ToString());
			GetState(key);
			if (!_items.TryGetValue(key, out value))
			{
				ULS.SendTraceTag(1651322989u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.UpdateState() State does not exists ({0}", key.ToString());
				throw new StateServiceLocalizedException();
			}
		}
		try
		{
			StateSqlSession.SetAndReleaseItemBytesExclusive(key, state, timeout, value.LockId, newItem: false);
		}
		finally
		{
			_items.Remove(key);
		}
	}

	internal void RefreshState(StateKey key)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322990u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.RefreshState() No key");
			throw new ArgumentNullException("key");
		}
		StateSqlSession.ResetItemTimeout(key);
	}

	internal void ReleaseState(StateKey key)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322991u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.ReleaseState() No key");
			throw new ArgumentNullException("key");
		}
		if (!_items.TryGetValue(key, out var value))
		{
			ULS.SendTraceTag(1651322992u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.ReleaseState() No lock data");
			throw new StateServiceLocalizedException();
		}
		try
		{
			StateSqlSession.ReleaseItemBytesExclusive(key, value.LockId);
		}
		finally
		{
			_items.Remove(key);
		}
	}

	private void ReleaseLockedStates()
	{
		StateKey[] array = new StateKey[_items.Count];
		_items.Keys.CopyTo(array, 0);
		StateKey[] array2 = array;
		foreach (StateKey stateKey in array2)
		{
			ULS.SendTraceTag(946562669u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "Releasing the exclusive lock on state data id {0}.", stateKey.ToString());
			try
			{
				ReleaseState(stateKey);
			}
			catch (StateServiceLocalizedException ex)
			{
				ULS.SendTraceTag(946562671u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "An exception was caught while releasing all locked states (key={0}): {1}:{2} ({3})", stateKey.ToString(), ex.GetType().ToString(), ex.Message, ex.StackTrace.ToString());
			}
		}
	}

	internal void DeleteState(StateKey key)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322993u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.DeleteState() No key");
			throw new ArgumentNullException("key");
		}
		if (!_items.TryGetValue(key, out var value))
		{
			ULS.SendTraceTag(946562672u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "Key {0} is being deleted without a previous get; this requires an extraneous sproc call.", key.ToString());
			GetState(key);
			if (!_items.TryGetValue(key, out value))
			{
				ULS.SendTraceTag(1651322994u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.DeleteState() State service does not have data");
				throw new StateServiceLocalizedException();
			}
		}
		try
		{
			StateSqlSession.RemoveItemBytes(key, value.LockId);
		}
		finally
		{
			_items.Remove(key);
		}
	}

	internal byte[] GetState(StateKey key)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322995u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.GetState() No key");
			throw new ArgumentNullException("key");
		}
		if (!_items.TryGetValue(key, out var value))
		{
			bool locked;
			TimeSpan lockAgeInSeconds;
			int lockId;
			byte[] itemBytes = StateSqlSession.GetItemBytes(key, obtainLock: true, out locked, out lockAgeInSeconds, out lockId);
			if (locked)
			{
				ULS.SendTraceTag(1651322996u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Unexpected, "StateManager.GetState() Locked data ({0})", key.Id.ToString());
				throw new StateServiceLocalizedException();
			}
			if (itemBytes == null)
			{
				ULS.SendTraceTag(1651322997u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.GetState() No data ({0})", key.Id.ToString());
				throw new StateServiceLocalizedException();
			}
			value = (_items[key] = new StateData(key, lockId, itemBytes));
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2402379u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateManager.GetState() Data cached ({0}) - Length: {1}", key.Id.ToString(), (value.Bytes != null) ? value.Bytes.Length.ToString(CultureInfo.InvariantCulture) : "<null object>");
		}
		return value.Bytes;
	}

	internal byte[] PeekState(StateKey key)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651322998u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateManager.PeekState() No key");
			throw new ArgumentNullException("key");
		}
		if (!_items.TryGetValue(key, out var value))
		{
			bool locked;
			TimeSpan lockAgeInSeconds;
			int lockId;
			byte[] itemBytes = StateSqlSession.GetItemBytes(key, obtainLock: false, out locked, out lockAgeInSeconds, out lockId);
			if (locked)
			{
				ULS.SendTraceTag(1651322999u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Unexpected, "StateManager.PeekState() Data locked ({0})", key.Id.ToString());
				throw new StateServiceLocalizedException();
			}
			return itemBytes;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2402380u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateManager.PeekState() Data cached ({0}) - Length: {1}", key.Id.ToString(), (value.Bytes != null) ? value.Bytes.Length.ToString(CultureInfo.InvariantCulture) : "<null object>");
		}
		return value.Bytes;
	}

	~StateManager()
	{
		Dispose(isGC: true);
	}

	void IDisposable.Dispose()
	{
		Dispose(isGC: false);
	}

	private void Dispose(bool isGC)
	{
		if (!disposed)
		{
			if (isGC)
			{
				ULS.SendTraceTag(1684300336u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "The Garbage Collector is calling Dispose on a StateManager that was not previously disposed corretly by the StateModule. (Count={0})", _items.Count);
			}
			else
			{
				ULS.SendTraceTag(946562675u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "The StateManager is disposing and calling ReleaseLockedStates() (Count={0})", _items.Count);
				ReleaseLockedStates();
			}
			disposed = true;
		}
	}
}
