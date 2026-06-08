using System;
using Cobalt.Base.IO;

namespace Microsoft.SharePoint
{
	// Token: 0x02001454 RID: 5204
	internal class SeedBlob
	{
		// Token: 0x0600D1AF RID: 53679 RVA: 0x00536398 File Offset: 0x00534598
		public SeedBlob(long bsn, long hostBlobId, Atom data, SPFileStreamType type)
		{
			this.Bsn = bsn;
			this.HostBlobId = hostBlobId;
			this.Data = data;
			this.Type = type;
		}

		// Token: 0x17003FCB RID: 16331
		// (get) Token: 0x0600D1B0 RID: 53680 RVA: 0x005363BD File Offset: 0x005345BD
		// (set) Token: 0x0600D1B1 RID: 53681 RVA: 0x005363C5 File Offset: 0x005345C5
		public long Bsn { get; private set; }

		// Token: 0x17003FCC RID: 16332
		// (get) Token: 0x0600D1B2 RID: 53682 RVA: 0x005363CE File Offset: 0x005345CE
		// (set) Token: 0x0600D1B3 RID: 53683 RVA: 0x005363D6 File Offset: 0x005345D6
		public long HostBlobId { get; private set; }

		// Token: 0x17003FCD RID: 16333
		// (get) Token: 0x0600D1B4 RID: 53684 RVA: 0x005363DF File Offset: 0x005345DF
		// (set) Token: 0x0600D1B5 RID: 53685 RVA: 0x005363E7 File Offset: 0x005345E7
		public Atom Data { get; private set; }

		// Token: 0x17003FCE RID: 16334
		// (get) Token: 0x0600D1B6 RID: 53686 RVA: 0x005363F0 File Offset: 0x005345F0
		// (set) Token: 0x0600D1B7 RID: 53687 RVA: 0x005363F8 File Offset: 0x005345F8
		public SPFileStreamType Type { get; private set; }
	}
}
