using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC3 RID: 8131
	internal class HttpStreamByteRange
	{
		// Token: 0x060140E4 RID: 82148 RVA: 0x007C4D28 File Offset: 0x007C2F28
		public HttpStreamByteRange()
		{
			this.m_min = long.MaxValue;
			this.m_max = long.MaxValue;
		}

		// Token: 0x1700607F RID: 24703
		// (get) Token: 0x060140E5 RID: 82149 RVA: 0x007C4D4E File Offset: 0x007C2F4E
		// (set) Token: 0x060140E6 RID: 82150 RVA: 0x007C4D56 File Offset: 0x007C2F56
		public long Min
		{
			get
			{
				return this.m_min;
			}
			set
			{
				this.m_min = value;
			}
		}

		// Token: 0x17006080 RID: 24704
		// (get) Token: 0x060140E7 RID: 82151 RVA: 0x007C4D5F File Offset: 0x007C2F5F
		// (set) Token: 0x060140E8 RID: 82152 RVA: 0x007C4D67 File Offset: 0x007C2F67
		public long Max
		{
			get
			{
				return this.m_max;
			}
			set
			{
				this.m_max = value;
			}
		}

		// Token: 0x060140E9 RID: 82153 RVA: 0x007C4D70 File Offset: 0x007C2F70
		public long Length()
		{
			return this.m_max - this.m_min + 1L;
		}

		// Token: 0x060140EA RID: 82154 RVA: 0x007C4D84 File Offset: 0x007C2F84
		public bool ApplyStreamLength(long contentLength)
		{
			if (contentLength <= 0L)
			{
				return false;
			}
			if (this.m_min == 9223372036854775807L)
			{
				if (contentLength < this.m_max)
				{
					return false;
				}
				this.m_min = contentLength + -this.m_max;
				this.m_max = contentLength - 1L;
			}
			else if (this.m_max == 9223372036854775807L || this.m_max > contentLength - 1L)
			{
				this.m_max = contentLength - 1L;
			}
			return this.m_max >= this.m_min;
		}

		// Token: 0x0400D222 RID: 53794
		private long m_min;

		// Token: 0x0400D223 RID: 53795
		private long m_max;
	}
}
