namespace System.Web.Http.Metadata.Providers;

public abstract class CachedModelMetadata<TPrototypeCache> : ModelMetadata
{
	private bool _convertEmptyStringToNull;

	private string _description;

	private bool _isReadOnly;

	private bool _isComplexType;

	private bool _convertEmptyStringToNullComputed;

	private bool _descriptionComputed;

	private bool _isReadOnlyComputed;

	private bool _isComplexTypeComputed;

	public sealed override bool ConvertEmptyStringToNull
	{
		get
		{
			if (!_convertEmptyStringToNullComputed)
			{
				_convertEmptyStringToNull = ComputeConvertEmptyStringToNull();
				_convertEmptyStringToNullComputed = true;
			}
			return _convertEmptyStringToNull;
		}
		set
		{
			_convertEmptyStringToNull = value;
			_convertEmptyStringToNullComputed = true;
		}
	}

	public sealed override string Description
	{
		get
		{
			if (!_descriptionComputed)
			{
				_description = ComputeDescription();
				_descriptionComputed = true;
			}
			return _description;
		}
		set
		{
			_description = value;
			_descriptionComputed = true;
		}
	}

	public sealed override bool IsReadOnly
	{
		get
		{
			if (!_isReadOnlyComputed)
			{
				_isReadOnly = ComputeIsReadOnly();
				_isReadOnlyComputed = true;
			}
			return _isReadOnly;
		}
		set
		{
			_isReadOnly = value;
			_isReadOnlyComputed = true;
		}
	}

	public sealed override bool IsComplexType
	{
		get
		{
			if (!_isComplexTypeComputed)
			{
				_isComplexType = ComputeIsComplexType();
				_isComplexTypeComputed = true;
			}
			return _isComplexType;
		}
	}

	protected TPrototypeCache PrototypeCache { get; set; }

	protected CachedModelMetadata(CachedModelMetadata<TPrototypeCache> prototype, Func<object> modelAccessor)
		: base(prototype.Provider, prototype.ContainerType, modelAccessor, prototype.ModelType, prototype.PropertyName, prototype.CacheKey)
	{
		PrototypeCache = prototype.PrototypeCache;
		_isComplexType = prototype.IsComplexType;
		_isComplexTypeComputed = true;
	}

	protected CachedModelMetadata(DataAnnotationsModelMetadataProvider provider, Type containerType, Type modelType, string propertyName, TPrototypeCache prototypeCache)
		: base(provider, containerType, null, modelType, propertyName)
	{
		PrototypeCache = prototypeCache;
	}

	protected virtual bool ComputeConvertEmptyStringToNull()
	{
		return base.ConvertEmptyStringToNull;
	}

	protected virtual string ComputeDescription()
	{
		return base.Description;
	}

	protected virtual bool ComputeIsReadOnly()
	{
		return base.IsReadOnly;
	}

	protected virtual bool ComputeIsComplexType()
	{
		return base.IsComplexType;
	}
}
