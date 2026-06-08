using System;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.ServiceModel.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001991 RID: 6545
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class ServiceErrorProcessingUtil
	{
		// Token: 0x060108BC RID: 67772 RVA: 0x00659364 File Offset: 0x00657564
		public static void SetError(HttpStatusCode error, string message)
		{
			ULS.SendTraceTag(1802057580U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "WCF Request {0} failed with error {1}", new object[]
			{
				WebOperationContext.Current.IncomingRequest.Method,
				message
			});
			throw new WebFaultException<string>(message, error);
		}

		// Token: 0x060108BD RID: 67773 RVA: 0x006593AC File Offset: 0x006575AC
		public static void SetException(HttpStatusCode error, Exception ex)
		{
			WebFaultException<string> webFaultException = ex as WebFaultException<string>;
			string text = ((webFaultException == null) ? ex.Message : webFaultException.Detail);
			ULS.SendTraceTag(1802057581U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "WCF Request {0} failed with error {1}, StackTrace {2}", new object[]
			{
				WebOperationContext.Current.IncomingRequest.Method,
				text,
				ex.StackTrace
			});
			throw new WebFaultException<string>(text, error);
		}

		// Token: 0x060108BE RID: 67774 RVA: 0x00659418 File Offset: 0x00657618
		public static bool VerifyPathSegmentIsGuid(string pathSegment, out Guid value)
		{
			bool flag = false;
			value = Guid.Empty;
			if (!string.IsNullOrEmpty(pathSegment))
			{
				try
				{
					value = new Guid(pathSegment);
					flag = true;
				}
				catch (FormatException ex)
				{
					ServiceErrorProcessingUtil.SetError(HttpStatusCode.BadRequest, string.Format(CultureInfo.InvariantCulture, "{0} cannot be converted to Guid: {1}", new object[] { pathSegment, ex.Message }));
				}
			}
			return flag;
		}

		// Token: 0x060108BF RID: 67775 RVA: 0x0065948C File Offset: 0x0065768C
		public static bool VerifyPathSegmentIsLong(string pathSegment, out long value)
		{
			bool flag = false;
			value = 0L;
			if (!string.IsNullOrEmpty(pathSegment))
			{
				if (long.TryParse(pathSegment, out value))
				{
					flag = true;
				}
				else
				{
					ServiceErrorProcessingUtil.SetError(HttpStatusCode.BadRequest, string.Format(CultureInfo.InvariantCulture, "{0} cannot be converted to long", new object[] { pathSegment }));
				}
			}
			return flag;
		}
	}
}
