using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200377F RID: 14207
	internal class ODataHttpClientRequestMessage : IBCSODataRequest, IODataRequestMessage
	{
		// Token: 0x06020E91 RID: 134801 RVA: 0x00B657D0 File Offset: 0x00B639D0
		public ODataHttpClientRequestMessage(string uri, ODataOperation operation)
		{
			this.request = (HttpWebRequest)WebRequest.Create(new Uri(uri));
			this.request.AllowAutoRedirect = false;
			this.operation = operation;
		}

		// Token: 0x06020E92 RID: 134802 RVA: 0x00B65801 File Offset: 0x00B63A01
		public string GetHeader(string headerName)
		{
			if (string.IsNullOrWhiteSpace(headerName))
			{
				throw new ArgumentNullException("headerName");
			}
			return this.request.Headers.Get(headerName);
		}

		// Token: 0x1700A767 RID: 42855
		// (get) Token: 0x06020E93 RID: 134803 RVA: 0x00B65827 File Offset: 0x00B63A27
		// (set) Token: 0x06020E94 RID: 134804 RVA: 0x00B65834 File Offset: 0x00B63A34
		public bool PreAuthenticate
		{
			get
			{
				return this.request.PreAuthenticate;
			}
			set
			{
				this.request.PreAuthenticate = value;
			}
		}

		// Token: 0x06020E95 RID: 134805 RVA: 0x00B65842 File Offset: 0x00B63A42
		public Stream GetStream()
		{
			return this.request.GetRequestStream();
		}

		// Token: 0x06020E96 RID: 134806 RVA: 0x00B65850 File Offset: 0x00B63A50
		public IBCSODataResponse GetResponse()
		{
			WebResponse response = this.request.GetResponse();
			return new ODataHttpClientResponseMessage((HttpWebResponse)response, this.operation);
		}

		// Token: 0x1700A768 RID: 42856
		// (get) Token: 0x06020E97 RID: 134807 RVA: 0x00B6587A File Offset: 0x00B63A7A
		public IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700A769 RID: 42857
		// (get) Token: 0x06020E98 RID: 134808 RVA: 0x00B65884 File Offset: 0x00B63A84
		// (set) Token: 0x06020E99 RID: 134809 RVA: 0x00B658F4 File Offset: 0x00B63AF4
		public string Method
		{
			get
			{
				string method;
				if ((method = this.request.Method) != null)
				{
					if (method == "GET")
					{
						return "GET";
					}
					if (method == "PUT")
					{
						return "PUT";
					}
					if (method == "POST")
					{
						return "POST";
					}
					if (method == "DELETE")
					{
						return "DELETE";
					}
				}
				return "GET";
			}
			set
			{
				if (value != null)
				{
					if (value == "GET")
					{
						this.request.Method = "GET";
						return;
					}
					if (value == "DELETE")
					{
						this.request.Method = "DELETE";
						return;
					}
					if (value == "POST")
					{
						this.request.Method = "POST";
						return;
					}
					if (!(value == "PUT"))
					{
						return;
					}
					this.request.Method = "PUT";
				}
			}
		}

		// Token: 0x06020E9A RID: 134810 RVA: 0x00B65980 File Offset: 0x00B63B80
		public void SetHeader(string headerName, string headerValue)
		{
			if (string.IsNullOrWhiteSpace(headerName))
			{
				throw new ArgumentNullException("headerName");
			}
			if (headerName == "Content-Type")
			{
				this.request.ContentType = headerValue;
				return;
			}
			if (headerName == "Accept")
			{
				this.request.Accept = headerValue;
				return;
			}
			if (headerName == "User-Agent")
			{
				this.request.UserAgent = headerValue;
				return;
			}
			this.request.Headers[headerName] = headerValue;
		}

		// Token: 0x1700A76A RID: 42858
		// (get) Token: 0x06020E9B RID: 134811 RVA: 0x00B65A00 File Offset: 0x00B63C00
		// (set) Token: 0x06020E9C RID: 134812 RVA: 0x00B65A0D File Offset: 0x00B63C0D
		public long ContentLength
		{
			get
			{
				return this.request.ContentLength;
			}
			set
			{
				this.request.ContentLength = value;
			}
		}

		// Token: 0x1700A76B RID: 42859
		// (get) Token: 0x06020E9D RID: 134813 RVA: 0x00B65A1B File Offset: 0x00B63C1B
		// (set) Token: 0x06020E9E RID: 134814 RVA: 0x00B65A28 File Offset: 0x00B63C28
		public string ContentType
		{
			get
			{
				return this.request.ContentType;
			}
			set
			{
				this.request.ContentType = value;
			}
		}

		// Token: 0x1700A76C RID: 42860
		// (get) Token: 0x06020E9F RID: 134815 RVA: 0x00B65A36 File Offset: 0x00B63C36
		// (set) Token: 0x06020EA0 RID: 134816 RVA: 0x00B65A43 File Offset: 0x00B63C43
		public Uri Url
		{
			get
			{
				return this.request.RequestUri;
			}
			set
			{
				throw new ArgumentException("Request Uri cannot be changed");
			}
		}

		// Token: 0x1700A76D RID: 42861
		// (get) Token: 0x06020EA1 RID: 134817 RVA: 0x00B65A4F File Offset: 0x00B63C4F
		// (set) Token: 0x06020EA2 RID: 134818 RVA: 0x00B65A5C File Offset: 0x00B63C5C
		public ICredentials Credentials
		{
			get
			{
				return this.request.Credentials;
			}
			set
			{
				this.request.Credentials = value;
			}
		}

		// Token: 0x1700A76E RID: 42862
		// (get) Token: 0x06020EA3 RID: 134819 RVA: 0x00B65A6A File Offset: 0x00B63C6A
		// (set) Token: 0x06020EA4 RID: 134820 RVA: 0x00B65A77 File Offset: 0x00B63C77
		public int Timeout
		{
			get
			{
				return this.request.Timeout;
			}
			set
			{
				this.request.Timeout = value;
			}
		}

		// Token: 0x1700A76F RID: 42863
		// (get) Token: 0x06020EA5 RID: 134821 RVA: 0x00B65A85 File Offset: 0x00B63C85
		// (set) Token: 0x06020EA6 RID: 134822 RVA: 0x00B65A92 File Offset: 0x00B63C92
		public IWebProxy Proxy
		{
			get
			{
				return this.request.Proxy;
			}
			set
			{
				this.request.Proxy = value;
			}
		}

		// Token: 0x1700A770 RID: 42864
		// (get) Token: 0x06020EA7 RID: 134823 RVA: 0x00B65AA0 File Offset: 0x00B63CA0
		// (set) Token: 0x06020EA8 RID: 134824 RVA: 0x00B65AAD File Offset: 0x00B63CAD
		public string ConnectionGroupName
		{
			get
			{
				return this.request.ConnectionGroupName;
			}
			set
			{
				this.request.ConnectionGroupName = value;
			}
		}

		// Token: 0x1700A771 RID: 42865
		// (get) Token: 0x06020EA9 RID: 134825 RVA: 0x00B65ABB File Offset: 0x00B63CBB
		public HttpWebRequest OriginalRequest
		{
			get
			{
				return this.request;
			}
		}

		// Token: 0x06020EAA RID: 134826 RVA: 0x00B65AC3 File Offset: 0x00B63CC3
		public void AddCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			this.request.ClientCertificates.Add(certificate);
		}

		// Token: 0x06020EAB RID: 134827 RVA: 0x00B65AE5 File Offset: 0x00B63CE5
		public void RemoveCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			this.request.ClientCertificates.Remove(certificate);
		}

		// Token: 0x0401AB6E RID: 109422
		private HttpWebRequest request;

		// Token: 0x0401AB6F RID: 109423
		private ODataOperation operation;
	}
}
