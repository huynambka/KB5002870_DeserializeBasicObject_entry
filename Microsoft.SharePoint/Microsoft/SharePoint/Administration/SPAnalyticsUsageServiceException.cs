using System;
using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB5 RID: 2997
	[Serializable]
	internal sealed class SPAnalyticsUsageServiceException : Exception
	{
		// Token: 0x06007ED8 RID: 32472 RVA: 0x0039C8A4 File Offset: 0x0039AAA4
		private SPAnalyticsUsageServiceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.HttpStatusCode = HttpStatusCode.InternalServerError;
		}

		// Token: 0x06007ED9 RID: 32473 RVA: 0x0039C8B9 File Offset: 0x0039AAB9
		public SPAnalyticsUsageServiceException(string message, HttpStatusCode httpStatusCode)
			: base(message)
		{
			this.HttpStatusCode = httpStatusCode;
		}

		// Token: 0x06007EDA RID: 32474 RVA: 0x0039C8C9 File Offset: 0x0039AAC9
		public SPAnalyticsUsageServiceException(string message, HttpStatusCode httpStatusCode, Exception innerException)
			: base(message, innerException)
		{
			this.HttpStatusCode = httpStatusCode;
		}

		// Token: 0x170024F4 RID: 9460
		// (get) Token: 0x06007EDB RID: 32475 RVA: 0x0039C8DA File Offset: 0x0039AADA
		// (set) Token: 0x06007EDC RID: 32476 RVA: 0x0039C8E2 File Offset: 0x0039AAE2
		public HttpStatusCode HttpStatusCode { get; private set; }
	}
}
