using System;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003787 RID: 14215
	[ClientServiceProcessingHandler]
	internal sealed class ODataHybridErrorHandler : ClientServiceProcessingHandler
	{
		// Token: 0x06020F0E RID: 134926 RVA: 0x00B681EC File Offset: 0x00B663EC
		protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
		{
			errorInformation = null;
			ODataHybridException ex2 = ex as ODataHybridException;
			if (ex2 != null)
			{
				errorInformation = new ErrorInformation();
				errorInformation.HttpStatusCode = new HttpStatusCode?(ex2.StatusCode);
				Exception innerException = ex2.InnerException;
				if (!string.IsNullOrEmpty(ex2.Message))
				{
					errorInformation.ErrorValue = ex2.ToString();
					errorInformation.Message = ex2.Message;
				}
				else if (innerException != null)
				{
					errorInformation.ErrorValue = innerException.ToString();
					errorInformation.Message = innerException.Message;
				}
				this.SetErrorCodeHeader(errorInformation.HttpStatusCode.ToString());
				return true;
			}
			return false;
		}

		// Token: 0x06020F0F RID: 134927 RVA: 0x00B68290 File Offset: 0x00B66490
		private void SetErrorCodeHeader(string errorCode)
		{
			HttpResponse response = HttpContext.Current.Response;
			ODataHybridHeaderProcessor.SetErrorCodeHeader(response.Headers, errorCode);
		}
	}
}
