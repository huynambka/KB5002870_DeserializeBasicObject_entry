using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class EntityTypeConfiguration : StructuralTypeConfiguration
{
	private List<PrimitivePropertyConfiguration> _keys = new List<PrimitivePropertyConfiguration>();

	private List<EnumPropertyConfiguration> _enumKeys = new List<EnumPropertyConfiguration>();

	public override EdmTypeKind Kind => (EdmTypeKind)2;

	public virtual bool HasStream { get; set; }

	public virtual IEnumerable<PrimitivePropertyConfiguration> Keys => _keys;

	public virtual IEnumerable<EnumPropertyConfiguration> EnumKeys => _enumKeys;

	public virtual EntityTypeConfiguration BaseType
	{
		get
		{
			return BaseTypeInternal as EntityTypeConfiguration;
		}
		set
		{
			DerivesFrom(value);
		}
	}

	public EntityTypeConfiguration()
	{
	}

	public EntityTypeConfiguration(ODataModelBuilder modelBuilder, Type clrType)
		: base(modelBuilder, clrType)
	{
	}

	public virtual EntityTypeConfiguration Abstract()
	{
		AbstractImpl();
		return this;
	}

	public virtual EntityTypeConfiguration MediaType()
	{
		HasStream = true;
		return this;
	}

	public virtual EntityTypeConfiguration HasKey(PropertyInfo keyProperty)
	{
		if (BaseType != null && BaseType.Keys().Any())
		{
			throw Error.InvalidOperation(SRResources.CannotDefineKeysOnDerivedTypes, FullName, BaseType.FullName);
		}
		if (keyProperty.PropertyType.IsEnum)
		{
			ModelBuilder.AddEnumType(keyProperty.PropertyType);
			EnumPropertyConfiguration enumPropertyConfiguration = AddEnumProperty(keyProperty);
			enumPropertyConfiguration.IsRequired();
			if (!_enumKeys.Contains(enumPropertyConfiguration))
			{
				_enumKeys.Add(enumPropertyConfiguration);
			}
		}
		else
		{
			PrimitivePropertyConfiguration primitivePropertyConfiguration = AddProperty(keyProperty);
			primitivePropertyConfiguration.IsRequired();
			if (!_keys.Contains(primitivePropertyConfiguration))
			{
				_keys.Add(primitivePropertyConfiguration);
			}
		}
		return this;
	}

	public virtual void RemoveKey(PrimitivePropertyConfiguration keyProperty)
	{
		if (keyProperty == null)
		{
			throw Error.ArgumentNull("keyProperty");
		}
		_keys.Remove(keyProperty);
	}

	public virtual void RemoveKey(EnumPropertyConfiguration enumKeyProperty)
	{
		if (enumKeyProperty == null)
		{
			throw Error.ArgumentNull("enumKeyProperty");
		}
		_enumKeys.Remove(enumKeyProperty);
	}

	public virtual EntityTypeConfiguration DerivesFromNothing()
	{
		DerivesFromNothingImpl();
		return this;
	}

	public virtual EntityTypeConfiguration DerivesFrom(EntityTypeConfiguration baseType)
	{
		if ((Keys.Any() || EnumKeys.Any()) && baseType.Keys().Any())
		{
			throw Error.InvalidOperation(SRResources.CannotDefineKeysOnDerivedTypes, FullName, baseType.FullName);
		}
		DerivesFromImpl(baseType);
		return this;
	}

	public override void RemoveProperty(PropertyInfo propertyInfo)
	{
		base.RemoveProperty(propertyInfo);
		_keys.RemoveAll((PrimitivePropertyConfiguration p) => p.PropertyInfo == propertyInfo);
		_enumKeys.RemoveAll((EnumPropertyConfiguration p) => p.PropertyInfo == propertyInfo);
	}
}
public class EntityTypeConfiguration<TEntityType> : StructuralTypeConfiguration<TEntityType> where TEntityType : class
{
	private EntityTypeConfiguration _configuration;

	private EntityCollectionConfiguration<TEntityType> _collection;

	private ODataModelBuilder _modelBuilder;

	public EntityTypeConfiguration BaseType => _configuration.BaseType;

	public IEnumerable<NavigationPropertyConfiguration> NavigationProperties => _configuration.NavigationProperties;

	public EntityCollectionConfiguration<TEntityType> Collection => _collection;

	internal EntityTypeConfiguration(ODataModelBuilder modelBuilder)
		: this(modelBuilder, new EntityTypeConfiguration(modelBuilder, typeof(TEntityType)))
	{
	}

	internal EntityTypeConfiguration(ODataModelBuilder modelBuilder, EntityTypeConfiguration configuration)
		: base((StructuralTypeConfiguration)configuration)
	{
		_modelBuilder = modelBuilder;
		_configuration = configuration;
		_collection = new EntityCollectionConfiguration<TEntityType>(configuration);
	}

	public EntityTypeConfiguration<TEntityType> Abstract()
	{
		_configuration.IsAbstract = true;
		return this;
	}

	public EntityTypeConfiguration<TEntityType> MediaType()
	{
		_configuration.HasStream = true;
		return this;
	}

	public EntityTypeConfiguration<TEntityType> DerivesFromNothing()
	{
		_configuration.DerivesFromNothing();
		return this;
	}

	public EntityTypeConfiguration<TEntityType> DerivesFrom<TBaseType>() where TBaseType : class
	{
		EntityTypeConfiguration<TBaseType> entityTypeConfiguration = _modelBuilder.EntityType<TBaseType>();
		_configuration.DerivesFrom(entityTypeConfiguration._configuration);
		return this;
	}

	public EntityTypeConfiguration<TEntityType> HasKey<TKey>(Expression<Func<TEntityType, TKey>> keyDefinitionExpression)
	{
		ICollection<PropertyInfo> selectedProperties = PropertySelectorVisitor.GetSelectedProperties(keyDefinitionExpression);
		foreach (PropertyInfo item in selectedProperties)
		{
			_configuration.HasKey(item);
		}
		return this;
	}

	public ActionConfiguration Action(string name)
	{
		ActionConfiguration actionConfiguration = _configuration.ModelBuilder.Action(name);
		actionConfiguration.SetBindingParameter("bindingParameter", _configuration);
		return actionConfiguration;
	}

	public FunctionConfiguration Function(string name)
	{
		FunctionConfiguration functionConfiguration = _configuration.ModelBuilder.Function(name);
		functionConfiguration.SetBindingParameter("bindingParameter", _configuration);
		return functionConfiguration;
	}
}
