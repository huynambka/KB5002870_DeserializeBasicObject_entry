using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D5A RID: 7514
	internal class LengthReportingReadOnlyCryptoStream : CryptoStream
	{
		// Token: 0x06012960 RID: 76128 RVA: 0x00721E8F File Offset: 0x0072008F
		internal LengthReportingReadOnlyCryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode)
			: base(stream, transform, mode)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			this.wrappedStream = stream;
		}

		// Token: 0x17005A27 RID: 23079
		// (get) Token: 0x06012961 RID: 76129 RVA: 0x00721EBD File Offset: 0x007200BD
		public override long Length
		{
			get
			{
				return this.wrappedStream.Length;
			}
		}

		// Token: 0x0400C3C4 RID: 50116
		private Stream wrappedStream;
	}
}
