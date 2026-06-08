using System;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000385 RID: 901
	internal sealed class SPAzureAccessControlDelegationServiceResponse
	{
		// Token: 0x06002AA1 RID: 10913 RVA: 0x001ED38E File Offset: 0x001EB58E
		internal SPAzureAccessControlDelegationServiceResponse(SPAzureAccessControlDelegationServiceResponseCode responseCode, string rawResponse)
		{
			this.m_ResponseCode = responseCode;
			this.m_RawResponse = rawResponse;
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x001ED3A4 File Offset: 0x001EB5A4
		public string RawResponse
		{
			get
			{
				return this.m_RawResponse;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x001ED3AC File Offset: 0x001EB5AC
		public SPAzureAccessControlDelegationServiceResponseCode ResponseCode
		{
			get
			{
				return this.m_ResponseCode;
			}
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x001ED3B4 File Offset: 0x001EB5B4
		internal T DecodeResponse<T>() where T : class
		{
			if (string.IsNullOrEmpty(this.m_RawResponse))
			{
				ULS.SendTraceTag(1855584U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "A response was not received from the delegation service.");
				throw new InvalidOperationException();
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Deserialize<T>(this.m_RawResponse);
		}

		// Token: 0x04001FAF RID: 8111
		private SPAzureAccessControlDelegationServiceResponseCode m_ResponseCode;

		// Token: 0x04001FB0 RID: 8112
		private string m_RawResponse;
	}
}
