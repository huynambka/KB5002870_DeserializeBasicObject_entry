using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.Description;
using System.Web.Http.Dispatcher;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Filters;
using System.Web.Http.Hosting;
using System.Web.Http.Metadata;
using System.Web.Http.Metadata.Providers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.Tracing;
using System.Web.Http.Validation;
using System.Web.Http.Validation.Providers;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.Services;

public class DefaultServices : ServicesContainer
{
	private ConcurrentDictionary<Type, object[]> _cacheMulti = new ConcurrentDictionary<Type, object[]>();

	private ConcurrentDictionary<Type, object> _cacheSingle = new ConcurrentDictionary<Type, object>();

	private readonly HttpConfiguration _configuration;

	private readonly Dictionary<Type, object> _defaultServicesSingle = new Dictionary<Type, object>();

	private readonly Dictionary<Type, List<object>> _defaultServicesMulti = new Dictionary<Type, List<object>>();

	private IDependencyResolver _lastKnownDependencyResolver;

	private readonly HashSet<Type> _serviceTypesSingle;

	private readonly HashSet<Type> _serviceTypesMulti;

	protected DefaultServices()
	{
	}

	private void SetSingle<T>(T instance) where T : class
	{
		_defaultServicesSingle[typeof(T)] = instance;
	}

	private void SetMultiple<T>(params T[] instances) where T : class
	{
		IEnumerable<object> collection = instances;
		_defaultServicesMulti[typeof(T)] = new List<object>(collection);
	}

	public DefaultServices(HttpConfiguration configuration)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		_configuration = configuration;
		SetSingle((IActionValueBinder)new DefaultActionValueBinder());
		SetSingle((IApiExplorer)new ApiExplorer(configuration));
		SetSingle((IAssembliesResolver)new DefaultAssembliesResolver());
		SetSingle((IBodyModelValidator)new DefaultBodyModelValidator());
		SetSingle<IContentNegotiator>((IContentNegotiator)new DefaultContentNegotiator());
		SetSingle<IDocumentationProvider>(null);
		SetMultiple(new IFilterProvider[2]
		{
			new ConfigurationFilterProvider(),
			new ActionDescriptorFilterProvider()
		});
		SetSingle<IHostBufferPolicySelector>(null);
		SetSingle((IHttpActionInvoker)new ApiControllerActionInvoker());
		SetSingle((IHttpActionSelector)new ApiControllerActionSelector());
		SetSingle((IHttpControllerActivator)new DefaultHttpControllerActivator());
		SetSingle((IHttpControllerSelector)new DefaultHttpControllerSelector(configuration));
		SetSingle((IHttpControllerTypeResolver)new DefaultHttpControllerTypeResolver());
		SetSingle((ITraceManager)new TraceManager());
		SetSingle<ITraceWriter>(null);
		SetMultiple(new ModelBinderProvider[8]
		{
			new TypeConverterModelBinderProvider(),
			new TypeMatchModelBinderProvider(),
			new KeyValuePairModelBinderProvider(),
			new ComplexModelDtoModelBinderProvider(),
			new ArrayModelBinderProvider(),
			new DictionaryModelBinderProvider(),
			new CollectionModelBinderProvider(),
			new MutableObjectModelBinderProvider()
		});
		SetSingle((ModelMetadataProvider)new DataAnnotationsModelMetadataProvider());
		SetMultiple(new ModelValidatorProvider[2]
		{
			new DataAnnotationsModelValidatorProvider(),
			new DataMemberModelValidatorProvider()
		});
		SetMultiple(new ValueProviderFactory[2]
		{
			new QueryStringValueProviderFactory(),
			new RouteDataValueProviderFactory()
		});
		ModelValidatorCache single = new ModelValidatorCache(new Lazy<IEnumerable<ModelValidatorProvider>>(() => this.GetModelValidatorProviders()));
		SetSingle((IModelValidatorCache)single);
		SetSingle((IExceptionHandler)new DefaultExceptionHandler());
		SetMultiple(new IExceptionLogger[0]);
		_serviceTypesSingle = new HashSet<Type>(_defaultServicesSingle.Keys);
		_serviceTypesMulti = new HashSet<Type>(_defaultServicesMulti.Keys);
		ResetCache();
	}

	public override bool IsSingleService(Type serviceType)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		return _serviceTypesSingle.Contains(serviceType);
	}

	public override object GetService(Type serviceType)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (_lastKnownDependencyResolver != _configuration.DependencyResolver)
		{
			ResetCache();
		}
		if (_cacheSingle.TryGetValue(serviceType, out var value))
		{
			return value;
		}
		if (!_serviceTypesSingle.Contains(serviceType))
		{
			throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, serviceType.Name);
		}
		object service = _lastKnownDependencyResolver.GetService(serviceType);
		if (!_cacheSingle.TryGetValue(serviceType, out value))
		{
			value = service ?? _defaultServicesSingle[serviceType];
			_cacheSingle.TryAdd(serviceType, value);
		}
		return value;
	}

	public override IEnumerable<object> GetServices(Type serviceType)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (_lastKnownDependencyResolver != _configuration.DependencyResolver)
		{
			ResetCache();
		}
		if (_cacheMulti.TryGetValue(serviceType, out var value))
		{
			return value;
		}
		if (!_serviceTypesMulti.Contains(serviceType))
		{
			throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, serviceType.Name);
		}
		IEnumerable<object> services = _lastKnownDependencyResolver.GetServices(serviceType);
		if (!_cacheMulti.TryGetValue(serviceType, out value))
		{
			value = services.Where((object s) => s != null).Concat(_defaultServicesMulti[serviceType]).ToArray();
			_cacheMulti.TryAdd(serviceType, value);
		}
		return value;
	}

	protected override List<object> GetServiceInstances(Type serviceType)
	{
		if (!_defaultServicesMulti.TryGetValue(serviceType, out var value))
		{
			throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, serviceType.Name);
		}
		return value;
	}

	protected override void ClearSingle(Type serviceType)
	{
		_defaultServicesSingle[serviceType] = null;
	}

	protected override void ReplaceSingle(Type serviceType, object service)
	{
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		_defaultServicesSingle[serviceType] = service;
	}

	private void ResetCache()
	{
		_cacheSingle = new ConcurrentDictionary<Type, object>();
		_cacheMulti = new ConcurrentDictionary<Type, object[]>();
		_lastKnownDependencyResolver = _configuration.DependencyResolver;
	}

	protected override void ResetCache(Type serviceType)
	{
		_cacheSingle.TryRemove(serviceType, out var _);
		_cacheMulti.TryRemove(serviceType, out var _);
	}
}
