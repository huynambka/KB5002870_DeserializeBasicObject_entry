using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

internal static class DeserializationHelpers
{
	internal static void ApplyProperty(ODataProperty property, IEdmStructuredTypeReference resourceType, object resource, ODataDeserializerProvider deserializerProvider, ODataDeserializerContext readContext)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		IEdmProperty val = ExtensionMethods.FindProperty(resourceType, property.Name);
		bool flag = false;
		string propertyName = property.Name;
		if (val != null)
		{
			propertyName = EdmLibHelpers.GetClrPropertyName(val, readContext.Model);
		}
		else
		{
			IEdmStructuredType val2 = ExtensionMethods.StructuredDefinition(resourceType);
			flag = val2 != null && val2.IsOpen;
		}
		if (!flag && val == null)
		{
			throw new ODataException("Does not support untyped value in non-open type.");
		}
		IEdmTypeReference propertyType = ((val != null) ? val.Type : null);
		EdmTypeKind typeKind;
		object propertyValue = ConvertValue(property.Value, ref propertyType, deserializerProvider, readContext, out typeKind);
		if (flag)
		{
			SetDynamicProperty(resource, resourceType, typeKind, propertyName, propertyValue, propertyType, readContext.Model);
		}
		else
		{
			SetDeclaredProperty(resource, typeKind, propertyName, propertyValue, val, readContext);
		}
	}

	internal static void SetDynamicProperty(object resource, IEdmStructuredTypeReference resourceType, EdmTypeKind propertyKind, string propertyName, object propertyValue, IEdmTypeReference propertyType, IEdmModel model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)propertyKind == 4 && propertyValue.GetType() != typeof(EdmComplexObjectCollection) && propertyValue.GetType() != typeof(EdmEnumObjectCollection))
		{
			SetDynamicCollectionProperty(resource, propertyName, propertyValue, EdmTypeSemantics.AsCollection(propertyType), ExtensionMethods.StructuredDefinition(resourceType), model);
		}
		else
		{
			SetDynamicProperty(resource, propertyName, propertyValue, ExtensionMethods.StructuredDefinition(resourceType), model);
		}
	}

	internal static void SetDeclaredProperty(object resource, EdmTypeKind propertyKind, string propertyName, object propertyValue, IEdmProperty edmProperty, ODataDeserializerContext readContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if ((int)propertyKind == 4)
		{
			SetCollectionProperty(resource, edmProperty, propertyValue, propertyName);
			return;
		}
		if (!readContext.IsUntyped && (int)propertyKind == 1)
		{
			propertyValue = EdmPrimitiveHelpers.ConvertPrimitiveValue(propertyValue, GetPropertyType(resource, propertyName));
		}
		SetProperty(resource, propertyName, propertyValue);
	}

	internal static void SetCollectionProperty(object resource, IEdmProperty edmProperty, object value, string propertyName)
	{
		SetCollectionProperty(resource, propertyName, EdmTypeSemantics.AsCollection(edmProperty.Type), value, clearCollection: false);
	}

	internal static void SetCollectionProperty(object resource, string propertyName, IEdmCollectionTypeReference edmPropertyType, object value, bool clearCollection)
	{
		if (value == null)
		{
			return;
		}
		IEnumerable items = value as IEnumerable;
		Type type = resource.GetType();
		Type propertyType = GetPropertyType(resource, propertyName);
		if (!propertyType.IsCollection(out var elementType))
		{
			string message = Error.Format(SRResources.PropertyIsNotCollection, propertyType.FullName, propertyName, type.FullName);
			throw new SerializationException(message);
		}
		if (CanSetProperty(resource, propertyName) && CollectionDeserializationHelpers.TryCreateInstance(propertyType, edmPropertyType, elementType, out var instance))
		{
			items.AddToCollection(instance, elementType, type, propertyName, propertyType);
			if (propertyType.IsArray)
			{
				instance = CollectionDeserializationHelpers.ToArray(instance, elementType);
			}
			SetProperty(resource, propertyName, instance);
			return;
		}
		if (!(GetProperty(resource, propertyName) is IEnumerable collection))
		{
			string message2 = Error.Format(SRResources.CannotAddToNullCollection, propertyName, type.FullName);
			throw new SerializationException(message2);
		}
		if (clearCollection)
		{
			collection.Clear(propertyName, type);
		}
		items.AddToCollection(collection, elementType, type, propertyName, propertyType);
	}

	internal static void SetDynamicCollectionProperty(object resource, string propertyName, object value, IEdmCollectionTypeReference edmPropertyType, IEdmStructuredType structuredType, IEdmModel model)
	{
		IEnumerable items = value as IEnumerable;
		Type type = resource.GetType();
		Type clrType = EdmLibHelpers.GetClrType(ExtensionMethods.ElementType(edmPropertyType), model);
		Type type2 = typeof(ICollection<>).MakeGenericType(clrType);
		if (CollectionDeserializationHelpers.TryCreateInstance(type2, edmPropertyType, clrType, out var instance))
		{
			items.AddToCollection(instance, clrType, type, propertyName, type2);
			SetDynamicProperty(resource, propertyName, instance, structuredType, model);
		}
	}

	internal static void SetProperty(object resource, string propertyName, object value)
	{
		if (!(resource is IDelta delta))
		{
			resource.GetType().GetProperty(propertyName).SetValue(resource, value, null);
		}
		else
		{
			delta.TrySetPropertyValue(propertyName, value);
		}
	}

	internal static void SetDynamicProperty(object resource, string propertyName, object value, IEdmStructuredType structuredType, IEdmModel model)
	{
		if (resource is IDelta delta)
		{
			delta.TrySetPropertyValue(propertyName, value);
			return;
		}
		PropertyInfo dynamicPropertyDictionary = EdmLibHelpers.GetDynamicPropertyDictionary(structuredType, model);
		if (dynamicPropertyDictionary == null)
		{
			return;
		}
		object value2 = dynamicPropertyDictionary.GetValue(resource);
		IDictionary<string, object> dictionary;
		if (value2 == null)
		{
			if (!dynamicPropertyDictionary.CanWrite)
			{
				throw Error.InvalidOperation(SRResources.CannotSetDynamicPropertyDictionary, propertyName, resource.GetType().FullName);
			}
			dictionary = new Dictionary<string, object>();
			dynamicPropertyDictionary.SetValue(resource, dictionary);
		}
		else
		{
			dictionary = (IDictionary<string, object>)value2;
		}
		if (dictionary.ContainsKey(propertyName))
		{
			throw Error.InvalidOperation(SRResources.DuplicateDynamicPropertyNameFound, propertyName, ExtensionMethods.FullTypeName((IEdmType)(object)structuredType));
		}
		dictionary.Add(propertyName, value);
	}

	internal static object ConvertValue(object oDataValue, ref IEdmTypeReference propertyType, ODataDeserializerProvider deserializerProvider, ODataDeserializerContext readContext, out EdmTypeKind typeKind)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		if (oDataValue == null)
		{
			typeKind = (EdmTypeKind)0;
			return null;
		}
		ODataEnumValue val = (ODataEnumValue)((oDataValue is ODataEnumValue) ? oDataValue : null);
		if (val != null)
		{
			typeKind = (EdmTypeKind)6;
			return ConvertEnumValue(val, ref propertyType, deserializerProvider, readContext);
		}
		ODataCollectionValue val2 = (ODataCollectionValue)((oDataValue is ODataCollectionValue) ? oDataValue : null);
		if (val2 != null)
		{
			typeKind = (EdmTypeKind)4;
			return ConvertCollectionValue(val2, ref propertyType, deserializerProvider, readContext);
		}
		ODataUntypedValue val3 = (ODataUntypedValue)((oDataValue is ODataUntypedValue) ? oDataValue : null);
		if (val3 != null)
		{
			if (val3.RawValue.StartsWith("[", StringComparison.Ordinal) || val3.RawValue.StartsWith("{", StringComparison.Ordinal))
			{
				throw new ODataException(Error.Format(SRResources.InvalidODataUntypedValue, val3.RawValue));
			}
			ODataCollectionValue val4 = (ODataCollectionValue)ODataUriUtils.ConvertFromUriLiteral(string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[1] { val3.RawValue }), (ODataVersion)0);
			using IEnumerator<object> enumerator = val4.Items.GetEnumerator();
			if (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				oDataValue = current;
			}
		}
		typeKind = (EdmTypeKind)1;
		return oDataValue;
	}

	internal static Type GetPropertyType(object resource, string propertyName)
	{
		if (resource is IDelta delta)
		{
			delta.TryGetPropertyType(propertyName, out var type);
			return type;
		}
		PropertyInfo property = resource.GetType().GetProperty(propertyName);
		if (!(property == null))
		{
			return property.PropertyType;
		}
		return null;
	}

	private static bool CanSetProperty(object resource, string propertyName)
	{
		if (resource is IDelta)
		{
			return true;
		}
		PropertyInfo property = resource.GetType().GetProperty(propertyName);
		if (property != null)
		{
			return property.GetSetMethod() != null;
		}
		return false;
	}

	private static object GetProperty(object resource, string propertyName)
	{
		if (resource is IDelta delta)
		{
			delta.TryGetPropertyValue(propertyName, out var value);
			return value;
		}
		PropertyInfo property = resource.GetType().GetProperty(propertyName);
		return property.GetValue(resource, null);
	}

	private static object ConvertCollectionValue(ODataCollectionValue collection, ref IEdmTypeReference propertyType, ODataDeserializerProvider deserializerProvider, ODataDeserializerContext readContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		IEdmCollectionTypeReference edmType2;
		if (propertyType == null)
		{
			string collectionElementTypeName = GetCollectionElementTypeName(collection.TypeName, isNested: false);
			IEdmModel model = readContext.Model;
			IEdmSchemaType edmType = ExtensionMethods.FindType(model, collectionElementTypeName);
			edmType2 = (IEdmCollectionTypeReference)(object)(propertyType = (IEdmTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(((IEdmType)(object)edmType).ToEdmTypeReference(isNullable: false))));
		}
		else
		{
			IEdmTypeReference obj = propertyType;
			edmType2 = (IEdmCollectionTypeReference)(object)((obj is IEdmCollectionTypeReference) ? obj : null);
		}
		ODataEdmTypeDeserializer edmTypeDeserializer = deserializerProvider.GetEdmTypeDeserializer((IEdmTypeReference)(object)edmType2);
		return edmTypeDeserializer.ReadInline(collection, (IEdmTypeReference)(object)edmType2, readContext);
	}

	private static object ConvertEnumValue(ODataEnumValue enumValue, ref IEdmTypeReference propertyType, ODataDeserializerProvider deserializerProvider, ODataDeserializerContext readContext)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		IEdmEnumTypeReference edmType;
		if (propertyType == null)
		{
			IEdmModel model = readContext.Model;
			IEdmType val = (IEdmType)(object)ExtensionMethods.FindType(model, enumValue.TypeName);
			edmType = (IEdmEnumTypeReference)(object)(propertyType = (IEdmTypeReference)new EdmEnumTypeReference((IEdmEnumType)(object)((val is IEdmEnumType) ? val : null), true));
		}
		else
		{
			edmType = EdmTypeSemantics.AsEnum(propertyType);
		}
		ODataEdmTypeDeserializer edmTypeDeserializer = deserializerProvider.GetEdmTypeDeserializer((IEdmTypeReference)(object)edmType);
		return edmTypeDeserializer.ReadInline(enumValue, propertyType, readContext);
	}

	internal static string GetCollectionElementTypeName(string typeName, bool isNested)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		int length = "Collection".Length;
		if (typeName != null && typeName.StartsWith("Collection(", StringComparison.Ordinal) && typeName[typeName.Length - 1] == ')' && typeName.Length != length + 2)
		{
			if (isNested)
			{
				throw new ODataException(Error.Format(SRResources.NestedCollectionsNotSupported, typeName));
			}
			string text = typeName.Substring(length + 1, typeName.Length - (length + 2));
			GetCollectionElementTypeName(text, isNested: true);
			return text;
		}
		return null;
	}
}
