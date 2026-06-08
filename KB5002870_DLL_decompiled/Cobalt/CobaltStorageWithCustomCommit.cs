using System;
using System.Collections.Generic;
using Cobalt.BlobStorage;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class CobaltStorageWithCustomCommit : RoutedCobaltStorage
{
	private readonly Dictionary<ScopePath, CobaltStorage> _cobaltStorages;

	protected CobaltStorageWithCustomCommit()
	{
		_cobaltStorages = new Dictionary<ScopePath, CobaltStorage>();
	}

	protected override CobaltStorage GetCobaltStorageForPath(ScopePath path)
	{
		if (!_cobaltStorages.TryGetValue(path, out var value))
		{
			if (!ShouldBuffer(path))
			{
				value = new CobaltStorageOnHostBlobStore(path, GetHostBlobStore(path), 0uL);
			}
			else
			{
				HostBlobStore hostBlobStore = GetHostBlobStore(path);
				WriteBufferedCobaltStorageOnHostBlobStore writeBufferedCobaltStorageOnHostBlobStore = WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, hostBlobStore);
				writeBufferedCobaltStorageOnHostBlobStore.CommitEvent += CobaltStorageOnCommitEvent;
				value = writeBufferedCobaltStorageOnHostBlobStore;
			}
			_cobaltStorages.Add(path, value);
		}
		return value;
	}

	private void CobaltStorageOnCommitEvent(object sender, EventArgs eventArgs)
	{
		Commit((WriteBufferedCobaltStorageOnHostBlobStore)sender);
	}

	private void Commit(WriteBufferedCobaltStorageOnHostBlobStore bufferedCobaltStorage)
	{
		if (bufferedCobaltStorage.GetBufferedUpdateOptions().TransactionContext == TransactionContext.MultiSession)
		{
			bufferedCobaltStorage.CommitBufferedChanges();
			return;
		}
		bufferedCobaltStorage.CommitEvent -= CobaltStorageOnCommitEvent;
		DoCommit(bufferedCobaltStorage);
	}

	protected abstract HostBlobStore GetHostBlobStore(ScopePath path);

	protected virtual bool ShouldBuffer(ScopePath path)
	{
		return false;
	}

	protected abstract void DoCommit(WriteBufferedCobaltStorageOnHostBlobStore bufferedCobaltStorage);
}
