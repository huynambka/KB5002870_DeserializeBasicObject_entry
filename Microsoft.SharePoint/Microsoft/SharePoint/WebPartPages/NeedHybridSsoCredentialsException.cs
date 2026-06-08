using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DD6 RID: 11734
	[Serializable]
	internal class NeedHybridSsoCredentialsException : Exception
	{
		// Token: 0x0601C763 RID: 116579 RVA: 0x009B9D2E File Offset: 0x009B7F2E
		public NeedHybridSsoCredentialsException(string url)
			: base(url)
		{
			this._url = url;
		}

		// Token: 0x0601C764 RID: 116580 RVA: 0x009B9D3E File Offset: 0x009B7F3E
		protected NeedHybridSsoCredentialsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x170093EB RID: 37867
		// (get) Token: 0x0601C765 RID: 116581 RVA: 0x009B9D48 File Offset: 0x009B7F48
		public string GetCredsUrl
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x04017AB9 RID: 96953
		private string _url;
	}
}
