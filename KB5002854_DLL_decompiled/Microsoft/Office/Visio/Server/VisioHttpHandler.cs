using System;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Visio.Server;

public sealed class VisioHttpHandler : IHttpAsyncHandler, IHttpHandler
{
	public bool IsReusable => true;

	public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback callback, object asyncState)
	{
		ULS.SendTraceTag(963407725u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "VisioHttpHandler.BeginProcessRequest");
		ULS.PerfmonIncrement(PCID.VsrvVWARequestsReceivedPerSecond, 1L);
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		try
		{
			SPUtility.SetThreadCulture(contextWeb);
		}
		finally
		{
			((IDisposable)contextWeb)?.Dispose();
		}
		string strA = context.Request.QueryString["V"];
		FrontEndAsyncTaskBase frontEndAsyncTaskBase = ((string.Compare(strA, "15", StringComparison.OrdinalIgnoreCase) != 0) ? ((FrontEndAsyncTaskBase)new GetDiagramAsyncTask(context, callback, asyncState)) : ((FrontEndAsyncTaskBase)new FrontEndAsyncTask(context, callback, asyncState)));
		try
		{
			frontEndAsyncTaskBase.Start();
			return frontEndAsyncTaskBase;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963407726u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "VisioHttpHandler.BeginProcessRequest failed. {0} {1}", context.Request.RawUrl, ex.ToString());
			throw;
		}
	}

	public void EndProcessRequest(IAsyncResult result)
	{
		ULS.SendTraceTag(963407727u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "VisioHttpHandler.EndProcessRequest");
	}

	public void ProcessRequest(HttpContext context)
	{
		throw new InvalidOperationException();
	}
}
