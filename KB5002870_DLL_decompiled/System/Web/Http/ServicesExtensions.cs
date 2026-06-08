using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Description;
using System.Web.Http.Dispatcher;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Filters;
using System.Web.Http.Hosting;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.Tracing;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ServicesExtensions
{
	public static IEnumerable<ModelBinderProvider> GetModelBinderProviders(this ServicesContainer services)
	{
		return services.GetServices<ModelBinderProvider>();
	}

	public static ModelMetadataProvider GetModelMetadataProvider(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<ModelMetadataProvider>();
	}

	public static IEnumerable<ModelValidatorProvider> GetModelValidatorProviders(this ServicesContainer services)
	{
		return services.GetServices<ModelValidatorProvider>();
	}

	internal static IModelValidatorCache GetModelValidatorCache(this ServicesContainer services)
	{
		return services.GetService<IModelValidatorCache>();
	}

	public static IContentNegotiator GetContentNegotiator(this ServicesContainer services)
	{
		return services.GetService<IContentNegotiator>();
	}

	public static IHttpControllerActivator GetHttpControllerActivator(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<IHttpControllerActivator>();
	}

	public static IHttpActionSelector GetActionSelector(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<IHttpActionSelector>();
	}

	public static IHttpActionInvoker GetActionInvoker(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<IHttpActionInvoker>();
	}

	public static IActionValueBinder GetActionValueBinder(this ServicesContainer services)
	{
		return services.GetService<IActionValueBinder>();
	}

	public static IEnumerable<ValueProviderFactory> GetValueProviderFactories(this ServicesContainer services)
	{
		return services.GetServices<ValueProviderFactory>();
	}

	public static IBodyModelValidator GetBodyModelValidator(this ServicesContainer services)
	{
		return services.GetService<IBodyModelValidator>();
	}

	public static IHostBufferPolicySelector GetHostBufferPolicySelector(this ServicesContainer services)
	{
		return services.GetService<IHostBufferPolicySelector>();
	}

	public static IHttpControllerSelector GetHttpControllerSelector(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<IHttpControllerSelector>();
	}

	public static IAssembliesResolver GetAssembliesResolver(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<IAssembliesResolver>();
	}

	public static IHttpControllerTypeResolver GetHttpControllerTypeResolver(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<IHttpControllerTypeResolver>();
	}

	public static IApiExplorer GetApiExplorer(this ServicesContainer services)
	{
		return services.GetServiceOrThrow<IApiExplorer>();
	}

	public static IDocumentationProvider GetDocumentationProvider(this ServicesContainer services)
	{
		return services.GetService<IDocumentationProvider>();
	}

	public static IExceptionHandler GetExceptionHandler(this ServicesContainer services)
	{
		return services.GetService<IExceptionHandler>();
	}

	public static IEnumerable<IExceptionLogger> GetExceptionLoggers(this ServicesContainer services)
	{
		return services.GetServices<IExceptionLogger>();
	}

	public static IEnumerable<IFilterProvider> GetFilterProviders(this ServicesContainer services)
	{
		return services.GetServices<IFilterProvider>();
	}

	public static ITraceManager GetTraceManager(this ServicesContainer services)
	{
		return services.GetService<ITraceManager>();
	}

	public static ITraceWriter GetTraceWriter(this ServicesContainer services)
	{
		return services.GetService<ITraceWriter>();
	}

	internal static IEnumerable<TService> GetServices<TService>(this ServicesContainer services)
	{
		if (services == null)
		{
			throw Error.ArgumentNull("services");
		}
		return services.GetServices(typeof(TService)).Cast<TService>();
	}

	private static TService GetService<TService>(this ServicesContainer services)
	{
		if (services == null)
		{
			throw Error.ArgumentNull("services");
		}
		return (TService)services.GetService(typeof(TService));
	}

	private static T GetServiceOrThrow<T>(this ServicesContainer services)
	{
		T service = services.GetService<T>();
		if (service == null)
		{
			throw Error.InvalidOperation(SRResources.DependencyResolverNoService, typeof(T).FullName);
		}
		return service;
	}
}
