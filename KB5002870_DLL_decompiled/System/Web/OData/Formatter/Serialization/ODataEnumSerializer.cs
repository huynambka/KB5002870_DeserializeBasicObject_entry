using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

public class ODataEnumSerializer : ODataEdmTypeSerializer
{
	public ODataEnumSerializer(ODataSerializerProvider serializerProvider)
		: base((ODataPayloadKind)2, serializerProvider)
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
		if (writeContext.RootElementName == null)
		{
			throw Error.Argument("writeContext", SRResources.RootElementNameMissing, typeof(ODataSerializerContext).Name);
		}
		IEdmTypeReference edmType = writeContext.GetEdmType(graph, type);
		messageWriter.WriteProperty(CreateProperty(graph, edmType, writeContext.RootElementName, writeContext));
	}

	public sealed override ODataValue CreateODataValue(object graph, IEdmTypeReference expectedType, ODataSerializerContext writeContext)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (!EdmTypeSemantics.IsEnum(expectedType))
		{
			throw Error.InvalidOperation(SRResources.CannotWriteType, typeof(ODataEnumSerializer).Name, ExtensionMethods.FullName(expectedType));
		}
		ODataEnumValue val = CreateODataEnumValue(graph, EdmTypeSemantics.AsEnum(expectedType), writeContext);
		if (val == null)
		{
			return (ODataValue)new ODataNullValue();
		}
		return (ODataValue)(object)val;
	}

	public virtual ODataEnumValue CreateODataEnumValue(object graph, IEdmEnumTypeReference enumType, ODataSerializerContext writeContext)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (graph == null)
		{
			return null;
		}
		string text = null;
		if (graph.GetType().IsEnum)
		{
			text = graph.ToString();
		}
		else if (graph.GetType() == typeof(EdmEnumObject))
		{
			text = ((EdmEnumObject)graph).Value;
		}
		ODataEnumValue val = new ODataEnumValue(text, ExtensionMethods.FullName((IEdmTypeReference)(object)enumType));
		ODataMetadataLevel metadataLevel = writeContext?.MetadataLevel ?? ODataMetadataLevel.MinimalMetadata;
		AddTypeNameAnnotationAsNeeded(val, enumType, metadataLevel);
		return val;
	}

	internal static void AddTypeNameAnnotationAsNeeded(ODataEnumValue enumValue, IEdmEnumTypeReference enumType, ODataMetadataLevel metadataLevel)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (ShouldAddTypeNameAnnotation(metadataLevel))
		{
			string text = ((!ShouldSuppressTypeNameSerialization(metadataLevel)) ? ExtensionMethods.FullName((IEdmTypeReference)(object)enumType) : null);
			((ODataAnnotatable)enumValue).TypeAnnotation = new ODataTypeAnnotation(text);
		}
	}

	private static bool ShouldAddTypeNameAnnotation(ODataMetadataLevel metadataLevel)
	{
		return metadataLevel switch
		{
			ODataMetadataLevel.MinimalMetadata => false, 
			_ => true, 
		};
	}

	private static bool ShouldSuppressTypeNameSerialization(ODataMetadataLevel metadataLevel)
	{
		return metadataLevel switch
		{
			ODataMetadataLevel.NoMetadata => true, 
			_ => false, 
		};
	}
}
