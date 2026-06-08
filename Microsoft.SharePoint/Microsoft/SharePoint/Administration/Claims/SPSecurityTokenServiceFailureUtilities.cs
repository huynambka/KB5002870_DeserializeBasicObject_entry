using System;
using System.Globalization;
using System.ServiceModel;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B76 RID: 7030
	public static class SPSecurityTokenServiceFailureUtilities
	{
		// Token: 0x060117C2 RID: 71618 RVA: 0x006CB8E0 File Offset: 0x006C9AE0
		public static void ThrowTokenIssuanceFailureException(string errorNamespace, string errorCode)
		{
			if (string.IsNullOrEmpty(errorNamespace))
			{
				throw new ArgumentNullException("errorNamespace");
			}
			if (string.IsNullOrEmpty(errorCode))
			{
				throw new ArgumentNullException("errorCode");
			}
			ULS.SendTraceTag(6157142U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Throwing token issuance failure exception. ErrorCode: {0}", new object[] { errorCode });
			InvalidRequestFaultException ex = new InvalidRequestFaultException("http://www.w3.org/2003/05/soap-envelope", "http://docs.oasis-open.org/ws-sx/ws-trust/200512");
			FaultCode faultCode = new FaultCode(errorCode, errorNamespace);
			FaultCode faultCode2 = new FaultCode("InvalidRequest", ex.Code.Namespace, faultCode);
			FaultCode faultCode3 = new FaultCode(ex.Code.Name, ex.Code.Namespace, faultCode2);
			FaultException ex2 = new FaultException(ex.Message, faultCode3);
			throw ex2;
		}

		// Token: 0x060117C3 RID: 71619 RVA: 0x006CB994 File Offset: 0x006C9B94
		public static bool IsTokenIssuanceFailureException(Exception ex)
		{
			string text = null;
			string text2 = null;
			return SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureException(ex, out text, out text2);
		}

		// Token: 0x060117C4 RID: 71620 RVA: 0x006CB9B0 File Offset: 0x006C9BB0
		public static bool IsTokenIssuanceFailureException(Exception exception, out string errorNamespace, out string errorCode)
		{
			FaultException ex = exception as FaultException;
			errorNamespace = null;
			errorCode = null;
			bool flag;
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

		// Token: 0x060117C5 RID: 71621 RVA: 0x006CBB44 File Offset: 0x006C9D44
		public static bool IsTokenIssuanceFailureExceptionInNameSpace(Exception exception, string errorNamespace)
		{
			if (string.IsNullOrEmpty(errorNamespace))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "errorNamespace" }), "errorNamespace");
			}
			bool flag = false;
			string text = null;
			string text2 = null;
			bool flag2 = SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureException(exception, out text, out text2);
			if (flag2)
			{
				flag = string.Equals(text, errorNamespace, StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}

		// Token: 0x060117C6 RID: 71622 RVA: 0x006CBBA4 File Offset: 0x006C9DA4
		public static bool IsSpecificTokenIssuanceFailureException(Exception exception, string errorNamespace, string errorCode)
		{
			if (string.IsNullOrEmpty(errorNamespace))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "errorNamespace" }), "errorNamespace");
			}
			if (string.IsNullOrEmpty(errorCode))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "errorCode" }), "errorCode");
			}
			bool flag = false;
			string text = null;
			string text2 = null;
			bool flag2 = SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureException(exception, out text, out text2);
			if (flag2)
			{
				flag = string.Equals(text, errorNamespace, StringComparison.OrdinalIgnoreCase) && string.Equals(text2, errorCode, StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}
	}
}
