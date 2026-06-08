using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class StateModule : IHttpModule
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IHttpModule.Init(HttpApplication context)
	{
		context.ReleaseRequestState += context_ReleaseRequestState;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IHttpModule.Dispose()
	{
	}

	private void context_ReleaseRequestState(object sender, EventArgs e)
	{
		HttpApplication httpApplication = (HttpApplication)sender;
		HttpContext context = httpApplication.Context;
		if (StateManager.HasManager(context))
		{
			IDisposable manager = StateManager.GetManager(context);
			try
			{
				manager?.Dispose();
			}
			catch (StateServiceLocalizedException)
			{
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(1651323001u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateModule.context_ReleaseRequestState(): Exception caught while calling manager.Dispose(): {0}", ex2.Message);
			}
			catch (ArgumentNullException)
			{
			}
		}
	}
}
