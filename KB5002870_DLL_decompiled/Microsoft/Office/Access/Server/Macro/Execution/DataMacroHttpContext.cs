using System;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal sealed class DataMacroHttpContext : IDisposable
{
	private bool m_createdNewContext;

	private bool m_disposed;

	private HttpContext m_oldContext;

	public DataMacroHttpContext(SPWeb web, int macroLimit, string sessionId)
	{
		Initialize(web.Site.HostName, web.ServerRelativeUrl, macroLimit, sessionId);
		SPControl.SetContextWeb(HttpContext.Current, web);
	}

	public DataMacroHttpContext(string hostName, string serverRelativeUrl, int macroLimit, string sessionId)
	{
		Initialize(hostName, serverRelativeUrl, macroLimit, sessionId);
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			ULS.ShipAssertTag(1714894433u, ULSCat.msoulscat_ACCSRV14_Data, HttpContext.Current != null, "DataMacroHttpContext.Dispose: HttpContext.Current should not be null.");
			ULS.ShipAssertTag(1714894434u, ULSCat.msoulscat_ACCSRV14_Data, m_oldContext == HttpContext.Current, "DataMacroHttpContext.Dispose: HttpContext.Current changed since the DataMacroHttpContext was constructed.");
			if (m_createdNewContext)
			{
				ULS.SendTraceTag(1714894435u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataMacroHttpContext.Dispose: Removing HttpContext with timestamp: {0}", HttpContext.Current.Timestamp);
				HttpContext.Current = null;
			}
			else
			{
				ULS.SendTraceTag(1714894436u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataMacroHttpContext.Dispose: Not removing preexisting HttpContext with timestamp: {0}", HttpContext.Current.Timestamp);
				MacroStartSettings.CurrentSettings = null;
			}
			GC.SuppressFinalize(this);
			m_disposed = true;
		}
	}

	private void Initialize(string hostName, string relativeUrl, int macroLimit, string sessionId)
	{
		if (HttpContext.Current == null)
		{
			string page = relativeUrl.Substring(1);
			HttpWorkerRequest httpWorkerRequest = null;
			httpWorkerRequest = (HostingEnvironment.IsHosted ? new FakeHttpWorkerRequest(hostName, HostingEnvironment.ApplicationVirtualPath, page) : new FakeHttpWorkerRequest(hostName, string.Empty, page));
			HttpContext httpContext = new HttpContext(httpWorkerRequest);
			httpContext.User = Thread.CurrentPrincipal;
			HttpContext.Current = httpContext;
			m_createdNewContext = true;
			ULS.SendTraceTag(1714894437u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataMacroHttpContext.Initialize: Created new HttpContext with timestamp: {0}", httpContext.Timestamp);
		}
		else
		{
			ULS.SendTraceTag(1714894438u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataMacroHttpContext.Initialize: Using existing HttpContext with timestamp: {0}", HttpContext.Current.Timestamp);
		}
		MacroStartSettings macroStartSettings = MacroStartSettings.TryGetMacroSettingsFromContext(HttpContext.Current);
		if (macroStartSettings == null)
		{
			macroStartSettings = (MacroStartSettings.CurrentSettings = new MacroStartSettings());
		}
		macroStartSettings.MacroLimit = macroLimit;
		macroStartSettings.AdsSessionId = sessionId;
		m_oldContext = HttpContext.Current;
	}
}
