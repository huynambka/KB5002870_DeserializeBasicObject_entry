using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.Filters;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Services;
using System.Web.Http.Tracing;
using System.Web.Http.Validation;

namespace System.Web.Http;

public class HttpConfiguration : IDisposable
{
	private readonly HttpRouteCollection _routes;

	private readonly ConcurrentDictionary<object, object> _properties = new ConcurrentDictionary<object, object>();

	private readonly MediaTypeFormatterCollection _formatters;

	private readonly Collection<DelegatingHandler> _messageHandlers = new Collection<DelegatingHandler>();

	private readonly HttpFilterCollection _filters = new HttpFilterCollection();

	private IDependencyResolver _dependencyResolver = EmptyResolver.Instance;

	private Action<HttpConfiguration> _initializer = DefaultInitializer;

	private bool _initialized;

	private bool _disposed;

	public Action<HttpConfiguration> Initializer
	{
		get
		{
			return _initializer;
		}
		set
		{
			if (value == null)
			{
				throw Error.ArgumentNull("value");
			}
			_initializer = value;
		}
	}

	public HttpFilterCollection Filters => _filters;

	public Collection<DelegatingHandler> MessageHandlers => _messageHandlers;

	public HttpRouteCollection Routes => _routes;

	public ConcurrentDictionary<object, object> Properties => _properties;

	public string VirtualPathRoot => _routes.VirtualPathRoot;

	public IDependencyResolver DependencyResolver
	{
		get
		{
			return _dependencyResolver;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_dependencyResolver = value;
		}
	}

	public ServicesContainer Services { get; internal set; }

	public ParameterBindingRulesCollection ParameterBindingRules { get; internal set; }

	public IncludeErrorDetailPolicy IncludeErrorDetailPolicy { get; set; }

	public MediaTypeFormatterCollection Formatters => _formatters;

	public HttpConfiguration()
		: this(new HttpRouteCollection(string.Empty))
	{
	}

	public HttpConfiguration(HttpRouteCollection routes)
	{
		if (routes == null)
		{
			throw Error.ArgumentNull("routes");
		}
		_routes = routes;
		_formatters = DefaultFormatters(this);
		Services = new DefaultServices(this);
		ParameterBindingRules = DefaultActionValueBinder.GetDefaultParameterBinders();
	}

	private HttpConfiguration(HttpConfiguration configuration, HttpControllerSettings settings)
	{
		_routes = configuration.Routes;
		_filters = configuration.Filters;
		_messageHandlers = configuration.MessageHandlers;
		_properties = configuration.Properties;
		_dependencyResolver = configuration.DependencyResolver;
		IncludeErrorDetailPolicy = configuration.IncludeErrorDetailPolicy;
		Services = (settings.IsServiceCollectionInitialized ? settings.Services : configuration.Services);
		_formatters = (settings.IsFormatterCollectionInitialized ? settings.Formatters : configuration.Formatters);
		ParameterBindingRules = (settings.IsParameterBindingRuleCollectionInitialized ? settings.ParameterBindingRules : configuration.ParameterBindingRules);
		Initializer = configuration.Initializer;
		if (settings.IsServiceCollectionInitialized && !settings.Services.GetModelValidatorProviders().SequenceEqual(configuration.Services.GetModelValidatorProviders()))
		{
			ModelValidatorCache service = new ModelValidatorCache(new Lazy<IEnumerable<ModelValidatorProvider>>(() => Services.GetModelValidatorProviders()));
			settings.Services.Replace(typeof(IModelValidatorCache), service);
		}
	}

	private static MediaTypeFormatterCollection DefaultFormatters(HttpConfiguration config)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MediaTypeFormatterCollection val = new MediaTypeFormatterCollection();
		((Collection<MediaTypeFormatter>)(object)val).Add((MediaTypeFormatter)(object)new JQueryMvcFormUrlEncodedFormatter(config));
		return val;
	}

	internal static HttpConfiguration ApplyControllerSettings(HttpControllerSettings settings, HttpConfiguration configuration)
	{
		if (!settings.IsFormatterCollectionInitialized && !settings.IsParameterBindingRuleCollectionInitialized && !settings.IsServiceCollectionInitialized)
		{
			return configuration;
		}
		HttpConfiguration httpConfiguration = new HttpConfiguration(configuration, settings);
		httpConfiguration.Initializer(httpConfiguration);
		return httpConfiguration;
	}

	private static void DefaultInitializer(HttpConfiguration configuration)
	{
		ModelMetadataProvider modelMetadataProvider = configuration.Services.GetModelMetadataProvider();
		IEnumerable<ModelValidatorProvider> modelValidatorProviders = configuration.Services.GetModelValidatorProviders();
		IRequiredMemberSelector requiredMemberSelector = (IRequiredMemberSelector)(object)new ModelValidationRequiredMemberSelector(modelMetadataProvider, modelValidatorProviders);
		foreach (MediaTypeFormatter item in (Collection<MediaTypeFormatter>)(object)configuration.Formatters)
		{
			if (item.RequiredMemberSelector == null)
			{
				item.RequiredMemberSelector = requiredMemberSelector;
			}
		}
		ITraceManager traceManager = configuration.Services.GetTraceManager();
		traceManager.Initialize(configuration);
	}

	public void EnsureInitialized()
	{
		if (!_initialized)
		{
			_initialized = true;
			Initializer(this);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_routes.Dispose();
				DependencyResolver.Dispose();
			}
		}
	}
}
