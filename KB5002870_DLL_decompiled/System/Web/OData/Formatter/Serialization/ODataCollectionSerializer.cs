using System.Collections;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

public class ODataCollectionSerializer : ODataEdmTypeSerializer
{
	public ODataCollectionSerializer(ODataSerializerProvider serializerProvider)
		: base((ODataPayloadKind)7, serializerProvider)
	{
	}

	public override void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		if (messageWriter == null)
		{
			throw Error.ArgumentNull("messageWriter");
		}
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		IEdmTypeReference edmType = writeContext.GetEdmType(graph, type);
		IEdmTypeReference elementType = GetElementType(edmType);
		ODataCollectionWriter writer = messageWriter.CreateODataCollectionWriter(elementType);
		WriteCollection(writer, graph, (IEdmTypeReference)(object)EdmTypeSemantics.AsCollection(edmType), writeContext);
	}

	public sealed override ODataValue CreateODataValue(object graph, IEdmTypeReference expectedType, ODataSerializerContext writeContext)
	{
		IEnumerable enumerable = graph as IEnumerable;
		if (enumerable == null && graph != null)
		{
			throw Error.Argument("graph", SRResources.ArgumentMustBeOfType, typeof(IEnumerable).Name);
		}
		if (expectedType == null)
		{
			throw Error.ArgumentNull("expectedType");
		}
		IEdmTypeReference elementType = GetElementType(expectedType);
		return (ODataValue)(object)CreateODataCollectionValue(enumerable, elementType, writeContext);
	}

	public void WriteCollection(ODataCollectionWriter writer, object graph, IEdmTypeReference collectionType, ODataSerializerContext writeContext)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (writer == null)
		{
			throw Error.ArgumentNull("writer");
		}
		ODataCollectionStart val = new ODataCollectionStart();
		val.Name = writeContext.RootElementName;
		ODataCollectionStart val2 = val;
		if (writeContext.Request != null)
		{
			if (writeContext.Request.ODataProperties().NextLink != null)
			{
				val2.NextPageLink = writeContext.Request.ODataProperties().NextLink;
			}
			if (writeContext.Request.ODataProperties().TotalCount.HasValue)
			{
				val2.Count = writeContext.Request.ODataProperties().TotalCount;
			}
		}
		writer.WriteStart(val2);
		if (graph != null)
		{
			ODataValue obj = CreateODataValue(graph, collectionType, writeContext);
			ODataCollectionValue val3 = (ODataCollectionValue)(object)((obj is ODataCollectionValue) ? obj : null);
			if (val3 != null)
			{
				foreach (object item in val3.Items)
				{
					writer.WriteItem(item);
				}
			}
		}
		writer.WriteEnd();
	}

	public virtual ODataCollectionValue CreateODataCollectionValue(IEnumerable enumerable, IEdmTypeReference elementType, ODataSerializerContext writeContext)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		if (elementType == null)
		{
			throw Error.ArgumentNull("elementType");
		}
		ArrayList arrayList = new ArrayList();
		if (enumerable != null)
		{
			ODataEdmTypeSerializer oDataEdmTypeSerializer = null;
			foreach (object item in enumerable)
			{
				if (item == null)
				{
					if (elementType.IsNullable)
					{
						arrayList.Add(null);
						continue;
					}
					throw new SerializationException(SRResources.NullElementInCollection);
				}
				IEdmTypeReference edmType = writeContext.GetEdmType(item, item.GetType());
				oDataEdmTypeSerializer = oDataEdmTypeSerializer ?? base.SerializerProvider.GetEdmTypeSerializer(edmType);
				if (oDataEdmTypeSerializer == null)
				{
					throw new SerializationException(Error.Format(SRResources.TypeCannotBeSerialized, ExtensionMethods.FullName(edmType), typeof(ODataMediaTypeFormatter).Name));
				}
				arrayList.Add(oDataEdmTypeSerializer.CreateODataValue(item, edmType, writeContext).GetInnerValue());
			}
		}
		string typeName = "Collection(" + ExtensionMethods.FullName(elementType) + ")";
		ODataCollectionValue val = new ODataCollectionValue();
		val.Items = arrayList.Cast<object>();
		val.TypeName = typeName;
		ODataCollectionValue val2 = val;
		AddTypeNameAnnotationAsNeeded(val2, writeContext.MetadataLevel);
		return val2;
	}

	internal override ODataProperty CreateProperty(object graph, IEdmTypeReference expectedType, string elementName, ODataSerializerContext writeContext)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ODataValue val = CreateODataValue(graph, expectedType, writeContext);
		if (val != null)
		{
			ODataProperty val2 = new ODataProperty();
			val2.Name = elementName;
			val2.Value = val;
			return val2;
		}
		return null;
	}

	protected internal static void AddTypeNameAnnotationAsNeeded(ODataCollectionValue value, ODataMetadataLevel metadataLevel)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (ShouldAddTypeNameAnnotation(metadataLevel))
		{
			string text = ((!ShouldSuppressTypeNameSerialization(metadataLevel)) ? value.TypeName : null);
			((ODataAnnotatable)value).TypeAnnotation = new ODataTypeAnnotation(text);
		}
	}

	internal static bool ShouldAddTypeNameAnnotation(ODataMetadataLevel metadataLevel)
	{
		return metadataLevel switch
		{
			ODataMetadataLevel.MinimalMetadata => false, 
			_ => true, 
		};
	}

	internal static bool ShouldSuppressTypeNameSerialization(ODataMetadataLevel metadataLevel)
	{
		return metadataLevel switch
		{
			ODataMetadataLevel.NoMetadata => true, 
			_ => false, 
		};
	}

	private static IEdmTypeReference GetElementType(IEdmTypeReference feedType)
	{
		if (EdmTypeSemantics.IsCollection(feedType))
		{
			return ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(feedType));
		}
		string message = Error.Format(SRResources.CannotWriteType, typeof(ODataResourceSetSerializer).Name, ExtensionMethods.FullName(feedType));
		throw new SerializationException(message);
	}
}
