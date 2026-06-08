using System.Collections.Specialized;
using System.IO;
using System.Net.Mime;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class CobaltHandler : IHttpHandler
{
	public class RequestImpl : HttpCobaltRequestHandler.Request
	{
		private readonly HttpContext _context;

		public override NameValueCollection Headers => _context.Request.Headers;

		public override Stream InputStream => _context.Request.InputStream;

		public RequestImpl(HttpContext context)
		{
			_context = context;
		}
	}

	public class ResponseImpl : HttpCobaltRequestHandler.Response
	{
		private readonly HttpContext _context;

		public override ContentType ContentType
		{
			get
			{
				return new ContentType(_context.Response.ContentType);
			}
			set
			{
				_context.Response.ContentType = value.ToString();
			}
		}

		public override Stream OutputStream => _context.Response.OutputStream;

		public override int StatusCode
		{
			get
			{
				return _context.Response.StatusCode;
			}
			set
			{
				_context.Response.StatusCode = value;
			}
		}

		public ResponseImpl(HttpContext context)
		{
			_context = context;
		}

		public override void AddHeader(string key, string value)
		{
			_context.Response.AddHeader(key, value);
		}
	}

	public bool IsReusable => true;

	static CobaltHandler()
	{
		Context.Global.SetHostServices((HostServices)(object)HostServices.Instance);
	}

	public void ProcessRequest(HttpContext httpContext)
	{
		if (!SPKillSwitch.IsActivated(RequestInstrumentationScopeManager.RequestInstrumentationScopeManagerKillSwitch, "8/30/2017", "RequestInstrumentationScopeManagerKillSwitch"))
		{
			using (ComponentTracer.Create(ComponentId.SharePointRequestModule, "ProcessRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stssoap\\cobalt\\CobaltHandler.cs", 28))
			{
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(17686914u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cobalt, (ULSTraceLevel)50, "Cobalt.ashx"))
				{
					SPHttpRequestBatchExecutor.Execute((HttpCobaltRequestHandler.Request)new RequestImpl(httpContext), (HttpCobaltRequestHandler.Response)new ResponseImpl(httpContext));
					return;
				}
			}
		}
		Context context = Context.CreateInstance(synchronize: false, (HostServices)(object)HostServices.Instance);
		using (ComponentTracer.Create(ComponentId.SharePointRequestModule, "ProcessRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stssoap\\cobalt\\CobaltHandler.cs", 44))
		{
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(24512449u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cobalt, (ULSTraceLevel)50, "Cobalt.ashx"))
			{
				using (new PushContext(context))
				{
					SPHttpRequestBatchExecutor.Execute((HttpCobaltRequestHandler.Request)new RequestImpl(httpContext), (HttpCobaltRequestHandler.Response)new ResponseImpl(httpContext));
				}
			}
		}
	}
}
