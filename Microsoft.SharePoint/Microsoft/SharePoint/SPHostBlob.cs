using System;
using Cobalt.Base.IO;

namespace Microsoft.SharePoint
{
	// Token: 0x02001459 RID: 5209
	internal class SPHostBlob
	{
		// Token: 0x17003FD0 RID: 16336
		// (get) Token: 0x0600D1BE RID: 53694 RVA: 0x00536439 File Offset: 0x00534639
		public SPFileStreamType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17003FD1 RID: 16337
		// (get) Token: 0x0600D1BF RID: 53695 RVA: 0x00536441 File Offset: 0x00534641
		// (set) Token: 0x0600D1C0 RID: 53696 RVA: 0x00536449 File Offset: 0x00534649
		public long Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
			}
		}

		// Token: 0x17003FD2 RID: 16338
		// (get) Token: 0x0600D1C1 RID: 53697 RVA: 0x00536452 File Offset: 0x00534652
		public Atom Data
		{
			get
			{
				return this.m_atom;
			}
		}

		// Token: 0x17003FD3 RID: 16339
		// (get) Token: 0x0600D1C2 RID: 53698 RVA: 0x0053645A File Offset: 0x0053465A
		// (set) Token: 0x0600D1C3 RID: 53699 RVA: 0x00536462 File Offset: 0x00534662
		public long BSN
		{
			get
			{
				return this.m_bsn;
			}
			set
			{
				this.m_bsn = value;
			}
		}

		// Token: 0x17003FD4 RID: 16340
		// (get) Token: 0x0600D1C4 RID: 53700 RVA: 0x0053646B File Offset: 0x0053466B
		public DateTime? ExpirationUTC
		{
			get
			{
				return this.m_expiryUTC;
			}
		}

		// Token: 0x0600D1C5 RID: 53701 RVA: 0x00536473 File Offset: 0x00534673
		public SPHostBlob(long bsn, long id, Atom atom, SPFileStreamType type, DateTime? expirationUTC = null)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			this.m_type = type;
			this.m_id = id;
			this.m_bsn = bsn;
			this.m_atom = atom;
			this.m_expiryUTC = expirationUTC;
		}

		// Token: 0x0400858B RID: 34187
		private long m_bsn;

		// Token: 0x0400858C RID: 34188
		private long m_id;

		// Token: 0x0400858D RID: 34189
		private Atom m_atom;

		// Token: 0x0400858E RID: 34190
		private SPFileStreamType m_type;

		// Token: 0x0400858F RID: 34191
		private DateTime? m_expiryUTC;
	}
}
