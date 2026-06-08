using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CBE RID: 3262
	internal abstract class SPDatabaseSnapshotter
	{
		// Token: 0x06008C52 RID: 35922 RVA: 0x003D9C00 File Offset: 0x003D7E00
		public SPDatabaseSnapshotter()
		{
		}

		// Token: 0x06008C53 RID: 35923
		public abstract bool IsSnapshotSupported(SPDatabase Database);

		// Token: 0x06008C54 RID: 35924
		public abstract string CreateSnapshot(SPDatabase database);

		// Token: 0x06008C55 RID: 35925
		public abstract void RestoreSnapshot(SPDatabaseSnapshot snapShot, bool force);

		// Token: 0x06008C56 RID: 35926
		public abstract void DeleteSnapshot(SPDatabaseSnapshot snapShot, bool force);

		// Token: 0x06008C57 RID: 35927
		public abstract List<SPDatabaseSnapshot> GetSnapshots(SPDatabase database);
	}
}
