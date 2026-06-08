using Cobalt.Base.IO;

namespace Cobalt;

public abstract class BinaryObjectNode : BasicObjectNode
{
	private bool _needToLoad;

	private Atom _loadedData;

	private Atom _pendingChanges;

	private AtomBuilderFromExistingAtom _atomBuilderPendingChanges;

	public Bytes DataForRead
	{
		get
		{
			if (_atomBuilderPendingChanges != null)
			{
				return new ReadOnlyBytes(_atomBuilderPendingChanges.Bytes);
			}
			if (_pendingChanges != null)
			{
				return _pendingChanges;
			}
			return LoadedData;
		}
	}

	public Bytes DataForWrite
	{
		get
		{
			EnsureAtomBuilder();
			return new ReadOnlyBytes(_atomBuilderPendingChanges.Bytes, allowDataWrites: true);
		}
	}

	public Atom LoadedData
	{
		get
		{
			if (_needToLoad)
			{
				if (base.PersistedObjectLoadState == null || !base.PersistedObjectLoadState.TryGetDataForPartition(PartitionId.Default, out _loadedData))
				{
					_loadedData = Atom.Empty;
				}
				_needToLoad = false;
			}
			return _loadedData;
		}
	}

	public bool IsDataLoaded
	{
		get
		{
			if (_atomBuilderPendingChanges == null && _pendingChanges == null && _needToLoad)
			{
				return !base.PersistedObjectLoadState.HasIncompleteState;
			}
			return true;
		}
	}

	protected BinaryObjectNode(ObjectId objectId)
		: base(objectId)
	{
		_loadedData = Atom.Empty;
	}

	public void WriteData(Bytes data)
	{
		if (data is Atom)
		{
			_pendingChanges = (Atom)data;
			_atomBuilderPendingChanges = null;
		}
		else
		{
			EnsureAtomBuilder();
			_atomBuilderPendingChanges.Bytes.SetLength(data.Length);
			data.CopyTo(_atomBuilderPendingChanges.Bytes);
		}
	}

	public void SetSize(ulong size)
	{
		EnsureAtomBuilder();
		_atomBuilderPendingChanges.Bytes.SetLength(checked((long)size));
	}

	public override void OnLoadObject(ObjectLoadState objectLoadState)
	{
		_needToLoad = true;
		_pendingChanges = null;
		_atomBuilderPendingChanges = null;
	}

	public sealed override void OnSaveObject(ObjectSaveState objectSaveState)
	{
		if (_atomBuilderPendingChanges != null)
		{
			_pendingChanges = _atomBuilderPendingChanges.FinishBuild();
			_atomBuilderPendingChanges = null;
		}
		if (_pendingChanges != null)
		{
			objectSaveState.SetDataForPartition(PartitionId.Default, _pendingChanges);
		}
	}

	public sealed override void OnClearDirtyState()
	{
		if (_pendingChanges != null)
		{
			_loadedData = _pendingChanges;
		}
		_pendingChanges = null;
		_atomBuilderPendingChanges = null;
	}

	private void EnsureAtomBuilder()
	{
		if (_atomBuilderPendingChanges == null)
		{
			Atom initialState = _pendingChanges ?? LoadedData;
			_atomBuilderPendingChanges = new AtomBuilderFromExistingAtom(initialState);
			SetDirty();
		}
	}
}
