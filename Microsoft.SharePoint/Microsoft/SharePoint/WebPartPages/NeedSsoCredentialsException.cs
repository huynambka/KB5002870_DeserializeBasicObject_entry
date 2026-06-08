using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DD5 RID: 11733
	[Serializable]
	internal class NeedSsoCredentialsException : Exception
	{
		// Token: 0x0601C760 RID: 116576 RVA: 0x009B9D0C File Offset: 0x009B7F0C
		public NeedSsoCredentialsException(string url)
			: base(url)
		{
			this._url = url;
		}

		// Token: 0x0601C761 RID: 116577 RVA: 0x009B9D1C File Offset: 0x009B7F1C
		protected NeedSsoCredentialsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x170093EA RID: 37866
		// (get) Token: 0x0601C762 RID: 116578 RVA: 0x009B9D26 File Offset: 0x009B7F26
		public string GetCredsUrl
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x04017AB8 RID: 96952
		private string _url;
	}
}
