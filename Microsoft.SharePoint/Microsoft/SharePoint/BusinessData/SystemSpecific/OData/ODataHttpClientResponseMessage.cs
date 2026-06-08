using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003781 RID: 14209
	internal class ODataHttpClientResponseMessage : IBCSODataResponse, IODataResponseMessage, IDisposable
	{
		// Token: 0x06020EB2 RID: 134834 RVA: 0x00B65B06 File Offset: 0x00B63D06
		public ODataHttpClientResponseMessage(HttpWebResponse res, ODataOperation operation)
		{
			this.response = res;
			this.operation = operation;
		}

		// Token: 0x06020EB3 RID: 134835 RVA: 0x00B65B28 File Offset: 0x00B63D28
		public string GetHeader(string headerName)
		{
			if (string.IsNullOrWhiteSpace(headerName))
			{
				throw new ArgumentNullException("headerName");
			}
			string text = headerName.ToUpperInvariant();
			string text2 = null;
			if (this.responseHeaders.ContainsKey(text))
			{
				text2 = this.responseHeaders[text];
			}
			return text2;
		}

		// Token: 0x1700A777 RID: 42871
		// (get) Token: 0x06020EB4 RID: 134836 RVA: 0x00B65B6D File Offset: 0x00B63D6D
		// (set) Token: 0x06020EB5 RID: 134837 RVA: 0x00B65B75 File Offset: 0x00B63D75
		public int MaxResponseSize
		{
			get
			{
				return this.maxResponseSize;
			}
			set
			{
				this.maxResponseSize = value;
			}
		}

		// Token: 0x06020EB6 RID: 134838 RVA: 0x00B65B80 File Offset: 0x00B63D80
		public Stream GetStream()
		{
			Stream responseStream = this.GetResponseStream();
			if (this.maxResponseSize > 0)
			{
				return new ThrottledStream(responseStream, this.maxResponseSize, this.operation);
			}
			return responseStream;
		}

		// Token: 0x06020EB7 RID: 134839 RVA: 0x00B65BB4 File Offset: 0x00B63DB4
		private Stream GetResponseStream()
		{
			string header = this.GetHeader("Content-Encoding");
			Stream responseStream = this.response.GetResponseStream();
			Stream stream;
			if (!string.IsNullOrEmpty(header))
			{
				string text;
				if ((text = header) != null)
				{
					if (text == "gzip")
					{
						return new GZipStream(responseStream, CompressionMode.Decompress);
					}
					if (text == "deflate")
					{
						return new DeflateStream(responseStream, CompressionMode.Decompress);
					}
				}
				stream = responseStream;
			}
			else
			{
				stream = responseStream;
			}
			return stream;
		}

		// Token: 0x1700A778 RID: 42872
		// (get) Token: 0x06020EB8 RID: 134840 RVA: 0x00B65C1F File Offset: 0x00B63E1F
		public IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06020EB9 RID: 134841 RVA: 0x00B65C28 File Offset: 0x00B63E28
		public void SetHeader(string headerName, string headerValue)
		{
			if (string.IsNullOrWhiteSpace(headerName))
			{
				throw new ArgumentNullException("headerName");
			}
			if (string.IsNullOrWhiteSpace(headerValue))
			{
				throw new ArgumentNullException("headerValue");
			}
			string text = headerName.ToUpperInvariant();
			this.responseHeaders[text] = headerValue;
		}

		// Token: 0x1700A779 RID: 42873
		// (get) Token: 0x06020EBA RID: 134842 RVA: 0x00B65C6F File Offset: 0x00B63E6F
		// (set) Token: 0x06020EBB RID: 134843 RVA: 0x00B65C7C File Offset: 0x00B63E7C
		public int StatusCode
		{
			get
			{
				return (int)this.response.StatusCode;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700A77A RID: 42874
		// (get) Token: 0x06020EBC RID: 134844 RVA: 0x00B65C83 File Offset: 0x00B63E83
		public string StatusDescription
		{
			get
			{
				return this.response.StatusDescription;
			}
		}

		// Token: 0x1700A77B RID: 42875
		// (get) Token: 0x06020EBD RID: 134845 RVA: 0x00B65C90 File Offset: 0x00B63E90
		public long ContentLength
		{
			get
			{
				return this.response.ContentLength;
			}
		}

		// Token: 0x1700A77C RID: 42876
		// (get) Token: 0x06020EBE RID: 134846 RVA: 0x00B65C9D File Offset: 0x00B63E9D
		public WebHeaderCollection OriginalHeaders
		{
			get
			{
				return this.response.Headers;
			}
		}

		// Token: 0x1700A77D RID: 42877
		// (get) Token: 0x06020EBF RID: 134847 RVA: 0x00B65CAA File Offset: 0x00B63EAA
		public HttpWebResponse OriginalResponse
		{
			get
			{
				return this.response;
			}
		}

		// Token: 0x06020EC0 RID: 134848 RVA: 0x00B65CB2 File Offset: 0x00B63EB2
		public void Dispose()
		{
			if (this.response != null)
			{
				this.response.Close();
				this.response = null;
			}
		}

		// Token: 0x0401AB70 RID: 109424
		private HttpWebResponse response;

		// Token: 0x0401AB71 RID: 109425
		private int maxResponseSize;

		// Token: 0x0401AB72 RID: 109426
		private IDictionary<string, string> responseHeaders = new Dictionary<string, string>();

		// Token: 0x0401AB73 RID: 109427
		private ODataOperation operation;
	}
}
