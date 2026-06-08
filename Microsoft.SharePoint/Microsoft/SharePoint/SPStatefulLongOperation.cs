using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001FCF RID: 8143
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPStatefulLongOperation : SPLongOperation
	{
		// Token: 0x06014145 RID: 82245 RVA: 0x007C70F5 File Offset: 0x007C52F5
		private SPStatefulLongOperation()
		{
		}

		// Token: 0x06014146 RID: 82246 RVA: 0x007C70FD File Offset: 0x007C52FD
		public static void Begin(SPStatefulLongOperation.BeginStatefulOperation beginOperation)
		{
			SPStatefulLongOperation.Begin(null, null, beginOperation);
		}

		// Token: 0x06014147 RID: 82247 RVA: 0x007C7108 File Offset: 0x007C5308
		public static void Begin(string leadingHtml, string trailingHtml, SPStatefulLongOperation.BeginStatefulOperation beginOperation)
		{
			if (beginOperation == null)
			{
				throw new ArgumentNullException("beginOperation");
			}
			using (SPStatefulLongOperation spstatefulLongOperation = new SPStatefulLongOperation())
			{
				if (leadingHtml != null)
				{
					spstatefulLongOperation.LeadingHTML = leadingHtml;
				}
				if (trailingHtml != null)
				{
					spstatefulLongOperation.TrailingHTML = trailingHtml;
				}
				spstatefulLongOperation.Begin(false);
				try
				{
					beginOperation(spstatefulLongOperation);
				}
				catch (Exception ex)
				{
					if (ex.GetType() != typeof(ThreadAbortException))
					{
						SPUtility.RedirectToErrorPage(ex.Message, null, null, HttpContext.Current);
					}
				}
			}
		}

		// Token: 0x06014148 RID: 82248 RVA: 0x007C7214 File Offset: 0x007C5414
		public void Run(SPStatefulLongOperation.RunStatefulOperation runOperation)
		{
			using (SPLongOperationState splongOperationState = new SPLongOperationState())
			{
				CultureInfo currentThreadCulture = Thread.CurrentThread.CurrentCulture;
				CultureInfo currentThreadUICulture = Thread.CurrentThread.CurrentUICulture;
				if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
				{
					SPThreadPool.RunAsyncWorkItemWithImpersonation(delegate(object state)
					{
						this.SetThreadCultureAndRun(runOperation, state as SPLongOperationState, currentThreadCulture, currentThreadUICulture);
					}, splongOperationState, new TimerCallback(this.UpdateProgress), splongOperationState, 1000);
				}
				else
				{
					SPUserToken spuserToken = null;
					SPContext spcontext = SPContext.Current;
					if (spcontext != null && spcontext.Site != null)
					{
						spuserToken = spcontext.Site.UserToken;
					}
					if (spuserToken == null)
					{
						throw new UnauthorizedAccessException();
					}
					SPThreadPool.RunAsyncWorkItemWithUserToken(delegate(object state)
					{
						this.SetThreadCultureAndRun(runOperation, state as SPLongOperationState, currentThreadCulture, currentThreadUICulture);
					}, splongOperationState, new TimerCallback(this.UpdateProgress), splongOperationState, 1000, spuserToken);
				}
			}
		}

		// Token: 0x06014149 RID: 82249 RVA: 0x007C731C File Offset: 0x007C551C
		private void SetThreadCultureAndRun(SPStatefulLongOperation.RunStatefulOperation runOperation, SPLongOperationState state, CultureInfo culture, CultureInfo uICulture)
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			try
			{
				SPUtility.SetThreadCulture(culture, uICulture);
				runOperation(state);
			}
			finally
			{
				SPUtility.SetThreadCulture(currentCulture, currentUICulture);
			}
		}

		// Token: 0x0601414A RID: 82250 RVA: 0x007C7368 File Offset: 0x007C5568
		private void UpdateProgress(object state)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && !DeltaPage.IsRenderingDelta(httpContext))
			{
				SPLongOperationState splongOperationState = state as SPLongOperationState;
				string text = null;
				if (splongOperationState != null)
				{
					text = splongOperationState.Status;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "<!-- -->";
				}
				HttpContext.Current.Response.Write(text);
				HttpContext.Current.Response.Flush();
			}
		}

		// Token: 0x02001FD0 RID: 8144
		// (Invoke) Token: 0x0601414C RID: 82252
		public delegate void BeginStatefulOperation(SPStatefulLongOperation longOperation);

		// Token: 0x02001FD1 RID: 8145
		// (Invoke) Token: 0x06014150 RID: 82256
		public delegate void RunStatefulOperation(SPLongOperationState state);
	}
}
