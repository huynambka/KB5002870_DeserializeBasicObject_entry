using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Backup;

internal abstract class SPDatabaseSnapshotter
{
	public SPDatabaseSnapshotter()
	{
	}

	public abstract bool IsSnapshotSupported(SPDatabase Database);

	public abstract string CreateSnapshot(SPDatabase database);

	public abstract void RestoreSnapshot(SPDatabaseSnapshot snapShot, bool force);

	public abstract void DeleteSnapshot(SPDatabaseSnapshot snapShot, bool force);

	public abstract List<SPDatabaseSnapshot> GetSnapshots(SPDatabase database);
}
