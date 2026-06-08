using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public abstract class StructuralTypeConfiguration : IEdmTypeConfiguration
{
	private const string DefaultNamespace = "Default";

	private string _namespace;

	private string _name;

	private PropertyInfo _dynamicPropertyDictionary;

	private StructuralTypeConfiguration _baseType;

	private bool _baseTypeConfigured;

	public abstract EdmTypeKind Kind { get; }

	public virtual Type ClrType { get; private set; }

	public virtual string FullName => Namespace + "." + Name;

	public virtual string Namespace
	{
		get
		{
			return _namespace;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_namespace = value;
			AddedExplicitly = true;
		}
	}

	public virtual string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_name = value;
			AddedExplicitly = true;
		}
	}

	public bool IsOpen => _dynamicPropertyDictionary != null;

	public PropertyInfo DynamicPropertyDictionary => _dynamicPropertyDictionary;

	public virtual bool? IsAbstract { get; set; }

	public virtual bool BaseTypeConfigured => _baseTypeConfigured;

	public IEnumerable<PropertyConfiguration> Properties => ExplicitProperties.Values;

	public ReadOnlyCollection<PropertyInfo> IgnoredProperties => new ReadOnlyCollection<PropertyInfo>(RemovedProperties);

	public virtual IEnumerable<NavigationPropertyConfiguration> NavigationProperties => ExplicitProperties.Values.OfType<NavigationPropertyConfiguration>();

	public QueryConfiguration QueryConfiguration { get; set; }

	public bool AddedExplicitly { get; set; }

	public virtual ODataModelBuilder ModelBuilder { get; private set; }

	protected internal IList<PropertyInfo> RemovedProperties { get; private set; }

	protected internal IDictionary<PropertyInfo, PropertyConfiguration> ExplicitProperties { get; private set; }

	protected internal virtual StructuralTypeConfiguration BaseTypeInternal => _baseType;

	protected StructuralTypeConfiguration()
	{
		ExplicitProperties = new Dictionary<PropertyInfo, PropertyConfiguration>();
		RemovedProperties = new List<PropertyInfo>();
		QueryConfiguration = new QueryConfiguration();
	}

	protected StructuralTypeConfiguration(ODataModelBuilder modelBuilder, Type clrType)
		: this()
	{
		if (modelBuilder == null)
		{
			throw Error.ArgumentNull("modelBuilder");
		}
		if (clrType == null)
		{
			throw Error.ArgumentNull("clrType");
		}
		ClrType = clrType;
		ModelBuilder = modelBuilder;
		_name = clrType.EdmName();
		_namespace = clrType.Namespace ?? "Default";
	}

	internal virtual void AbstractImpl()
	{
		IsAbstract = true;
	}

	internal virtual void DerivesFromNothingImpl()
	{
		_baseType = null;
		_baseTypeConfigured = true;
	}

	internal virtual void DerivesFromImpl(StructuralTypeConfiguration baseType)
	{
		if (baseType == null)
		{
			throw Error.ArgumentNull("baseType");
		}
		_baseType = baseType;
		_baseTypeConfigured = true;
		if (!baseType.ClrType.IsAssignableFrom(ClrType) || baseType.ClrType == ClrType)
		{
			throw Error.Argument("baseType", SRResources.TypeDoesNotInheritFromBaseType, ClrType.FullName, baseType.ClrType.FullName);
		}
		foreach (PropertyConfiguration property in Properties)
		{
			ValidatePropertyNotAlreadyDefinedInBaseTypes(property.PropertyInfo);
		}
		foreach (PropertyConfiguration item in this.DerivedProperties())
		{
			ValidatePropertyNotAlreadyDefinedInDerivedTypes(item.PropertyInfo);
		}
	}

	public virtual PrimitivePropertyConfiguration AddProperty(PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (!propertyInfo.ReflectedType.IsAssignableFrom(ClrType))
		{
			throw Error.Argument("propertyInfo", SRResources.PropertyDoesNotBelongToType, propertyInfo.Name, ClrType.FullName);
		}
		ValidatePropertyNotAlreadyDefinedInBaseTypes(propertyInfo);
		ValidatePropertyNotAlreadyDefinedInDerivedTypes(propertyInfo);
		if (RemovedProperties.Any((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)))
		{
			RemovedProperties.Remove(RemovedProperties.First((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)));
		}
		PrimitivePropertyConfiguration primitivePropertyConfiguration = ValidatePropertyNotAlreadyDefinedOtherTypes<PrimitivePropertyConfiguration>(propertyInfo, SRResources.MustBePrimitiveProperty);
		if (primitivePropertyConfiguration == null)
		{
			primitivePropertyConfiguration = new PrimitivePropertyConfiguration(propertyInfo, this);
			ExplicitProperties[propertyInfo] = primitivePropertyConfiguration;
		}
		return primitivePropertyConfiguration;
	}

	public virtual EnumPropertyConfiguration AddEnumProperty(PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (!propertyInfo.ReflectedType.IsAssignableFrom(ClrType))
		{
			throw Error.Argument("propertyInfo", SRResources.PropertyDoesNotBelongToType, propertyInfo.Name, ClrType.FullName);
		}
		if (!TypeHelper.IsEnum(propertyInfo.PropertyType))
		{
			throw Error.Argument("propertyInfo", SRResources.MustBeEnumProperty, propertyInfo.Name, ClrType.FullName);
		}
		ValidatePropertyNotAlreadyDefinedInBaseTypes(propertyInfo);
		ValidatePropertyNotAlreadyDefinedInDerivedTypes(propertyInfo);
		if (RemovedProperties.Any((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)))
		{
			RemovedProperties.Remove(RemovedProperties.First((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)));
		}
		EnumPropertyConfiguration enumPropertyConfiguration = ValidatePropertyNotAlreadyDefinedOtherTypes<EnumPropertyConfiguration>(propertyInfo, SRResources.MustBeEnumProperty);
		if (enumPropertyConfiguration == null)
		{
			enumPropertyConfiguration = new EnumPropertyConfiguration(propertyInfo, this);
			ExplicitProperties[propertyInfo] = enumPropertyConfiguration;
		}
		return enumPropertyConfiguration;
	}

	public virtual ComplexPropertyConfiguration AddComplexProperty(PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (!propertyInfo.ReflectedType.IsAssignableFrom(ClrType))
		{
			throw Error.Argument("propertyInfo", SRResources.PropertyDoesNotBelongToType, propertyInfo.Name, ClrType.FullName);
		}
		if (propertyInfo.PropertyType == ClrType)
		{
			throw Error.Argument("propertyInfo", SRResources.RecursiveComplexTypesNotAllowed, ClrType.FullName, propertyInfo.Name);
		}
		ValidatePropertyNotAlreadyDefinedInBaseTypes(propertyInfo);
		ValidatePropertyNotAlreadyDefinedInDerivedTypes(propertyInfo);
		if (RemovedProperties.Any((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)))
		{
			RemovedProperties.Remove(RemovedProperties.First((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)));
		}
		ComplexPropertyConfiguration complexPropertyConfiguration = ValidatePropertyNotAlreadyDefinedOtherTypes<ComplexPropertyConfiguration>(propertyInfo, SRResources.MustBeComplexProperty);
		if (complexPropertyConfiguration == null)
		{
			complexPropertyConfiguration = new ComplexPropertyConfiguration(propertyInfo, this);
			ExplicitProperties[propertyInfo] = complexPropertyConfiguration;
			ModelBuilder.AddComplexType(propertyInfo.PropertyType);
		}
		return complexPropertyConfiguration;
	}

	public virtual CollectionPropertyConfiguration AddCollectionProperty(PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (!propertyInfo.DeclaringType.IsAssignableFrom(ClrType))
		{
			throw Error.Argument("propertyInfo", SRResources.PropertyDoesNotBelongToType);
		}
		ValidatePropertyNotAlreadyDefinedInBaseTypes(propertyInfo);
		ValidatePropertyNotAlreadyDefinedInDerivedTypes(propertyInfo);
		if (RemovedProperties.Any((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)))
		{
			RemovedProperties.Remove(RemovedProperties.First((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)));
		}
		CollectionPropertyConfiguration collectionPropertyConfiguration = ValidatePropertyNotAlreadyDefinedOtherTypes<CollectionPropertyConfiguration>(propertyInfo, SRResources.MustBeCollectionProperty);
		if (collectionPropertyConfiguration == null)
		{
			collectionPropertyConfiguration = new CollectionPropertyConfiguration(propertyInfo, this);
			ExplicitProperties[propertyInfo] = collectionPropertyConfiguration;
			if (collectionPropertyConfiguration.ElementType == ClrType)
			{
				throw Error.Argument("propertyInfo", SRResources.RecursiveComplexTypesNotAllowed, ClrType.Name, collectionPropertyConfiguration.Name);
			}
			IEdmPrimitiveTypeReference edmPrimitiveTypeReferenceOrNull = EdmLibHelpers.GetEdmPrimitiveTypeReferenceOrNull(collectionPropertyConfiguration.ElementType);
			if (edmPrimitiveTypeReferenceOrNull == null && !TypeHelper.IsEnum(collectionPropertyConfiguration.ElementType))
			{
				ModelBuilder.AddComplexType(collectionPropertyConfiguration.ElementType);
			}
		}
		return collectionPropertyConfiguration;
	}

	public virtual void AddDynamicPropertyDictionary(PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (!typeof(IDictionary<string, object>).IsAssignableFrom(propertyInfo.PropertyType))
		{
			throw Error.Argument("propertyInfo", SRResources.ArgumentMustBeOfType, "IDictionary<string, object>");
		}
		if (!propertyInfo.DeclaringType.IsAssignableFrom(ClrType))
		{
			throw Error.Argument("propertyInfo", SRResources.PropertyDoesNotBelongToType);
		}
		if (IgnoredProperties.Contains(propertyInfo))
		{
			RemovedProperties.Remove(propertyInfo);
		}
		if (_dynamicPropertyDictionary != null)
		{
			throw Error.Argument("propertyInfo", SRResources.MoreThanOneDynamicPropertyContainerFound, ClrType.Name);
		}
		_dynamicPropertyDictionary = propertyInfo;
	}

	public virtual void RemoveProperty(PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (!propertyInfo.ReflectedType.IsAssignableFrom(ClrType))
		{
			throw Error.Argument("propertyInfo", SRResources.PropertyDoesNotBelongToType, propertyInfo.Name, ClrType.FullName);
		}
		if (ExplicitProperties.Keys.Any((PropertyInfo key) => key.Name.Equals(propertyInfo.Name)))
		{
			ExplicitProperties.Remove(ExplicitProperties.Keys.First((PropertyInfo key) => key.Name.Equals(propertyInfo.Name)));
		}
		if (!RemovedProperties.Any((PropertyInfo prop) => prop.Name.Equals(propertyInfo.Name)))
		{
			RemovedProperties.Add(propertyInfo);
		}
		if (_dynamicPropertyDictionary == propertyInfo)
		{
			_dynamicPropertyDictionary = null;
		}
	}

	public virtual NavigationPropertyConfiguration AddNavigationProperty(PropertyInfo navigationProperty, EdmMultiplicity multiplicity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return AddNavigationProperty(navigationProperty, multiplicity, containsTarget: false);
	}

	public virtual NavigationPropertyConfiguration AddContainedNavigationProperty(PropertyInfo navigationProperty, EdmMultiplicity multiplicity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return AddNavigationProperty(navigationProperty, multiplicity, containsTarget: true);
	}

	private NavigationPropertyConfiguration AddNavigationProperty(PropertyInfo navigationProperty, EdmMultiplicity multiplicity, bool containsTarget)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (navigationProperty == null)
		{
			throw Error.ArgumentNull("navigationProperty");
		}
		if (!navigationProperty.ReflectedType.IsAssignableFrom(ClrType))
		{
			throw Error.Argument("navigationProperty", SRResources.PropertyDoesNotBelongToType, navigationProperty.Name, ClrType.FullName);
		}
		ValidatePropertyNotAlreadyDefinedInBaseTypes(navigationProperty);
		ValidatePropertyNotAlreadyDefinedInDerivedTypes(navigationProperty);
		NavigationPropertyConfiguration navigationPropertyConfiguration;
		if (ExplicitProperties.ContainsKey(navigationProperty))
		{
			PropertyConfiguration propertyConfiguration = ExplicitProperties[navigationProperty];
			if (propertyConfiguration.Kind != PropertyKind.Navigation)
			{
				throw Error.Argument("navigationProperty", SRResources.MustBeNavigationProperty, navigationProperty.Name, ClrType.FullName);
			}
			navigationPropertyConfiguration = propertyConfiguration as NavigationPropertyConfiguration;
			if (navigationPropertyConfiguration.Multiplicity != multiplicity)
			{
				throw Error.Argument("navigationProperty", SRResources.MustHaveMatchingMultiplicity, navigationProperty.Name, multiplicity);
			}
		}
		else
		{
			navigationPropertyConfiguration = new NavigationPropertyConfiguration(navigationProperty, multiplicity, this);
			if (containsTarget)
			{
				navigationPropertyConfiguration = navigationPropertyConfiguration.Contained();
			}
			ExplicitProperties[navigationProperty] = navigationPropertyConfiguration;
			ModelBuilder.AddEntityType(navigationPropertyConfiguration.RelatedClrType);
		}
		return navigationPropertyConfiguration;
	}

	internal T ValidatePropertyNotAlreadyDefinedOtherTypes<T>(PropertyInfo propertyInfo, string typeErrorMessage) where T : class
	{
		T val = null;
		PropertyInfo propertyInfo2 = ExplicitProperties.Keys.FirstOrDefault((PropertyInfo key) => key.Name.Equals(propertyInfo.Name));
		if (propertyInfo2 != null)
		{
			val = ExplicitProperties[propertyInfo2] as T;
			if (val == null)
			{
				throw Error.Argument("propertyInfo", typeErrorMessage, propertyInfo.Name, ClrType.FullName);
			}
		}
		return val;
	}

	internal void ValidatePropertyNotAlreadyDefinedInBaseTypes(PropertyInfo propertyInfo)
	{
		PropertyConfiguration propertyConfiguration = this.DerivedProperties().FirstOrDefault((PropertyConfiguration p) => p.Name == propertyInfo.Name);
		if (propertyConfiguration != null)
		{
			throw Error.Argument("propertyInfo", SRResources.CannotRedefineBaseTypeProperty, propertyInfo.Name, propertyConfiguration.PropertyInfo.ReflectedType.FullName);
		}
	}

	internal void ValidatePropertyNotAlreadyDefinedInDerivedTypes(PropertyInfo propertyInfo)
	{
		foreach (StructuralTypeConfiguration item in ModelBuilder.DerivedTypes(this))
		{
			PropertyConfiguration propertyConfiguration = item.Properties.FirstOrDefault((PropertyConfiguration p) => p.Name == propertyInfo.Name);
			if (propertyConfiguration != null)
			{
				throw Error.Argument("propertyInfo", SRResources.PropertyAlreadyDefinedInDerivedType, propertyInfo.Name, FullName, item.FullName);
			}
		}
	}
}
public abstract class StructuralTypeConfiguration<TStructuralType> where TStructuralType : class
{
	private StructuralTypeConfiguration _configuration;

	public IEnumerable<PropertyConfiguration> Properties => _configuration.Properties;

	public string FullName => _configuration.FullName;

	public string Namespace
	{
		get
		{
			return _configuration.Namespace;
		}
		set
		{
			_configuration.Namespace = value;
		}
	}

	public string Name
	{
		get
		{
			return _configuration.Name;
		}
		set
		{
			_configuration.Name = value;
		}
	}

	public bool IsOpen => _configuration.IsOpen;

	internal StructuralTypeConfiguration Configuration => _configuration;

	protected StructuralTypeConfiguration(StructuralTypeConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		_configuration = configuration;
	}

	public virtual void Ignore<TProperty>(Expression<Func<TStructuralType, TProperty>> propertyExpression)
	{
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(propertyExpression);
		_configuration.RemoveProperty(selectedProperty);
	}

	public PrimitivePropertyConfiguration Property(Expression<Func<TStructuralType, string>> propertyExpression)
	{
		return GetPrimitivePropertyConfiguration(propertyExpression, optional: true);
	}

	public PrimitivePropertyConfiguration Property(Expression<Func<TStructuralType, byte[]>> propertyExpression)
	{
		return GetPrimitivePropertyConfiguration(propertyExpression, optional: true);
	}

	public PrimitivePropertyConfiguration Property(Expression<Func<TStructuralType, Stream>> propertyExpression)
	{
		return GetPrimitivePropertyConfiguration(propertyExpression, optional: true);
	}

	public PrimitivePropertyConfiguration Property<T>(Expression<Func<TStructuralType, T?>> propertyExpression) where T : struct
	{
		return GetPrimitivePropertyConfiguration(propertyExpression, optional: true);
	}

	public PrimitivePropertyConfiguration Property<T>(Expression<Func<TStructuralType, T>> propertyExpression) where T : struct
	{
		return GetPrimitivePropertyConfiguration(propertyExpression, optional: false);
	}

	public EnumPropertyConfiguration EnumProperty<T>(Expression<Func<TStructuralType, T?>> propertyExpression) where T : struct
	{
		return GetEnumPropertyConfiguration(propertyExpression, optional: true);
	}

	public EnumPropertyConfiguration EnumProperty<T>(Expression<Func<TStructuralType, T>> propertyExpression) where T : struct
	{
		return GetEnumPropertyConfiguration(propertyExpression, optional: false);
	}

	public ComplexPropertyConfiguration ComplexProperty<TComplexType>(Expression<Func<TStructuralType, TComplexType>> propertyExpression)
	{
		return GetComplexPropertyConfiguration(propertyExpression);
	}

	public CollectionPropertyConfiguration CollectionProperty<TElementType>(Expression<Func<TStructuralType, IEnumerable<TElementType>>> propertyExpression)
	{
		return GetCollectionPropertyConfiguration(propertyExpression);
	}

	public void HasDynamicProperties(Expression<Func<TStructuralType, IDictionary<string, object>>> propertyExpression)
	{
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(propertyExpression);
		_configuration.AddDynamicPropertyDictionary(selectedProperty);
	}

	public NavigationPropertyConfiguration HasMany<TTargetEntity>(Expression<Func<TStructuralType, IEnumerable<TTargetEntity>>> navigationPropertyExpression) where TTargetEntity : class
	{
		return GetOrCreateNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)3);
	}

	public NavigationPropertyConfiguration HasOptional<TTargetEntity>(Expression<Func<TStructuralType, TTargetEntity>> navigationPropertyExpression) where TTargetEntity : class
	{
		return GetOrCreateNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)1);
	}

	public NavigationPropertyConfiguration HasOptional<TTargetEntity>(Expression<Func<TStructuralType, TTargetEntity>> navigationPropertyExpression, Expression<Func<TStructuralType, TTargetEntity, bool>> referentialConstraintExpression) where TTargetEntity : class
	{
		NavigationPropertyConfiguration orCreateNavigationProperty = GetOrCreateNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)1);
		IDictionary<PropertyInfo, PropertyInfo> selectedProperty = PropertyPairSelectorVisitor.GetSelectedProperty(referentialConstraintExpression);
		foreach (KeyValuePair<PropertyInfo, PropertyInfo> item in selectedProperty)
		{
			orCreateNavigationProperty.HasConstraint(item);
		}
		return orCreateNavigationProperty;
	}

	public NavigationPropertyConfiguration HasRequired<TTargetEntity>(Expression<Func<TStructuralType, TTargetEntity>> navigationPropertyExpression) where TTargetEntity : class
	{
		return GetOrCreateNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)2);
	}

	public NavigationPropertyConfiguration HasRequired<TTargetEntity>(Expression<Func<TStructuralType, TTargetEntity>> navigationPropertyExpression, Expression<Func<TStructuralType, TTargetEntity, bool>> referentialConstraintExpression) where TTargetEntity : class
	{
		NavigationPropertyConfiguration orCreateNavigationProperty = GetOrCreateNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)2);
		IDictionary<PropertyInfo, PropertyInfo> selectedProperty = PropertyPairSelectorVisitor.GetSelectedProperty(referentialConstraintExpression);
		foreach (KeyValuePair<PropertyInfo, PropertyInfo> item in selectedProperty)
		{
			orCreateNavigationProperty.HasConstraint(item);
		}
		return orCreateNavigationProperty;
	}

	public NavigationPropertyConfiguration ContainsMany<TTargetEntity>(Expression<Func<TStructuralType, IEnumerable<TTargetEntity>>> navigationPropertyExpression) where TTargetEntity : class
	{
		return GetOrCreateContainedNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)3);
	}

	public NavigationPropertyConfiguration ContainsOptional<TTargetEntity>(Expression<Func<TStructuralType, TTargetEntity>> navigationPropertyExpression) where TTargetEntity : class
	{
		return GetOrCreateContainedNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)1);
	}

	public NavigationPropertyConfiguration ContainsRequired<TTargetEntity>(Expression<Func<TStructuralType, TTargetEntity>> navigationPropertyExpression) where TTargetEntity : class
	{
		return GetOrCreateContainedNavigationProperty(navigationPropertyExpression, (EdmMultiplicity)2);
	}

	public StructuralTypeConfiguration<TStructuralType> Count()
	{
		_configuration.QueryConfiguration.SetCount(enableCount: true);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Count(QueryOptionSetting setting)
	{
		_configuration.QueryConfiguration.SetCount(setting == QueryOptionSetting.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> OrderBy(QueryOptionSetting setting, params string[] properties)
	{
		_configuration.QueryConfiguration.SetOrderBy(properties, setting == QueryOptionSetting.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> OrderBy(params string[] properties)
	{
		_configuration.QueryConfiguration.SetOrderBy(properties, enableOrderBy: true);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> OrderBy(QueryOptionSetting setting)
	{
		_configuration.QueryConfiguration.SetOrderBy(null, setting == QueryOptionSetting.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> OrderBy()
	{
		_configuration.QueryConfiguration.SetOrderBy(null, enableOrderBy: true);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Filter(QueryOptionSetting setting, params string[] properties)
	{
		_configuration.QueryConfiguration.SetFilter(properties, setting == QueryOptionSetting.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Filter(params string[] properties)
	{
		_configuration.QueryConfiguration.SetFilter(properties, enableFilter: true);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Filter(QueryOptionSetting setting)
	{
		_configuration.QueryConfiguration.SetFilter(null, setting == QueryOptionSetting.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Filter()
	{
		_configuration.QueryConfiguration.SetFilter(null, enableFilter: true);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Select(SelectExpandType selectType, params string[] properties)
	{
		_configuration.QueryConfiguration.SetSelect(properties, selectType);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Select(params string[] properties)
	{
		_configuration.QueryConfiguration.SetSelect(properties, SelectExpandType.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Select(SelectExpandType selectType)
	{
		_configuration.QueryConfiguration.SetSelect(null, selectType);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Select()
	{
		_configuration.QueryConfiguration.SetSelect(null, SelectExpandType.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Page(int? maxTopValue, int? pageSizeValue)
	{
		_configuration.QueryConfiguration.SetMaxTop(maxTopValue);
		_configuration.QueryConfiguration.SetPageSize(pageSizeValue);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Page()
	{
		_configuration.QueryConfiguration.SetMaxTop(null);
		_configuration.QueryConfiguration.SetPageSize(null);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand(int maxDepth, SelectExpandType expandType, params string[] properties)
	{
		_configuration.QueryConfiguration.SetExpand(properties, maxDepth, expandType);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand(params string[] properties)
	{
		_configuration.QueryConfiguration.SetExpand(properties, null, SelectExpandType.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand(int maxDepth, params string[] properties)
	{
		_configuration.QueryConfiguration.SetExpand(properties, maxDepth, SelectExpandType.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand(SelectExpandType expandType, params string[] properties)
	{
		_configuration.QueryConfiguration.SetExpand(properties, null, expandType);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand(SelectExpandType expandType, int maxDepth)
	{
		_configuration.QueryConfiguration.SetExpand(null, maxDepth, expandType);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand(int maxDepth)
	{
		_configuration.QueryConfiguration.SetExpand(null, maxDepth, SelectExpandType.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand(SelectExpandType expandType)
	{
		_configuration.QueryConfiguration.SetExpand(null, null, expandType);
		_configuration.AddedExplicitly = true;
		return this;
	}

	public StructuralTypeConfiguration<TStructuralType> Expand()
	{
		_configuration.QueryConfiguration.SetExpand(null, null, SelectExpandType.Allowed);
		_configuration.AddedExplicitly = true;
		return this;
	}

	internal NavigationPropertyConfiguration GetOrCreateNavigationProperty(Expression navigationPropertyExpression, EdmMultiplicity multiplicity)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(navigationPropertyExpression);
		return _configuration.AddNavigationProperty(selectedProperty, multiplicity);
	}

	internal NavigationPropertyConfiguration GetOrCreateContainedNavigationProperty(Expression navigationPropertyExpression, EdmMultiplicity multiplicity)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(navigationPropertyExpression);
		return _configuration.AddContainedNavigationProperty(selectedProperty, multiplicity);
	}

	private PrimitivePropertyConfiguration GetPrimitivePropertyConfiguration(Expression propertyExpression, bool optional)
	{
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(propertyExpression);
		PrimitivePropertyConfiguration primitivePropertyConfiguration = _configuration.AddProperty(selectedProperty);
		if (optional)
		{
			primitivePropertyConfiguration.IsOptional();
		}
		return primitivePropertyConfiguration;
	}

	private EnumPropertyConfiguration GetEnumPropertyConfiguration(Expression propertyExpression, bool optional)
	{
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(propertyExpression);
		EnumPropertyConfiguration enumPropertyConfiguration = _configuration.AddEnumProperty(selectedProperty);
		if (optional)
		{
			enumPropertyConfiguration.IsOptional();
		}
		return enumPropertyConfiguration;
	}

	private ComplexPropertyConfiguration GetComplexPropertyConfiguration(Expression propertyExpression, bool optional = false)
	{
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(propertyExpression);
		ComplexPropertyConfiguration complexPropertyConfiguration = _configuration.AddComplexProperty(selectedProperty);
		if (optional)
		{
			complexPropertyConfiguration.IsOptional();
		}
		else
		{
			complexPropertyConfiguration.IsRequired();
		}
		return complexPropertyConfiguration;
	}

	private CollectionPropertyConfiguration GetCollectionPropertyConfiguration(Expression propertyExpression, bool optional = false)
	{
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(propertyExpression);
		CollectionPropertyConfiguration collectionPropertyConfiguration = _configuration.AddCollectionProperty(selectedProperty);
		if (optional)
		{
			collectionPropertyConfiguration.IsOptional();
		}
		else
		{
			collectionPropertyConfiguration.IsRequired();
		}
		return collectionPropertyConfiguration;
	}
}
