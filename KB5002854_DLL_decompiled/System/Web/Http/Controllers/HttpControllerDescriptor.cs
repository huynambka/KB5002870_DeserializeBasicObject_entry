using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Dispatcher;
using System.Web.Http.Filters;
using System.Web.Http.Internal;

namespace System.Web.Http.Controllers;

public class HttpControllerDescriptor
{
	private readonly ConcurrentDictionary<object, object> _properties = new ConcurrentDictionary<object, object>();

	private HttpConfiguration _configuration;

	private string _controllerName;

	private Type _controllerType;

	private object[] _attributeCache;

	private object[] _declaredOnlyAttributeCache;

	public virtual ConcurrentDictionary<object, object> Properties => _properties;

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

	public string ControllerName
	{
		get
		{
			return _controllerName;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_controllerName = value;
		}
	}

	public Type ControllerType
	{
		get
		{
			return _controllerType;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_controllerType = value;
		}
	}

	public HttpControllerDescriptor(HttpConfiguration configuration, string controllerName, Type controllerType)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (controllerName == null)
		{
			throw Error.ArgumentNull("controllerName");
		}
		if (controllerType == null)
		{
			throw Error.ArgumentNull("controllerType");
		}
		_configuration = configuration;
		_controllerName = controllerName;
		_controllerType = controllerType;
		Initialize();
	}

	public HttpControllerDescriptor()
	{
	}

	internal HttpControllerDescriptor(HttpConfiguration configuration)
	{
		Initialize(configuration);
	}

	public virtual IHttpController CreateController(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		IHttpControllerActivator httpControllerActivator = Configuration.Services.GetHttpControllerActivator();
		return httpControllerActivator.Create(request, this, ControllerType);
	}

	public virtual Collection<IFilter> GetFilters()
	{
		return GetCustomAttributes<IFilter>();
	}

	public virtual Collection<T> GetCustomAttributes<T>() where T : class
	{
		return GetCustomAttributes<T>(inherit: true);
	}

	public virtual Collection<T> GetCustomAttributes<T>(bool inherit) where T : class
	{
		object[] objects;
		if (inherit)
		{
			if (_attributeCache == null)
			{
				_attributeCache = ControllerType.GetCustomAttributes(inherit: true);
			}
			objects = _attributeCache;
		}
		else
		{
			if (_declaredOnlyAttributeCache == null)
			{
				_declaredOnlyAttributeCache = ControllerType.GetCustomAttributes(inherit: false);
			}
			objects = _declaredOnlyAttributeCache;
		}
		return new Collection<T>(TypeHelper.OfType<T>(objects));
	}

	internal void Initialize(HttpConfiguration configuration)
	{
		_configuration = configuration;
	}

	private void Initialize()
	{
		InvokeAttributesOnControllerType(this, ControllerType);
	}

	private static void InvokeAttributesOnControllerType(HttpControllerDescriptor controllerDescriptor, Type type)
	{
		if (type == null)
		{
			return;
		}
		InvokeAttributesOnControllerType(controllerDescriptor, type.BaseType);
		object[] customAttributes = type.GetCustomAttributes(inherit: false);
		object[] array = customAttributes;
		foreach (object obj in array)
		{
			if (obj is IControllerConfiguration controllerConfiguration)
			{
				HttpConfiguration configuration = controllerDescriptor.Configuration;
				HttpControllerSettings httpControllerSettings = new HttpControllerSettings(configuration);
				controllerConfiguration.Initialize(httpControllerSettings, controllerDescriptor);
				controllerDescriptor.Configuration = HttpConfiguration.ApplyControllerSettings(httpControllerSettings, configuration);
			}
		}
	}
}
