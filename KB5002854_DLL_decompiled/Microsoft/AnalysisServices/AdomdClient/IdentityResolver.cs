using System;
using System.Security.Principal;
using System.Threading;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class IdentityResolver : IDisposable
{
	private WindowsImpersonationContext ctx;

	private IPrincipal originalPrincipal;

	private IdentityResolver(ConnectionInfo connInfo)
	{
		if (connInfo.RevertToProcessAccountForConnection)
		{
			return;
		}
		if (connInfo.UserIdentity == UserIdentityType.SharePointPrincipal)
		{
			if (!connInfo.SupportsSharePointAuth())
			{
				try
				{
					SetWindowsIdentity();
				}
				catch (Exception innerException)
				{
					throw new InvalidOperationException("", innerException);
				}
			}
		}
		else if (connInfo.SupportsSharePointAuth())
		{
			SetWindowsPrincipal();
		}
	}

	internal static IDisposable Resolve(ConnectionInfo connInfo)
	{
		return new IdentityResolver(connInfo);
	}

	public void Dispose()
	{
		if (ctx != null)
		{
			ctx.Undo();
			ctx = null;
		}
		if (originalPrincipal != null)
		{
			Thread.CurrentPrincipal = originalPrincipal;
			originalPrincipal = null;
		}
	}

	private void SetWindowsIdentity()
	{
		XmlaClient.TraceVerbose("Recovering windows identity from SharePoint");
		WindowsIdentity windowsIdentityFromCurrentPrincipal = XmlaClient.SPProxy.GetWindowsIdentityFromCurrentPrincipal();
		originalPrincipal = Thread.CurrentPrincipal;
		ctx = windowsIdentityFromCurrentPrincipal.Impersonate();
		Thread.CurrentPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
		XmlaClient.TraceVerbose("Set thread identity to user '{0}'", windowsIdentityFromCurrentPrincipal.Name);
	}

	private void SetWindowsPrincipal()
	{
		WindowsIdentity windowsIdentity = null;
		try
		{
			using (WindowsIdentity.Impersonate(IntPtr.Zero))
			{
				windowsIdentity = XmlaClient.SPProxy.GetWindowsIdentityFromCurrentPrincipal();
			}
		}
		catch
		{
		}
		if (windowsIdentity == null || !windowsIdentity.User.Equals(WindowsIdentity.GetCurrent().User))
		{
			XmlaClient.TraceVerbose("Setting windows principal on the thread to match the windows user {0}", WindowsIdentity.GetCurrent().Name);
			originalPrincipal = Thread.CurrentPrincipal;
			Thread.CurrentPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
		}
		else
		{
			XmlaClient.TraceVerbose("SharePoint principal matches windows user so leaving SharePoint principal. User {0}", WindowsIdentity.GetCurrent().Name);
		}
	}
}
