using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpActionInvokerTracer : IHttpActionInvoker, IDecorator<IHttpActionInvoker>
{
	private const string InvokeActionAsyncMethodName = "InvokeActionAsync";

	private readonly IHttpActionInvoker _innerInvoker;

	private readonly ITraceWriter _traceWriter;

	public IHttpActionInvoker Inner => _innerInvoker;

	public HttpActionInvokerTracer(IHttpActionInvoker innerInvoker, ITraceWriter traceWriter)
	{
		_innerInvoker = innerInvoker;
		_traceWriter = traceWriter;
	}

	Task<HttpResponseMessage> IHttpActionInvoker.InvokeActionAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		if (actionContext == null)
		{
			throw new ArgumentNullException("actionContext");
		}
		return _traceWriter.TraceBeginEndAsync(actionContext.ControllerContext.Request, TraceCategories.ActionCategory, TraceLevel.Info, _innerInvoker.GetType().Name, "InvokeActionAsync", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceActionInvokeMessage, FormattingUtilities.ActionInvokeToString(actionContext));
		}, () => _innerInvoker.InvokeActionAsync(actionContext, cancellationToken), delegate(TraceRecord tr, HttpResponseMessage result)
		{
			if (result != null)
			{
				tr.Status = result.StatusCode;
			}
		}, null);
	}
}
