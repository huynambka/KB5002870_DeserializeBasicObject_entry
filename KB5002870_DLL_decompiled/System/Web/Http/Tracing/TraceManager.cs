using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Services;
using System.Web.Http.Tracing.Tracers;

namespace System.Web.Http.Tracing;

internal class TraceManager : ITraceManager
{
	public void Initialize(HttpConfiguration configuration)
	{
		ITraceWriter traceWriter = configuration.Services.GetTraceWriter();
		if (traceWriter != null)
		{
			CreateAllTracers(configuration, traceWriter);
		}
	}

	private static void CreateAllTracers(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		CreateActionInvokerTracer(configuration, traceWriter);
		CreateActionSelectorTracer(configuration, traceWriter);
		CreateActionValueBinderTracer(configuration, traceWriter);
		CreateContentNegotiatorTracer(configuration, traceWriter);
		CreateControllerActivatorTracer(configuration, traceWriter);
		CreateControllerSelectorTracer(configuration, traceWriter);
		CreateHttpControllerTypeResolverTracer(configuration, traceWriter);
		CreateMessageHandlerTracers(configuration, traceWriter);
		CreateMediaTypeFormatterTracers(configuration, traceWriter);
	}

	private static TService GetService<TService>(ServicesContainer services)
	{
		return (TService)services.GetService(typeof(TService));
	}

	private static void CreateActionInvokerTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		IHttpActionInvoker service = GetService<IHttpActionInvoker>(configuration.Services);
		if (service != null && !(service is HttpActionInvokerTracer))
		{
			HttpActionInvokerTracer service2 = new HttpActionInvokerTracer(service, traceWriter);
			configuration.Services.Replace(typeof(IHttpActionInvoker), service2);
		}
	}

	private static void CreateActionSelectorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		IHttpActionSelector service = GetService<IHttpActionSelector>(configuration.Services);
		if (service != null && !(service is HttpActionSelectorTracer))
		{
			HttpActionSelectorTracer service2 = new HttpActionSelectorTracer(service, traceWriter);
			configuration.Services.Replace(typeof(IHttpActionSelector), service2);
		}
	}

	private static void CreateActionValueBinderTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		IActionValueBinder service = GetService<IActionValueBinder>(configuration.Services);
		if (service != null && !(service is ActionValueBinderTracer))
		{
			ActionValueBinderTracer service2 = new ActionValueBinderTracer(service, traceWriter);
			configuration.Services.Replace(typeof(IActionValueBinder), service2);
		}
	}

	private static void CreateContentNegotiatorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		IContentNegotiator contentNegotiator = configuration.Services.GetContentNegotiator();
		if (contentNegotiator != null && !(contentNegotiator is ContentNegotiatorTracer))
		{
			ContentNegotiatorTracer service = new ContentNegotiatorTracer(contentNegotiator, traceWriter);
			configuration.Services.Replace(typeof(IContentNegotiator), service);
		}
	}

	private static void CreateControllerActivatorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		IHttpControllerActivator service = GetService<IHttpControllerActivator>(configuration.Services);
		if (service != null && !(service is HttpControllerActivatorTracer))
		{
			HttpControllerActivatorTracer service2 = new HttpControllerActivatorTracer(service, traceWriter);
			configuration.Services.Replace(typeof(IHttpControllerActivator), service2);
		}
	}

	private static void CreateControllerSelectorTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		IHttpControllerSelector httpControllerSelector = configuration.Services.GetHttpControllerSelector();
		if (httpControllerSelector != null && !(httpControllerSelector is HttpControllerSelectorTracer))
		{
			HttpControllerSelectorTracer service = new HttpControllerSelectorTracer(httpControllerSelector, traceWriter);
			configuration.Services.Replace(typeof(IHttpControllerSelector), service);
		}
	}

	private static void CreateHttpControllerTypeResolverTracer(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		if (configuration.Services.GetHttpControllerTypeResolver() is DefaultHttpControllerTypeResolver innerResolver)
		{
			IHttpControllerTypeResolver service = new DefaultHttpControllerTypeResolverTracer(innerResolver, traceWriter);
			configuration.Services.Replace(typeof(IHttpControllerTypeResolver), service);
		}
	}

	private static void CreateMediaTypeFormatterTracers(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		for (int i = 0; i < ((Collection<MediaTypeFormatter>)(object)configuration.Formatters).Count; i++)
		{
			MediaTypeFormatter val = ((Collection<MediaTypeFormatter>)(object)configuration.Formatters)[i];
			if (!(val is IFormatterTracer))
			{
				((Collection<MediaTypeFormatter>)(object)configuration.Formatters)[i] = MediaTypeFormatterTracer.CreateTracer(((Collection<MediaTypeFormatter>)(object)configuration.Formatters)[i], traceWriter, null);
			}
		}
	}

	private static void CreateMessageHandlerTracers(HttpConfiguration configuration, ITraceWriter traceWriter)
	{
		int count = configuration.MessageHandlers.Count;
		if ((count > 0 && configuration.MessageHandlers[0].InnerHandler != null) || AreMessageHandlerTracersRegistered(configuration.MessageHandlers))
		{
			return;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			if (configuration.MessageHandlers[num] is RequestMessageHandlerTracer || configuration.MessageHandlers[num] is MessageHandlerTracer)
			{
				configuration.MessageHandlers.RemoveAt(num);
			}
		}
		count = configuration.MessageHandlers.Count;
		for (int i = 0; i < count * 2; i += 2)
		{
			DelegatingHandler innerHandler = configuration.MessageHandlers[i];
			DelegatingHandler item = new MessageHandlerTracer(innerHandler, traceWriter);
			configuration.MessageHandlers.Insert(i, item);
		}
		configuration.MessageHandlers.Insert(0, new RequestMessageHandlerTracer(traceWriter));
	}

	private static bool AreMessageHandlerTracersRegistered(Collection<DelegatingHandler> messageHandlers)
	{
		int count = messageHandlers.Count;
		if (count == 0)
		{
			return false;
		}
		if (!(messageHandlers[0] is RequestMessageHandlerTracer))
		{
			return false;
		}
		if (count % 2 != 1)
		{
			return false;
		}
		for (int i = 2; i < count; i += 2)
		{
			DelegatingHandler delegatingHandler = messageHandlers[i - 1];
			DelegatingHandler delegatingHandler2 = messageHandlers[i];
			if (!(delegatingHandler is MessageHandlerTracer))
			{
				return false;
			}
			DelegatingHandler inner = Decorator.GetInner(delegatingHandler);
			if (inner != delegatingHandler2)
			{
				return false;
			}
		}
		return true;
	}
}
