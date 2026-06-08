using System;
using System.Net;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.MobileMessage;

internal class SPErrorCodeHelper
{
	public static SPMobileMessageServiceErrorCode FromException(Exception e)
	{
		SPMobileMessageServiceErrorCode sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.UnknownError;
		if (e is WebException ex)
		{
			if (ex.Status == WebExceptionStatus.ConnectFailure)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebConnectFailure;
			}
			else if (ex.Status == WebExceptionStatus.MessageLengthLimitExceeded)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebMessageLengthLimitExceeded;
			}
			else if (ex.Status == WebExceptionStatus.NameResolutionFailure)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebNameResolutionFailure;
			}
			else if (ex.Status == WebExceptionStatus.ProtocolError)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebProtocolError;
			}
			else if (ex.Status == WebExceptionStatus.ProxyNameResolutionFailure)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebProxyNameResolutionFailure;
			}
			else if (ex.Status == WebExceptionStatus.ReceiveFailure)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebReceiveFailure;
			}
			else if (ex.Status == WebExceptionStatus.RequestProhibitedByProxy)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebRequestProhibitedByProxy;
			}
			else if (ex.Status == WebExceptionStatus.SecureChannelFailure)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebSecureChannelFailure;
			}
			else if (ex.Status == WebExceptionStatus.SendFailure)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebSendFailure;
			}
			else if (ex.Status == WebExceptionStatus.Timeout)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebTimeout;
			}
			else if (ex.Status == WebExceptionStatus.TrustFailure)
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebTrustFailure;
			}
			if (sPMobileMessageServiceErrorCode != SPMobileMessageServiceErrorCode.UnknownError)
			{
				return sPMobileMessageServiceErrorCode;
			}
		}
		if (e is SoapException ex2)
		{
			if (SoapException.IsClientFaultCode(ex2.Code))
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapClientFault;
			}
			else if (SoapException.IsMustUnderstandFaultCode(ex2.Code))
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapMustUnderstandFault;
			}
			else if (SoapException.IsServerFaultCode(ex2.Code))
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapServerFault;
			}
			else if (SoapException.IsVersionMismatchFaultCode(ex2.Code))
			{
				sPMobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapVersionMismatchFault;
			}
			if (sPMobileMessageServiceErrorCode != SPMobileMessageServiceErrorCode.UnknownError)
			{
				return sPMobileMessageServiceErrorCode;
			}
		}
		return sPMobileMessageServiceErrorCode;
	}

	public static string ToDescription(SPMobileMessageServiceErrorCode errorCode)
	{
		return errorCode switch
		{
			SPMobileMessageServiceErrorCode.Success => "No error was encountered.", 
			SPMobileMessageServiceErrorCode.WebConnectFailure => "Web fault: The remote service point could not be contacted at the transport level.", 
			SPMobileMessageServiceErrorCode.WebMessageLengthLimitExceeded => "Web fault: A message was received that exceeded the specified limit when sending a request or receiving a response from the server.", 
			SPMobileMessageServiceErrorCode.WebNameResolutionFailure => "Web fault: The name resolver service could not resolve the host name.", 
			SPMobileMessageServiceErrorCode.WebProtocolError => "Web fault: The response received from the server was complete but indicated a protocol-level error. For example, an HTTP protocol error such as 401 Access Denied would use this status.", 
			SPMobileMessageServiceErrorCode.WebProxyNameResolutionFailure => "Web fault: The name resolver service could not resolve the proxy host name.", 
			SPMobileMessageServiceErrorCode.WebReceiveFailure => "Web fault: A complete response was not received from the remote server.", 
			SPMobileMessageServiceErrorCode.WebRequestProhibitedByProxy => "Web fault: This request was not permitted by the proxy.", 
			SPMobileMessageServiceErrorCode.WebSecureChannelFailure => "Web fault: An error occurred while establishing a connection using SSL.", 
			SPMobileMessageServiceErrorCode.WebSendFailure => "Web fault: A complete request could not be sent to the remote server.", 
			SPMobileMessageServiceErrorCode.WebTimeout => "Web fault: No response was received during the time-out period for a request.", 
			SPMobileMessageServiceErrorCode.WebTrustFailure => "Web fault: A server certificate could not be validated.", 
			SPMobileMessageServiceErrorCode.SoapVersionMismatchFault => "SOAP fault: code = Version Mismatch.", 
			SPMobileMessageServiceErrorCode.SoapMustUnderstandFault => "SOAP fault: code = Must Understand.", 
			SPMobileMessageServiceErrorCode.SoapClientFault => "SOAP fault: code = Client.", 
			SPMobileMessageServiceErrorCode.SoapServerFault => "SOAP fault: code = Server.", 
			SPMobileMessageServiceErrorCode.UnknownError => "SOAP fault: code = Unknown Error.", 
			SPMobileMessageServiceErrorCode.InvalidResponse => "Failed to parse response xml.", 
			_ => "Unknown Error", 
		};
	}
}
