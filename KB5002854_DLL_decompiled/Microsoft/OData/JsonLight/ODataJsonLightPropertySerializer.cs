using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal class ODataJsonLightPropertySerializer : ODataJsonLightSerializer
{
	private readonly ODataJsonLightValueSerializer jsonLightValueSerializer;

	private PropertySerializationInfo currentPropertyInfo;

	internal ODataJsonLightValueSerializer JsonLightValueSerializer => jsonLightValueSerializer;

	internal ODataJsonLightPropertySerializer(ODataJsonLightOutputContext jsonLightOutputContext, bool initContextUriBuilder = false)
		: base(jsonLightOutputContext, initContextUriBuilder)
	{
		jsonLightValueSerializer = new ODataJsonLightValueSerializer(this, initContextUriBuilder);
	}

	internal void WriteTopLevelProperty(ODataProperty property)
	{
		if (property.ODataValue == null || property.ODataValue.IsNullValue)
		{
			throw new ODataException("A null top-level property is not allowed to be serialized.");
		}
		WriteTopLevelPayload(delegate
		{
			base.JsonWriter.StartObjectScope();
			ODataPayloadKind payloadKind = (base.JsonLightOutputContext.MessageWriterSettings.IsIndividualProperty ? ODataPayloadKind.IndividualProperty : ODataPayloadKind.Property);
			ODataContextUrlInfo contextInfo = ODataContextUrlInfo.Create(property.ODataValue, base.JsonLightOutputContext.MessageWriterSettings.ODataUri, base.Model);
			WriteContextUriProperty(payloadKind, () => contextInfo);
			WriteProperty(property, null, isTopLevel: true, allowStreamProperty: false, CreateDuplicatePropertyNameChecker());
			base.JsonWriter.EndObjectScope();
		});
	}

	internal void WriteProperties(IEdmStructuredType owningType, IEnumerable<ODataProperty> properties, bool isComplexValue, IDuplicatePropertyNameChecker duplicatePropertyNameChecker)
	{
		if (properties == null)
		{
			return;
		}
		foreach (ODataProperty property in properties)
		{
			WriteProperty(property, owningType, isTopLevel: false, !isComplexValue, duplicatePropertyNameChecker);
		}
	}

	private bool IsOpenProperty(ODataProperty property)
	{
		bool flag = ((property.SerializationInfo == null) ? ((!base.WritingResponse && currentPropertyInfo.MetadataType.OwningType == null) || currentPropertyInfo.MetadataType.IsOpenProperty) : (property.SerializationInfo.PropertyKind == ODataPropertyKind.Open));
		if (flag)
		{
			WriterValidator.ValidateOpenPropertyValue(property.Name, property.ODataValue);
		}
		return flag;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "Splitting the code would make the logic harder to understand; class coupling is only slightly above threshold.")]
	private void WriteProperty(ODataProperty property, IEdmStructuredType owningType, bool isTopLevel, bool allowStreamProperty, IDuplicatePropertyNameChecker duplicatePropertyNameChecker)
	{
		WriterValidationUtils.ValidatePropertyNotNull(property);
		string name = property.Name;
		if (!base.JsonLightOutputContext.PropertyCacheHandler.InResourceSetScope())
		{
			WriterValidationUtils.ValidatePropertyName(name);
			currentPropertyInfo = new PropertySerializationInfo(name, owningType)
			{
				IsTopLevel = isTopLevel
			};
		}
		else
		{
			currentPropertyInfo = base.JsonLightOutputContext.PropertyCacheHandler.GetProperty(name, owningType);
		}
		WriterValidationUtils.ValidatePropertyDefined(currentPropertyInfo, base.MessageWriterSettings.ThrowOnUndeclaredPropertyForNonOpenType);
		duplicatePropertyNameChecker.ValidatePropertyUniqueness(property);
		WriteInstanceAnnotation(property, isTopLevel, currentPropertyInfo.MetadataType.IsUndeclaredProperty);
		ODataValue oDataValue = property.ODataValue;
		if (oDataValue is ODataUntypedValue untypedValue)
		{
			WriteUntypedValue(untypedValue);
			return;
		}
		if (oDataValue is ODataStreamReferenceValue streamReferenceValue)
		{
			if (!allowStreamProperty)
			{
				throw new ODataException(Strings.ODataWriter_StreamPropertiesMustBePropertiesOfODataResource(name));
			}
			WriterValidationUtils.ValidateStreamReferenceProperty(property, currentPropertyInfo.MetadataType.EdmProperty, base.WritingResponse);
			WriteStreamReferenceProperty(name, streamReferenceValue);
			return;
		}
		if (oDataValue is ODataNullValue || oDataValue == null)
		{
			WriteNullProperty(property);
			return;
		}
		bool isOpenPropertyType = IsOpenProperty(property);
		if (oDataValue is ODataPrimitiveValue primitiveValue)
		{
			WritePrimitiveProperty(primitiveValue, isOpenPropertyType);
		}
		else if (oDataValue is ODataEnumValue enumValue)
		{
			WriteEnumProperty(enumValue, isOpenPropertyType);
		}
		else if (oDataValue is ODataCollectionValue collectionValue)
		{
			WriteCollectionProperty(collectionValue, isOpenPropertyType);
		}
	}

	private void WriteUntypedValue(ODataUntypedValue untypedValue)
	{
		if (!base.MessageWriterSettings.ThrowOnUndeclaredPropertyForNonOpenType)
		{
			base.JsonWriter.WriteName(currentPropertyInfo.WireName);
			jsonLightValueSerializer.WriteUntypedValue(untypedValue);
			return;
		}
		throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(currentPropertyInfo.PropertyName, ExtensionMethods.FullTypeName((IEdmType)(object)currentPropertyInfo.MetadataType.OwningType)));
	}

	private void WriteInstanceAnnotation(ODataProperty property, bool isTopLevel, bool isUndeclaredProperty)
	{
		if (property.InstanceAnnotations.Count != 0)
		{
			if (isTopLevel)
			{
				base.InstanceAnnotationWriter.WriteInstanceAnnotations(property.InstanceAnnotations);
			}
			else
			{
				base.InstanceAnnotationWriter.WriteInstanceAnnotations(property.InstanceAnnotations, property.Name, isUndeclaredProperty);
			}
		}
	}

	private void WriteStreamReferenceProperty(string propertyName, ODataStreamReferenceValue streamReferenceValue)
	{
		Uri editLink = streamReferenceValue.EditLink;
		if (editLink != null)
		{
			base.ODataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.mediaEditLink");
			base.JsonWriter.WriteValue(UriToString(editLink));
		}
		Uri readLink = streamReferenceValue.ReadLink;
		if (readLink != null)
		{
			base.ODataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.mediaReadLink");
			base.JsonWriter.WriteValue(UriToString(readLink));
		}
		string contentType = streamReferenceValue.ContentType;
		if (contentType != null)
		{
			base.ODataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.mediaContentType");
			base.JsonWriter.WriteValue(contentType);
		}
		string eTag = streamReferenceValue.ETag;
		if (eTag != null)
		{
			base.ODataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.mediaEtag");
			base.JsonWriter.WriteValue(eTag);
		}
	}

	private void WriteNullProperty(ODataProperty property)
	{
		WriterValidator.ValidateNullPropertyValue(currentPropertyInfo.MetadataType.TypeReference, property.Name, base.Model);
		if (currentPropertyInfo.IsTopLevel)
		{
			throw new ODataException("A null top-level property is not allowed to be serialized.");
		}
		base.JsonWriter.WriteName(property.Name);
		JsonLightValueSerializer.WriteNullValue();
	}

	private void WriteEnumProperty(ODataEnumValue enumValue, bool isOpenPropertyType)
	{
		ResolveEnumValueTypeName(enumValue, isOpenPropertyType);
		WritePropertyTypeName();
		base.JsonWriter.WriteName(currentPropertyInfo.WireName);
		JsonLightValueSerializer.WriteEnumValue(enumValue, currentPropertyInfo.MetadataType.TypeReference);
	}

	private void ResolveEnumValueTypeName(ODataEnumValue enumValue, bool isOpenPropertyType)
	{
		string propertyName;
		if (currentPropertyInfo.ValueType == null || currentPropertyInfo.ValueType.TypeName != enumValue.TypeName)
		{
			IEdmTypeReference val = TypeNameOracle.ResolveAndValidateTypeForEnumValue(base.Model, enumValue, isOpenPropertyType);
			bool flag = string.Equals(((object)base.JsonLightOutputContext.Model).GetType().Name, "ClientEdmModel", StringComparison.OrdinalIgnoreCase);
			string valueTypeNameForWriting = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(enumValue, currentPropertyInfo.MetadataType.TypeReference, val, flag || isOpenPropertyType);
			currentPropertyInfo.ValueType = new PropertyValueTypeInfo(enumValue.TypeName, val);
			currentPropertyInfo.TypeNameToWrite = valueTypeNameForWriting;
		}
		else if (TypeNameOracle.TryGetTypeNameFromAnnotation(enumValue, out propertyName))
		{
			currentPropertyInfo.TypeNameToWrite = propertyName;
		}
	}

	private void WriteCollectionProperty(ODataCollectionValue collectionValue, bool isOpenPropertyType)
	{
		ResolveCollectionValueTypeName(collectionValue, isOpenPropertyType);
		WritePropertyTypeName();
		base.JsonWriter.WriteName(currentPropertyInfo.WireName);
		JsonLightValueSerializer.WriteCollectionValue(collectionValue, currentPropertyInfo.MetadataType.TypeReference, currentPropertyInfo.ValueType.TypeReference, currentPropertyInfo.IsTopLevel, isInUri: false, isOpenPropertyType);
	}

	private void ResolveCollectionValueTypeName(ODataCollectionValue collectionValue, bool isOpenPropertyType)
	{
		string propertyName;
		if (currentPropertyInfo.ValueType == null || currentPropertyInfo.ValueType.TypeName != collectionValue.TypeName)
		{
			IEdmTypeReference typeReference = TypeNameOracle.ResolveAndValidateTypeForCollectionValue(base.Model, currentPropertyInfo.MetadataType.TypeReference, collectionValue, isOpenPropertyType, WriterValidator);
			currentPropertyInfo.ValueType = new PropertyValueTypeInfo(collectionValue.TypeName, typeReference);
			currentPropertyInfo.TypeNameToWrite = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(collectionValue, currentPropertyInfo, isOpenPropertyType);
		}
		else if (TypeNameOracle.TryGetTypeNameFromAnnotation(collectionValue, out propertyName))
		{
			currentPropertyInfo.TypeNameToWrite = propertyName;
		}
	}

	private void WritePrimitiveProperty(ODataPrimitiveValue primitiveValue, bool isOpenPropertyType)
	{
		ResolvePrimitiveValueTypeName(primitiveValue, isOpenPropertyType);
		WritePropertyTypeName();
		base.JsonWriter.WriteName(currentPropertyInfo.WireName);
		JsonLightValueSerializer.WritePrimitiveValue(primitiveValue.Value, currentPropertyInfo.ValueType.TypeReference, currentPropertyInfo.MetadataType.TypeReference);
	}

	private void ResolvePrimitiveValueTypeName(ODataPrimitiveValue primitiveValue, bool isOpenPropertyType)
	{
		string name = primitiveValue.Value.GetType().Name;
		string propertyName;
		if (currentPropertyInfo.ValueType == null || currentPropertyInfo.ValueType.TypeName != name)
		{
			IEdmTypeReference typeReference = TypeNameOracle.ResolveAndValidateTypeForPrimitiveValue(primitiveValue);
			currentPropertyInfo.ValueType = new PropertyValueTypeInfo(name, typeReference);
			currentPropertyInfo.TypeNameToWrite = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(primitiveValue, currentPropertyInfo, isOpenPropertyType);
		}
		else if (TypeNameOracle.TryGetTypeNameFromAnnotation(primitiveValue, out propertyName))
		{
			currentPropertyInfo.TypeNameToWrite = propertyName;
		}
	}

	private void WritePropertyTypeName()
	{
		string typeNameToWrite = currentPropertyInfo.TypeNameToWrite;
		if (typeNameToWrite != null)
		{
			if (currentPropertyInfo.IsTopLevel)
			{
				base.ODataAnnotationWriter.WriteODataTypeInstanceAnnotation(typeNameToWrite);
			}
			else
			{
				base.ODataAnnotationWriter.WriteODataTypePropertyAnnotation(currentPropertyInfo.PropertyName, typeNameToWrite);
			}
		}
	}
}
