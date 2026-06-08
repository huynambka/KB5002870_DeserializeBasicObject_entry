using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020B6 RID: 8374
	internal class SPPageReliabilityMonitor : SPReliabilityMonitor
	{
		// Token: 0x060148FF RID: 84223 RVA: 0x007F5111 File Offset: 0x007F3311
		internal SPPageReliabilityMonitor(string pageName, uint startTag, uint successTag, uint unexpectedFailureTag, uint threadAbortExceptionTag, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: base(pageName, startTag, successTag, unexpectedFailureTag, logType, properties)
		{
			this.threadAbortExceptionTag = threadAbortExceptionTag;
		}

		// Token: 0x06014900 RID: 84224 RVA: 0x007F512C File Offset: 0x007F332C
		internal void UnexpectedFailure(Exception ex, string comment, HttpContext context, uint unexpectedFailureTag)
		{
			if (context == null)
			{
				base.UnexpectedFailure(unexpectedFailureTag, this.scenarioName + " - httpContext is null", null);
				return;
			}
			if (context.Response == null)
			{
				base.UnexpectedFailure(unexpectedFailureTag, this.scenarioName + " - response is null", null);
				return;
			}
			if (ex == null)
			{
				base.UnexpectedFailure(unexpectedFailureTag, this.scenarioName + " - exception is null", null);
				return;
			}
			if (!(ex is ThreadAbortException))
			{
				base.UnexpectedFailure(unexpectedFailureTag, string.Concat(new string[]
				{
					this.scenarioName,
					" - ",
					comment,
					" - ",
					ex.ToString()
				}), null);
				return;
			}
			if (!context.Response.IsClientConnected)
			{
				base.ExpectedFailure(this.threadAbortExceptionTag, this.scenarioName + " - ThreadAbortException page closed by client", null);
				return;
			}
			if (this.HandleRedirectionFailureIfNecessary(context))
			{
				string text = string.Format("{0} - Redirecting to {1}.", this.scenarioName, context.Response.RedirectLocation);
				base.ExpectedFailure(this.threadAbortExceptionTag, text, null);
				return;
			}
			base.UnexpectedFailure(this.threadAbortExceptionTag, this.scenarioName + " - ThreadAbortException", null);
		}

		// Token: 0x06014901 RID: 84225 RVA: 0x007F5258 File Offset: 0x007F3458
		internal bool HandleRedirectionFailureIfNecessary(HttpContext context)
		{
			if (context != null && context.Response != null && context.Response.IsRequestBeingRedirected)
			{
				string text = string.Format("{0} - Redirecting to {1}.", this.scenarioName, context.Response.RedirectLocation);
				base.ExpectedFailure(this.threadAbortExceptionTag, text, null);
				return true;
			}
			return false;
		}

		// Token: 0x06014902 RID: 84226 RVA: 0x007F52AC File Offset: 0x007F34AC
		internal bool ExpectRedirection(HttpContext context)
		{
			if (context != null && context.Response != null && context.Response.IsRequestBeingRedirected)
			{
				base.Success(null);
				return true;
			}
			base.UnexpectedFailure(this.threadAbortExceptionTag, this.scenarioName + " - Did not redirect", null);
			return false;
		}

		// Token: 0x0400D6E0 RID: 55008
		protected readonly uint threadAbortExceptionTag;
	}
}
