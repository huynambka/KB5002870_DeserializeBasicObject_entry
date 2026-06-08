using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers;

public abstract class HttpActionDescriptor
{
	private readonly ConcurrentDictionary<object, object> _properties = new ConcurrentDictionary<object, object>();

	private IActionResultConverter _converter;

	private readonly Lazy<Collection<FilterInfo>> _filterPipeline;

	private FilterGrouping _filterGrouping;

	private Collection<FilterInfo> _filterPipelineForGrouping;

	private HttpConfiguration _configuration;

	private HttpControllerDescriptor _controllerDescriptor;

	private readonly Collection<HttpMethod> _supportedHttpMethods = new Collection<HttpMethod>();

	private HttpActionBinding _actionBinding;

	private static readonly ResponseMessageResultConverter _responseMessageResultConverter = new ResponseMessageResultConverter();

	private static readonly VoidResultConverter _voidResultConverter = new VoidResultConverter();

	public abstract string ActionName { get; }

	public HttpConfiguration Configuration
	{
		get
		{
			return _configuration;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_configuration = value;
		}
	}

	public virtual HttpActionBinding ActionBinding
	{
		get
		{
			if (_actionBinding == null)
			{
				ServicesContainer services = _controllerDescriptor.Configuration.Services;
				IActionValueBinder actionValueBinder = services.GetActionValueBinder();
				HttpActionBinding binding = actionValueBinder.GetBinding(this);
				_actionBinding = binding;
			}
			return _actionBinding;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_actionBinding = value;
		}
	}

	public HttpControllerDescriptor ControllerDescriptor
	{
		get
		{
			return _controllerDescriptor;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_controllerDescriptor = value;
		}
	}

	public abstract Type ReturnType { get; }

	public virtual IActionResultConverter ResultConverter
	{
		get
		{
			if (_converter == null)
			{
				_converter = GetResultConverter(ReturnType);
			}
			return _converter;
		}
	}

	public virtual Collection<HttpMethod> SupportedHttpMethods => _supportedHttpMethods;

	public virtual ConcurrentDictionary<object, object> Properties => _properties;

	protected HttpActionDescriptor()
	{
		_filterPipeline = new Lazy<Collection<FilterInfo>>(InitializeFilterPipeline);
	}

	protected HttpActionDescriptor(HttpControllerDescriptor controllerDescriptor)
		: this()
	{
		if (controllerDescriptor == null)
		{
			throw Error.ArgumentNull("controllerDescriptor");
		}
		_controllerDescriptor = controllerDescriptor;
		_configuration = _controllerDescriptor.Configuration;
	}

	public virtual Collection<T> GetCustomAttributes<T>() where T : class
	{
		return GetCustomAttributes<T>(inherit: true);
	}

	public virtual Collection<T> GetCustomAttributes<T>(bool inherit) where T : class
	{
		return new Collection<T>();
	}

	public virtual Collection<IFilter> GetFilters()
	{
		return new Collection<IFilter>();
	}

	public abstract Collection<HttpParameterDescriptor> GetParameters();

	internal static IActionResultConverter GetResultConverter(Type type)
	{
		if (type != null && type.IsGenericParameter)
		{
			throw Error.InvalidOperation(SRResources.HttpActionDescriptor_NoConverterForGenericParamterTypeExists, type);
		}
		if (type == null)
		{
			return _voidResultConverter;
		}
		if (typeof(HttpResponseMessage).IsAssignableFrom(type))
		{
			return _responseMessageResultConverter;
		}
		if (typeof(IHttpActionResult).IsAssignableFrom(type))
		{
			return null;
		}
		Type instanceType = typeof(ValueResultConverter<>).MakeGenericType(type);
		return TypeActivator.Create<IActionResultConverter>(instanceType)();
	}

	public abstract Task<object> ExecuteAsync(HttpControllerContext controllerContext, IDictionary<string, object> arguments, CancellationToken cancellationToken);

	public virtual Collection<FilterInfo> GetFilterPipeline()
	{
		return _filterPipeline.Value;
	}

	internal FilterGrouping GetFilterGrouping()
	{
		Collection<FilterInfo> filterPipeline = GetFilterPipeline();
		if (_filterGrouping == null || _filterPipelineForGrouping != filterPipeline)
		{
			_filterGrouping = new FilterGrouping(filterPipeline);
			_filterPipelineForGrouping = filterPipeline;
		}
		return _filterGrouping;
	}

	private Collection<FilterInfo> InitializeFilterPipeline()
	{
		IEnumerable<IFilterProvider> filterProviders = _configuration.Services.GetFilterProviders();
		IEnumerable<FilterInfo> source = filterProviders.SelectMany((IFilterProvider fp) => fp.GetFilters(_configuration, this)).OrderBy((FilterInfo f) => f, FilterInfoComparer.Instance);
		source = RemoveDuplicates(source.Reverse()).Reverse();
		return new Collection<FilterInfo>(source.ToList());
	}

	private static IEnumerable<FilterInfo> RemoveDuplicates(IEnumerable<FilterInfo> filters)
	{
		HashSet<Type> visitedTypes = new HashSet<Type>();
		foreach (FilterInfo filter in filters)
		{
			object filterInstance = filter.Instance;
			Type filterInstanceType = filterInstance.GetType();
			if (!visitedTypes.Contains(filterInstanceType) || AllowMultiple(filterInstance))
			{
				yield return filter;
				visitedTypes.Add(filterInstanceType);
			}
		}
	}

	private static bool AllowMultiple(object filterInstance)
	{
		if (filterInstance is IFilter filter)
		{
			return filter.AllowMultiple;
		}
		return true;
	}
}
