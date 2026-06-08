using System;
using System.Runtime.Serialization;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DCF RID: 11727
	[Serializable]
	internal sealed class DataViewWebPartException : WebPartPageUserException
	{
		// Token: 0x0601C6BC RID: 116412 RVA: 0x009B2DE6 File Offset: 0x009B0FE6
		public DataViewWebPartException(string s, Exception soapException)
			: base(s)
		{
			this._soapException = soapException as SoapException;
		}

		// Token: 0x0601C6BD RID: 116413 RVA: 0x009B2DFB File Offset: 0x009B0FFB
		public DataViewWebPartException(string exceptionMessage)
			: base(exceptionMessage)
		{
		}

		// Token: 0x0601C6BE RID: 116414 RVA: 0x009B2E04 File Offset: 0x009B1004
		private DataViewWebPartException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x170093C6 RID: 37830
		// (get) Token: 0x0601C6BF RID: 116415 RVA: 0x009B2E0E File Offset: 0x009B100E
		public SoapException SoapException
		{
			get
			{
				return this._soapException;
			}
		}

		// Token: 0x04017A6E RID: 96878
		private SoapException _soapException;
	}
}
