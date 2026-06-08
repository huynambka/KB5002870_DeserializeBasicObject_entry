using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020E0 RID: 8416
	internal class SPTextReader : TextReader
	{
		// Token: 0x06014A4D RID: 84557 RVA: 0x007FCD4F File Offset: 0x007FAF4F
		public SPTextReader(SPChunkedStringBuffer spcrb)
		{
			this.m_spcrb = spcrb;
		}

		// Token: 0x170062C6 RID: 25286
		// (get) Token: 0x06014A4E RID: 84558 RVA: 0x007FCD5E File Offset: 0x007FAF5E
		public int Position
		{
			get
			{
				return this.m_cPosition;
			}
		}

		// Token: 0x06014A4F RID: 84559 RVA: 0x007FCD66 File Offset: 0x007FAF66
		protected override void Dispose(bool disposing)
		{
			if (this.m_disposed)
			{
				return;
			}
			if (disposing)
			{
				this.m_spcrb = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06014A50 RID: 84560 RVA: 0x007FCD84 File Offset: 0x007FAF84
		public override int Peek()
		{
			if (this.m_spcrb == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			char c = '0';
			if (this.m_spcrb.Read(this.m_cPosition, ref c))
			{
				return (int)c;
			}
			return -1;
		}

		// Token: 0x06014A51 RID: 84561 RVA: 0x007FCDC8 File Offset: 0x007FAFC8
		public override int Read()
		{
			if (this.m_spcrb == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			char c = '0';
			if (this.m_spcrb.Read(this.m_cPosition, ref c))
			{
				this.m_cPosition++;
				return (int)c;
			}
			return -1;
		}

		// Token: 0x06014A52 RID: 84562 RVA: 0x007FCE18 File Offset: 0x007FB018
		public override int Read(char[] buffer, int index, int count)
		{
			int num = this.m_spcrb.Read(buffer, index, this.m_cPosition, count);
			this.m_cPosition += num;
			return num;
		}

		// Token: 0x06014A53 RID: 84563 RVA: 0x007FCE49 File Offset: 0x007FB049
		public override string ReadToEnd()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06014A54 RID: 84564 RVA: 0x007FCE50 File Offset: 0x007FB050
		public override string ToString()
		{
			return this.m_spcrb.ToString();
		}

		// Token: 0x06014A55 RID: 84565 RVA: 0x007FCE5D File Offset: 0x007FB05D
		public override int ReadBlock(char[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400D768 RID: 55144
		private SPChunkedStringBuffer m_spcrb;

		// Token: 0x0400D769 RID: 55145
		private int m_cPosition;

		// Token: 0x0400D76A RID: 55146
		private bool m_disposed;
	}
}
