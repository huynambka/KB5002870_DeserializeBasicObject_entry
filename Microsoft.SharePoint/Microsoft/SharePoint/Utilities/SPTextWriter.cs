using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020DD RID: 8413
	internal class SPTextWriter : TextWriter
	{
		// Token: 0x170062C3 RID: 25283
		// (get) Token: 0x06014A3B RID: 84539 RVA: 0x007FCB0A File Offset: 0x007FAD0A
		public SPChunkedStringBuffer Buffer
		{
			get
			{
				return this.m_sb;
			}
		}

		// Token: 0x06014A3C RID: 84540 RVA: 0x007FCB12 File Offset: 0x007FAD12
		public SPTextWriter(SPChunkedStringBuffer sb, IFormatProvider formatProvider)
			: base(formatProvider)
		{
			if (sb == null)
			{
				throw new ArgumentNullException("sb");
			}
			this.m_sb = sb;
			this.m_isOpen = true;
		}

		// Token: 0x06014A3D RID: 84541 RVA: 0x007FCB37 File Offset: 0x007FAD37
		protected override void Dispose(bool disposing)
		{
			if (this.m_disposed)
			{
				return;
			}
			if (disposing)
			{
				this.m_sb = null;
				this.m_isOpen = false;
				this.m_disposed = true;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06014A3E RID: 84542 RVA: 0x007FCB61 File Offset: 0x007FAD61
		public override void Write(char value)
		{
			if (!this.m_isOpen)
			{
				throw new InvalidOperationException();
			}
			this.m_sb.Append(value);
		}

		// Token: 0x06014A3F RID: 84543 RVA: 0x007FCB7D File Offset: 0x007FAD7D
		public override void Write(char[] buffer)
		{
			if (!this.m_isOpen)
			{
				throw new InvalidOperationException();
			}
			this.m_sb.Append(buffer);
		}

		// Token: 0x06014A40 RID: 84544 RVA: 0x007FCB9A File Offset: 0x007FAD9A
		public override void Write(string value)
		{
			if (!this.m_isOpen)
			{
				throw new InvalidOperationException();
			}
			if (value != null)
			{
				this.m_sb.Append(value);
			}
		}

		// Token: 0x06014A41 RID: 84545 RVA: 0x007FCBB9 File Offset: 0x007FADB9
		public override void Write(int value)
		{
			this.m_sb.AppendBase10(value);
		}

		// Token: 0x06014A42 RID: 84546 RVA: 0x007FCBC8 File Offset: 0x007FADC8
		public override void Write(char[] buffer, int index, int count)
		{
			if (!this.m_isOpen)
			{
				throw new InvalidOperationException();
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.m_sb.Append(buffer, index, count);
		}

		// Token: 0x06014A43 RID: 84547 RVA: 0x007FCC31 File Offset: 0x007FAE31
		public void WriteUtf16String(IntPtr pData, int nLength)
		{
			this.m_sb.AppendUTF16String(pData, nLength);
		}

		// Token: 0x170062C4 RID: 25284
		// (get) Token: 0x06014A44 RID: 84548 RVA: 0x007FCC40 File Offset: 0x007FAE40
		public override Encoding Encoding
		{
			get
			{
				if (SPTextWriter.s_encoding == null)
				{
					SPTextWriter.s_encoding = new UnicodeEncoding(false, false);
				}
				return SPTextWriter.s_encoding;
			}
		}

		// Token: 0x0400D75E RID: 55134
		private bool m_isOpen;

		// Token: 0x0400D75F RID: 55135
		private SPChunkedStringBuffer m_sb;

		// Token: 0x0400D760 RID: 55136
		private static UnicodeEncoding s_encoding;

		// Token: 0x0400D761 RID: 55137
		private bool m_disposed;
	}
}
