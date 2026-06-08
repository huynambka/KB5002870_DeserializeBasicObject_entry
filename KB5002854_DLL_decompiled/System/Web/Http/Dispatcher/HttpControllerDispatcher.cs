using System.Net;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Properties;

namespace System.Web.Http.Dispatcher;

public class HttpControllerDispatcher : HttpMessageHandler
{
	private readonly HttpConfiguration _configuration;

	private IExceptionLogger _exceptionLogger;

	private IExceptionHandler _exceptionHandler;

	private IHttpControllerSelector _controllerSelector;

	public HttpConfiguration Configuration => _configuration;

	internal IExceptionLogger ExceptionLogger
	{
		get
		{
			if (_exceptionLogger == null)
			{
				_exceptionLogger = ExceptionServices.GetLogger(_configuration);
			}
			return _exceptionLogger;
		}
		set
		{
			_exceptionLogger = value;
		}
	}

	internal IExceptionHandler ExceptionHandler
	{
		get
		{
			if (_exceptionHandler == null)
			{
				_exceptionHandler = ExceptionServices.GetHandler(_configuration);
			}
			return _exceptionHandler;
		}
		set
		{
			_exceptionHandler = value;
		}
	}

	private IHttpControllerSelector ControllerSelector
	{
		get
		{
			if (_controllerSelector == null)
			{
				_controllerSelector = _configuration.Services.GetHttpControllerSelector();
			}
			return _controllerSelector;
		}
	}

	public HttpControllerDispatcher(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		_configuration = configuration;
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpControllerContext controllerContext = null;
		ExceptionDispatchInfo exceptionInfo;
		try
		{
			HttpControllerDescriptor controllerDescriptor = ControllerSelector.SelectController(request);
			if (controllerDescriptor == null)
			{
				return request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, request.RequestUri), SRResources.NoControllerSelected);
			}
			IHttpController controller = controllerDescriptor.CreateController(request);
			if (controller == null)
			{
				return request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, request.RequestUri), SRResources.NoControllerCreated);
			}
			controllerContext = CreateControllerContext(request, controllerDescriptor, controller);
			return await controller.ExecuteAsync(controllerContext, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (HttpResponseException ex2)
		{
			return ex2.Response;
		}
		catch (Exception source)
		{
			exceptionInfo = ExceptionDispatchInfo.Capture(source);
		}
		ExceptionContext exceptionContext = new ExceptionContext(exceptionInfo.SourceException, ExceptionCatchBlocks.HttpControllerDispatcher, request)
		{
			ControllerContext = controllerContext
		};
		await ExceptionLogger.LogAsync(exceptionContext, cancellationToken);
		HttpResponseMessage response = await ExceptionHandler.HandleAsync(exceptionContext, cancellationToken);
		if (response == null)
		{
			exceptionInfo.Throw();
		}
		return response;
	}

	private static HttpControllerContext CreateControllerContext(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, IHttpController controller)
	{
		HttpConfiguration configuration = controllerDescriptor.Configuration;
		HttpConfiguration configuration2 = request.GetConfiguration();
		if (configuration2 == null)
		{
			request.SetConfiguration(configuration);
		}
		else if (configuration2 != configuration)
		{
			request.SetConfiguration(configuration);
		}
		HttpRequestContext httpRequestContext = request.GetRequestContext();
		if (httpRequestContext == null)
		{
			RequestBackedHttpRequestContext requestBackedHttpRequestContext = new RequestBackedHttpRequestContext(request);
			requestBackedHttpRequestContext.Configuration = configuration;
			httpRequestContext = requestBackedHttpRequestContext;
			request.SetRequestContext(httpRequestContext);
		}
		return new HttpControllerContext(httpRequestContext, request, controllerDescriptor, controller);
	}

	private static HttpConfiguration EnsureNonNull(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		return configuration;
	}
}
