using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Batch;
using System.Web.Http.Filters;
using System.Web.Http.Routing;
using System.Web.OData.Batch;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using System.Web.OData.Routing;
using System.Web.OData.Routing.Conventions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Extensions;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpConfigurationExtensions
{
	private const string ETagHandlerKey = "System.Web.OData.ETagHandler";

	private const string TimeZoneInfoKey = "System.Web.OData.TimeZoneInfo";

	private const string UrlKeyDelimiterKey = "System.Web.OData.UrlKeyDelimiterKey";

	private const string ContinueOnErrorKey = "System.Web.OData.ContinueOnErrorKey";

	private const string NullDynamicPropertyKey = "System.Web.OData.NullDynamicPropertyKey";

	private const string ContainerBuilderFactoryKey = "System.Web.OData.ContainerBuilderFactoryKey";

	private const string RootContainerMappingsKey = "System.Web.OData.RootContainerMappingsKey";

	private const string DefaultQuerySettingsKey = "System.Web.OData.DefaultQuerySettings";

	private const string NonODataRootContainerKey = "System.Web.OData.NonODataRootContainerKey";

	public static void AddODataQueryFilter(this HttpConfiguration configuration)
	{
		configuration.AddODataQueryFilter((IActionFilter)(object)new EnableQueryAttribute());
	}

	public static void SetDefaultQuerySettings(this HttpConfiguration configuration, DefaultQuerySettings defaultQuerySettings)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (defaultQuerySettings == null)
		{
			throw Error.ArgumentNull("defaultQuerySettings");
		}
		if (!defaultQuerySettings.MaxTop.HasValue || defaultQuerySettings.MaxTop > 0)
		{
			ModelBoundQuerySettings.DefaultModelBoundQuerySettings.MaxTop = defaultQuerySettings.MaxTop;
		}
		configuration.Properties["System.Web.OData.DefaultQuerySettings"] = defaultQuerySettings;
	}

	public static DefaultQuerySettings GetDefaultQuerySettings(this HttpConfiguration configuration)
	{
		if (!configuration.Properties.TryGetValue("System.Web.OData.DefaultQuerySettings", out var value))
		{
			DefaultQuerySettings defaultQuerySettings = new DefaultQuerySettings();
			configuration.SetDefaultQuerySettings(defaultQuerySettings);
			return defaultQuerySettings;
		}
		return value as DefaultQuerySettings;
	}

	public static HttpConfiguration MaxTop(this HttpConfiguration configuration, int? maxTopValue)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.MaxTop = maxTopValue;
		if (!maxTopValue.HasValue || maxTopValue > 0)
		{
			ModelBoundQuerySettings.DefaultModelBoundQuerySettings.MaxTop = maxTopValue;
		}
		return configuration;
	}

	public static HttpConfiguration Expand(this HttpConfiguration configuration, QueryOptionSetting setting)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableExpand = setting == QueryOptionSetting.Allowed;
		return configuration;
	}

	public static HttpConfiguration Expand(this HttpConfiguration configuration)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableExpand = true;
		return configuration;
	}

	public static HttpConfiguration Select(this HttpConfiguration configuration, QueryOptionSetting setting)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableSelect = setting == QueryOptionSetting.Allowed;
		return configuration;
	}

	public static HttpConfiguration Select(this HttpConfiguration configuration)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableSelect = true;
		return configuration;
	}

	public static HttpConfiguration Filter(this HttpConfiguration configuration, QueryOptionSetting setting)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableFilter = setting == QueryOptionSetting.Allowed;
		return configuration;
	}

	public static HttpConfiguration Filter(this HttpConfiguration configuration)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableFilter = true;
		return configuration;
	}

	public static HttpConfiguration OrderBy(this HttpConfiguration configuration, QueryOptionSetting setting)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableOrderBy = setting == QueryOptionSetting.Allowed;
		return configuration;
	}

	public static HttpConfiguration OrderBy(this HttpConfiguration configuration)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableOrderBy = true;
		return configuration;
	}

	public static HttpConfiguration Count(this HttpConfiguration configuration, QueryOptionSetting setting)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableCount = setting == QueryOptionSetting.Allowed;
		return configuration;
	}

	public static HttpConfiguration Count(this HttpConfiguration configuration)
	{
		DefaultQuerySettings defaultQuerySettings = configuration.GetDefaultQuerySettings();
		defaultQuerySettings.EnableCount = true;
		return configuration;
	}

	public static void AddODataQueryFilter(this HttpConfiguration configuration, IActionFilter queryFilter)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		configuration.Services.Add(typeof(IFilterProvider), (object)new QueryFilterProvider(queryFilter));
	}

	public static IETagHandler GetETagHandler(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (!configuration.Properties.TryGetValue("System.Web.OData.ETagHandler", out var value))
		{
			IETagHandler iETagHandler = new DefaultODataETagHandler();
			configuration.SetETagHandler(iETagHandler);
			return iETagHandler;
		}
		if (value == null)
		{
			throw Error.InvalidOperation(SRResources.NullETagHandler);
		}
		if (!(value is IETagHandler result))
		{
			throw Error.InvalidOperation(SRResources.InvalidETagHandler, value.GetType());
		}
		return result;
	}

	public static void SetETagHandler(this HttpConfiguration configuration, IETagHandler handler)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (handler == null)
		{
			throw Error.ArgumentNull("handler");
		}
		configuration.Properties["System.Web.OData.ETagHandler"] = handler;
	}

	public static TimeZoneInfo GetTimeZoneInfo(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (!configuration.Properties.TryGetValue("System.Web.OData.TimeZoneInfo", out var value))
		{
			TimeZoneInfo local = TimeZoneInfo.Local;
			configuration.SetTimeZoneInfo(local);
			return local;
		}
		if (!(value is TimeZoneInfo result))
		{
			throw Error.InvalidOperation(SRResources.InvalidTimeZoneInfo, value.GetType(), typeof(TimeZoneInfo));
		}
		return result;
	}

	public static void SetTimeZoneInfo(this HttpConfiguration configuration, TimeZoneInfo timeZoneInfo)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (timeZoneInfo == null)
		{
			throw Error.ArgumentNull("timeZoneInfo");
		}
		configuration.Properties["System.Web.OData.TimeZoneInfo"] = timeZoneInfo;
		TimeZoneInfoHelper.TimeZone = timeZoneInfo;
	}

	public static void EnableContinueOnErrorHeader(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		configuration.Properties["System.Web.OData.ContinueOnErrorKey"] = true;
	}

	internal static bool HasEnabledContinueOnErrorHeader(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (configuration.Properties.TryGetValue("System.Web.OData.ContinueOnErrorKey", out var value))
		{
			return (bool)value;
		}
		return false;
	}

	public static void SetSerializeNullDynamicProperty(this HttpConfiguration configuration, bool serialize)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		configuration.Properties["System.Web.OData.NullDynamicPropertyKey"] = serialize;
	}

	public static void SetUrlKeyDelimiter(this HttpConfiguration configuration, ODataUrlKeyDelimiter urlKeyDelimiter)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		configuration.Properties["System.Web.OData.UrlKeyDelimiterKey"] = urlKeyDelimiter;
	}

	internal static bool HasEnabledNullDynamicProperty(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (configuration.Properties.TryGetValue("System.Web.OData.NullDynamicPropertyKey", out var value))
		{
			return (bool)value;
		}
		return false;
	}

	internal static ODataUrlKeyDelimiter GetUrlKeyDelimiter(this HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (configuration.Properties.TryGetValue("System.Web.OData.UrlKeyDelimiterKey", out var value))
		{
			return (ODataUrlKeyDelimiter)((value is ODataUrlKeyDelimiter) ? value : null);
		}
		configuration.Properties["System.Web.OData.UrlKeyDelimiterKey"] = null;
		return null;
	}

	public static HttpConfiguration UseCustomContainerBuilder(this HttpConfiguration configuration, Func<IContainerBuilder> builderFactory)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (builderFactory == null)
		{
			throw Error.ArgumentNull("builderFactory");
		}
		configuration.Properties["System.Web.OData.ContainerBuilderFactoryKey"] = builderFactory;
		return configuration;
	}

	public static void EnableDependencyInjection(this HttpConfiguration configuration)
	{
		configuration.EnableDependencyInjection(null);
	}

	public static void EnableDependencyInjection(this HttpConfiguration configuration, Action<IContainerBuilder> configureAction)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (configuration.HasNonODataRootContainer())
		{
			throw Error.InvalidOperation(SRResources.CannotReEnableDependencyInjection);
		}
		configuration.CreateNonODataRootContainer(configureAction);
	}

	public static ODataRoute MapODataServiceRoute(this HttpConfiguration configuration, string routeName, string routePrefix, Action<IContainerBuilder> configureAction)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (routeName == null)
		{
			throw Error.ArgumentNull("routeName");
		}
		IServiceProvider serviceProvider = configuration.CreateODataRootContainer(routeName, configureAction);
		IODataPathHandler requiredService = ServiceProviderServiceExtensions.GetRequiredService<IODataPathHandler>(serviceProvider);
		if (requiredService != null && requiredService.UrlKeyDelimiter == null)
		{
			ODataUrlKeyDelimiter urlKeyDelimiter = configuration.GetUrlKeyDelimiter();
			requiredService.UrlKeyDelimiter = urlKeyDelimiter;
		}
		ODataPathRouteConstraint pathConstraint = new ODataPathRouteConstraint(routeName);
		ServiceProviderServiceExtensions.GetServices<IODataRoutingConvention>(serviceProvider);
		HttpRouteCollection routes = configuration.Routes;
		routePrefix = RemoveTrailingSlash(routePrefix);
		HttpMessageHandler service = ServiceProviderServiceExtensions.GetService<HttpMessageHandler>(serviceProvider);
		ODataRoute oDataRoute;
		if (service != null)
		{
			oDataRoute = new ODataRoute(routePrefix, pathConstraint, null, null, null, service);
		}
		else
		{
			ODataBatchHandler service2 = ServiceProviderServiceExtensions.GetService<ODataBatchHandler>(serviceProvider);
			if (service2 != null)
			{
				service2.ODataRouteName = routeName;
				string text = (string.IsNullOrEmpty(routePrefix) ? ODataRouteConstants.Batch : (routePrefix + '/' + ODataRouteConstants.Batch));
				HttpRouteCollectionExtensions.MapHttpBatchRoute(routes, routeName + "Batch", text, (HttpBatchHandler)(object)service2);
			}
			oDataRoute = new ODataRoute(routePrefix, pathConstraint);
		}
		routes.Add(routeName, (IHttpRoute)(object)oDataRoute);
		return oDataRoute;
	}

	public static ODataRoute MapODataServiceRoute(this HttpConfiguration configuration, string routeName, string routePrefix, IEdmModel model)
	{
		return configuration.MapODataServiceRoute(routeName, routePrefix, (Action<IContainerBuilder>)delegate(IContainerBuilder builder)
		{
			ContainerBuilderExtensions.AddService<IEnumerable<IODataRoutingConvention>>(ContainerBuilderExtensions.AddService<IEdmModel>(builder, (ServiceLifetime)0, (Func<IServiceProvider, IEdmModel>)((IServiceProvider sp) => model)), (ServiceLifetime)0, (Func<IServiceProvider, IEnumerable<IODataRoutingConvention>>)((IServiceProvider sp) => ODataRoutingConventions.CreateDefaultWithAttributeRouting(routeName, configuration)));
		});
	}

	public static ODataRoute MapODataServiceRoute(this HttpConfiguration configuration, string routeName, string routePrefix, IEdmModel model, ODataBatchHandler batchHandler)
	{
		return configuration.MapODataServiceRoute(routeName, routePrefix, (Action<IContainerBuilder>)delegate(IContainerBuilder builder)
		{
			ContainerBuilderExtensions.AddService<IEnumerable<IODataRoutingConvention>>(ContainerBuilderExtensions.AddService<ODataBatchHandler>(ContainerBuilderExtensions.AddService<IEdmModel>(builder, (ServiceLifetime)0, (Func<IServiceProvider, IEdmModel>)((IServiceProvider sp) => model)), (ServiceLifetime)0, (Func<IServiceProvider, ODataBatchHandler>)((IServiceProvider sp) => batchHandler)), (ServiceLifetime)0, (Func<IServiceProvider, IEnumerable<IODataRoutingConvention>>)((IServiceProvider sp) => ODataRoutingConventions.CreateDefaultWithAttributeRouting(routeName, configuration)));
		});
	}

	public static ODataRoute MapODataServiceRoute(this HttpConfiguration configuration, string routeName, string routePrefix, IEdmModel model, HttpMessageHandler defaultHandler)
	{
		return configuration.MapODataServiceRoute(routeName, routePrefix, (Action<IContainerBuilder>)delegate(IContainerBuilder builder)
		{
			ContainerBuilderExtensions.AddService<IEnumerable<IODataRoutingConvention>>(ContainerBuilderExtensions.AddService<HttpMessageHandler>(ContainerBuilderExtensions.AddService<IEdmModel>(builder, (ServiceLifetime)0, (Func<IServiceProvider, IEdmModel>)((IServiceProvider sp) => model)), (ServiceLifetime)0, (Func<IServiceProvider, HttpMessageHandler>)((IServiceProvider sp) => defaultHandler)), (ServiceLifetime)0, (Func<IServiceProvider, IEnumerable<IODataRoutingConvention>>)((IServiceProvider sp) => ODataRoutingConventions.CreateDefaultWithAttributeRouting(routeName, configuration)));
		});
	}

	public static ODataRoute MapODataServiceRoute(this HttpConfiguration configuration, string routeName, string routePrefix, IEdmModel model, IODataPathHandler pathHandler, IEnumerable<IODataRoutingConvention> routingConventions)
	{
		return configuration.MapODataServiceRoute(routeName, routePrefix, (Action<IContainerBuilder>)delegate(IContainerBuilder builder)
		{
			ContainerBuilderExtensions.AddService<IEnumerable<IODataRoutingConvention>>(ContainerBuilderExtensions.AddService<IODataPathHandler>(ContainerBuilderExtensions.AddService<IEdmModel>(builder, (ServiceLifetime)0, (Func<IServiceProvider, IEdmModel>)((IServiceProvider sp) => model)), (ServiceLifetime)0, (Func<IServiceProvider, IODataPathHandler>)((IServiceProvider sp) => pathHandler)), (ServiceLifetime)0, (Func<IServiceProvider, IEnumerable<IODataRoutingConvention>>)((IServiceProvider sp) => routingConventions.ToList().AsEnumerable()));
		});
	}

	public static ODataRoute MapODataServiceRoute(this HttpConfiguration configuration, string routeName, string routePrefix, IEdmModel model, IODataPathHandler pathHandler, IEnumerable<IODataRoutingConvention> routingConventions, ODataBatchHandler batchHandler)
	{
		return configuration.MapODataServiceRoute(routeName, routePrefix, (Action<IContainerBuilder>)delegate(IContainerBuilder builder)
		{
			ContainerBuilderExtensions.AddService<ODataBatchHandler>(ContainerBuilderExtensions.AddService<IEnumerable<IODataRoutingConvention>>(ContainerBuilderExtensions.AddService<IODataPathHandler>(ContainerBuilderExtensions.AddService<IEdmModel>(builder, (ServiceLifetime)0, (Func<IServiceProvider, IEdmModel>)((IServiceProvider sp) => model)), (ServiceLifetime)0, (Func<IServiceProvider, IODataPathHandler>)((IServiceProvider sp) => pathHandler)), (ServiceLifetime)0, (Func<IServiceProvider, IEnumerable<IODataRoutingConvention>>)((IServiceProvider sp) => routingConventions.ToList().AsEnumerable())), (ServiceLifetime)0, (Func<IServiceProvider, ODataBatchHandler>)((IServiceProvider sp) => batchHandler));
		});
	}

	public static ODataRoute MapODataServiceRoute(this HttpConfiguration configuration, string routeName, string routePrefix, IEdmModel model, IODataPathHandler pathHandler, IEnumerable<IODataRoutingConvention> routingConventions, HttpMessageHandler defaultHandler)
	{
		return configuration.MapODataServiceRoute(routeName, routePrefix, (Action<IContainerBuilder>)delegate(IContainerBuilder builder)
		{
			ContainerBuilderExtensions.AddService<HttpMessageHandler>(ContainerBuilderExtensions.AddService<IEnumerable<IODataRoutingConvention>>(ContainerBuilderExtensions.AddService<IODataPathHandler>(ContainerBuilderExtensions.AddService<IEdmModel>(builder, (ServiceLifetime)0, (Func<IServiceProvider, IEdmModel>)((IServiceProvider sp) => model)), (ServiceLifetime)0, (Func<IServiceProvider, IODataPathHandler>)((IServiceProvider sp) => pathHandler)), (ServiceLifetime)0, (Func<IServiceProvider, IEnumerable<IODataRoutingConvention>>)((IServiceProvider sp) => routingConventions.ToList().AsEnumerable())), (ServiceLifetime)0, (Func<IServiceProvider, HttpMessageHandler>)((IServiceProvider sp) => defaultHandler));
		});
	}

	private static string RemoveTrailingSlash(string routePrefix)
	{
		if (!string.IsNullOrEmpty(routePrefix))
		{
			int index = routePrefix.Length - 1;
			if (routePrefix[index] == '/')
			{
				routePrefix = routePrefix.Substring(0, routePrefix.Length - 1);
			}
		}
		return routePrefix;
	}

	internal static IServiceProvider CreateODataRootContainer(this HttpConfiguration configuration, string routeName, Action<IContainerBuilder> configureAction)
	{
		IServiceProvider serviceProvider = configuration.CreateRootContainerImplementation(configureAction);
		configuration.SetODataRootContainer(routeName, serviceProvider);
		return serviceProvider;
	}

	internal static IServiceProvider GetODataRootContainer(this HttpConfiguration configuration, string routeName)
	{
		if (configuration.GetRootContainerMappings().TryGetValue(routeName, out var value))
		{
			return value;
		}
		throw Error.InvalidOperation(SRResources.NullContainer);
	}

	internal static void SetODataRootContainer(this HttpConfiguration configuration, string routeName, IServiceProvider rootContainer)
	{
		configuration.GetRootContainerMappings()[routeName] = rootContainer;
	}

	private static ConcurrentDictionary<string, IServiceProvider> GetRootContainerMappings(this HttpConfiguration configuration)
	{
		return (ConcurrentDictionary<string, IServiceProvider>)configuration.Properties.GetOrAdd("System.Web.OData.RootContainerMappingsKey", (object key) => new ConcurrentDictionary<string, IServiceProvider>());
	}

	internal static void CreateNonODataRootContainer(this HttpConfiguration configuration, Action<IContainerBuilder> configureAction)
	{
		IServiceProvider rootContainer = configuration.CreateRootContainerImplementation(configureAction);
		configuration.SetNonODataRootContainer(rootContainer);
	}

	internal static IServiceProvider GetNonODataRootContainer(this HttpConfiguration configuration)
	{
		if (configuration.Properties.TryGetValue("System.Web.OData.NonODataRootContainerKey", out var value))
		{
			return (IServiceProvider)value;
		}
		throw Error.InvalidOperation(SRResources.NoNonODataHttpRouteRegistered);
	}

	internal static void SetNonODataRootContainer(this HttpConfiguration configuration, IServiceProvider rootContainer)
	{
		configuration.Properties["System.Web.OData.NonODataRootContainerKey"] = rootContainer;
	}

	private static bool HasNonODataRootContainer(this HttpConfiguration configuration)
	{
		return configuration.Properties.ContainsKey("System.Web.OData.NonODataRootContainerKey");
	}

	private static IServiceProvider CreateRootContainerImplementation(this HttpConfiguration configuration, Action<IContainerBuilder> configureAction)
	{
		IContainerBuilder val = configuration.CreateContainerBuilderWithDefaultServices();
		configureAction?.Invoke(val);
		IServiceProvider serviceProvider = val.BuildContainer();
		if (serviceProvider == null)
		{
			throw Error.InvalidOperation(SRResources.NullContainer);
		}
		return serviceProvider;
	}

	private static IContainerBuilder CreateContainerBuilderWithDefaultServices(this HttpConfiguration configuration)
	{
		IContainerBuilder val;
		if (configuration.Properties.TryGetValue("System.Web.OData.ContainerBuilderFactoryKey", out var value))
		{
			Func<IContainerBuilder> func = (Func<IContainerBuilder>)value;
			val = func();
			if (val == null)
			{
				throw Error.InvalidOperation(SRResources.NullContainerBuilder);
			}
		}
		else
		{
			val = (IContainerBuilder)(object)new DefaultContainerBuilder();
		}
		ContainerBuilderExtensions.AddService<HttpConfiguration>(val, (ServiceLifetime)0, (Func<IServiceProvider, HttpConfiguration>)((IServiceProvider sp) => configuration));
		ContainerBuilderExtensions.AddService<DefaultQuerySettings>(val, (ServiceLifetime)0, (Func<IServiceProvider, DefaultQuerySettings>)((IServiceProvider sp) => configuration.GetDefaultQuerySettings()));
		ContainerBuilderExtensions.AddDefaultODataServices(val);
		val.AddDefaultWebApiServices();
		return val;
	}
}
