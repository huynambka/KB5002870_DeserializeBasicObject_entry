using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Internal;
using System.Web.Http.Validation;

namespace System.Web.Http.Metadata;

public class ModelMetadata
{
	private readonly Type _containerType;

	private readonly Type _modelType;

	private readonly string _propertyName;

	private EfficientTypePropertyKey<Type, string> _cacheKey;

	private Dictionary<string, object> _additionalValues;

	private bool _convertEmptyStringToNull = true;

	private object _model;

	private Func<object> _modelAccessor;

	private IEnumerable<ModelMetadata> _properties;

	private Type _realModelType;

	public virtual Dictionary<string, object> AdditionalValues
	{
		get
		{
			if (_additionalValues == null)
			{
				_additionalValues = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			}
			return _additionalValues;
		}
	}

	public Type ContainerType => _containerType;

	public virtual bool ConvertEmptyStringToNull
	{
		get
		{
			return _convertEmptyStringToNull;
		}
		set
		{
			_convertEmptyStringToNull = value;
		}
	}

	public virtual string Description { get; set; }

	public virtual bool IsComplexType => !TypeHelper.HasStringConverter(ModelType);

	public bool IsNullableValueType => TypeHelper.IsNullableValueType(ModelType);

	public virtual bool IsReadOnly { get; set; }

	public object Model
	{
		get
		{
			if (_modelAccessor != null)
			{
				_model = _modelAccessor();
				_modelAccessor = null;
			}
			return _model;
		}
		set
		{
			_model = value;
			_modelAccessor = null;
			_properties = null;
			_realModelType = null;
		}
	}

	public Type ModelType => _modelType;

	public virtual IEnumerable<ModelMetadata> Properties
	{
		get
		{
			if (_properties == null)
			{
				_properties = Provider.GetMetadataForProperties(Model, RealModelType);
			}
			return _properties;
		}
	}

	public string PropertyName => _propertyName;

	protected ModelMetadataProvider Provider { get; set; }

	internal Type RealModelType
	{
		get
		{
			if (_realModelType == null)
			{
				_realModelType = ModelType;
				if (Model != null && !TypeHelper.IsNullableValueType(ModelType))
				{
					_realModelType = Model.GetType();
				}
			}
			return _realModelType;
		}
	}

	internal EfficientTypePropertyKey<Type, string> CacheKey
	{
		get
		{
			if (_cacheKey == null)
			{
				_cacheKey = CreateCacheKey(ContainerType, ModelType, PropertyName);
			}
			return _cacheKey;
		}
	}

	public ModelMetadata(ModelMetadataProvider provider, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
	{
		if (provider == null)
		{
			throw Error.ArgumentNull("provider");
		}
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		Provider = provider;
		_containerType = containerType;
		_modelAccessor = modelAccessor;
		_modelType = modelType;
		_propertyName = propertyName;
	}

	internal ModelMetadata(ModelMetadataProvider provider, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName, EfficientTypePropertyKey<Type, string> cacheKey)
		: this(provider, containerType, modelAccessor, modelType, propertyName)
	{
		if (cacheKey == null)
		{
			throw Error.ArgumentNull("cacheKey");
		}
		_cacheKey = cacheKey;
	}

	public virtual string GetDisplayName()
	{
		return PropertyName ?? ModelType.Name;
	}

	public virtual IEnumerable<ModelValidator> GetValidators(IEnumerable<ModelValidatorProvider> validatorProviders)
	{
		if (validatorProviders == null)
		{
			throw Error.ArgumentNull("validatorProviders");
		}
		return validatorProviders.SelectMany((ModelValidatorProvider provider) => provider.GetValidators(this, validatorProviders));
	}

	private static EfficientTypePropertyKey<Type, string> CreateCacheKey(Type containerType, Type modelType, string propertyName)
	{
		return new EfficientTypePropertyKey<Type, string>(containerType ?? modelType, propertyName);
	}
}
