using System.Linq;
using System.Reflection;
using System.Web.Http;
using Microsoft.OData.Edm;
using Newtonsoft.Json;

namespace System.Web.OData.Query.Expressions;

internal class SelectExpandWrapperConverter : JsonConverter
{
	private class JsonPropertyNameMapper : IPropertyMapper
	{
		private IEdmModel _model;

		private IEdmStructuredType _type;

		public JsonPropertyNameMapper(IEdmModel model, IEdmStructuredType type)
		{
			_model = model;
			_type = type;
		}

		public string MapProperty(string propertyName)
		{
			IEdmProperty val = ExtensionMethods.Properties(_type).Single((IEdmProperty s) => ((IEdmNamedElement)s).Name == propertyName);
			PropertyInfo propertyInfo = GetPropertyInfo(val);
			JsonPropertyAttribute jsonProperty = GetJsonProperty(propertyInfo);
			if (jsonProperty != null && !string.IsNullOrWhiteSpace(jsonProperty.PropertyName))
			{
				return jsonProperty.PropertyName;
			}
			return ((IEdmNamedElement)val).Name;
		}

		private PropertyInfo GetPropertyInfo(IEdmProperty property)
		{
			ClrPropertyInfoAnnotation annotationValue = ExtensionMethods.GetAnnotationValue<ClrPropertyInfoAnnotation>(_model, (IEdmElement)(object)property);
			if (annotationValue != null)
			{
				return annotationValue.ClrPropertyInfo;
			}
			ClrTypeAnnotation annotationValue2 = ExtensionMethods.GetAnnotationValue<ClrTypeAnnotation>(_model, (IEdmElement)(object)property.DeclaringType);
			return annotationValue2.ClrType.GetProperty(((IEdmNamedElement)property).Name);
		}

		private static JsonPropertyAttribute GetJsonProperty(PropertyInfo property)
		{
			return property.GetCustomAttributes(typeof(JsonPropertyAttribute), inherit: false).OfType<JsonPropertyAttribute>().SingleOrDefault();
		}
	}

	private static readonly Func<IEdmModel, IEdmStructuredType, IPropertyMapper> _mapperProvider = (IEdmModel model, IEdmStructuredType type) => new JsonPropertyNameMapper(model, type);

	public override bool CanConvert(Type objectType)
	{
		if (objectType == null)
		{
			throw Error.ArgumentNull("objectType");
		}
		return objectType.IsAssignableFrom(typeof(ISelectExpandWrapper));
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		throw new NotImplementedException();
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (value is ISelectExpandWrapper selectExpandWrapper)
		{
			serializer.Serialize(writer, (object)selectExpandWrapper.ToDictionary(_mapperProvider));
		}
	}
}
