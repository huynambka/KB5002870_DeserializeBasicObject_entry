using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Builder.Conventions;
using System.Web.OData.Builder.Conventions.Attributes;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class ODataConventionModelBuilder : ODataModelBuilder
{
	private static readonly List<IConvention> _conventions = new List<IConvention>
	{
		new AbstractTypeDiscoveryConvention(),
		new DataContractAttributeEdmTypeConvention(),
		new NotMappedAttributeConvention(),
		new DataMemberAttributeEdmPropertyConvention(),
		new RequiredAttributeEdmPropertyConvention(),
		new ConcurrencyCheckAttributeEdmPropertyConvention(),
		new TimestampAttributeEdmPropertyConvention(),
		new ColumnAttributeEdmPropertyConvention(),
		new KeyAttributeEdmPropertyConvention(),
		new EntityKeyConvention(),
		new ComplexTypeAttributeConvention(),
		new IgnoreDataMemberAttributeEdmPropertyConvention(),
		new NotFilterableAttributeEdmPropertyConvention(),
		new NonFilterableAttributeEdmPropertyConvention(),
		new NotSortableAttributeEdmPropertyConvention(),
		new UnsortableAttributeEdmPropertyConvention(),
		new NotNavigableAttributeEdmPropertyConvention(),
		new NotExpandableAttributeEdmPropertyConvention(),
		new NotCountableAttributeEdmPropertyConvention(),
		new MediaTypeAttributeConvention(),
		new AutoExpandAttributeEdmPropertyConvention(),
		new AutoExpandAttributeEdmTypeConvention(),
		new PageAttributeEdmPropertyConvention(),
		new PageAttributeEdmTypeConvention(),
		new ExpandAttributeEdmPropertyConvention(),
		new ExpandAttributeEdmTypeConvention(),
		new CountAttributeEdmPropertyConvention(),
		new CountAttributeEdmTypeConvention(),
		new OrderByAttributeEdmTypeConvention(),
		new FilterAttributeEdmTypeConvention(),
		new OrderByAttributeEdmPropertyConvention(),
		new FilterAttributeEdmPropertyConvention(),
		new SelectAttributeEdmTypeConvention(),
		new SelectAttributeEdmPropertyConvention(),
		new SelfLinksGenerationConvention(),
		new NavigationLinksGenerationConvention(),
		new AssociationSetDiscoveryConvention(),
		new ActionLinkGenerationConvention(),
		new FunctionLinkGenerationConvention()
	};

	private HashSet<StructuralTypeConfiguration> _mappedTypes;

	private HashSet<NavigationSourceConfiguration> _configuredNavigationSources;

	private HashSet<Type> _ignoredTypes;

	private IEnumerable<StructuralTypeConfiguration> _explicitlyAddedTypes;

	private bool _isModelBeingBuilt;

	private bool _isQueryCompositionMode;

	private Lazy<IDictionary<Type, List<Type>>> _allTypesWithDerivedTypeMapping;

	public bool ModelAliasingEnabled { get; set; }

	public Action<ODataConventionModelBuilder> OnModelCreating { get; set; }

	public ODataConventionModelBuilder()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		Initialize((IAssembliesResolver)new DefaultAssembliesResolver(), isQueryCompositionMode: false);
	}

	public ODataConventionModelBuilder(HttpConfiguration configuration)
		: this(configuration, isQueryCompositionMode: false)
	{
	}

	public ODataConventionModelBuilder(HttpConfiguration configuration, bool isQueryCompositionMode)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		Initialize(ServicesExtensions.GetAssembliesResolver(configuration.Services), isQueryCompositionMode);
	}

	internal void Initialize(IAssembliesResolver assembliesResolver, bool isQueryCompositionMode)
	{
		_isQueryCompositionMode = isQueryCompositionMode;
		_configuredNavigationSources = new HashSet<NavigationSourceConfiguration>();
		_mappedTypes = new HashSet<StructuralTypeConfiguration>();
		_ignoredTypes = new HashSet<Type>();
		ModelAliasingEnabled = true;
		_allTypesWithDerivedTypeMapping = new Lazy<IDictionary<Type, List<Type>>>(() => BuildDerivedTypesMapping(assembliesResolver), isThreadSafe: false);
	}

	public ODataConventionModelBuilder Ignore<T>()
	{
		_ignoredTypes.Add(typeof(T));
		return this;
	}

	public ODataConventionModelBuilder Ignore(params Type[] types)
	{
		foreach (Type item in types)
		{
			_ignoredTypes.Add(item);
		}
		return this;
	}

	public override EntityTypeConfiguration AddEntityType(Type type)
	{
		EntityTypeConfiguration entityTypeConfiguration = base.AddEntityType(type);
		if (_isModelBeingBuilt)
		{
			MapType(entityTypeConfiguration);
		}
		return entityTypeConfiguration;
	}

	public override ComplexTypeConfiguration AddComplexType(Type type)
	{
		ComplexTypeConfiguration complexTypeConfiguration = base.AddComplexType(type);
		if (_isModelBeingBuilt)
		{
			MapType(complexTypeConfiguration);
		}
		return complexTypeConfiguration;
	}

	public override EntitySetConfiguration AddEntitySet(string name, EntityTypeConfiguration entityType)
	{
		EntitySetConfiguration entitySetConfiguration = base.AddEntitySet(name, entityType);
		if (_isModelBeingBuilt)
		{
			ApplyNavigationSourceConventions(entitySetConfiguration);
		}
		return entitySetConfiguration;
	}

	public override SingletonConfiguration AddSingleton(string name, EntityTypeConfiguration entityType)
	{
		SingletonConfiguration singletonConfiguration = base.AddSingleton(name, entityType);
		if (_isModelBeingBuilt)
		{
			ApplyNavigationSourceConventions(singletonConfiguration);
		}
		return singletonConfiguration;
	}

	public override EnumTypeConfiguration AddEnumType(Type type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (!type.IsEnum)
		{
			throw Error.Argument("type", SRResources.TypeCannotBeEnum, type.FullName);
		}
		EnumTypeConfiguration enumTypeConfiguration = EnumTypes.SingleOrDefault((EnumTypeConfiguration e) => e.ClrType == type);
		if (enumTypeConfiguration == null)
		{
			enumTypeConfiguration = base.AddEnumType(type);
			foreach (object member in Enum.GetValues(type))
			{
				IEnumerable<EnumMemberConfiguration> members = enumTypeConfiguration.Members;
				Func<EnumMemberConfiguration, bool> predicate = (EnumMemberConfiguration m) => m.Name.Equals(member.ToString());
				bool addedExplicitly = members.Any(predicate);
				EnumMemberConfiguration enumMemberConfiguration = enumTypeConfiguration.AddMember((Enum)member);
				enumMemberConfiguration.AddedExplicitly = addedExplicitly;
			}
			ApplyEnumTypeConventions(enumTypeConfiguration);
		}
		return enumTypeConfiguration;
	}

	public override IEdmModel GetEdmModel()
	{
		if (_isModelBeingBuilt)
		{
			throw Error.NotSupported(SRResources.GetEdmModelCalledMoreThanOnce);
		}
		_explicitlyAddedTypes = new List<StructuralTypeConfiguration>(StructuralTypes);
		_isModelBeingBuilt = true;
		MapTypes();
		DiscoverInheritanceRelationships();
		if (!_isQueryCompositionMode)
		{
			RediscoverComplexTypes();
		}
		PruneUnreachableTypes();
		IEnumerable<NavigationSourceConfiguration> enumerable = new List<NavigationSourceConfiguration>(NavigationSources);
		foreach (NavigationSourceConfiguration item in enumerable)
		{
			ApplyNavigationSourceConventions(item);
		}
		foreach (OperationConfiguration operation in Operations)
		{
			ApplyOperationConventions(operation);
		}
		if (OnModelCreating != null)
		{
			OnModelCreating(this);
		}
		return base.GetEdmModel();
	}

	internal bool IsIgnoredType(Type type)
	{
		return _ignoredTypes.Contains(type);
	}

	internal void DiscoverInheritanceRelationships()
	{
		Dictionary<Type, EntityTypeConfiguration> dictionary = StructuralTypes.OfType<EntityTypeConfiguration>().ToDictionary((EntityTypeConfiguration e) => e.ClrType);
		foreach (EntityTypeConfiguration item in from e in StructuralTypes.OfType<EntityTypeConfiguration>()
			where !e.BaseTypeConfigured
			select e)
		{
			Type baseType = item.ClrType.BaseType;
			while (baseType != null)
			{
				if (dictionary.TryGetValue(baseType, out var value))
				{
					RemoveBaseTypeProperties(item, value);
					if (_isQueryCompositionMode)
					{
						PrimitivePropertyConfiguration[] array = item.Keys.ToArray();
						foreach (PrimitivePropertyConfiguration keyProperty in array)
						{
							item.RemoveKey(keyProperty);
						}
						EnumPropertyConfiguration[] array2 = item.EnumKeys.ToArray();
						foreach (EnumPropertyConfiguration enumKeyProperty in array2)
						{
							item.RemoveKey(enumKeyProperty);
						}
					}
					item.DerivesFrom(value);
					break;
				}
				baseType = baseType.BaseType;
			}
		}
		Dictionary<Type, ComplexTypeConfiguration> dictionary2 = StructuralTypes.OfType<ComplexTypeConfiguration>().ToDictionary((ComplexTypeConfiguration e) => e.ClrType);
		foreach (ComplexTypeConfiguration item2 in from e in StructuralTypes.OfType<ComplexTypeConfiguration>()
			where !e.BaseTypeConfigured
			select e)
		{
			Type baseType2 = item2.ClrType.BaseType;
			while (baseType2 != null)
			{
				if (dictionary2.TryGetValue(baseType2, out var value2))
				{
					RemoveBaseTypeProperties(item2, value2);
					item2.DerivesFrom(value2);
					break;
				}
				baseType2 = baseType2.BaseType;
			}
		}
	}

	internal void RemoveBaseTypeProperties(StructuralTypeConfiguration derivedStructrualType, StructuralTypeConfiguration baseStructuralType)
	{
		IEnumerable<StructuralTypeConfiguration> enumerable = new StructuralTypeConfiguration[1] { derivedStructrualType }.Concat(this.DerivedTypes(derivedStructrualType));
		foreach (PropertyConfiguration property in baseStructuralType.Properties.Concat(baseStructuralType.DerivedProperties()))
		{
			foreach (StructuralTypeConfiguration item in enumerable)
			{
				PropertyConfiguration propertyConfiguration = item.Properties.SingleOrDefault((PropertyConfiguration p) => p.PropertyInfo.Name == property.PropertyInfo.Name);
				if (propertyConfiguration != null)
				{
					item.RemoveProperty(propertyConfiguration.PropertyInfo);
				}
			}
		}
		foreach (PropertyInfo ignoredProperty in baseStructuralType.IgnoredProperties())
		{
			foreach (StructuralTypeConfiguration item2 in enumerable)
			{
				PropertyConfiguration propertyConfiguration2 = item2.Properties.SingleOrDefault((PropertyConfiguration p) => p.PropertyInfo.Name == ignoredProperty.Name);
				if (propertyConfiguration2 != null)
				{
					item2.RemoveProperty(propertyConfiguration2.PropertyInfo);
				}
			}
		}
	}

	private void RediscoverComplexTypes()
	{
		EntityTypeConfiguration[] misconfiguredEntityTypes = (from entity in StructuralTypes.Except(_explicitlyAddedTypes).OfType<EntityTypeConfiguration>()
			where !entity.Keys().Any()
			select entity).ToArray();
		ReconfigureEntityTypesAsComplexType(misconfiguredEntityTypes);
		DiscoverInheritanceRelationships();
	}

	private void ReconfigureEntityTypesAsComplexType(EntityTypeConfiguration[] misconfiguredEntityTypes)
	{
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Invalid comparison between Unknown and I4
		IList<EntityTypeConfiguration> source = (from entity in StructuralTypes.OfType<EntityTypeConfiguration>()
			where entity.Keys().Any()
			select entity).Concat(_explicitlyAddedTypes.OfType<EntityTypeConfiguration>()).Except(misconfiguredEntityTypes).ToList();
		HashSet<EntityTypeConfiguration> hashSet = new HashSet<EntityTypeConfiguration>();
		foreach (EntityTypeConfiguration entityTypeConfiguration in misconfiguredEntityTypes)
		{
			if (hashSet.Contains(entityTypeConfiguration))
			{
				continue;
			}
			IEnumerable<EntityTypeConfiguration> basedTypes = entityTypeConfiguration.BaseTypes().OfType<EntityTypeConfiguration>();
			if (source.Any((EntityTypeConfiguration e) => basedTypes.Any((EntityTypeConfiguration a) => a.ClrType == e.ClrType)))
			{
				hashSet.Add(entityTypeConfiguration);
				continue;
			}
			IList<EntityTypeConfiguration> list = this.DerivedTypes(entityTypeConfiguration).Concat(new EntityTypeConfiguration[1] { entityTypeConfiguration }).OfType<EntityTypeConfiguration>()
				.ToList();
			foreach (EntityTypeConfiguration subEnityType in list)
			{
				Func<EntityTypeConfiguration, bool> predicate = (EntityTypeConfiguration e) => e.ClrType == subEnityType.ClrType;
				if (source.Any(predicate))
				{
					throw Error.InvalidOperation(SRResources.CannotReconfigEntityTypeAsComplexType, entityTypeConfiguration.ClrType.FullName, subEnityType.ClrType.FullName);
				}
				RemoveStructuralType(subEnityType.ClrType);
			}
			AddComplexType(entityTypeConfiguration.ClrType);
			foreach (EntityTypeConfiguration subEnityType2 in list)
			{
				hashSet.Add(subEnityType2);
				IList<StructuralTypeConfiguration> list2 = StructuralTypes.ToList();
				foreach (StructuralTypeConfiguration item in list2)
				{
					NavigationPropertyConfiguration[] array = item.NavigationProperties.Where((NavigationPropertyConfiguration navigationProperty) => navigationProperty.RelatedClrType == subEnityType2.ClrType).ToArray();
					NavigationPropertyConfiguration[] array2 = array;
					foreach (NavigationPropertyConfiguration navigationPropertyConfiguration in array2)
					{
						string name = navigationPropertyConfiguration.Name;
						item.RemoveProperty(navigationPropertyConfiguration.PropertyInfo);
						PropertyConfiguration propertyConfiguration = (((int)navigationPropertyConfiguration.Multiplicity != 3) ? ((StructuralPropertyConfiguration)item.AddComplexProperty(navigationPropertyConfiguration.PropertyInfo)) : ((StructuralPropertyConfiguration)item.AddCollectionProperty(navigationPropertyConfiguration.PropertyInfo)));
						propertyConfiguration.AddedExplicitly = false;
						ReapplyPropertyConvention(propertyConfiguration, item);
						propertyConfiguration.Name = name;
					}
				}
			}
		}
	}

	private void MapTypes()
	{
		foreach (StructuralTypeConfiguration explicitlyAddedType in _explicitlyAddedTypes)
		{
			MapType(explicitlyAddedType);
		}
		ApplyForeignKeyConventions();
	}

	private void ApplyForeignKeyConventions()
	{
		ForeignKeyAttributeConvention foreignKeyAttributeConvention = new ForeignKeyAttributeConvention();
		ForeignKeyDiscoveryConvention foreignKeyDiscoveryConvention = new ForeignKeyDiscoveryConvention();
		ActionOnDeleteAttributeConvention actionOnDeleteAttributeConvention = new ActionOnDeleteAttributeConvention();
		foreach (EntityTypeConfiguration item in StructuralTypes.OfType<EntityTypeConfiguration>())
		{
			foreach (PropertyConfiguration property in item.Properties)
			{
				foreignKeyAttributeConvention.Apply(property, item, this);
				foreignKeyDiscoveryConvention.Apply(property, item, this);
				actionOnDeleteAttributeConvention.Apply(property, item, this);
			}
		}
	}

	private void MapType(StructuralTypeConfiguration edmType)
	{
		if (!_mappedTypes.Contains(edmType))
		{
			_mappedTypes.Add(edmType);
			MapStructuralType(edmType);
			ApplyTypeAndPropertyConventions(edmType);
		}
	}

	private void MapStructuralType(StructuralTypeConfiguration structuralType)
	{
		IEnumerable<PropertyInfo> properties = ConventionsHelpers.GetProperties(structuralType, _isQueryCompositionMode);
		foreach (PropertyInfo property in properties)
		{
			bool isCollection;
			IEdmTypeConfiguration mappedType;
			PropertyKind propertyType = GetPropertyType(property, out isCollection, out mappedType);
			switch (propertyType)
			{
			case PropertyKind.Primitive:
			case PropertyKind.Complex:
			case PropertyKind.Enum:
				MapStructuralProperty(structuralType, property, propertyType, isCollection);
				continue;
			case PropertyKind.Dynamic:
				structuralType.AddDynamicPropertyDictionary(property);
				continue;
			}
			if (structuralType.NavigationProperties.All((NavigationPropertyConfiguration p) => p.Name != property.Name))
			{
				NavigationPropertyConfiguration navigationPropertyConfiguration = (isCollection ? structuralType.AddNavigationProperty(property, (EdmMultiplicity)3) : structuralType.AddNavigationProperty(property, (EdmMultiplicity)1));
				ContainedAttribute customAttribute = property.GetCustomAttribute<ContainedAttribute>();
				if (customAttribute != null)
				{
					navigationPropertyConfiguration.Contained();
				}
				navigationPropertyConfiguration.AddedExplicitly = false;
			}
		}
		MapDerivedTypes(structuralType);
	}

	internal void MapDerivedTypes(StructuralTypeConfiguration structuralType)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		HashSet<Type> hashSet = new HashSet<Type>();
		Queue<StructuralTypeConfiguration> queue = new Queue<StructuralTypeConfiguration>();
		queue.Enqueue(structuralType);
		while (queue.Count != 0)
		{
			StructuralTypeConfiguration structuralTypeConfiguration = queue.Dequeue();
			hashSet.Add(structuralTypeConfiguration.ClrType);
			if (!_allTypesWithDerivedTypeMapping.Value.TryGetValue(structuralTypeConfiguration.ClrType, out var value))
			{
				continue;
			}
			foreach (Type item2 in value)
			{
				if (!hashSet.Contains(item2) && !IsIgnoredType(item2))
				{
					StructuralTypeConfiguration item = (((int)structuralTypeConfiguration.Kind != 2) ? ((StructuralTypeConfiguration)AddComplexType(item2)) : ((StructuralTypeConfiguration)AddEntityType(item2)));
					queue.Enqueue(item);
				}
			}
		}
	}

	private void MapStructuralProperty(StructuralTypeConfiguration type, PropertyInfo property, PropertyKind propertyKind, bool isCollection)
	{
		bool addedExplicitly = type.Properties.Any((PropertyConfiguration p) => p.PropertyInfo.Name == property.Name);
		PropertyConfiguration propertyConfiguration;
		if (!isCollection)
		{
			switch (propertyKind)
			{
			case PropertyKind.Primitive:
				propertyConfiguration = type.AddProperty(property);
				break;
			case PropertyKind.Enum:
				AddEnumType(TypeHelper.GetUnderlyingTypeOrSelf(property.PropertyType));
				propertyConfiguration = type.AddEnumProperty(property);
				break;
			default:
				propertyConfiguration = type.AddComplexProperty(property);
				break;
			}
		}
		else
		{
			_ = _isQueryCompositionMode;
			Type elementType;
			if (property.PropertyType.IsGenericType)
			{
				Type type2 = property.PropertyType.GetGenericArguments().First();
				Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(type2);
				if (underlyingTypeOrSelf.IsEnum)
				{
					AddEnumType(underlyingTypeOrSelf);
				}
			}
			else if (property.PropertyType.IsCollection(out elementType))
			{
				Type underlyingTypeOrSelf2 = TypeHelper.GetUnderlyingTypeOrSelf(elementType);
				if (underlyingTypeOrSelf2.IsEnum)
				{
					AddEnumType(underlyingTypeOrSelf2);
				}
			}
			propertyConfiguration = type.AddCollectionProperty(property);
		}
		propertyConfiguration.AddedExplicitly = addedExplicitly;
	}

	private PropertyKind GetPropertyType(PropertyInfo property, out bool isCollection, out IEdmTypeConfiguration mappedType)
	{
		if (typeof(IDictionary<string, object>).IsAssignableFrom(property.PropertyType))
		{
			mappedType = null;
			isCollection = false;
			return PropertyKind.Dynamic;
		}
		if (TryGetPropertyTypeKind(property.PropertyType, out mappedType, out var propertyKind))
		{
			isCollection = false;
			return propertyKind;
		}
		if (property.PropertyType.IsCollection(out var elementType))
		{
			isCollection = true;
			if (TryGetPropertyTypeKind(elementType, out mappedType, out propertyKind))
			{
				return propertyKind;
			}
			return PropertyKind.Navigation;
		}
		isCollection = false;
		return PropertyKind.Navigation;
	}

	private bool TryGetPropertyTypeKind(Type propertyType, out IEdmTypeConfiguration mappedType, out PropertyKind propertyKind)
	{
		if (EdmLibHelpers.GetEdmPrimitiveTypeOrNull(propertyType) != null)
		{
			mappedType = null;
			propertyKind = PropertyKind.Primitive;
			return true;
		}
		mappedType = GetStructuralTypeOrNull(propertyType);
		if (mappedType != null)
		{
			if (mappedType is ComplexTypeConfiguration)
			{
				propertyKind = PropertyKind.Complex;
			}
			else if (mappedType is EnumTypeConfiguration)
			{
				propertyKind = PropertyKind.Enum;
			}
			else
			{
				propertyKind = PropertyKind.Navigation;
			}
			return true;
		}
		Type baseType = propertyType.BaseType;
		while (baseType != null && baseType != typeof(object))
		{
			IEdmTypeConfiguration structuralTypeOrNull = GetStructuralTypeOrNull(baseType);
			if (structuralTypeOrNull != null && structuralTypeOrNull is ComplexTypeConfiguration)
			{
				propertyKind = PropertyKind.Complex;
				return true;
			}
			baseType = baseType.BaseType;
		}
		PropertyKind propertyKind2 = PropertyKind.Navigation;
		if (InferEdmTypeFromDerivedTypes(propertyType, ref propertyKind2))
		{
			if (propertyKind2 == PropertyKind.Complex)
			{
				ReconfigInferedEntityTypeAsComplexType(propertyType);
			}
			propertyKind = propertyKind2;
			return true;
		}
		if (TypeHelper.IsEnum(propertyType))
		{
			propertyKind = PropertyKind.Enum;
			return true;
		}
		propertyKind = PropertyKind.Navigation;
		return false;
	}

	internal void ReconfigInferedEntityTypeAsComplexType(Type propertyType)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		HashSet<Type> hashSet = new HashSet<Type>();
		Queue<Type> queue = new Queue<Type>();
		queue.Enqueue(propertyType);
		IList<EntityTypeConfiguration> list = new List<EntityTypeConfiguration>();
		while (queue.Count != 0)
		{
			Type type = queue.Dequeue();
			hashSet.Add(type);
			if (!_allTypesWithDerivedTypeMapping.Value.TryGetValue(type, out var value))
			{
				continue;
			}
			foreach (Type derivedType in value)
			{
				if (!hashSet.Contains(derivedType))
				{
					StructuralTypeConfiguration structuralTypeConfiguration = StructuralTypes.Except(_explicitlyAddedTypes).FirstOrDefault((StructuralTypeConfiguration c) => c.ClrType == derivedType);
					if (structuralTypeConfiguration != null && (int)structuralTypeConfiguration.Kind == 2)
					{
						list.Add((EntityTypeConfiguration)structuralTypeConfiguration);
					}
					queue.Enqueue(derivedType);
				}
			}
		}
		if (list.Any())
		{
			ReconfigureEntityTypesAsComplexType(list.ToArray());
		}
	}

	internal bool InferEdmTypeFromDerivedTypes(Type propertyType, ref PropertyKind propertyKind)
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		Queue<Type> queue = new Queue<Type>();
		queue.Enqueue(propertyType);
		IList<StructuralTypeConfiguration> list = new List<StructuralTypeConfiguration>();
		while (queue.Count != 0)
		{
			Type type = queue.Dequeue();
			hashSet.Add(type);
			if (!_allTypesWithDerivedTypeMapping.Value.TryGetValue(type, out var value))
			{
				continue;
			}
			foreach (Type derivedType in value)
			{
				if (!hashSet.Contains(derivedType))
				{
					StructuralTypeConfiguration structuralTypeConfiguration = _explicitlyAddedTypes.FirstOrDefault((StructuralTypeConfiguration c) => c.ClrType == derivedType);
					if (structuralTypeConfiguration != null)
					{
						list.Add(structuralTypeConfiguration);
					}
					queue.Enqueue(derivedType);
				}
			}
		}
		if (!list.Any())
		{
			return false;
		}
		IEnumerable<EntityTypeConfiguration> source = list.OfType<EntityTypeConfiguration>().ToList();
		IEnumerable<ComplexTypeConfiguration> source2 = list.OfType<ComplexTypeConfiguration>().ToList();
		if (!source.Any())
		{
			propertyKind = PropertyKind.Complex;
			return true;
		}
		if (!source2.Any())
		{
			propertyKind = PropertyKind.Navigation;
			return true;
		}
		throw Error.InvalidOperation(SRResources.CannotInferEdmType, propertyType.FullName, string.Join(",", source.Select((EntityTypeConfiguration e) => e.ClrType.FullName)), string.Join(",", source2.Select((ComplexTypeConfiguration e) => e.ClrType.FullName)));
	}

	private void PruneUnreachableTypes()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Invalid comparison between Unknown and I4
		Queue<StructuralTypeConfiguration> queue = new Queue<StructuralTypeConfiguration>(_explicitlyAddedTypes);
		HashSet<StructuralTypeConfiguration> hashSet = new HashSet<StructuralTypeConfiguration>();
		while (queue.Count != 0)
		{
			StructuralTypeConfiguration structuralTypeConfiguration = queue.Dequeue();
			foreach (PropertyConfiguration item2 in structuralTypeConfiguration.Properties.Where((PropertyConfiguration property) => property.Kind != PropertyKind.Primitive))
			{
				if (item2.Kind == PropertyKind.Collection)
				{
					CollectionPropertyConfiguration collectionPropertyConfiguration = item2 as CollectionPropertyConfiguration;
					if (EdmLibHelpers.GetEdmPrimitiveTypeOrNull(collectionPropertyConfiguration.ElementType) != null)
					{
						continue;
					}
				}
				IEdmTypeConfiguration structuralTypeOrNull = GetStructuralTypeOrNull(item2.RelatedClrType);
				if (structuralTypeOrNull is StructuralTypeConfiguration item && !hashSet.Contains(structuralTypeOrNull))
				{
					queue.Enqueue(item);
				}
			}
			if ((int)structuralTypeConfiguration.Kind == 2)
			{
				EntityTypeConfiguration entityTypeConfiguration = (EntityTypeConfiguration)structuralTypeConfiguration;
				if (entityTypeConfiguration.BaseType != null && !hashSet.Contains(entityTypeConfiguration.BaseType))
				{
					queue.Enqueue(entityTypeConfiguration.BaseType);
				}
				foreach (EntityTypeConfiguration item3 in this.DerivedTypes(entityTypeConfiguration))
				{
					if (!hashSet.Contains(item3))
					{
						queue.Enqueue(item3);
					}
				}
			}
			else if ((int)structuralTypeConfiguration.Kind == 3)
			{
				ComplexTypeConfiguration complexTypeConfiguration = (ComplexTypeConfiguration)structuralTypeConfiguration;
				if (complexTypeConfiguration.BaseType != null && !hashSet.Contains(complexTypeConfiguration.BaseType))
				{
					queue.Enqueue(complexTypeConfiguration.BaseType);
				}
				foreach (ComplexTypeConfiguration item4 in this.DerivedTypes(complexTypeConfiguration))
				{
					if (!hashSet.Contains(item4))
					{
						queue.Enqueue(item4);
					}
				}
			}
			hashSet.Add(structuralTypeConfiguration);
		}
		StructuralTypeConfiguration[] array = StructuralTypes.ToArray();
		StructuralTypeConfiguration[] array2 = array;
		foreach (StructuralTypeConfiguration structuralTypeConfiguration2 in array2)
		{
			if (!hashSet.Contains(structuralTypeConfiguration2))
			{
				RemoveStructuralType(structuralTypeConfiguration2.ClrType);
			}
		}
	}

	private void ApplyTypeAndPropertyConventions(StructuralTypeConfiguration edmTypeConfiguration)
	{
		foreach (IConvention convention in _conventions)
		{
			if (convention is IEdmTypeConvention edmTypeConvention)
			{
				edmTypeConvention.Apply(edmTypeConfiguration, this);
			}
			if (convention is IEdmPropertyConvention propertyConvention)
			{
				ApplyPropertyConvention(propertyConvention, edmTypeConfiguration);
			}
		}
	}

	private void ApplyEnumTypeConventions(EnumTypeConfiguration enumTypeConfiguration)
	{
		DataContractAttributeEnumTypeConvention dataContractAttributeEnumTypeConvention = new DataContractAttributeEnumTypeConvention();
		dataContractAttributeEnumTypeConvention.Apply(enumTypeConfiguration, this);
	}

	private void ApplyNavigationSourceConventions(NavigationSourceConfiguration navigationSourceConfiguration)
	{
		if (_configuredNavigationSources.Contains(navigationSourceConfiguration))
		{
			return;
		}
		_configuredNavigationSources.Add(navigationSourceConfiguration);
		foreach (INavigationSourceConvention item in _conventions.OfType<INavigationSourceConvention>())
		{
			item?.Apply(navigationSourceConfiguration, this);
		}
	}

	private void ApplyOperationConventions(OperationConfiguration operation)
	{
		foreach (IOperationConvention item in _conventions.OfType<IOperationConvention>())
		{
			item.Apply(operation, this);
		}
	}

	private IEdmTypeConfiguration GetStructuralTypeOrNull(Type clrType)
	{
		IEdmTypeConfiguration edmTypeConfiguration = StructuralTypes.SingleOrDefault((StructuralTypeConfiguration edmType) => edmType.ClrType == clrType);
		if (edmTypeConfiguration == null)
		{
			Type type = TypeHelper.GetUnderlyingTypeOrSelf(clrType);
			edmTypeConfiguration = EnumTypes.SingleOrDefault((EnumTypeConfiguration edmType) => edmType.ClrType == type);
		}
		return edmTypeConfiguration;
	}

	private void ApplyPropertyConvention(IEdmPropertyConvention propertyConvention, StructuralTypeConfiguration edmTypeConfiguration)
	{
		PropertyConfiguration[] array = edmTypeConfiguration.Properties.ToArray();
		foreach (PropertyConfiguration edmProperty in array)
		{
			propertyConvention.Apply(edmProperty, edmTypeConfiguration, this);
		}
	}

	private void ReapplyPropertyConvention(PropertyConfiguration property, StructuralTypeConfiguration edmTypeConfiguration)
	{
		foreach (IEdmPropertyConvention item in _conventions.OfType<IEdmPropertyConvention>())
		{
			item.Apply(property, edmTypeConfiguration, this);
		}
	}

	private static Dictionary<Type, List<Type>> BuildDerivedTypesMapping(IAssembliesResolver assemblyResolver)
	{
		IEnumerable<Type> enumerable = from t in TypeHelper.GetLoadedTypes(assemblyResolver)
			where t.IsVisible && t.IsClass && t != typeof(object)
			select t;
		Dictionary<Type, List<Type>> dictionary = enumerable.ToDictionary((Type k) => k, (Type k) => new List<Type>());
		foreach (Type item in enumerable)
		{
			if (item.BaseType != null && dictionary.TryGetValue(item.BaseType, out var value))
			{
				value.Add(item);
			}
		}
		return dictionary;
	}

	public override void ValidateModel(IEdmModel model)
	{
		if (!_isQueryCompositionMode)
		{
			base.ValidateModel(model);
		}
	}
}
