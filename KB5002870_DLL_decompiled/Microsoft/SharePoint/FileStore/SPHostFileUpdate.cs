using Cobalt;

namespace Microsoft.SharePoint.FileStore;

internal class SPHostFileUpdate : HostFileUpdate
{
	private readonly SPHostFile _hostFile;

	private readonly SPFile _spFile;

	private readonly FilePartitionId _partitionId;

	public SPHostFileUpdate(SPHostFile spHostFile, FilePartitionId filePartitionId, SPFile spfile)
	{
		_hostFile = spHostFile;
		_partitionId = filePartitionId;
		_spFile = spfile;
	}

	public override void Commit()
	{
		if (LockUpdateIfCreated != null)
		{
			_hostFile.CommitFileLockUpdate(LockUpdateIfCreated);
		}
		if (EditorsTableUpdateIfCreated != null)
		{
			_hostFile.CommitEditorsTableUpdate(EditorsTableUpdateIfCreated);
		}
	}
}
