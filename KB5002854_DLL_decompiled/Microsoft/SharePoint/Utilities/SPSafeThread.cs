using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSafeThread
{
	public delegate void CodeToRun();

	public static void Execute(CodeToRun codeToRun)
	{
		try
		{
			codeToRun?.Invoke();
		}
		catch (Exception ex)
		{
			try
			{
				ULSTraceLevel level = ULSTraceLevel.Monitorable;
				if (ex is ThreadAbortException)
				{
					level = ULSTraceLevel.Verbose;
				}
				ULS.SendTraceTag(1872718u, ULSCat.msoulscat_WSS_General, level, "The background thread crashed with exception : '{0}' Stack Trace : '{1}'", ex.Message, ex.StackTrace);
			}
			catch
			{
			}
		}
	}

	private SPSafeThread()
	{
	}
}
