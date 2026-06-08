using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200378B RID: 14219
	internal class MemoryResponseMessage : IODataResponseMessage, IDisposable
	{
		// Token: 0x06020F38 RID: 134968 RVA: 0x00B696D4 File Offset: 0x00B678D4
		public MemoryResponseMessage(byte[] entry)
		{
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			this.stream = new MemoryStream(entry, 0, entry.Length);
			this.headers = new Dictionary<string, string>();
		}

		// Token: 0x06020F39 RID: 134969 RVA: 0x00B69708 File Offset: 0x00B67908
		public string GetHeader(string headerName)
		{
			string text;
			this.headers.TryGetValue(headerName, out text);
			return text;
		}

		// Token: 0x06020F3A RID: 134970 RVA: 0x00B69725 File Offset: 0x00B67925
		public void SetHeader(string headerName, string headerValue)
		{
			this.headers[headerName] = headerValue;
		}

		// Token: 0x1700A788 RID: 42888
		// (get) Token: 0x06020F3B RID: 134971 RVA: 0x00B69734 File Offset: 0x00B67934
		public IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				return this.headers;
			}
		}

		// Token: 0x1700A789 RID: 42889
		// (get) Token: 0x06020F3C RID: 134972 RVA: 0x00B6973C File Offset: 0x00B6793C
		// (set) Token: 0x06020F3D RID: 134973 RVA: 0x00B69744 File Offset: 0x00B67944
		public int StatusCode
		{
			get
			{
				return this.statusCode;
			}
			set
			{
				this.statusCode = value;
			}
		}

		// Token: 0x06020F3E RID: 134974 RVA: 0x00B6974D File Offset: 0x00B6794D
		public Stream GetStream()
		{
			return this.stream;
		}

		// Token: 0x06020F3F RID: 134975 RVA: 0x00B69755 File Offset: 0x00B67955
		public void Dispose()
		{
			if (this.stream != null)
			{
				this.stream.Dispose();
				this.stream = null;
			}
		}

		// Token: 0x0401AB94 RID: 109460
		private Stream stream;

		// Token: 0x0401AB95 RID: 109461
		private IDictionary<string, string> headers;

		// Token: 0x0401AB96 RID: 109462
		private int statusCode;
	}
}
