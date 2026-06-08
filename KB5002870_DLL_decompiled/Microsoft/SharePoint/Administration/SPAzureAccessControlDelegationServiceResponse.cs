using System;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlDelegationServiceResponse
{
	private SPAzureAccessControlDelegationServiceResponseCode m_ResponseCode;

	private string m_RawResponse;

	public string RawResponse => m_RawResponse;

	public SPAzureAccessControlDelegationServiceResponseCode ResponseCode => m_ResponseCode;

	internal SPAzureAccessControlDelegationServiceResponse(SPAzureAccessControlDelegationServiceResponseCode responseCode, string rawResponse)
	{
		m_ResponseCode = responseCode;
		m_RawResponse = rawResponse;
	}

	internal T DecodeResponse<T>() where T : class
	{
		if (string.IsNullOrEmpty(m_RawResponse))
		{
			ULS.SendTraceTag(1855584u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "A response was not received from the delegation service.");
			throw new InvalidOperationException();
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Deserialize<T>(m_RawResponse);
	}
}
