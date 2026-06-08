using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Cobalt.Base;

namespace Cobalt.BranchStorage;

public class NewLocalBranchStore : BranchStore, IDisposable
{
	public class BranchImpl : TemporaryBranch
	{
		private readonly NewLocalBranchStore _store;

		public BranchImpl(NewLocalBranchStore store, ExtendedGuid branchId, UserAgent userAgent, LocalHostBlobStore hostBlobStore)
			: base(branchId, userAgent, hostBlobStore)
		{
			_store = store;
		}
	}

	private readonly FilePath _storageFolder;

	private readonly UserAgent _userAgent;

	private readonly DisposalEscrow _disposal;

	private readonly ReaderWriterLockSlim _lock;

	private readonly Dictionary<ExtendedGuid, BranchImpl> _branches;

	public NewLocalBranchStore(FilePath storageFolder, UserAgent userAgent)
	{
		_lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
		_branches = new Dictionary<ExtendedGuid, BranchImpl>();
		_storageFolder = storageFolder;
		_userAgent = userAgent;
		_disposal = new DisposalEscrow();
	}

	public static NewLocalBranchStore CreateTemporary(UserAgent userAgent)
	{
		FilePath filePath = new FilePath(FilePath.TempDirectory, RelativePath.Create($"LocalStore-{ArrayGuid.NewGuid()}", isFolder: true));
		Directory.CreateDirectory(filePath);
		return new NewLocalBranchStore(filePath, userAgent);
	}

	public override Branch GetBranch(ExtendedGuid branchId)
	{
		BranchImpl value;
		try
		{
			_lock.EnterReadLock();
			if (_branches.TryGetValue(branchId, out value))
			{
				return value;
			}
		}
		finally
		{
			_lock.ExitReadLock();
		}
		try
		{
			_lock.EnterWriteLock();
			if (_branches.TryGetValue(branchId, out value))
			{
				return value;
			}
			LocalHostBlobStore.Config config = new LocalHostBlobStore.Config();
			config.DisposeFileAtomData = false;
			config.EnableMultiSessionUpdates = true;
			LocalHostBlobStore.Config config2 = config;
			bool synchronize = true;
			LocalHostBlobStore localHostBlobStore = new LocalHostBlobStore(config2, _storageFolder, synchronize);
			_disposal.Add(localHostBlobStore);
			value = new BranchImpl(this, branchId, _userAgent, localHostBlobStore);
			_branches.Add(branchId, value);
			return value;
		}
		finally
		{
			_lock.ExitWriteLock();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}
