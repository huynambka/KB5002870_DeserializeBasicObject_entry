using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Web.Http;
using System.Web.OData.Batch;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter;

public static class ODataModelBinderConverter
{
	private static readonly MethodInfo EnumTryParseMethod = typeof(Enum).GetMethods().Single((MethodInfo m) => m.Name == "TryParse" && m.GetParameters().Length == 2);

	private static readonly MethodInfo CastMethodInfo = typeof(Enumerable).GetMethod("Cast");

	public static object Convert(object graph, IEdmTypeReference edmTypeReference, Type clrType, string parameterName, ODataDeserializerContext readContext, IServiceProvider requestContainer)
	{
		if (graph == null || graph is ODataNullValue)
		{
			return null;
		}
		ODataDeserializerProvider requiredService = ServiceProviderServiceExtensions.GetRequiredService<ODataDeserializerProvider>(requestContainer);
		ODataCollectionValue val = (ODataCollectionValue)((graph is ODataCollectionValue) ? graph : null);
		if (val != null)
		{
			return ConvertCollection(val, edmTypeReference, clrType, parameterName, readContext, requestContainer);
		}
		ODataEnumValue val2 = (ODataEnumValue)((graph is ODataEnumValue) ? graph : null);
		if (val2 != null)
		{
			IEdmEnumTypeReference edmType = EdmTypeSemantics.AsEnum(edmTypeReference);
			ODataEnumDeserializer oDataEnumDeserializer = (ODataEnumDeserializer)requiredService.GetEdmTypeDeserializer((IEdmTypeReference)(object)edmType);
			return oDataEnumDeserializer.ReadInline(val2, (IEdmTypeReference)(object)edmType, readContext);
		}
		if (EdmTypeSemantics.IsPrimitive(edmTypeReference))
		{
			return EdmPrimitiveHelpers.ConvertPrimitiveValue(graph, clrType);
		}
		return ConvertResourceOrResourceSet(graph, edmTypeReference, readContext);
	}

	internal static object ConvertTo(string valueString, Type type)
	{
		if (valueString == null)
		{
			return null;
		}
		if (type.IsNullable() && string.Equals(valueString, "null", StringComparison.Ordinal))
		{
			return null;
		}
		if (TypeHelper.IsEnum(type))
		{
			string[] array = valueString.Split(new char[1] { '\'' }, StringSplitOptions.None);
			if (array.Length == 3 && string.IsNullOrEmpty(array[2]))
			{
				valueString = array[1];
			}
			Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(type);
			object[] array2 = new object[2]
			{
				valueString,
				Enum.ToObject(underlyingTypeOrSelf, 0)
			};
			if (!(bool)EnumTryParseMethod.MakeGenericMethod(underlyingTypeOrSelf).Invoke(null, array2))
			{
				throw Error.InvalidOperation(SRResources.ModelBinderUtil_ValueCannotBeEnum, valueString, type.Name);
			}
			return array2[1];
		}
		if (type == typeof(Date) || type == typeof(Date?))
		{
			EdmCoreModel instance = EdmCoreModel.Instance;
			IEdmPrimitiveTypeReference edmPrimitiveTypeReferenceOrNull = EdmLibHelpers.GetEdmPrimitiveTypeReferenceOrNull(type);
			return ODataUriUtils.ConvertFromUriLiteral(valueString, (ODataVersion)0, (IEdmModel)(object)instance, (IEdmTypeReference)(object)edmPrimitiveTypeReferenceOrNull);
		}
		object value;
		try
		{
			value = ODataUriUtils.ConvertFromUriLiteral(valueString, (ODataVersion)0);
		}
		catch
		{
			if (type == typeof(string))
			{
				return valueString;
			}
			throw;
		}
		EdmLibHelpers.IsNonstandardEdmPrimitive(type, out var isNonstandardEdmPrimitive);
		if (isNonstandardEdmPrimitive)
		{
			return EdmPrimitiveHelpers.ConvertPrimitiveValue(value, type);
		}
		type = Nullable.GetUnderlyingType(type) ?? type;
		return System.Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
	}

	private static object ConvertCollection(ODataCollectionValue collectionValue, IEdmTypeReference edmTypeReference, Type clrType, string parameterName, ODataDeserializerContext readContext, IServiceProvider requestContainer)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		IEdmCollectionTypeReference val = (IEdmCollectionTypeReference)(object)((edmTypeReference is IEdmCollectionTypeReference) ? edmTypeReference : null);
		ODataDeserializerProvider requiredService = ServiceProviderServiceExtensions.GetRequiredService<ODataDeserializerProvider>(requestContainer);
		ODataCollectionDeserializer oDataCollectionDeserializer = (ODataCollectionDeserializer)requiredService.GetEdmTypeDeserializer((IEdmTypeReference)(object)val);
		object obj = oDataCollectionDeserializer.ReadInline(collectionValue, (IEdmTypeReference)(object)val, readContext);
		if (obj == null)
		{
			return null;
		}
		IEnumerable items = obj as IEnumerable;
		if (!clrType.IsCollection(out var elementType))
		{
			throw new ODataException(string.Format(CultureInfo.InvariantCulture, SRResources.ParameterTypeIsNotCollection, new object[2] { parameterName, clrType }));
		}
		if (CollectionDeserializationHelpers.TryCreateInstance(clrType, val, elementType, out var instance))
		{
			items.AddToCollection(instance, elementType, parameterName, clrType);
			if (clrType.IsArray)
			{
				return CollectionDeserializationHelpers.ToArray(instance, elementType);
			}
			return instance;
		}
		return null;
	}

	private static object ConvertResourceOrResourceSet(object oDataValue, IEdmTypeReference edmTypeReference, ODataDeserializerContext readContext)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		string text = oDataValue as string;
		if (edmTypeReference.IsNullable && string.Equals(text, "null", StringComparison.Ordinal))
		{
			return null;
		}
		HttpRequestMessage request = readContext.Request;
		ODataMessageReaderSettings readerSettings = request.GetReaderSettings();
		using MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(text));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		IODataRequestMessage val = (IODataRequestMessage)(object)new ODataMessageWrapper(memoryStream, null, request.GetODataContentIdMapping());
		ODataMessageReader val2 = new ODataMessageReader(val, readerSettings, readContext.Model);
		try
		{
			HttpRequestMessageExtensions.RegisterForDispose(request, (IDisposable)val2);
			if (EdmTypeSemantics.IsCollection(edmTypeReference))
			{
				return ConvertResourceSet(val2, edmTypeReference, readContext);
			}
			return ConvertResource(val2, edmTypeReference, readContext);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static object ConvertResourceSet(ODataMessageReader oDataMessageReader, IEdmTypeReference edmTypeReference, ODataDeserializerContext readContext)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		IEdmCollectionTypeReference val = EdmTypeSemantics.AsCollection(edmTypeReference);
		EdmEntitySet val2 = null;
		if (EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(val)))
		{
			val2 = new EdmEntitySet(readContext.Model.EntityContainer, "temp", ExtensionMethods.EntityDefinition(EdmTypeSemantics.AsEntity(ExtensionMethods.ElementType(val))));
		}
		ODataReader reader = oDataMessageReader.CreateODataUriParameterResourceSetReader((IEdmEntitySetBase)(object)val2, ExtensionMethods.StructuredDefinition(EdmTypeSemantics.AsStructured(ExtensionMethods.ElementType(val))));
		ODataResourceSetWrapper oDataResourceSetWrapper = reader.ReadResourceOrResourceSet() as ODataResourceSetWrapper;
		ODataDeserializerProvider deserializerProvider = readContext.Request.GetDeserializerProvider();
		ODataResourceSetDeserializer oDataResourceSetDeserializer = (ODataResourceSetDeserializer)deserializerProvider.GetEdmTypeDeserializer((IEdmTypeReference)(object)val);
		object obj = oDataResourceSetDeserializer.ReadInline(oDataResourceSetWrapper, (IEdmTypeReference)(object)val, readContext);
		if (obj is IEnumerable enumerable)
		{
			IEnumerable enumerable2 = enumerable;
			if (EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(val)))
			{
				enumerable2 = CovertResourceSetIds(enumerable, oDataResourceSetWrapper, val, readContext);
			}
			if (readContext.IsUntyped)
			{
				return enumerable2.ConvertToEdmObject(val);
			}
			IEdmTypeReference edmTypeReference2 = ExtensionMethods.ElementType(val);
			Type clrType = EdmLibHelpers.GetClrType(edmTypeReference2, readContext.Model);
			return CastMethodInfo.MakeGenericMethod(clrType).Invoke(null, new object[1] { enumerable2 }) as IEnumerable;
		}
		return null;
	}

	private static object ConvertResource(ODataMessageReader oDataMessageReader, IEdmTypeReference edmTypeReference, ODataDeserializerContext readContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		EdmEntitySet val = null;
		if (EdmTypeSemantics.IsEntity(edmTypeReference))
		{
			IEdmEntityTypeReference val2 = EdmTypeSemantics.AsEntity(edmTypeReference);
			val = new EdmEntitySet(readContext.Model.EntityContainer, "temp", ExtensionMethods.EntityDefinition(val2));
		}
		ODataReader reader = oDataMessageReader.CreateODataUriParameterResourceReader((IEdmNavigationSource)(object)val, ExtensionMethods.ToStructuredType(edmTypeReference));
		object obj = reader.ReadResourceOrResourceSet();
		ODataResourceWrapper oDataResourceWrapper = obj as ODataResourceWrapper;
		ODataDeserializerProvider deserializerProvider = readContext.Request.GetDeserializerProvider();
		ODataResourceDeserializer oDataResourceDeserializer = (ODataResourceDeserializer)deserializerProvider.GetEdmTypeDeserializer(edmTypeReference);
		object obj2 = oDataResourceDeserializer.ReadInline(oDataResourceWrapper, edmTypeReference, readContext);
		if (EdmTypeSemantics.IsEntity(edmTypeReference))
		{
			IEdmEntityTypeReference entityTypeReference = EdmTypeSemantics.AsEntity(edmTypeReference);
			return CovertResourceId(obj2, oDataResourceWrapper.Resource, entityTypeReference, readContext);
		}
		return obj2;
	}

	private static IEnumerable CovertResourceSetIds(IEnumerable sources, ODataResourceSetWrapper resourceSet, IEdmCollectionTypeReference collectionType, ODataDeserializerContext readContext)
	{
		IEdmEntityTypeReference entityTypeReference = EdmTypeSemantics.AsEntity(ExtensionMethods.ElementType(collectionType));
		int i = 0;
		foreach (object item in sources)
		{
			object newItem = CovertResourceId(item, resourceSet.Resources[i].Resource, entityTypeReference, readContext);
			i++;
			yield return newItem;
		}
	}

	private static object CovertResourceId(object source, ODataResource resource, IEdmEntityTypeReference entityTypeReference, ODataDeserializerContext readContext)
	{
		if (resource.Id == null || resource.Properties.Any())
		{
			return source;
		}
		HttpRequestMessage request = readContext.Request;
		DefaultODataPathHandler pathHandler = new DefaultODataPathHandler();
		string serviceRoot = GetServiceRoot(request);
		IEnumerable<KeyValuePair<string, object>> keys = GetKeys(pathHandler, serviceRoot, resource.Id, request.GetRequestContainer());
		IList<IEdmStructuralProperty> list = ExtensionMethods.Key(entityTypeReference).ToList();
		if (list.Count == 1 && keys.Count() == 1)
		{
			object value = keys.First().Value;
			DeserializationHelpers.SetDeclaredProperty(source, (EdmTypeKind)1, ((IEdmNamedElement)list[0]).Name, value, (IEdmProperty)(object)list[0], readContext);
			return source;
		}
		IDictionary<string, object> dictionary = keys.ToDictionary((KeyValuePair<string, object> e) => e.Key, (KeyValuePair<string, object> e) => e.Value);
		foreach (IEdmStructuralProperty item in list)
		{
			if (dictionary.TryGetValue(((IEdmNamedElement)item).Name, out var value2))
			{
				DeserializationHelpers.SetDeclaredProperty(source, (EdmTypeKind)1, ((IEdmNamedElement)item).Name, value2, (IEdmProperty)(object)item, readContext);
			}
		}
		return source;
	}

	private static string GetServiceRoot(HttpRequestMessage request)
	{
		return HttpRequestMessageExtensions.GetUrlHelper(request).CreateODataLink(request.ODataProperties().RouteName, request.GetPathHandler(), new List<ODataPathSegment>());
	}

	private static IEnumerable<KeyValuePair<string, object>> GetKeys(DefaultODataPathHandler pathHandler, string serviceRoot, Uri uri, IServiceProvider requestContainer)
	{
		ODataPath oDataPath = pathHandler.Parse(serviceRoot, uri.ToString(), requestContainer);
		KeySegment val = oDataPath.Segments.OfType<KeySegment>().Last();
		if (val == null)
		{
			throw Error.InvalidOperation(SRResources.EntityReferenceMustHasKeySegment, uri);
		}
		return val.Keys;
	}
}
