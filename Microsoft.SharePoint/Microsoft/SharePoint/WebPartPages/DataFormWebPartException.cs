using System;
using System.Runtime.Serialization;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DBA RID: 11706
	[Serializable]
	internal class DataFormWebPartException : WebPartPageUserException
	{
		// Token: 0x0601C651 RID: 116305 RVA: 0x009AE456 File Offset: 0x009AC656
		public DataFormWebPartException(string s, Exception soapException)
			: base(s)
		{
			this._soapException = soapException as SoapException;
		}

		// Token: 0x0601C652 RID: 116306 RVA: 0x009AE46B File Offset: 0x009AC66B
		protected DataFormWebPartException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x170093B4 RID: 37812
		// (get) Token: 0x0601C653 RID: 116307 RVA: 0x009AE475 File Offset: 0x009AC675
		public override string Message
		{
			get
			{
				return base.Message;
			}
		}

		// Token: 0x0601C654 RID: 116308 RVA: 0x009AE47D File Offset: 0x009AC67D
		public DataFormWebPartException(string exceptionMessage)
			: base(exceptionMessage)
		{
		}

		// Token: 0x170093B5 RID: 37813
		// (get) Token: 0x0601C655 RID: 116309 RVA: 0x009AE486 File Offset: 0x009AC686
		public SoapException SoapException
		{
			get
			{
				return this._soapException;
			}
		}

		// Token: 0x040179D6 RID: 96726
		private SoapException _soapException;
	}
}
