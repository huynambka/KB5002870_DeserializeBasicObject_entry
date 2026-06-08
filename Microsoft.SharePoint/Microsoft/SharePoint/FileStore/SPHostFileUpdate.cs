using System;
using Cobalt;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200112F RID: 4399
	internal class SPHostFileUpdate : HostFileUpdate
	{
		// Token: 0x0600B092 RID: 45202 RVA: 0x0046FD84 File Offset: 0x0046DF84
		public SPHostFileUpdate(SPHostFile spHostFile, FilePartitionId filePartitionId, SPFile spfile)
		{
			this._hostFile = spHostFile;
			this._partitionId = filePartitionId;
			this._spFile = spfile;
		}

		// Token: 0x0600B093 RID: 45203 RVA: 0x0046FDA1 File Offset: 0x0046DFA1
		public override void Commit()
		{
			if (this.LockUpdateIfCreated != null)
			{
				this._hostFile.CommitFileLockUpdate(this.LockUpdateIfCreated);
			}
			if (this.EditorsTableUpdateIfCreated != null)
			{
				this._hostFile.CommitEditorsTableUpdate(this.EditorsTableUpdateIfCreated);
			}
		}

		// Token: 0x04006543 RID: 25923
		private readonly SPHostFile _hostFile;

		// Token: 0x04006544 RID: 25924
		private readonly SPFile _spFile;

		// Token: 0x04006545 RID: 25925
		private readonly FilePartitionId _partitionId;
	}
}
