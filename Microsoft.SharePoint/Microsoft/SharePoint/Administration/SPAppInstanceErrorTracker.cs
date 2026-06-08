using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001D89 RID: 7561
	internal static class SPAppInstanceErrorTracker
	{
		// Token: 0x17005A85 RID: 23173
		// (get) Token: 0x06012AA5 RID: 76453 RVA: 0x00725BAE File Offset: 0x00723DAE
		private static Stack<SPAppInstanceErrorDetails> ErrorDetails
		{
			get
			{
				if (SPAppInstanceErrorTracker.errorDetails == null)
				{
					SPAppInstanceErrorTracker.errorDetails = new Stack<SPAppInstanceErrorDetails>(7);
				}
				return SPAppInstanceErrorTracker.errorDetails;
			}
		}

		// Token: 0x06012AA6 RID: 76454 RVA: 0x00725BC7 File Offset: 0x00723DC7
		internal static void PushErrorContext(SPAppInstanceErrorType type, Type source, string detailToken)
		{
			SPAppInstanceErrorTracker.ErrorDetails.Push(SPAppInstanceErrorDetails.Create(type, source, detailToken));
		}

		// Token: 0x06012AA7 RID: 76455 RVA: 0x00725BDB File Offset: 0x00723DDB
		internal static void PopErrorContext()
		{
			SPAppInstanceErrorTracker.ErrorDetails.Pop();
		}

		// Token: 0x17005A86 RID: 23174
		// (get) Token: 0x06012AA8 RID: 76456 RVA: 0x00725BE8 File Offset: 0x00723DE8
		internal static SPAppInstanceErrorDetails TopErrorContext
		{
			get
			{
				if (SPAppInstanceErrorTracker.ErrorDetails.Count > 0)
				{
					return SPAppInstanceErrorTracker.ErrorDetails.Peek();
				}
				return null;
			}
		}

		// Token: 0x06012AA9 RID: 76457 RVA: 0x00725C04 File Offset: 0x00723E04
		internal static SPAppInstanceErrorDetails GetCurrentError(Exception ex)
		{
			SPAppInstanceErrorDetails spappInstanceErrorDetails = SPAppInstanceErrorTracker.TopErrorContext;
			if (spappInstanceErrorDetails == null)
			{
				ULS.SendTraceTag(2376226U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Returning unknown error since there are no tracked errors.");
				spappInstanceErrorDetails = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, null, "AppLifecycleError_Unknown");
			}
			if (ex != null)
			{
				spappInstanceErrorDetails.SetException(ex);
			}
			SPAppInstanceErrorTracker.ErrorDetails.Clear();
			ULS.SendTraceTag(2376227U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Returning error with exception information. Type: {0}, Source: {1}, Detail: {2}, Correlation: {3}, Exception: {4}", new object[] { spappInstanceErrorDetails.ErrorType, spappInstanceErrorDetails.Source, spappInstanceErrorDetails.ErrorDetail, spappInstanceErrorDetails.CorrelationId, ex });
			return spappInstanceErrorDetails;
		}

		// Token: 0x0400C515 RID: 50453
		[ThreadStatic]
		private static Stack<SPAppInstanceErrorDetails> errorDetails;
	}
}
