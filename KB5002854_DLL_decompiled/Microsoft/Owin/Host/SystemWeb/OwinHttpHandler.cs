using System;
using System.Web;
using System.Web.Routing;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb;

public sealed class OwinHttpHandler : IHttpAsyncHandler, IHttpHandler
{
	private readonly string _pathBase;

	private readonly Func<OwinAppContext> _appAccessor;

	private readonly RequestContext _requestContext;

	private readonly string _requestPath;

	public bool IsReusable => true;

	public OwinHttpHandler()
		: this(Utils.NormalizePath(HttpRuntime.AppDomainAppVirtualPath), OwinApplication.Accessor)
	{
	}

	internal OwinHttpHandler(string pathBase, OwinAppContext app)
		: this(pathBase, () => app)
	{
	}

	internal OwinHttpHandler(string pathBase, Func<OwinAppContext> appAccessor)
	{
		_pathBase = pathBase;
		_appAccessor = appAccessor;
	}

	internal OwinHttpHandler(string pathBase, Func<OwinAppContext> appAccessor, RequestContext context, string path)
		: this(pathBase, appAccessor)
	{
		_requestContext = context;
		_requestPath = path;
	}

	void IHttpHandler.ProcessRequest(HttpContext context)
	{
		throw new NotImplementedException();
	}

	IAsyncResult IHttpAsyncHandler.BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
	{
		return BeginProcessRequest(new HttpContextWrapper(context), cb, extraData);
	}

	public IAsyncResult BeginProcessRequest(HttpContextBase httpContext, AsyncCallback callback, object extraData)
	{
		if (httpContext == null)
		{
			throw new ArgumentNullException("httpContext");
		}
		try
		{
			OwinAppContext owinAppContext = _appAccessor();
			RequestContext requestContext = _requestContext ?? new RequestContext(httpContext, new RouteData());
			string pathBase = _pathBase;
			string requestPath = _requestPath ?? (httpContext.Request.AppRelativeCurrentExecutionFilePath.Substring(1) + httpContext.Request.PathInfo);
			OwinCallContext owinCallContext = owinAppContext.CreateCallContext(requestContext, pathBase, requestPath, callback, extraData);
			try
			{
				owinCallContext.Execute();
			}
			catch (Exception ex)
			{
				if (!owinCallContext.TryRelayExceptionToIntegratedPipeline(sync: true, ex))
				{
					owinCallContext.Complete(sync: true, ErrorState.Capture(ex));
				}
			}
			return owinCallContext.AsyncResult;
		}
		catch (Exception exception)
		{
			CallContextAsyncResult callContextAsyncResult = new CallContextAsyncResult(null, callback, extraData);
			callContextAsyncResult.Complete(completedSynchronously: true, ErrorState.Capture(exception));
			return callContextAsyncResult;
		}
	}

	public void EndProcessRequest(IAsyncResult result)
	{
		CallContextAsyncResult.End(result);
	}
}
