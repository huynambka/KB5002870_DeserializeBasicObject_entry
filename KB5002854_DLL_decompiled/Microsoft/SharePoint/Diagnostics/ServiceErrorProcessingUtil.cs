using System;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.ServiceModel.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class ServiceErrorProcessingUtil
{
	public static void SetError(HttpStatusCode error, string message)
	{
		ULS.SendTraceTag(1802057580u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "WCF Request {0} failed with error {1}", WebOperationContext.Current.IncomingRequest.Method, message);
		throw new WebFaultException<string>(message, error);
	}

	public static void SetException(HttpStatusCode error, Exception ex)
	{
		string text = ((!(ex is WebFaultException<string> ex2)) ? ex.Message : ex2.Detail);
		ULS.SendTraceTag(1802057581u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "WCF Request {0} failed with error {1}, StackTrace {2}", WebOperationContext.Current.IncomingRequest.Method, text, ex.StackTrace);
		throw new WebFaultException<string>(text, error);
	}

	public static bool VerifyPathSegmentIsGuid(string pathSegment, out Guid value)
	{
		bool result = false;
		value = Guid.Empty;
		if (!string.IsNullOrEmpty(pathSegment))
		{
			try
			{
				value = new Guid(pathSegment);
				result = true;
			}
			catch (FormatException ex)
			{
				SetError(HttpStatusCode.BadRequest, string.Format(CultureInfo.InvariantCulture, "{0} cannot be converted to Guid: {1}", new object[2] { pathSegment, ex.Message }));
			}
		}
		return result;
	}

	public static bool VerifyPathSegmentIsLong(string pathSegment, out long value)
	{
		bool result = false;
		value = 0L;
		if (!string.IsNullOrEmpty(pathSegment))
		{
			if (long.TryParse(pathSegment, out value))
			{
				result = true;
			}
			else
			{
				SetError(HttpStatusCode.BadRequest, string.Format(CultureInfo.InvariantCulture, "{0} cannot be converted to long", new object[1] { pathSegment }));
			}
		}
		return result;
	}
}
