using System;
using Cobalt.BlobStorage;
using Cobalt.StreamStorage;

namespace Cobalt;

public class WriteBufferedCobaltStorageOnHostBlobStore : CobaltStorageOnHostBlobStore
{
	private readonly HostBlobStoreCommitBuffer _commitBuffer;

	public HostBlobStore HostBlobStore => _commitBuffer.BaseStore;

	public HostBlobStore HostBlobStorePreChanges => _commitBuffer.BaseStore;

	public event EventHandler<EventArgs> CommitEvent;

	public static WriteBufferedCobaltStorageOnHostBlobStore Create(ScopePath streamScope, HostBlobStore hostBlobStore)
	{
		HostBlobStoreCommitBuffer commitBuffer = new HostBlobStoreCommitBuffer(hostBlobStore);
		return new WriteBufferedCobaltStorageOnHostBlobStore(streamScope, commitBuffer);
	}

	private WriteBufferedCobaltStorageOnHostBlobStore(ScopePath streamScope, HostBlobStoreCommitBuffer commitBuffer)
		: base(streamScope, commitBuffer, 0uL)
	{
		_commitBuffer = commitBuffer;
		_commitBuffer.CommitEvent += CommitBufferOnCommitEvent;
	}

	protected virtual void OnCommit()
	{
		if (_commitBuffer.HasBufferedChanges && this.CommitEvent != null)
		{
			this.CommitEvent(this, EventArgs.Empty);
		}
	}

	public HostBlobStoreUpdateState GetBufferedChanges()
	{
		return _commitBuffer.GetCommitBufferUpdateState();
	}

	public StoreUpdateOptions GetBufferedUpdateOptions()
	{
		return _commitBuffer.CommitBufferUpdateOptions;
	}

	public void CommitBufferedChanges()
	{
		_commitBuffer.Commit();
	}

	protected override IStreamStorage OnWrapStreamStorage(IStreamStorage streamStorage)
	{
		StreamStorageWithChangeNotify streamStorageWithChangeNotify = new StreamStorageWithChangeNotify(streamStorage);
		streamStorageWithChangeNotify.ChangeEvent += delegate
		{
			OnCommit();
		};
		return streamStorageWithChangeNotify;
	}

	protected override void OnAfterExecuteRequest(Request request)
	{
		if (request.CompletedSuccessfully)
		{
			OnCommit();
		}
	}

	private void CommitBufferOnCommitEvent(object o, EventArgs eventArgs)
	{
	}
}
