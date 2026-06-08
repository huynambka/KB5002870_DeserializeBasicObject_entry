using System;
using System.Globalization;
using System.ServiceModel;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

public static class SPSecurityTokenServiceFailureUtilities
{
	public static void ThrowTokenIssuanceFailureException(string errorNamespace, string errorCode)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		if (string.IsNullOrEmpty(errorNamespace))
		{
			throw new ArgumentNullException("errorNamespace");
		}
		if (string.IsNullOrEmpty(errorCode))
		{
			throw new ArgumentNullException("errorCode");
		}
		ULS.SendTraceTag(6157142u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Throwing token issuance failure exception. ErrorCode: {0}", errorCode);
		InvalidRequestFaultException ex = new InvalidRequestFaultException("http://www.w3.org/2003/05/soap-envelope", "http://docs.oasis-open.org/ws-sx/ws-trust/200512");
		FaultCode subCode = new FaultCode(errorCode, errorNamespace);
		FaultCode subCode2 = new FaultCode("InvalidRequest", ((FaultException)(object)ex).Code.Namespace, subCode);
		FaultCode code = new FaultCode(((FaultException)(object)ex).Code.Name, ((FaultException)(object)ex).Code.Namespace, subCode2);
		FaultException ex2 = new FaultException(((Exception)(object)ex).Message, code);
		throw ex2;
	}

	public static bool IsTokenIssuanceFailureException(Exception ex)
	{
		string errorNamespace = null;
		string errorCode = null;
		return IsTokenIssuanceFailureException(ex, out errorNamespace, out errorCode);
	}

	public static bool IsTokenIssuanceFailureException(Exception exception, out string errorNamespace, out string errorCode)
	{
		bool flag = false;
		FaultException ex = exception as FaultException;
		errorNamespace = null;
		errorCode = null;
		if (ex == null)
		{
			flag = false;
		}
		else if (ex.Message == null || !string.Equals("ID3035: The request was not valid or is malformed.", ex.Message, StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		else if (ex.Code == null || ex.Code.Name == null || !string.Equals("Sender", ex.Code.Name, StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		else if (ex.Code.Namespace == null || !string.Equals("http://www.w3.org/2003/05/soap-envelope", ex.Code.Namespace, StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		else if (ex.Code.SubCode == null || ex.Code.SubCode.Name == null || !string.Equals(ex.Code.SubCode.Name, "InvalidRequest", StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		else if (ex.Code.SubCode.Namespace == null || !string.Equals("http://www.w3.org/2003/05/soap-envelope", ex.Code.SubCode.Namespace, StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		else if (ex.Code.SubCode.SubCode == null || ex.Code.SubCode.SubCode.Name == null || ex.Code.SubCode.SubCode.Namespace == null)
		{
			flag = false;
		}
		else
		{
			flag = true;
			errorNamespace = ex.Code.SubCode.SubCode.Namespace;
			errorCode = ex.Code.SubCode.SubCode.Name;
		}
		return flag;
	}

	public static bool IsTokenIssuanceFailureExceptionInNameSpace(Exception exception, string errorNamespace)
	{
		if (string.IsNullOrEmpty(errorNamespace))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "errorNamespace"), "errorNamespace");
		}
		bool result = false;
		string errorNamespace2 = null;
		string errorCode = null;
		if (IsTokenIssuanceFailureException(exception, out errorNamespace2, out errorCode))
		{
			result = string.Equals(errorNamespace2, errorNamespace, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	public static bool IsSpecificTokenIssuanceFailureException(Exception exception, string errorNamespace, string errorCode)
	{
		if (string.IsNullOrEmpty(errorNamespace))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "errorNamespace"), "errorNamespace");
		}
		if (string.IsNullOrEmpty(errorCode))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "errorCode"), "errorCode");
		}
		bool result = false;
		string errorNamespace2 = null;
		string errorCode2 = null;
		if (IsTokenIssuanceFailureException(exception, out errorNamespace2, out errorCode2))
		{
			result = string.Equals(errorNamespace2, errorNamespace, StringComparison.OrdinalIgnoreCase) && string.Equals(errorCode2, errorCode, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}
}
