using System;
using AbsBlobStore;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB5 RID: 8117
	internal class SPABSHostBlob
	{
		// Token: 0x17006068 RID: 24680
		// (get) Token: 0x06014090 RID: 82064 RVA: 0x007C36BE File Offset: 0x007C18BE
		// (set) Token: 0x06014091 RID: 82065 RVA: 0x007C36C6 File Offset: 0x007C18C6
		public Guid DocId
		{
			get
			{
				return this.m_Docid;
			}
			set
			{
				this.m_Docid = value;
			}
		}

		// Token: 0x17006069 RID: 24681
		// (get) Token: 0x06014092 RID: 82066 RVA: 0x007C36CF File Offset: 0x007C18CF
		// (set) Token: 0x06014093 RID: 82067 RVA: 0x007C36D7 File Offset: 0x007C18D7
		public Guid SiteId
		{
			get
			{
				return this.m_Siteid;
			}
			set
			{
				this.m_Siteid = value;
			}
		}

		// Token: 0x1700606A RID: 24682
		// (get) Token: 0x06014094 RID: 82068 RVA: 0x007C36E0 File Offset: 0x007C18E0
		public SPCoordinatedStreamBuffer StreamBuffer
		{
			get
			{
				return this.m_csb;
			}
		}

		// Token: 0x1700606B RID: 24683
		// (get) Token: 0x06014095 RID: 82069 RVA: 0x007C36E8 File Offset: 0x007C18E8
		// (set) Token: 0x06014096 RID: 82070 RVA: 0x007C36F0 File Offset: 0x007C18F0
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

		// Token: 0x1700606C RID: 24684
		// (get) Token: 0x06014097 RID: 82071 RVA: 0x007C36F9 File Offset: 0x007C18F9
		// (set) Token: 0x06014098 RID: 82072 RVA: 0x007C3701 File Offset: 0x007C1901
		public AbsBlobInfo ABSInfo
		{
			get
			{
				return this.m_AbsInfo;
			}
			set
			{
				this.m_AbsInfo = value;
			}
		}

		// Token: 0x1700606D RID: 24685
		// (get) Token: 0x06014099 RID: 82073 RVA: 0x007C370A File Offset: 0x007C190A
		public byte[] AbsInfoAsBytes
		{
			get
			{
				if (this.m_AbsInfoBytes == null && this.m_AbsInfo != null)
				{
					this.m_AbsInfoBytes = this.m_AbsInfo.AbsInfoBytes;
				}
				return this.m_AbsInfoBytes;
			}
		}

		// Token: 0x1700606E RID: 24686
		// (get) Token: 0x0601409A RID: 82074 RVA: 0x007C3733 File Offset: 0x007C1933
		// (set) Token: 0x0601409B RID: 82075 RVA: 0x007C373B File Offset: 0x007C193B
		public bool StreamFilled
		{
			get
			{
				return this.m_Filled;
			}
			set
			{
				this.m_Filled = value;
			}
		}

		// Token: 0x1700606F RID: 24687
		// (get) Token: 0x0601409C RID: 82076 RVA: 0x007C3744 File Offset: 0x007C1944
		// (set) Token: 0x0601409D RID: 82077 RVA: 0x007C374C File Offset: 0x007C194C
		internal byte Partition
		{
			get
			{
				return this.m_Partition;
			}
			set
			{
				this.m_Partition = value;
			}
		}

		// Token: 0x17006070 RID: 24688
		// (get) Token: 0x0601409E RID: 82078 RVA: 0x007C3755 File Offset: 0x007C1955
		// (set) Token: 0x0601409F RID: 82079 RVA: 0x007C375D File Offset: 0x007C195D
		public string StreamHash
		{
			get
			{
				return this.m_streamHashBytes;
			}
			set
			{
				this.m_streamHashBytes = value;
			}
		}

		// Token: 0x17006071 RID: 24689
		// (get) Token: 0x060140A0 RID: 82080 RVA: 0x007C3766 File Offset: 0x007C1966
		// (set) Token: 0x060140A1 RID: 82081 RVA: 0x007C376E File Offset: 0x007C196E
		public int Length
		{
			get
			{
				return this.m_Length;
			}
			set
			{
				this.m_Length = value;
			}
		}

		// Token: 0x060140A2 RID: 82082 RVA: 0x007C3778 File Offset: 0x007C1978
		public SPABSHostBlob(Guid SiteId, Guid DocId, long bsn, byte Partition, int length, string streamHash, SPCoordinatedStreamBuffer csb, AbsBlobInfo absInfo)
		{
			this.SiteId = SiteId;
			this.DocId = DocId;
			this.BSN = bsn;
			this.Partition = Partition;
			this.m_csb = csb;
			this.m_Filled = false;
			this.ABSInfo = absInfo;
			this.Length = length;
			this.StreamHash = streamHash;
		}

		// Token: 0x0400D1BB RID: 53691
		private long m_bsn;

		// Token: 0x0400D1BC RID: 53692
		private Guid m_Siteid;

		// Token: 0x0400D1BD RID: 53693
		private Guid m_Docid;

		// Token: 0x0400D1BE RID: 53694
		private byte m_Partition;

		// Token: 0x0400D1BF RID: 53695
		private bool m_Filled;

		// Token: 0x0400D1C0 RID: 53696
		private SPCoordinatedStreamBuffer m_csb;

		// Token: 0x0400D1C1 RID: 53697
		private AbsBlobInfo m_AbsInfo;

		// Token: 0x0400D1C2 RID: 53698
		private byte[] m_AbsInfoBytes;

		// Token: 0x0400D1C3 RID: 53699
		private string m_streamHashBytes;

		// Token: 0x0400D1C4 RID: 53700
		private int m_Length;
	}
}
