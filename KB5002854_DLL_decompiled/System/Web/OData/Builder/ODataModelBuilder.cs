using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class ODataModelBuilder
{
	private static readonly Version _defaultDataServiceVersion = EdmConstants.EdmVersion4;

	private static readonly Version _defaultMaxDataServiceVersion = EdmConstants.EdmVersion4;

	private Dictionary<Type, EnumTypeConfiguration> _enumTypes = new Dictionary<Type, EnumTypeConfiguration>();

	private Dictionary<Type, StructuralTypeConfiguration> _structuralTypes = new Dictionary<Type, StructuralTypeConfiguration>();

	private Dictionary<string, NavigationSourceConfiguration> _navigationSources = new Dictionary<string, NavigationSourceConfiguration>();

	private Dictionary<Type, PrimitiveTypeConfiguration> _primitiveTypes = new Dictionary<Type, PrimitiveTypeConfiguration>();

	private List<OperationConfiguration> _operations = new List<OperationConfiguration>();

	private Version _dataServiceVersion;

	private Version _maxDataServiceVersion;

	public string Namespace { get; set; }

	public string ContainerName { get; set; }

	public Version DataServiceVersion
	{
		get
		{
			return _dataServiceVersion;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_dataServiceVersion = value;
		}
	}

	public Version MaxDataServiceVersion
	{
		get
		{
			return _maxDataServiceVersion;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_maxDataServiceVersion = value;
		}
	}

	public virtual IEnumerable<EntitySetConfiguration> EntitySets => _navigationSources.Values.OfType<EntitySetConfiguration>();

	public virtual IEnumerable<StructuralTypeConfiguration> StructuralTypes => _structuralTypes.Values;

	public virtual IEnumerable<EnumTypeConfiguration> EnumTypes => _enumTypes.Values;

	public virtual IEnumerable<SingletonConfiguration> Singletons => _navigationSources.Values.OfType<SingletonConfiguration>();

	public virtual IEnumerable<NavigationSourceConfiguration> NavigationSources => _navigationSources.Values;

	public virtual IEnumerable<OperationConfiguration> Operations => _operations;

	public NavigationPropertyBindingOption BindingOptions { get; set; }

	public ODataModelBuilder()
	{
		Namespace = "Default";
		ContainerName = "Container";
		DataServiceVersion = _defaultDataServiceVersion;
		MaxDataServiceVersion = _defaultMaxDataServiceVersion;
		BindingOptions = NavigationPropertyBindingOption.None;
	}

	public EntityTypeConfiguration<TEntityType> EntityType<TEntityType>() where TEntityType : class
	{
		return new EntityTypeConfiguration<TEntityType>(this, AddEntityType(typeof(TEntityType)));
	}

	public ComplexTypeConfiguration<TComplexType> ComplexType<TComplexType>() where TComplexType : class
	{
		return new ComplexTypeConfiguration<TComplexType>(this, AddComplexType(typeof(TComplexType)));
	}

	public EntitySetConfiguration<TEntityType> EntitySet<TEntityType>(string name) where TEntityType : class
	{
		EntityTypeConfiguration entityType = AddEntityType(typeof(TEntityType));
		return new EntitySetConfiguration<TEntityType>(this, AddEntitySet(name, entityType));
	}

	public EnumTypeConfiguration<TEnumType> EnumType<TEnumType>()
	{
		return new EnumTypeConfiguration<TEnumType>(AddEnumType(typeof(TEnumType)));
	}

	public SingletonConfiguration<TEntityType> Singleton<TEntityType>(string name) where TEntityType : class
	{
		EntityTypeConfiguration entityType = AddEntityType(typeof(TEntityType));
		return new SingletonConfiguration<TEntityType>(this, AddSingleton(name, entityType));
	}

	public virtual ActionConfiguration Action(string name)
	{
		ActionConfiguration actionConfiguration = new ActionConfiguration(this, name);
		_operations.Add(actionConfiguration);
		return actionConfiguration;
	}

	public virtual FunctionConfiguration Function(string name)
	{
		FunctionConfiguration functionConfiguration = new FunctionConfiguration(this, name);
		_operations.Add(functionConfiguration);
		return functionConfiguration;
	}

	public virtual EntityTypeConfiguration AddEntityType(Type type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (!_structuralTypes.ContainsKey(type))
		{
			EntityTypeConfiguration entityTypeConfiguration = new EntityTypeConfiguration(this, type);
			_structuralTypes.Add(type, entityTypeConfiguration);
			return entityTypeConfiguration;
		}
		if (!(_structuralTypes[type] is EntityTypeConfiguration entityTypeConfiguration2) || entityTypeConfiguration2.ClrType != type)
		{
			throw Error.Argument("type", SRResources.TypeCannotBeEntityWasComplex, type.FullName);
		}
		return entityTypeConfiguration2;
	}

	public virtual ComplexTypeConfiguration AddComplexType(Type type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (!_structuralTypes.ContainsKey(type))
		{
			ComplexTypeConfiguration complexTypeConfiguration = new ComplexTypeConfiguration(this, type);
			_structuralTypes.Add(type, complexTypeConfiguration);
			return complexTypeConfiguration;
		}
		if (!(_structuralTypes[type] is ComplexTypeConfiguration complexTypeConfiguration2) || complexTypeConfiguration2.ClrType != type)
		{
			throw Error.Argument("type", SRResources.TypeCannotBeComplexWasEntity, type.FullName);
		}
		return complexTypeConfiguration2;
	}

	public virtual EnumTypeConfiguration AddEnumType(Type type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (!type.IsEnum)
		{
			throw Error.Argument("type", SRResources.TypeCannotBeEnum, type.FullName);
		}
		if (!_enumTypes.ContainsKey(type))
		{
			EnumTypeConfiguration enumTypeConfiguration = new EnumTypeConfiguration(this, type);
			_enumTypes.Add(type, enumTypeConfiguration);
			return enumTypeConfiguration;
		}
		EnumTypeConfiguration enumTypeConfiguration2 = _enumTypes[type];
		if (enumTypeConfiguration2.ClrType != type)
		{
			throw Error.Argument("type", SRResources.TypeCannotBeEnum, type.FullName);
		}
		return enumTypeConfiguration2;
	}

	public virtual void AddOperation(OperationConfiguration operation)
	{
		_operations.Add(operation);
	}

	public virtual EntitySetConfiguration AddEntitySet(string name, EntityTypeConfiguration entityType)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw Error.ArgumentNullOrEmpty("name");
		}
		if (entityType == null)
		{
			throw Error.ArgumentNull("entityType");
		}
		if (name.Contains("."))
		{
			throw Error.NotSupported(SRResources.InvalidEntitySetName, name);
		}
		EntitySetConfiguration entitySetConfiguration = null;
		if (_navigationSources.ContainsKey(name))
		{
			entitySetConfiguration = _navigationSources[name] as EntitySetConfiguration;
			if (entitySetConfiguration == null)
			{
				throw Error.Argument("name", SRResources.EntitySetNameAlreadyConfiguredAsSingleton, name);
			}
			if (entitySetConfiguration.EntityType != entityType)
			{
				throw Error.Argument("entityType", SRResources.EntitySetAlreadyConfiguredDifferentEntityType, entitySetConfiguration.Name, entitySetConfiguration.EntityType.Name);
			}
		}
		else
		{
			entitySetConfiguration = new EntitySetConfiguration(this, entityType, name);
			_navigationSources[name] = entitySetConfiguration;
		}
		return entitySetConfiguration;
	}

	public virtual SingletonConfiguration AddSingleton(string name, EntityTypeConfiguration entityType)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw Error.ArgumentNullOrEmpty("name");
		}
		if (entityType == null)
		{
			throw Error.ArgumentNull("entityType");
		}
		if (name.Contains("."))
		{
			throw Error.NotSupported(SRResources.InvalidSingletonName, name);
		}
		SingletonConfiguration singletonConfiguration = null;
		if (_navigationSources.ContainsKey(name))
		{
			singletonConfiguration = _navigationSources[name] as SingletonConfiguration;
			if (singletonConfiguration == null)
			{
				throw Error.Argument("name", SRResources.SingletonNameAlreadyConfiguredAsEntitySet, name);
			}
			if (singletonConfiguration.EntityType != entityType)
			{
				throw Error.Argument("entityType", SRResources.SingletonAlreadyConfiguredDifferentEntityType, singletonConfiguration.Name, singletonConfiguration.EntityType.Name);
			}
		}
		else
		{
			singletonConfiguration = new SingletonConfiguration(this, entityType, name);
			_navigationSources[name] = singletonConfiguration;
		}
		return singletonConfiguration;
	}

	public virtual bool RemoveStructuralType(Type type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		return _structuralTypes.Remove(type);
	}

	public virtual bool RemoveEnumType(Type type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		return _enumTypes.Remove(type);
	}

	public virtual bool RemoveEntitySet(string name)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (_navigationSources.ContainsKey(name) && _navigationSources[name] is EntitySetConfiguration)
		{
			return _navigationSources.Remove(name);
		}
		return false;
	}

	public virtual bool RemoveSingleton(string name)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		if (_navigationSources.ContainsKey(name) && _navigationSources[name] is SingletonConfiguration)
		{
			return _navigationSources.Remove(name);
		}
		return false;
	}

	public virtual bool RemoveOperation(string name)
	{
		if (name == null)
		{
			throw Error.ArgumentNull("name");
		}
		OperationConfiguration[] array = _operations.Where((OperationConfiguration p) => p.Name == name).ToArray();
		return array.Count() switch
		{
			1 => RemoveOperation(array[0]), 
			0 => false, 
			_ => throw Error.InvalidOperation(SRResources.MoreThanOneOperationFound, name), 
		};
	}

	public virtual bool RemoveOperation(OperationConfiguration operation)
	{
		if (operation == null)
		{
			throw Error.ArgumentNull("operation");
		}
		return _operations.Remove(operation);
	}

	public IEdmTypeConfiguration GetTypeConfigurationOrNull(Type type)
	{
		if (_primitiveTypes.ContainsKey(type))
		{
			return _primitiveTypes[type];
		}
		IEdmPrimitiveType edmPrimitiveTypeOrNull = EdmLibHelpers.GetEdmPrimitiveTypeOrNull(type);
		PrimitiveTypeConfiguration primitiveTypeConfiguration = null;
		if (edmPrimitiveTypeOrNull != null)
		{
			primitiveTypeConfiguration = new PrimitiveTypeConfiguration(this, edmPrimitiveTypeOrNull, type);
			_primitiveTypes[type] = primitiveTypeConfiguration;
			return primitiveTypeConfiguration;
		}
		if (_structuralTypes.ContainsKey(type))
		{
			return _structuralTypes[type];
		}
		if (_enumTypes.ContainsKey(type))
		{
			return _enumTypes[type];
		}
		return null;
	}

	public virtual IEdmModel GetEdmModel()
	{
		IEdmModel val = EdmModelHelperMethods.BuildEdmModel(this);
		ValidateModel(val);
		return val;
	}

	public virtual void ValidateModel(IEdmModel model)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		foreach (IEdmEntityType item in ExtensionMethods.SchemaElementsAcrossModels(model).OfType<IEdmEntityType>())
		{
			if (!((IEdmStructuredType)item).IsAbstract && !ExtensionMethods.Key(item).Any())
			{
				throw Error.InvalidOperation(SRResources.EntityTypeDoesntHaveKeyDefined, ((IEdmNamedElement)item).Name);
			}
		}
		foreach (IEdmNavigationSource item2 in model.EntityContainer.Elements.OfType<IEdmNavigationSource>())
		{
			if (!ExtensionMethods.Key(ExtensionMethods.EntityType(item2)).Any())
			{
				throw Error.InvalidOperation(SRResources.NavigationSourceTypeHasNoKeys, ((IEdmNamedElement)item2).Name, ExtensionMethods.FullName((IEdmSchemaElement)(object)ExtensionMethods.EntityType(item2)));
			}
		}
	}
}
