using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPStatefulLongOperation : SPLongOperation
{
	public delegate void BeginStatefulOperation(SPStatefulLongOperation longOperation);

	public delegate void RunStatefulOperation(SPLongOperationState state);

	private SPStatefulLongOperation()
	{
	}

	public static void Begin(BeginStatefulOperation beginOperation)
	{
		Begin(null, null, beginOperation);
	}

	public static void Begin(string leadingHtml, string trailingHtml, BeginStatefulOperation beginOperation)
	{
		if (beginOperation == null)
		{
			throw new ArgumentNullException("beginOperation");
		}
		using SPStatefulLongOperation sPStatefulLongOperation = new SPStatefulLongOperation();
		if (leadingHtml != null)
		{
			sPStatefulLongOperation.LeadingHTML = leadingHtml;
		}
		if (trailingHtml != null)
		{
			sPStatefulLongOperation.TrailingHTML = trailingHtml;
		}
		sPStatefulLongOperation.Begin(closeGearPageDiv: false);
		try
		{
			beginOperation(sPStatefulLongOperation);
		}
		catch (Exception ex)
		{
			if (ex.GetType() != typeof(ThreadAbortException))
			{
				SPUtility.RedirectToErrorPage(ex.Message, null, null, HttpContext.Current);
			}
		}
	}

	public void Run(RunStatefulOperation runOperation)
	{
		using SPLongOperationState sPLongOperationState = new SPLongOperationState();
		CultureInfo currentThreadCulture = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentThreadUICulture = Thread.CurrentThread.CurrentUICulture;
		if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
		{
			SPThreadPool.RunAsyncWorkItemWithImpersonation(delegate(object state)
			{
				SetThreadCultureAndRun(runOperation, state as SPLongOperationState, currentThreadCulture, currentThreadUICulture);
			}, sPLongOperationState, UpdateProgress, sPLongOperationState, 1000);
			return;
		}
		SPUserToken sPUserToken = null;
		SPContext current = SPContext.Current;
		if (current != null && current.Site != null)
		{
			sPUserToken = current.Site.UserToken;
		}
		if (sPUserToken == null)
		{
			throw new UnauthorizedAccessException();
		}
		SPThreadPool.RunAsyncWorkItemWithUserToken(delegate(object state)
		{
			SetThreadCultureAndRun(runOperation, state as SPLongOperationState, currentThreadCulture, currentThreadUICulture);
		}, sPLongOperationState, UpdateProgress, sPLongOperationState, 1000, sPUserToken);
	}

	private void SetThreadCultureAndRun(RunStatefulOperation runOperation, SPLongOperationState state, CultureInfo culture, CultureInfo uICulture)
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

	private void UpdateProgress(object state)
	{
		HttpContext current = HttpContext.Current;
		if (current != null && !DeltaPage.IsRenderingDelta(current))
		{
			SPLongOperationState sPLongOperationState = state as SPLongOperationState;
			string text = null;
			if (sPLongOperationState != null)
			{
				text = sPLongOperationState.Status;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "<!-- -->";
			}
			HttpContext.Current.Response.Write(text);
			HttpContext.Current.Response.Flush();
		}
	}
}
