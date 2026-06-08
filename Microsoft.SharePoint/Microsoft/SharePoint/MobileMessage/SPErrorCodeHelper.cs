using System;
using System.Net;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001591 RID: 5521
	internal class SPErrorCodeHelper
	{
		// Token: 0x0600E191 RID: 57745 RVA: 0x0058DF64 File Offset: 0x0058C164
		public static SPMobileMessageServiceErrorCode FromException(Exception e)
		{
			SPMobileMessageServiceErrorCode spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.UnknownError;
			WebException ex = e as WebException;
			if (ex != null)
			{
				if (ex.Status == WebExceptionStatus.ConnectFailure)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebConnectFailure;
				}
				else if (ex.Status == WebExceptionStatus.MessageLengthLimitExceeded)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebMessageLengthLimitExceeded;
				}
				else if (ex.Status == WebExceptionStatus.NameResolutionFailure)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebNameResolutionFailure;
				}
				else if (ex.Status == WebExceptionStatus.ProtocolError)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebProtocolError;
				}
				else if (ex.Status == WebExceptionStatus.ProxyNameResolutionFailure)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebProxyNameResolutionFailure;
				}
				else if (ex.Status == WebExceptionStatus.ReceiveFailure)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebReceiveFailure;
				}
				else if (ex.Status == WebExceptionStatus.RequestProhibitedByProxy)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebRequestProhibitedByProxy;
				}
				else if (ex.Status == WebExceptionStatus.SecureChannelFailure)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebSecureChannelFailure;
				}
				else if (ex.Status == WebExceptionStatus.SendFailure)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebSendFailure;
				}
				else if (ex.Status == WebExceptionStatus.Timeout)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebTimeout;
				}
				else if (ex.Status == WebExceptionStatus.TrustFailure)
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.WebTrustFailure;
				}
				if (spmobileMessageServiceErrorCode != SPMobileMessageServiceErrorCode.UnknownError)
				{
					return spmobileMessageServiceErrorCode;
				}
			}
			SoapException ex2 = e as SoapException;
			if (ex2 != null)
			{
				if (SoapException.IsClientFaultCode(ex2.Code))
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapClientFault;
				}
				else if (SoapException.IsMustUnderstandFaultCode(ex2.Code))
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapMustUnderstandFault;
				}
				else if (SoapException.IsServerFaultCode(ex2.Code))
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapServerFault;
				}
				else if (SoapException.IsVersionMismatchFaultCode(ex2.Code))
				{
					spmobileMessageServiceErrorCode = SPMobileMessageServiceErrorCode.SoapVersionMismatchFault;
				}
				if (spmobileMessageServiceErrorCode != SPMobileMessageServiceErrorCode.UnknownError)
				{
					return spmobileMessageServiceErrorCode;
				}
			}
			return spmobileMessageServiceErrorCode;
		}

		// Token: 0x0600E192 RID: 57746 RVA: 0x0058E07C File Offset: 0x0058C27C
		public static string ToDescription(SPMobileMessageServiceErrorCode errorCode)
		{
			if (errorCode == SPMobileMessageServiceErrorCode.Success)
			{
				return "No error was encountered.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebConnectFailure)
			{
				return "Web fault: The remote service point could not be contacted at the transport level.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebMessageLengthLimitExceeded)
			{
				return "Web fault: A message was received that exceeded the specified limit when sending a request or receiving a response from the server.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebNameResolutionFailure)
			{
				return "Web fault: The name resolver service could not resolve the host name.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebProtocolError)
			{
				return "Web fault: The response received from the server was complete but indicated a protocol-level error. For example, an HTTP protocol error such as 401 Access Denied would use this status.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebProxyNameResolutionFailure)
			{
				return "Web fault: The name resolver service could not resolve the proxy host name.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebReceiveFailure)
			{
				return "Web fault: A complete response was not received from the remote server.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebRequestProhibitedByProxy)
			{
				return "Web fault: This request was not permitted by the proxy.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebSecureChannelFailure)
			{
				return "Web fault: An error occurred while establishing a connection using SSL.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebSendFailure)
			{
				return "Web fault: A complete request could not be sent to the remote server.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebTimeout)
			{
				return "Web fault: No response was received during the time-out period for a request.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.WebTrustFailure)
			{
				return "Web fault: A server certificate could not be validated.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.SoapVersionMismatchFault)
			{
				return "SOAP fault: code = Version Mismatch.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.SoapMustUnderstandFault)
			{
				return "SOAP fault: code = Must Understand.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.SoapClientFault)
			{
				return "SOAP fault: code = Client.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.SoapServerFault)
			{
				return "SOAP fault: code = Server.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.UnknownError)
			{
				return "SOAP fault: code = Unknown Error.";
			}
			if (errorCode == SPMobileMessageServiceErrorCode.InvalidResponse)
			{
				return "Failed to parse response xml.";
			}
			return "Unknown Error";
		}
	}
}
