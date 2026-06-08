using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class CobaltStorage
{
	public abstract ArrayGuid UniqueId { get; }

	public abstract ScopePath StreamScope { get; }

	public abstract IStreamStorage StreamStorage { get; }

	public abstract RequestProcessor RequestProcessor { get; }

	public bool IsOneNote => false;

	public abstract IObjectStorage GetObjectStorage(ScopePath path);

	public static CobaltStorage CreateEmptyTemporary()
	{
		LocalHostBlobStore.Config config = new LocalHostBlobStore.Config();
		config.EnableMultiSessionUpdates = true;
		LocalHostBlobStore hostBlobStore = new LocalHostBlobStore(config);
		return new CobaltStorageOnHostBlobStore(ScopePath.Content, hostBlobStore, 0uL);
	}

	public abstract Dump GetDump(ScopePath path, Progress progress);

	public IList<StorageAnalysis> GetStorageAnalysis(ScopePath path, Progress progress)
	{
		if (!path.IsUnderOrEqual(StreamScope))
		{
			return new StorageAnalysis[0];
		}
		return OnGetStorageAnalysis(path, progress);
	}

	public IList<StorageAnalysis> GetStorageAnalysis(string path)
	{
		return GetStorageAnalysis(new ScopePath(path), Progress.Nil);
	}

	protected abstract IList<StorageAnalysis> OnGetStorageAnalysis(ScopePath path, Progress progress);
}
