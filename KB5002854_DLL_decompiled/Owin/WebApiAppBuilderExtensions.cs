using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Threading;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Hosting;
using System.Web.Http.Owin;

namespace Owin;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class WebApiAppBuilderExtensions
{
	private static readonly IHostBufferPolicySelector _defaultBufferPolicySelector = (IHostBufferPolicySelector)(object)new OwinBufferPolicySelector();

	public static IAppBuilder UseWebApi(this IAppBuilder builder, HttpConfiguration configuration)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (builder == null)
		{
			throw new ArgumentNullException("builder");
		}
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		HttpServer val = new HttpServer(configuration);
		try
		{
			HttpMessageHandlerOptions options = CreateOptions(builder, val, configuration);
			return builder.UseMessageHandler(options);
		}
		catch
		{
			((HttpMessageHandler)(object)val).Dispose();
			throw;
		}
	}

	public static IAppBuilder UseWebApi(this IAppBuilder builder, HttpServer httpServer)
	{
		if (builder == null)
		{
			throw new ArgumentNullException("builder");
		}
		if (httpServer == null)
		{
			throw new ArgumentNullException("httpServer");
		}
		HttpConfiguration configuration = httpServer.Configuration;
		HttpMessageHandlerOptions options = CreateOptions(builder, httpServer, configuration);
		return builder.UseMessageHandler(options);
	}

	private static IAppBuilder UseMessageHandler(this IAppBuilder builder, HttpMessageHandlerOptions options)
	{
		return builder.Use((object)typeof(HttpMessageHandlerAdapter), new object[1] { options });
	}

	private static HttpMessageHandlerOptions CreateOptions(IAppBuilder builder, HttpServer server, HttpConfiguration configuration)
	{
		ServicesContainer services = configuration.Services;
		IHostBufferPolicySelector bufferPolicySelector = ServicesExtensions.GetHostBufferPolicySelector(services) ?? _defaultBufferPolicySelector;
		IExceptionLogger logger = ExceptionServices.GetLogger(services);
		IExceptionHandler handler = ExceptionServices.GetHandler(services);
		HttpMessageHandlerOptions httpMessageHandlerOptions = new HttpMessageHandlerOptions();
		httpMessageHandlerOptions.MessageHandler = (HttpMessageHandler)(object)server;
		httpMessageHandlerOptions.BufferPolicySelector = bufferPolicySelector;
		httpMessageHandlerOptions.ExceptionLogger = logger;
		httpMessageHandlerOptions.ExceptionHandler = handler;
		httpMessageHandlerOptions.AppDisposing = builder.GetOnAppDisposingProperty();
		return httpMessageHandlerOptions;
	}

	internal static CancellationToken GetOnAppDisposingProperty(this IAppBuilder builder)
	{
		IDictionary<string, object> properties = builder.Properties;
		if (properties == null)
		{
			return CancellationToken.None;
		}
		if (!properties.TryGetValue("host.OnAppDisposing", out var value))
		{
			return CancellationToken.None;
		}
		CancellationToken? cancellationToken = value as CancellationToken?;
		if (!cancellationToken.HasValue)
		{
			return CancellationToken.None;
		}
		return cancellationToken.Value;
	}
}
