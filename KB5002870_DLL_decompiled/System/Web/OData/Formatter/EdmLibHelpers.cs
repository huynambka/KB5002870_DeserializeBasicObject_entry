using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Linq;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Builder;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using System.Web.OData.Query.Expressions;
using System.Xml.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Vocabularies;
using Microsoft.OData.Edm.Vocabularies.V1;
using Microsoft.OData.UriParser;
using Microsoft.Spatial;

namespace System.Web.OData.Formatter;

internal static class EdmLibHelpers
{
	private static readonly EdmCoreModel _coreModel = EdmCoreModel.Instance;

	private static readonly IAssembliesResolver _defaultAssemblyResolver = (IAssembliesResolver)new DefaultAssembliesResolver();

	private static ConcurrentDictionary<IEdmEntitySet, IEnumerable<IEdmStructuralProperty>> _concurrencyProperties;

	private static readonly Dictionary<Type, IEdmPrimitiveType> _builtInTypesMapping = new KeyValuePair<Type, IEdmPrimitiveType>[60]
	{
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(string), GetPrimitiveType((EdmPrimitiveTypeKind)13)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(bool), GetPrimitiveType((EdmPrimitiveTypeKind)2)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(bool?), GetPrimitiveType((EdmPrimitiveTypeKind)2)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(byte), GetPrimitiveType((EdmPrimitiveTypeKind)3)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(byte?), GetPrimitiveType((EdmPrimitiveTypeKind)3)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(decimal), GetPrimitiveType((EdmPrimitiveTypeKind)5)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(decimal?), GetPrimitiveType((EdmPrimitiveTypeKind)5)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(double), GetPrimitiveType((EdmPrimitiveTypeKind)6)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(double?), GetPrimitiveType((EdmPrimitiveTypeKind)6)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Guid), GetPrimitiveType((EdmPrimitiveTypeKind)7)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Guid?), GetPrimitiveType((EdmPrimitiveTypeKind)7)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(short), GetPrimitiveType((EdmPrimitiveTypeKind)8)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(short?), GetPrimitiveType((EdmPrimitiveTypeKind)8)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(int), GetPrimitiveType((EdmPrimitiveTypeKind)9)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(int?), GetPrimitiveType((EdmPrimitiveTypeKind)9)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(long), GetPrimitiveType((EdmPrimitiveTypeKind)10)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(long?), GetPrimitiveType((EdmPrimitiveTypeKind)10)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(sbyte), GetPrimitiveType((EdmPrimitiveTypeKind)11)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(sbyte?), GetPrimitiveType((EdmPrimitiveTypeKind)11)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(float), GetPrimitiveType((EdmPrimitiveTypeKind)12)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(float?), GetPrimitiveType((EdmPrimitiveTypeKind)12)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(byte[]), GetPrimitiveType((EdmPrimitiveTypeKind)1)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Stream), GetPrimitiveType((EdmPrimitiveTypeKind)14)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Geography), GetPrimitiveType((EdmPrimitiveTypeKind)16)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeographyPoint), GetPrimitiveType((EdmPrimitiveTypeKind)17)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeographyLineString), GetPrimitiveType((EdmPrimitiveTypeKind)18)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeographyPolygon), GetPrimitiveType((EdmPrimitiveTypeKind)19)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeographyCollection), GetPrimitiveType((EdmPrimitiveTypeKind)20)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeographyMultiLineString), GetPrimitiveType((EdmPrimitiveTypeKind)22)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeographyMultiPoint), GetPrimitiveType((EdmPrimitiveTypeKind)23)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeographyMultiPolygon), GetPrimitiveType((EdmPrimitiveTypeKind)21)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Geometry), GetPrimitiveType((EdmPrimitiveTypeKind)24)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeometryPoint), GetPrimitiveType((EdmPrimitiveTypeKind)25)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeometryLineString), GetPrimitiveType((EdmPrimitiveTypeKind)26)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeometryPolygon), GetPrimitiveType((EdmPrimitiveTypeKind)27)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeometryCollection), GetPrimitiveType((EdmPrimitiveTypeKind)28)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeometryMultiLineString), GetPrimitiveType((EdmPrimitiveTypeKind)30)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeometryMultiPoint), GetPrimitiveType((EdmPrimitiveTypeKind)31)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(GeometryMultiPolygon), GetPrimitiveType((EdmPrimitiveTypeKind)29)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(DateTimeOffset), GetPrimitiveType((EdmPrimitiveTypeKind)4)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(DateTimeOffset?), GetPrimitiveType((EdmPrimitiveTypeKind)4)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(TimeSpan), GetPrimitiveType((EdmPrimitiveTypeKind)15)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(TimeSpan?), GetPrimitiveType((EdmPrimitiveTypeKind)15)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Date), GetPrimitiveType((EdmPrimitiveTypeKind)32)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Date?), GetPrimitiveType((EdmPrimitiveTypeKind)32)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(TimeOfDay), GetPrimitiveType((EdmPrimitiveTypeKind)33)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(TimeOfDay?), GetPrimitiveType((EdmPrimitiveTypeKind)33)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(XElement), GetPrimitiveType((EdmPrimitiveTypeKind)13)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(Binary), GetPrimitiveType((EdmPrimitiveTypeKind)1)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(ushort), GetPrimitiveType((EdmPrimitiveTypeKind)9)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(ushort?), GetPrimitiveType((EdmPrimitiveTypeKind)9)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(uint), GetPrimitiveType((EdmPrimitiveTypeKind)10)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(uint?), GetPrimitiveType((EdmPrimitiveTypeKind)10)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(ulong), GetPrimitiveType((EdmPrimitiveTypeKind)10)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(ulong?), GetPrimitiveType((EdmPrimitiveTypeKind)10)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(char[]), GetPrimitiveType((EdmPrimitiveTypeKind)13)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(char), GetPrimitiveType((EdmPrimitiveTypeKind)13)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(char?), GetPrimitiveType((EdmPrimitiveTypeKind)13)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(DateTime), GetPrimitiveType((EdmPrimitiveTypeKind)4)),
		new KeyValuePair<Type, IEdmPrimitiveType>(typeof(DateTime?), GetPrimitiveType((EdmPrimitiveTypeKind)4))
	}.ToDictionary((KeyValuePair<Type, IEdmPrimitiveType> kvp) => kvp.Key, (KeyValuePair<Type, IEdmPrimitiveType> kvp) => kvp.Value);

	public static IEdmType GetEdmType(this IEdmModel edmModel, Type clrType)
	{
		if (edmModel == null)
		{
			throw Error.ArgumentNull("edmModel");
		}
		if (clrType == null)
		{
			throw Error.ArgumentNull("clrType");
		}
		return GetEdmType(edmModel, clrType, testCollections: true);
	}

	private static IEdmType GetEdmType(IEdmModel edmModel, Type clrType, bool testCollections)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		IEdmPrimitiveType edmPrimitiveTypeOrNull = GetEdmPrimitiveTypeOrNull(clrType);
		if (edmPrimitiveTypeOrNull != null)
		{
			return (IEdmType)(object)edmPrimitiveTypeOrNull;
		}
		if (testCollections)
		{
			Type type = ExtractGenericInterface(clrType, typeof(IEnumerable<>));
			if (type != null)
			{
				Type type2 = type.GetGenericArguments()[0];
				if (IsSelectExpandWrapper(type2, out var entityType))
				{
					type2 = entityType;
				}
				IEdmType edmType = GetEdmType(edmModel, type2, testCollections: false);
				if (edmType != null)
				{
					return (IEdmType)new EdmCollectionType(edmType.ToEdmTypeReference(IsNullable(type2)));
				}
			}
		}
		Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(clrType);
		if (underlyingTypeOrSelf.IsEnum)
		{
			clrType = underlyingTypeOrSelf;
		}
		IEdmType val = (from val2 in edmModel.SchemaElements.OfType<IEdmType>()
			select new
			{
				EdmType = val2,
				Annotation = ExtensionMethods.GetAnnotationValue<ClrTypeAnnotation>(edmModel, (IEdmElement)(object)val2)
			} into tuple
			where tuple.Annotation != null && tuple.Annotation.ClrType == clrType
			select tuple.EdmType).SingleOrDefault();
		val = (IEdmType)(((object)val) ?? ((object)ExtensionMethods.FindType(edmModel, clrType.EdmFullName())));
		if (clrType.BaseType != null)
		{
			val = val ?? GetEdmType(edmModel, clrType.BaseType, testCollections);
		}
		return val;
	}

	public static IEdmTypeReference GetEdmTypeReference(this IEdmModel edmModel, Type clrType)
	{
		IEdmType edmType = edmModel.GetEdmType(clrType);
		if (edmType != null)
		{
			bool isNullable = IsNullable(clrType);
			return edmType.ToEdmTypeReference(isNullable);
		}
		return null;
	}

	public static IEdmTypeReference ToEdmTypeReference(this IEdmType edmType, bool isNullable)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		EdmTypeKind typeKind = edmType.TypeKind;
		return (IEdmTypeReference)((typeKind - 1) switch
		{
			3 => (object)new EdmCollectionTypeReference((IEdmCollectionType)(object)((edmType is IEdmCollectionType) ? edmType : null)), 
			2 => (object)new EdmComplexTypeReference((IEdmComplexType)(object)((edmType is IEdmComplexType) ? edmType : null), isNullable), 
			1 => (object)new EdmEntityTypeReference((IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null), isNullable), 
			4 => (object)new EdmEntityReferenceTypeReference((IEdmEntityReferenceType)(object)((edmType is IEdmEntityReferenceType) ? edmType : null), isNullable), 
			5 => (object)new EdmEnumTypeReference((IEdmEnumType)(object)((edmType is IEdmEnumType) ? edmType : null), isNullable), 
			0 => _coreModel.GetPrimitive(((IEdmPrimitiveType)((edmType is IEdmPrimitiveType) ? edmType : null)).PrimitiveKind, isNullable), 
			_ => throw Error.NotSupported(SRResources.EdmTypeNotSupported, ToTraceStringExtensionMethods.ToTraceString(edmType)), 
		});
	}

	public static IEdmCollectionType GetCollection(this IEdmEntityType entityType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		return (IEdmCollectionType)new EdmCollectionType((IEdmTypeReference)new EdmEntityTypeReference(entityType, false));
	}

	public static Type GetClrType(IEdmTypeReference edmTypeReference, IEdmModel edmModel)
	{
		return GetClrType(edmTypeReference, edmModel, _defaultAssemblyResolver);
	}

	public static Type GetClrType(IEdmTypeReference edmTypeReference, IEdmModel edmModel, IAssembliesResolver assembliesResolver)
	{
		if (edmTypeReference == null)
		{
			throw Error.ArgumentNull("edmTypeReference");
		}
		Type type = (from kvp in _builtInTypesMapping
			where EdmElementComparer.IsEquivalentTo(edmTypeReference.Definition, (IEdmType)(object)kvp.Value) && (!edmTypeReference.IsNullable || IsNullable(kvp.Key))
			select kvp.Key).FirstOrDefault();
		if (type != null)
		{
			return type;
		}
		Type clrType = GetClrType(edmTypeReference.Definition, edmModel, assembliesResolver);
		if (clrType != null && clrType.IsEnum && edmTypeReference.IsNullable)
		{
			return clrType.ToNullable();
		}
		return clrType;
	}

	public static Type GetClrType(IEdmType edmType, IEdmModel edmModel)
	{
		return GetClrType(edmType, edmModel, _defaultAssemblyResolver);
	}

	public static Type GetClrType(IEdmType edmType, IEdmModel edmModel, IAssembliesResolver assembliesResolver)
	{
		IEdmSchemaType val = (IEdmSchemaType)(object)((edmType is IEdmSchemaType) ? edmType : null);
		ClrTypeAnnotation annotationValue = ExtensionMethods.GetAnnotationValue<ClrTypeAnnotation>(edmModel, (IEdmElement)(object)val);
		if (annotationValue != null)
		{
			return annotationValue.ClrType;
		}
		string text = ExtensionMethods.FullName((IEdmSchemaElement)(object)val);
		IEnumerable<Type> matchingTypes = GetMatchingTypes(text, assembliesResolver);
		if (matchingTypes.Count() > 1)
		{
			throw Error.Argument("edmTypeReference", SRResources.MultipleMatchingClrTypesForEdmType, text, string.Join(",", matchingTypes.Select((Type type) => type.AssemblyQualifiedName)));
		}
		ExtensionMethods.SetAnnotationValue<ClrTypeAnnotation>(edmModel, (IEdmElement)(object)val, new ClrTypeAnnotation(matchingTypes.SingleOrDefault()));
		return matchingTypes.SingleOrDefault();
	}

	public static bool IsNotFilterable(IEdmProperty edmProperty, IEdmProperty pathEdmProperty, IEdmStructuredType pathEdmStructuredType, IEdmModel edmModel, bool enableFilter)
	{
		QueryableRestrictionsAnnotation propertyRestrictions = GetPropertyRestrictions(edmProperty, edmModel);
		if (propertyRestrictions != null && propertyRestrictions.Restrictions.NotFilterable)
		{
			return true;
		}
		if (pathEdmStructuredType == null)
		{
			pathEdmStructuredType = edmProperty.DeclaringType;
		}
		ModelBoundQuerySettings modelBoundQuerySettings = GetModelBoundQuerySettings(pathEdmProperty, pathEdmStructuredType, edmModel);
		if (!enableFilter)
		{
			return !modelBoundQuerySettings.Filterable(((IEdmNamedElement)edmProperty).Name);
		}
		if (modelBoundQuerySettings.FilterConfigurations.TryGetValue(((IEdmNamedElement)edmProperty).Name, out var value))
		{
			return !value;
		}
		return modelBoundQuerySettings.DefaultEnableFilter == false;
	}

	public static bool IsNotSortable(IEdmProperty edmProperty, IEdmProperty pathEdmProperty, IEdmStructuredType pathEdmStructuredType, IEdmModel edmModel, bool enableOrderBy)
	{
		QueryableRestrictionsAnnotation propertyRestrictions = GetPropertyRestrictions(edmProperty, edmModel);
		if (propertyRestrictions != null && propertyRestrictions.Restrictions.NotSortable)
		{
			return true;
		}
		if (pathEdmStructuredType == null)
		{
			pathEdmStructuredType = edmProperty.DeclaringType;
		}
		ModelBoundQuerySettings modelBoundQuerySettings = GetModelBoundQuerySettings(pathEdmProperty, pathEdmStructuredType, edmModel);
		if (!enableOrderBy)
		{
			return !modelBoundQuerySettings.Sortable(((IEdmNamedElement)edmProperty).Name);
		}
		if (modelBoundQuerySettings.OrderByConfigurations.TryGetValue(((IEdmNamedElement)edmProperty).Name, out var value))
		{
			return !value;
		}
		return modelBoundQuerySettings.DefaultEnableOrderBy == false;
	}

	public static bool IsNotSelectable(IEdmProperty edmProperty, IEdmProperty pathEdmProperty, IEdmStructuredType pathEdmStructuredType, IEdmModel edmModel, bool enableSelect)
	{
		if (pathEdmStructuredType == null)
		{
			pathEdmStructuredType = edmProperty.DeclaringType;
		}
		ModelBoundQuerySettings modelBoundQuerySettings = GetModelBoundQuerySettings(pathEdmProperty, pathEdmStructuredType, edmModel);
		if (!enableSelect)
		{
			return !modelBoundQuerySettings.Selectable(((IEdmNamedElement)edmProperty).Name);
		}
		if (modelBoundQuerySettings.SelectConfigurations.TryGetValue(((IEdmNamedElement)edmProperty).Name, out var value))
		{
			return value == SelectExpandType.Disabled;
		}
		return modelBoundQuerySettings.DefaultSelectType == SelectExpandType.Disabled;
	}

	public static bool IsNotNavigable(IEdmProperty edmProperty, IEdmModel edmModel)
	{
		return GetPropertyRestrictions(edmProperty, edmModel)?.Restrictions.NotNavigable ?? false;
	}

	public static bool IsNotExpandable(IEdmProperty edmProperty, IEdmModel edmModel)
	{
		return GetPropertyRestrictions(edmProperty, edmModel)?.Restrictions.NotExpandable ?? false;
	}

	public static bool IsAutoSelect(IEdmProperty property, IEdmProperty pathProperty, IEdmStructuredType pathStructuredType, IEdmModel edmModel, ModelBoundQuerySettings querySettings = null)
	{
		if (querySettings == null)
		{
			querySettings = GetModelBoundQuerySettings(pathProperty, pathStructuredType, edmModel);
		}
		if (querySettings != null && querySettings.IsAutomaticSelect(((IEdmNamedElement)property).Name))
		{
			return true;
		}
		return false;
	}

	public static bool IsAutoExpand(IEdmProperty navigationProperty, IEdmProperty pathProperty, IEdmStructuredType pathStructuredType, IEdmModel edmModel, bool isSelectPresent = false, ModelBoundQuerySettings querySettings = null)
	{
		QueryableRestrictionsAnnotation propertyRestrictions = GetPropertyRestrictions(navigationProperty, edmModel);
		if (propertyRestrictions != null && propertyRestrictions.Restrictions.AutoExpand)
		{
			if (propertyRestrictions.Restrictions.DisableAutoExpandWhenSelectIsPresent)
			{
				return !isSelectPresent;
			}
			return true;
		}
		if (querySettings == null)
		{
			querySettings = GetModelBoundQuerySettings(pathProperty, pathStructuredType, edmModel);
		}
		if (querySettings != null && querySettings.IsAutomaticExpand(((IEdmNamedElement)navigationProperty).Name))
		{
			return true;
		}
		return false;
	}

	public static IEnumerable<IEdmNavigationProperty> GetAutoExpandNavigationProperties(IEdmProperty pathProperty, IEdmStructuredType pathStructuredType, IEdmModel edmModel, bool isSelectPresent = false, ModelBoundQuerySettings querySettings = null)
	{
		List<IEdmNavigationProperty> list = new List<IEdmNavigationProperty>();
		IEdmEntityType val = (IEdmEntityType)(object)((pathStructuredType is IEdmEntityType) ? pathStructuredType : null);
		if (val != null)
		{
			List<IEdmEntityType> list2 = new List<IEdmEntityType>();
			list2.Add(val);
			list2.AddRange(GetAllDerivedEntityTypes(val, edmModel));
			foreach (IEdmEntityType entityType in list2)
			{
				IEnumerable<IEdmNavigationProperty> enumerable = ((entityType == val) ? ExtensionMethods.NavigationProperties((IEdmStructuredType)(object)entityType) : ExtensionMethods.DeclaredNavigationProperties((IEdmStructuredType)(object)entityType));
				if (enumerable != null)
				{
					list.AddRange(enumerable.Where((IEdmNavigationProperty navigationProperty) => IsAutoExpand((IEdmProperty)(object)navigationProperty, pathProperty, (IEdmStructuredType)(object)entityType, edmModel, isSelectPresent, querySettings)));
				}
			}
		}
		return list;
	}

	public static IEnumerable<IEdmStructuralProperty> GetAutoSelectProperties(IEdmProperty pathProperty, IEdmStructuredType pathStructuredType, IEdmModel edmModel, ModelBoundQuerySettings querySettings = null)
	{
		List<IEdmStructuralProperty> list = new List<IEdmStructuralProperty>();
		IEdmStructuredType obj = pathStructuredType;
		IEdmEntityType val = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
		if (val != null)
		{
			List<IEdmEntityType> list2 = new List<IEdmEntityType>();
			list2.Add(val);
			list2.AddRange(GetAllDerivedEntityTypes(val, edmModel));
			foreach (IEdmEntityType entityType in list2)
			{
				IEnumerable<IEdmStructuralProperty> enumerable = ((entityType == val) ? ExtensionMethods.StructuralProperties((IEdmStructuredType)(object)entityType) : ExtensionMethods.DeclaredStructuralProperties((IEdmStructuredType)(object)entityType));
				if (enumerable != null)
				{
					list.AddRange(enumerable.Where((IEdmStructuralProperty property) => IsAutoSelect((IEdmProperty)(object)property, pathProperty, (IEdmStructuredType)(object)entityType, edmModel, querySettings)));
				}
			}
		}
		else if (pathStructuredType != null)
		{
			IEnumerable<IEdmStructuralProperty> enumerable2 = ExtensionMethods.StructuralProperties(pathStructuredType);
			if (enumerable2 != null)
			{
				list.AddRange(enumerable2.Where((IEdmStructuralProperty property) => IsAutoSelect((IEdmProperty)(object)property, pathProperty, pathStructuredType, edmModel, querySettings)));
			}
		}
		return list;
	}

	public static bool IsTopLimitExceeded(IEdmProperty property, IEdmStructuredType structuredType, IEdmModel edmModel, int top, DefaultQuerySettings defaultQuerySettings, out int maxTop)
	{
		maxTop = 0;
		ModelBoundQuerySettings modelBoundQuerySettings = GetModelBoundQuerySettings(property, structuredType, edmModel, defaultQuerySettings);
		if (modelBoundQuerySettings != null && top > modelBoundQuerySettings.MaxTop)
		{
			maxTop = modelBoundQuerySettings.MaxTop.Value;
			return true;
		}
		return false;
	}

	public static bool IsNotCountable(IEdmProperty property, IEdmStructuredType structuredType, IEdmModel edmModel, bool enableCount)
	{
		if (property != null)
		{
			QueryableRestrictionsAnnotation propertyRestrictions = GetPropertyRestrictions(property, edmModel);
			if (propertyRestrictions != null && propertyRestrictions.Restrictions.NotCountable)
			{
				return true;
			}
		}
		ModelBoundQuerySettings modelBoundQuerySettings = GetModelBoundQuerySettings(property, structuredType, edmModel);
		if (modelBoundQuerySettings != null && ((!modelBoundQuerySettings.Countable.HasValue && !enableCount) || modelBoundQuerySettings.Countable == false))
		{
			return true;
		}
		return false;
	}

	public static bool IsExpandable(string propertyName, IEdmProperty property, IEdmStructuredType structuredType, IEdmModel edmModel, out ExpandConfiguration expandConfiguration)
	{
		expandConfiguration = null;
		ModelBoundQuerySettings modelBoundQuerySettings = GetModelBoundQuerySettings(property, structuredType, edmModel);
		if (modelBoundQuerySettings != null)
		{
			bool flag = modelBoundQuerySettings.Expandable(propertyName);
			if (!modelBoundQuerySettings.ExpandConfigurations.TryGetValue(propertyName, out expandConfiguration) && flag)
			{
				expandConfiguration = new ExpandConfiguration
				{
					ExpandType = modelBoundQuerySettings.DefaultExpandType.Value,
					MaxDepth = modelBoundQuerySettings.DefaultMaxDepth
				};
			}
			return flag;
		}
		return false;
	}

	public static ModelBoundQuerySettings GetModelBoundQuerySettings(IEdmProperty property, IEdmStructuredType structuredType, IEdmModel edmModel, DefaultQuerySettings defaultQuerySettings = null)
	{
		ModelBoundQuerySettings modelBoundQuerySettings = GetModelBoundQuerySettings<IEdmStructuredType>(structuredType, edmModel, defaultQuerySettings);
		if (property == null)
		{
			return modelBoundQuerySettings;
		}
		ModelBoundQuerySettings modelBoundQuerySettings2 = GetModelBoundQuerySettings<IEdmProperty>(property, edmModel, defaultQuerySettings);
		return GetMergedPropertyQuerySettings(modelBoundQuerySettings2, modelBoundQuerySettings);
	}

	public static IEnumerable<IEdmEntityType> GetAllDerivedEntityTypes(IEdmEntityType entityType, IEdmModel edmModel)
	{
		List<IEdmEntityType> list = new List<IEdmEntityType>();
		if (entityType != null)
		{
			List<IEdmStructuredType> list2 = new List<IEdmStructuredType>();
			list2.Add((IEdmStructuredType)(object)entityType);
			while (list2.Count > 0)
			{
				IEdmStructuredType val = list2[0];
				list.Add((IEdmEntityType)(object)((val is IEdmEntityType) ? val : null));
				IEnumerable<IEdmStructuredType> enumerable = edmModel.FindDirectlyDerivedTypes(val);
				if (enumerable != null)
				{
					list2.AddRange(enumerable);
				}
				list2.RemoveAt(0);
			}
		}
		list.RemoveAt(0);
		return list;
	}

	public static IEdmType GetElementType(IEdmTypeReference edmTypeReference)
	{
		if (EdmTypeSemantics.IsCollection(edmTypeReference))
		{
			return ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmTypeReference)).Definition;
		}
		return edmTypeReference.Definition;
	}

	public static void GetPropertyAndStructuredTypeFromPath(IEnumerable<ODataPathSegment> segments, out IEdmProperty property, out IEdmStructuredType structuredType, out string name)
	{
		property = null;
		structuredType = null;
		name = string.Empty;
		string text = string.Empty;
		if (segments == null)
		{
			return;
		}
		IEnumerable<ODataPathSegment> enumerable = segments.Reverse();
		foreach (ODataPathSegment item in enumerable)
		{
			NavigationPropertySegment val = (NavigationPropertySegment)(object)((item is NavigationPropertySegment) ? item : null);
			if (val != null)
			{
				property = (IEdmProperty)(object)val.NavigationProperty;
				if (structuredType == null)
				{
					structuredType = (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(val.NavigationProperty);
				}
				name = ((IEdmNamedElement)val.NavigationProperty).Name + text;
				break;
			}
			PropertySegment val2 = (PropertySegment)(object)((item is PropertySegment) ? item : null);
			if (val2 != null)
			{
				property = (IEdmProperty)(object)val2.Property;
				if (structuredType == null)
				{
					IEdmType elementType = GetElementType(property.Type);
					structuredType = (IEdmStructuredType)(object)((elementType is IEdmStructuredType) ? elementType : null);
				}
				name = ((IEdmNamedElement)property).Name + text;
				break;
			}
			EntitySetSegment val3 = (EntitySetSegment)(object)((item is EntitySetSegment) ? item : null);
			if (val3 != null)
			{
				if (structuredType == null)
				{
					structuredType = (IEdmStructuredType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)val3.EntitySet);
				}
				name = ((IEdmNamedElement)val3.EntitySet).Name + text;
				break;
			}
			TypeSegment val4 = (TypeSegment)(object)((item is TypeSegment) ? item : null);
			if (val4 != null)
			{
				IEdmType elementType2 = GetElementType(((ODataPathSegment)val4).EdmType.ToEdmTypeReference(isNullable: false));
				structuredType = (IEdmStructuredType)(object)((elementType2 is IEdmStructuredType) ? elementType2 : null);
				text = "/" + structuredType;
			}
		}
	}

	public static string GetClrPropertyName(IEdmProperty edmProperty, IEdmModel edmModel)
	{
		if (edmProperty == null)
		{
			throw Error.ArgumentNull("edmProperty");
		}
		if (edmModel == null)
		{
			throw Error.ArgumentNull("edmModel");
		}
		string name = ((IEdmNamedElement)edmProperty).Name;
		ClrPropertyInfoAnnotation annotationValue = ExtensionMethods.GetAnnotationValue<ClrPropertyInfoAnnotation>(edmModel, (IEdmElement)(object)edmProperty);
		if (annotationValue != null)
		{
			PropertyInfo clrPropertyInfo = annotationValue.ClrPropertyInfo;
			if (clrPropertyInfo != null)
			{
				name = clrPropertyInfo.Name;
			}
		}
		return name;
	}

	public static PropertyInfo GetDynamicPropertyDictionary(IEdmStructuredType edmType, IEdmModel edmModel)
	{
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		if (edmModel == null)
		{
			throw Error.ArgumentNull("edmModel");
		}
		return ExtensionMethods.GetAnnotationValue<DynamicPropertyDictionaryAnnotation>(edmModel, (IEdmElement)(object)edmType)?.PropertyInfo;
	}

	public static IEdmPrimitiveType GetEdmPrimitiveTypeOrNull(Type clrType)
	{
		if (!_builtInTypesMapping.TryGetValue(clrType, out var value))
		{
			return null;
		}
		return value;
	}

	public static IEdmPrimitiveTypeReference GetEdmPrimitiveTypeReferenceOrNull(Type clrType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		IEdmPrimitiveType edmPrimitiveTypeOrNull = GetEdmPrimitiveTypeOrNull(clrType);
		if (edmPrimitiveTypeOrNull == null)
		{
			return null;
		}
		return _coreModel.GetPrimitive(edmPrimitiveTypeOrNull.PrimitiveKind, IsNullable(clrType));
	}

	public static Type IsNonstandardEdmPrimitive(Type type, out bool isNonstandardEdmPrimitive)
	{
		IEdmPrimitiveTypeReference edmPrimitiveTypeReferenceOrNull = GetEdmPrimitiveTypeReferenceOrNull(type);
		if (edmPrimitiveTypeReferenceOrNull == null)
		{
			isNonstandardEdmPrimitive = false;
			return type;
		}
		Type clrType = GetClrType((IEdmTypeReference)(object)edmPrimitiveTypeReferenceOrNull, (IEdmModel)(object)EdmCoreModel.Instance);
		isNonstandardEdmPrimitive = type != clrType;
		return clrType;
	}

	public static string EdmName(this Type clrType)
	{
		return MangleClrTypeName(clrType);
	}

	public static string EdmFullName(this Type clrType)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
		{
			clrType.Namespace,
			clrType.EdmName()
		});
	}

	public static IEnumerable<IEdmStructuralProperty> GetConcurrencyProperties(this IEdmModel model, IEdmEntitySet entitySet)
	{
		if (_concurrencyProperties != null && _concurrencyProperties.TryGetValue(entitySet, out var value))
		{
			return value;
		}
		IList<IEdmStructuralProperty> list = new List<IEdmStructuralProperty>();
		IEdmEntityType val = ExtensionMethods.EntityType((IEdmNavigationSource)(object)entitySet);
		IEnumerable<IEdmVocabularyAnnotation> source = ExtensionMethods.FindVocabularyAnnotations<IEdmVocabularyAnnotation>(model, (IEdmVocabularyAnnotatable)(object)entitySet, CoreVocabularyModel.ConcurrencyTerm);
		IEdmVocabularyAnnotation val2 = source.FirstOrDefault();
		if (val2 != null)
		{
			IEdmExpression value2 = val2.Value;
			IEdmCollectionExpression val3 = (IEdmCollectionExpression)(object)((value2 is IEdmCollectionExpression) ? value2 : null);
			if (val3 != null)
			{
				foreach (IEdmExpression element in val3.Elements)
				{
					IEdmPathExpression val4 = (IEdmPathExpression)(object)((element is IEdmPathExpression) ? element : null);
					if (val4 != null)
					{
						string text = val4.PathSegments.First();
						IEdmProperty val5 = ((IEdmStructuredType)val).FindProperty(text);
						IEdmStructuralProperty val6 = (IEdmStructuralProperty)(object)((val5 is IEdmStructuralProperty) ? val5 : null);
						if (val6 != null)
						{
							list.Add(val6);
						}
					}
				}
			}
		}
		if (_concurrencyProperties == null)
		{
			_concurrencyProperties = new ConcurrentDictionary<IEdmEntitySet, IEnumerable<IEdmStructuralProperty>>();
		}
		_concurrencyProperties[entitySet] = list;
		return list;
	}

	public static bool IsDynamicTypeWrapper(Type type)
	{
		if (type != null)
		{
			return typeof(DynamicTypeWrapper).IsAssignableFrom(type);
		}
		return false;
	}

	public static bool IsNullable(Type type)
	{
		if (type.IsValueType)
		{
			return Nullable.GetUnderlyingType(type) != null;
		}
		return true;
	}

	private static ModelBoundQuerySettings GetMergedPropertyQuerySettings(ModelBoundQuerySettings propertyQuerySettings, ModelBoundQuerySettings propertyTypeQuerySettings)
	{
		ModelBoundQuerySettings modelBoundQuerySettings = new ModelBoundQuerySettings(propertyQuerySettings);
		if (propertyTypeQuerySettings != null)
		{
			if (!modelBoundQuerySettings.PageSize.HasValue)
			{
				modelBoundQuerySettings.PageSize = propertyTypeQuerySettings.PageSize;
			}
			int? maxTop = modelBoundQuerySettings.MaxTop;
			if (maxTop.GetValueOrDefault() == 0 && maxTop.HasValue)
			{
				int? maxTop2 = propertyTypeQuerySettings.MaxTop;
				if (maxTop2.GetValueOrDefault() != 0 || !maxTop2.HasValue)
				{
					modelBoundQuerySettings.MaxTop = propertyTypeQuerySettings.MaxTop;
				}
			}
			if (!modelBoundQuerySettings.Countable.HasValue)
			{
				modelBoundQuerySettings.Countable = propertyTypeQuerySettings.Countable;
			}
			if (modelBoundQuerySettings.OrderByConfigurations.Count == 0 && !modelBoundQuerySettings.DefaultEnableOrderBy.HasValue)
			{
				modelBoundQuerySettings.CopyOrderByConfigurations(propertyTypeQuerySettings.OrderByConfigurations);
				modelBoundQuerySettings.DefaultEnableOrderBy = propertyTypeQuerySettings.DefaultEnableOrderBy;
			}
			if (modelBoundQuerySettings.FilterConfigurations.Count == 0 && !modelBoundQuerySettings.DefaultEnableFilter.HasValue)
			{
				modelBoundQuerySettings.CopyFilterConfigurations(propertyTypeQuerySettings.FilterConfigurations);
				modelBoundQuerySettings.DefaultEnableFilter = propertyTypeQuerySettings.DefaultEnableFilter;
			}
			if (modelBoundQuerySettings.SelectConfigurations.Count == 0 && !modelBoundQuerySettings.DefaultSelectType.HasValue)
			{
				modelBoundQuerySettings.CopySelectConfigurations(propertyTypeQuerySettings.SelectConfigurations);
				modelBoundQuerySettings.DefaultSelectType = propertyTypeQuerySettings.DefaultSelectType;
			}
			if (modelBoundQuerySettings.ExpandConfigurations.Count == 0 && !modelBoundQuerySettings.DefaultExpandType.HasValue)
			{
				modelBoundQuerySettings.CopyExpandConfigurations(propertyTypeQuerySettings.ExpandConfigurations);
				modelBoundQuerySettings.DefaultExpandType = propertyTypeQuerySettings.DefaultExpandType;
				modelBoundQuerySettings.DefaultMaxDepth = propertyTypeQuerySettings.DefaultMaxDepth;
			}
		}
		return modelBoundQuerySettings;
	}

	private static ModelBoundQuerySettings GetModelBoundQuerySettings<T>(T key, IEdmModel edmModel, DefaultQuerySettings defaultQuerySettings = null) where T : IEdmElement
	{
		if (key == null)
		{
			return null;
		}
		ModelBoundQuerySettings modelBoundQuerySettings = ExtensionMethods.GetAnnotationValue<ModelBoundQuerySettings>(edmModel, (IEdmElement)(object)key);
		if (modelBoundQuerySettings == null)
		{
			modelBoundQuerySettings = new ModelBoundQuerySettings();
			if (defaultQuerySettings != null && (!defaultQuerySettings.MaxTop.HasValue || defaultQuerySettings.MaxTop > 0))
			{
				modelBoundQuerySettings.MaxTop = defaultQuerySettings.MaxTop;
			}
		}
		return modelBoundQuerySettings;
	}

	private static QueryableRestrictionsAnnotation GetPropertyRestrictions(IEdmProperty edmProperty, IEdmModel edmModel)
	{
		return ExtensionMethods.GetAnnotationValue<QueryableRestrictionsAnnotation>(edmModel, (IEdmElement)(object)edmProperty);
	}

	private static IEdmPrimitiveType GetPrimitiveType(EdmPrimitiveTypeKind primitiveKind)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return _coreModel.GetPrimitiveType(primitiveKind);
	}

	private static bool IsSelectExpandWrapper(Type type, out Type entityType)
	{
		if (type == null)
		{
			entityType = null;
			return false;
		}
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(SelectExpandWrapper<>))
		{
			entityType = type.GetGenericArguments()[0];
			return true;
		}
		return IsSelectExpandWrapper(type.BaseType, out entityType);
	}

	private static Type ExtractGenericInterface(Type queryType, Type interfaceType)
	{
		Func<Type, bool> func = (Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == interfaceType;
		if (!func(queryType))
		{
			return queryType.GetInterfaces().FirstOrDefault(func);
		}
		return queryType;
	}

	private static IEnumerable<Type> GetMatchingTypes(string edmFullName, IAssembliesResolver assembliesResolver)
	{
		return from t in TypeHelper.GetLoadedTypes(assembliesResolver)
			where t.IsPublic && t.EdmFullName() == edmFullName
			select t;
	}

	private static string MangleClrTypeName(Type type)
	{
		if (!type.IsGenericType)
		{
			return type.Name;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}Of{1}", new object[2]
		{
			type.Name.Replace('`', '_'),
			string.Join("_", from t in type.GetGenericArguments()
				select MangleClrTypeName(t))
		});
	}
}
