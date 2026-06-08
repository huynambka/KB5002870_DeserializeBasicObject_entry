using System;
using System.Net;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020012A8 RID: 4776
	internal class SPConnectorException : ClientServiceException
	{
		// Token: 0x0600BD17 RID: 48407 RVA: 0x004C91AF File Offset: 0x004C73AF
		public SPConnectorException(HttpStatusCode httpCode)
			: this(httpCode, null)
		{
		}

		// Token: 0x0600BD18 RID: 48408 RVA: 0x004C91BC File Offset: 0x004C73BC
		public SPConnectorException(HttpStatusCode httpCode, string message)
			: base(message)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(httpCode)
			};
		}

		// Token: 0x0600BD19 RID: 48409 RVA: 0x004C91EC File Offset: 0x004C73EC
		public SPConnectorException(HttpStatusCode httpCode, string message, Exception innerException)
			: base(message, innerException)
		{
			base.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = new HttpStatusCode?(httpCode)
			};
		}
	}
}
