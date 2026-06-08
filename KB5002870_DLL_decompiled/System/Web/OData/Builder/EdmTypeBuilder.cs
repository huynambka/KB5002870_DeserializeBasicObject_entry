using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

internal class EdmTypeBuilder
{
	private readonly List<IEdmTypeConfiguration> _configurations;

	private readonly Dictionary<Type, IEdmType> _types = new Dictionary<Type, IEdmType>();

	private readonly Dictionary<PropertyInfo, IEdmProperty> _properties = new Dictionary<PropertyInfo, IEdmProperty>();

	private readonly Dictionary<IEdmProperty, QueryableRestrictions> _propertiesRestrictions = new Dictionary<IEdmProperty, QueryableRestrictions>();

	private readonly Dictionary<IEdmProperty, ModelBoundQuerySettings> _propertiesQuerySettings = new Dictionary<IEdmProperty, ModelBoundQuerySettings>();

	private readonly Dictionary<IEdmStructuredType, ModelBoundQuerySettings> _structuredTypeQuerySettings = new Dictionary<IEdmStructuredType, ModelBoundQuerySettings>();

	private readonly Dictionary<Enum, IEdmEnumMember> _members = new Dictionary<Enum, IEdmEnumMember>();

	private readonly Dictionary<IEdmStructuredType, PropertyInfo> _openTypes = new Dictionary<IEdmStructuredType, PropertyInfo>();

	internal EdmTypeBuilder(IEnumerable<IEdmTypeConfiguration> configurations)
	{
		_configurations = configurations.ToList();
	}

	private Dictionary<Type, IEdmType> GetEdmTypes()
	{
		_types.Clear();
		_properties.Clear();
		_members.Clear();
		_openTypes.Clear();
		foreach (IEdmTypeConfiguration configuration in _configurations)
		{
			CreateEdmTypeHeader(configuration);
		}
		foreach (IEdmTypeConfiguration configuration2 in _configurations)
		{
			CreateEdmTypeBody(configuration2);
		}
		foreach (StructuralTypeConfiguration item in _configurations.OfType<StructuralTypeConfiguration>())
		{
			CreateNavigationProperty(item);
		}
		return _types;
	}

	private void CreateEdmTypeHeader(IEdmTypeConfiguration config)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		IEdmType val = GetEdmType(config.ClrType);
		if (val == null)
		{
			if ((int)config.Kind == 3)
			{
				ComplexTypeConfiguration complexTypeConfiguration = (ComplexTypeConfiguration)config;
				IEdmComplexType val2 = null;
				if (complexTypeConfiguration.BaseType != null)
				{
					CreateEdmTypeHeader(complexTypeConfiguration.BaseType);
					IEdmType edmType = GetEdmType(complexTypeConfiguration.BaseType.ClrType);
					val2 = (IEdmComplexType)(object)((edmType is IEdmComplexType) ? edmType : null);
				}
				EdmComplexType val3 = new EdmComplexType(config.Namespace, config.Name, val2, complexTypeConfiguration.IsAbstract ?? false, complexTypeConfiguration.IsOpen);
				_types.Add(config.ClrType, (IEdmType)(object)val3);
				if (complexTypeConfiguration.IsOpen)
				{
					_openTypes.Add((IEdmStructuredType)(object)val3, complexTypeConfiguration.DynamicPropertyDictionary);
				}
				val = (IEdmType)(object)val3;
			}
			else if ((int)config.Kind == 2)
			{
				EntityTypeConfiguration entityTypeConfiguration = config as EntityTypeConfiguration;
				IEdmEntityType val4 = null;
				if (entityTypeConfiguration.BaseType != null)
				{
					CreateEdmTypeHeader(entityTypeConfiguration.BaseType);
					IEdmType edmType2 = GetEdmType(entityTypeConfiguration.BaseType.ClrType);
					val4 = (IEdmEntityType)(object)((edmType2 is IEdmEntityType) ? edmType2 : null);
				}
				EdmEntityType val5 = new EdmEntityType(config.Namespace, config.Name, val4, entityTypeConfiguration.IsAbstract ?? false, entityTypeConfiguration.IsOpen, entityTypeConfiguration.HasStream);
				_types.Add(config.ClrType, (IEdmType)(object)val5);
				if (entityTypeConfiguration.IsOpen)
				{
					_openTypes.Add((IEdmStructuredType)(object)val5, entityTypeConfiguration.DynamicPropertyDictionary);
				}
				val = (IEdmType)(object)val5;
			}
			else
			{
				EnumTypeConfiguration enumTypeConfiguration = config as EnumTypeConfiguration;
				_types.Add(enumTypeConfiguration.ClrType, (IEdmType)new EdmEnumType(enumTypeConfiguration.Namespace, enumTypeConfiguration.Name, GetTypeKind(enumTypeConfiguration.UnderlyingType), enumTypeConfiguration.IsFlags));
			}
		}
		IEdmStructuredType val6 = (IEdmStructuredType)(object)((val is IEdmStructuredType) ? val : null);
		StructuralTypeConfiguration structuralTypeConfiguration = config as StructuralTypeConfiguration;
		if (val6 != null && structuralTypeConfiguration != null && !_structuredTypeQuerySettings.ContainsKey(val6))
		{
			ModelBoundQuerySettings modelBoundQuerySettings = structuralTypeConfiguration.QueryConfiguration.ModelBoundQuerySettings;
			if (modelBoundQuerySettings != null)
			{
				_structuredTypeQuerySettings.Add(val6, structuralTypeConfiguration.QueryConfiguration.ModelBoundQuerySettings);
			}
		}
	}

	private void CreateEdmTypeBody(IEdmTypeConfiguration config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		IEdmType edmType = GetEdmType(config.ClrType);
		if ((int)edmType.TypeKind == 3)
		{
			CreateComplexTypeBody((EdmComplexType)edmType, (ComplexTypeConfiguration)config);
		}
		else if ((int)edmType.TypeKind == 2)
		{
			CreateEntityTypeBody((EdmEntityType)edmType, (EntityTypeConfiguration)config);
		}
		else
		{
			CreateEnumTypeBody((EdmEnumType)edmType, (EnumTypeConfiguration)config);
		}
	}

	private void CreateStructuralTypeBody(EdmStructuredType type, StructuralTypeConfiguration config)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		foreach (PropertyConfiguration property in config.Properties)
		{
			IEdmProperty val = null;
			switch (property.Kind)
			{
			case PropertyKind.Primitive:
			{
				PrimitivePropertyConfiguration primitivePropertyConfiguration = (PrimitivePropertyConfiguration)property;
				EdmPrimitiveTypeKind val3 = (EdmPrimitiveTypeKind)(((_003F?)primitivePropertyConfiguration.TargetEdmTypeKind) ?? GetTypeKind(primitivePropertyConfiguration.PropertyInfo.PropertyType));
				IEdmTypeReference primitive = (IEdmTypeReference)(object)EdmCoreModel.Instance.GetPrimitive(val3, primitivePropertyConfiguration.OptionalProperty);
				val = (IEdmProperty)(object)type.AddStructuralProperty(primitivePropertyConfiguration.Name, primitive, (string)null);
				break;
			}
			case PropertyKind.Complex:
			{
				ComplexPropertyConfiguration complexPropertyConfiguration = property as ComplexPropertyConfiguration;
				IEdmType edmType = GetEdmType(complexPropertyConfiguration.RelatedClrType);
				IEdmComplexType val2 = (IEdmComplexType)(object)((edmType is IEdmComplexType) ? edmType : null);
				val = (IEdmProperty)(object)type.AddStructuralProperty(complexPropertyConfiguration.Name, (IEdmTypeReference)new EdmComplexTypeReference(val2, complexPropertyConfiguration.OptionalProperty));
				break;
			}
			case PropertyKind.Collection:
				val = CreateStructuralTypeCollectionPropertyBody(type, (CollectionPropertyConfiguration)property);
				break;
			case PropertyKind.Enum:
				val = CreateStructuralTypeEnumPropertyBody(type, (EnumPropertyConfiguration)property);
				break;
			}
			if (val != null)
			{
				if (property.PropertyInfo != null)
				{
					_properties[property.PropertyInfo] = val;
				}
				if (property.IsRestricted)
				{
					_propertiesRestrictions[val] = new QueryableRestrictions(property);
				}
				if (property.QueryConfiguration.ModelBoundQuerySettings != null)
				{
					_propertiesQuerySettings.Add(val, property.QueryConfiguration.ModelBoundQuerySettings);
				}
			}
		}
	}

	private IEdmProperty CreateStructuralTypeCollectionPropertyBody(EdmStructuredType type, CollectionPropertyConfiguration collectionProperty)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		IEdmTypeReference val = null;
		Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(collectionProperty.ElementType);
		if (underlyingTypeOrSelf.IsEnum)
		{
			IEdmType edmType = GetEdmType(underlyingTypeOrSelf);
			if (edmType == null)
			{
				throw Error.InvalidOperation(SRResources.EnumTypeDoesNotExist, underlyingTypeOrSelf.Name);
			}
			IEdmEnumType val2 = (IEdmEnumType)edmType;
			bool flag = collectionProperty.ElementType != underlyingTypeOrSelf;
			val = (IEdmTypeReference)new EdmEnumTypeReference(val2, flag);
		}
		else
		{
			IEdmType edmType2 = GetEdmType(collectionProperty.ElementType);
			if (edmType2 != null)
			{
				IEdmComplexType val3 = (IEdmComplexType)(object)((edmType2 is IEdmComplexType) ? edmType2 : null);
				val = (IEdmTypeReference)new EdmComplexTypeReference(val3, collectionProperty.OptionalProperty);
			}
			else
			{
				val = (IEdmTypeReference)(object)EdmLibHelpers.GetEdmPrimitiveTypeReferenceOrNull(collectionProperty.ElementType);
			}
		}
		return (IEdmProperty)(object)type.AddStructuralProperty(collectionProperty.Name, (IEdmTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(val)));
	}

	private IEdmProperty CreateStructuralTypeEnumPropertyBody(EdmStructuredType type, EnumPropertyConfiguration enumProperty)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(enumProperty.RelatedClrType);
		IEdmType edmType = GetEdmType(underlyingTypeOrSelf);
		if (edmType == null)
		{
			throw Error.InvalidOperation(SRResources.EnumTypeDoesNotExist, underlyingTypeOrSelf.Name);
		}
		IEdmEnumType val = (IEdmEnumType)edmType;
		IEdmTypeReference val2 = (IEdmTypeReference)new EdmEnumTypeReference(val, enumProperty.OptionalProperty);
		return (IEdmProperty)(object)type.AddStructuralProperty(enumProperty.Name, val2, (string)null);
	}

	private void CreateComplexTypeBody(EdmComplexType type, ComplexTypeConfiguration config)
	{
		CreateStructuralTypeBody((EdmStructuredType)(object)type, config);
	}

	private void CreateEntityTypeBody(EdmEntityType type, EntityTypeConfiguration config)
	{
		CreateStructuralTypeBody((EdmStructuredType)(object)type, config);
		IEnumerable<IEdmStructuralProperty> enumerable = config.Keys.Select((PrimitivePropertyConfiguration p) => ((EdmStructuredType)type).DeclaredProperties.OfType<IEdmStructuralProperty>().First((IEdmStructuralProperty dp) => ((IEdmNamedElement)dp).Name == p.Name));
		type.AddKeys(enumerable);
		enumerable = config.EnumKeys.Select((EnumPropertyConfiguration p) => ((EdmStructuredType)type).DeclaredProperties.OfType<IEdmStructuralProperty>().First((IEdmStructuralProperty dp) => ((IEdmNamedElement)dp).Name == p.Name));
		type.AddKeys(enumerable);
	}

	private void CreateNavigationProperty(StructuralTypeConfiguration config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		EdmStructuredType val = (EdmStructuredType)GetEdmType(config.ClrType);
		foreach (NavigationPropertyConfiguration navigationProperty in config.NavigationProperties)
		{
			EdmNavigationPropertyInfo val2 = new EdmNavigationPropertyInfo();
			val2.Name = navigationProperty.Name;
			val2.TargetMultiplicity = navigationProperty.Multiplicity;
			_003F val3 = val2;
			IEdmType edmType = GetEdmType(navigationProperty.RelatedClrType);
			((EdmNavigationPropertyInfo)val3).Target = (IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null);
			val2.ContainsTarget = navigationProperty.ContainsTarget;
			val2.OnDelete = navigationProperty.OnDeleteAction;
			EdmNavigationPropertyInfo val4 = val2;
			if (navigationProperty.PrincipalProperties.Any())
			{
				val4.PrincipalProperties = GetDeclaringPropertyInfo(navigationProperty.PrincipalProperties);
			}
			if (navigationProperty.DependentProperties.Any())
			{
				val4.DependentProperties = GetDeclaringPropertyInfo(navigationProperty.DependentProperties);
			}
			IEdmProperty val5 = (IEdmProperty)(object)val.AddUnidirectionalNavigation(val4);
			if (navigationProperty.PropertyInfo != null && val5 != null)
			{
				_properties[navigationProperty.PropertyInfo] = val5;
			}
			if (val5 != null)
			{
				if (navigationProperty.IsRestricted)
				{
					_propertiesRestrictions[val5] = new QueryableRestrictions(navigationProperty);
				}
				if (navigationProperty.QueryConfiguration.ModelBoundQuerySettings != null)
				{
					_propertiesQuerySettings.Add(val5, navigationProperty.QueryConfiguration.ModelBoundQuerySettings);
				}
			}
		}
	}

	private IList<IEdmStructuralProperty> GetDeclaringPropertyInfo(IEnumerable<PropertyInfo> propertyInfos)
	{
		IList<IEdmProperty> list = new List<IEdmProperty>();
		foreach (PropertyInfo propertyInfo in propertyInfos)
		{
			if (_properties.TryGetValue(propertyInfo, out var value))
			{
				list.Add(value);
				continue;
			}
			Type baseType = propertyInfo.ReflectedType.BaseType;
			while (baseType != null)
			{
				PropertyInfo property = baseType.GetProperty(propertyInfo.Name);
				if (_properties.TryGetValue(property, out value))
				{
					list.Add(value);
					break;
				}
				baseType = baseType.BaseType;
			}
		}
		return list.OfType<IEdmStructuralProperty>().ToList();
	}

	private void CreateEnumTypeBody(EdmEnumType type, EnumTypeConfiguration config)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		foreach (EnumMemberConfiguration member in config.Members)
		{
			long num;
			try
			{
				num = Convert.ToInt64(member.MemberInfo, CultureInfo.InvariantCulture);
			}
			catch
			{
				throw Error.Argument("value", SRResources.EnumValueCannotBeLong, Enum.GetName(member.MemberInfo.GetType(), member.MemberInfo));
			}
			EdmEnumMember val = new EdmEnumMember((IEdmEnumType)(object)type, member.Name, (IEdmEnumMemberValue)new EdmEnumMemberValue(num));
			type.AddMember((IEdmEnumMember)(object)val);
			_members[member.MemberInfo] = (IEdmEnumMember)(object)val;
		}
	}

	private IEdmType GetEdmType(Type clrType)
	{
		_types.TryGetValue(clrType, out var value);
		return value;
	}

	public static EdmTypeMap GetTypesAndProperties(IEnumerable<IEdmTypeConfiguration> configurations)
	{
		if (configurations == null)
		{
			throw Error.ArgumentNull("configurations");
		}
		EdmTypeBuilder edmTypeBuilder = new EdmTypeBuilder(configurations);
		return new EdmTypeMap(edmTypeBuilder.GetEdmTypes(), edmTypeBuilder._properties, edmTypeBuilder._propertiesRestrictions, edmTypeBuilder._propertiesQuerySettings, edmTypeBuilder._structuredTypeQuerySettings, edmTypeBuilder._members, edmTypeBuilder._openTypes);
	}

	public static EdmPrimitiveTypeKind GetTypeKind(Type clrType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		IEdmPrimitiveType edmPrimitiveTypeOrNull = EdmLibHelpers.GetEdmPrimitiveTypeOrNull(clrType);
		if (edmPrimitiveTypeOrNull == null)
		{
			throw Error.Argument("clrType", SRResources.MustBePrimitiveType, clrType.FullName);
		}
		return edmPrimitiveTypeOrNull.PrimitiveKind;
	}
}
