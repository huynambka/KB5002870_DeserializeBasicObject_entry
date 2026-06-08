using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Http.Internal;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers;

public abstract class HttpParameterDescriptor
{
	private sealed class AmbiguousParameterBindingAttribute : ParameterBindingAttribute
	{
		public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
		{
			string message = Error.Format(SRResources.ParameterBindingConflictingAttributes, parameter.ParameterName);
			return parameter.BindAsError(message);
		}
	}

	private readonly ConcurrentDictionary<object, object> _properties = new ConcurrentDictionary<object, object>();

	private ParameterBindingAttribute _parameterBindingAttribute;

	private bool _searchedModelBinderAttribute;

	private HttpConfiguration _configuration;

	private HttpActionDescriptor _actionDescriptor;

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

	public HttpActionDescriptor ActionDescriptor
	{
		get
		{
			return _actionDescriptor;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_actionDescriptor = value;
		}
	}

	public ConcurrentDictionary<object, object> Properties => _properties;

	public virtual object DefaultValue => null;

	public abstract string ParameterName { get; }

	public abstract Type ParameterType { get; }

	public virtual string Prefix
	{
		get
		{
			ParameterBindingAttribute parameterBinderAttribute = ParameterBinderAttribute;
			if (!(parameterBinderAttribute is ModelBinderAttribute modelBinderAttribute))
			{
				return null;
			}
			return modelBinderAttribute.Name;
		}
	}

	public virtual bool IsOptional => false;

	public virtual ParameterBindingAttribute ParameterBinderAttribute
	{
		get
		{
			if (_parameterBindingAttribute == null && !_searchedModelBinderAttribute)
			{
				_searchedModelBinderAttribute = true;
				_parameterBindingAttribute = FindParameterBindingAttribute();
			}
			return _parameterBindingAttribute;
		}
		set
		{
			_parameterBindingAttribute = value;
		}
	}

	protected HttpParameterDescriptor()
	{
	}

	protected HttpParameterDescriptor(HttpActionDescriptor actionDescriptor)
	{
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		_actionDescriptor = actionDescriptor;
		_configuration = _actionDescriptor.Configuration;
	}

	public virtual Collection<T> GetCustomAttributes<T>() where T : class
	{
		return new Collection<T>();
	}

	private ParameterBindingAttribute FindParameterBindingAttribute()
	{
		return ChooseAttribute(GetCustomAttributes<ParameterBindingAttribute>()) ?? ChooseAttribute(ParameterType.GetCustomAttributes<ParameterBindingAttribute>(inherit: false));
	}

	private static ParameterBindingAttribute ChooseAttribute(IList<ParameterBindingAttribute> list)
	{
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count > 1)
		{
			return new AmbiguousParameterBindingAttribute();
		}
		return list[0];
	}
}
