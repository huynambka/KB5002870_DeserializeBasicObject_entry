using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200080E RID: 2062
	public sealed class UserIdAndSid
	{
		// Token: 0x060054C3 RID: 21699 RVA: 0x0028F10F File Offset: 0x0028D30F
		public UserIdAndSid(int id, byte[] sid)
		{
			this.id = id;
			this.sid = sid;
		}

		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x060054C4 RID: 21700 RVA: 0x0028F125 File Offset: 0x0028D325
		public int Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x060054C5 RID: 21701 RVA: 0x0028F12D File Offset: 0x0028D32D
		public byte[] Sid
		{
			get
			{
				return this.sid;
			}
		}

		// Token: 0x0400341A RID: 13338
		private readonly int id;

		// Token: 0x0400341B RID: 13339
		private readonly byte[] sid;
	}
}
