using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder.Conventions;

internal static class ConventionsHelpers
{
	private class PropertyEqualityComparer : IEqualityComparer<PropertyInfo>
	{
		public static PropertyEqualityComparer Instance = new PropertyEqualityComparer();

		public bool Equals(PropertyInfo x, PropertyInfo y)
		{
			return x.Name == y.Name;
		}

		public int GetHashCode(PropertyInfo obj)
		{
			return obj.Name.GetHashCode();
		}
	}

	public static IEnumerable<KeyValuePair<string, object>> GetEntityKey(ResourceContext resourceContext)
	{
		IEdmStructuredType structuredType = resourceContext.StructuredType;
		IEdmEntityType val = (IEdmEntityType)(object)((structuredType is IEdmEntityType) ? structuredType : null);
		if (val == null)
		{
			return Enumerable.Empty<KeyValuePair<string, object>>();
		}
		IEnumerable<IEdmStructuralProperty> source = ExtensionMethods.Key(val);
		return source.Select((IEdmStructuralProperty k) => new KeyValuePair<string, object>(((IEdmNamedElement)k).Name, GetKeyValue((IEdmProperty)(object)k, resourceContext)));
	}

	private static object GetKeyValue(IEdmProperty key, ResourceContext resourceContext)
	{
		object propertyValue = resourceContext.GetPropertyValue(((IEdmNamedElement)key).Name);
		if (propertyValue == null)
		{
			IEdmTypeReference edmType = resourceContext.EdmObject.GetEdmType();
			throw Error.InvalidOperation(SRResources.KeyValueCannotBeNull, ((IEdmNamedElement)key).Name, edmType.Definition);
		}
		return ConvertValue(propertyValue);
	}

	public static object ConvertValue(object value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		Type type = value.GetType();
		value = ((!type.IsEnum) ? ODataPrimitiveSerializer.ConvertUnsupportedPrimitives(value) : ((object)new ODataEnumValue(value.ToString(), type.EdmFullName())));
		return value;
	}

	public static string GetEntityKeyValue(ResourceContext resourceContext)
	{
		IEdmStructuredType structuredType = resourceContext.StructuredType;
		IEdmEntityType val = (IEdmEntityType)(object)((structuredType is IEdmEntityType) ? structuredType : null);
		if (val == null)
		{
			return string.Empty;
		}
		IEnumerable<IEdmProperty> source = (IEnumerable<IEdmProperty>)ExtensionMethods.Key(val);
		if (source.Count() == 1)
		{
			return GetUriRepresentationForKeyValue(source.First(), resourceContext);
		}
		IEnumerable<string> values = source.Select((IEdmProperty key) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
		{
			((IEdmNamedElement)key).Name,
			GetUriRepresentationForKeyValue(key, resourceContext)
		}));
		return string.Join(",", values);
	}

	public static IEnumerable<PropertyInfo> GetProperties(StructuralTypeConfiguration structural, bool includeReadOnly)
	{
		IEnumerable<PropertyInfo> allProperties = GetAllProperties(structural, includeReadOnly);
		if (structural.BaseTypeInternal != null)
		{
			IEnumerable<PropertyInfo> allProperties2 = GetAllProperties(structural.BaseTypeInternal, includeReadOnly);
			return allProperties.Except(allProperties2, PropertyEqualityComparer.Instance);
		}
		return allProperties;
	}

	public static IEnumerable<PropertyInfo> GetAllProperties(StructuralTypeConfiguration type, bool includeReadOnly)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		return from p in type.ClrType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			where p.IsValidStructuralProperty() && !type.IgnoredProperties().Any((PropertyInfo propertyInfo) => propertyInfo.Name == p.Name) && (includeReadOnly || p.GetSetMethod() != null || p.PropertyType.IsCollection())
			select p;
	}

	public static bool IsValidStructuralProperty(this PropertyInfo propertyInfo)
	{
		if (propertyInfo == null)
		{
			throw Error.ArgumentNull("propertyInfo");
		}
		if (propertyInfo.GetIndexParameters().Any())
		{
			return false;
		}
		if (propertyInfo.CanRead)
		{
			MethodInfo getMethod = propertyInfo.GetGetMethod();
			if (getMethod != null && propertyInfo.PropertyType.IsValidStructuralPropertyType())
			{
				return true;
			}
		}
		return false;
	}

	public static IEnumerable<PropertyInfo> IgnoredProperties(this StructuralTypeConfiguration structuralType)
	{
		if (structuralType == null)
		{
			return Enumerable.Empty<PropertyInfo>();
		}
		if (structuralType is EntityTypeConfiguration entityTypeConfiguration)
		{
			return entityTypeConfiguration.IgnoredProperties.Concat(entityTypeConfiguration.BaseType.IgnoredProperties());
		}
		return structuralType.IgnoredProperties;
	}

	public static bool IsValidStructuralPropertyType(this Type type)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (!type.IsGenericTypeDefinition && !type.IsPointer && !(type == typeof(object)))
		{
			if (type.IsCollection(out var elementType))
			{
				return !(elementType == typeof(object));
			}
			return true;
		}
		return false;
	}

	public static string GetUriRepresentationForValue(object value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		Type type = value.GetType();
		value = ((!type.IsEnum) ? ODataPrimitiveSerializer.ConvertUnsupportedPrimitives(value) : ((object)new ODataEnumValue(value.ToString(), type.EdmFullName())));
		return ODataUriUtils.ConvertToUriLiteral(value, (ODataVersion)0);
	}

	private static string GetUriRepresentationForKeyValue(IEdmProperty key, ResourceContext resourceContext)
	{
		object propertyValue = resourceContext.GetPropertyValue(((IEdmNamedElement)key).Name);
		if (propertyValue == null)
		{
			IEdmTypeReference edmType = resourceContext.EdmObject.GetEdmType();
			throw Error.InvalidOperation(SRResources.KeyValueCannotBeNull, ((IEdmNamedElement)key).Name, edmType.Definition);
		}
		return GetUriRepresentationForValue(propertyValue);
	}
}
