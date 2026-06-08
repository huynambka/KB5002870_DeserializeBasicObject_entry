using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.JsonLight;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal sealed class JsonLightInstanceAnnotationWriter
{
	private readonly ODataJsonLightValueSerializer valueSerializer;

	private readonly JsonLightTypeNameOracle typeNameOracle;

	private readonly IJsonWriter jsonWriter;

	private readonly JsonLightODataAnnotationWriter odataAnnotationWriter;

	private readonly IWriterValidator writerValidator;

	internal JsonLightInstanceAnnotationWriter(ODataJsonLightValueSerializer valueSerializer, JsonLightTypeNameOracle typeNameOracle)
	{
		this.valueSerializer = valueSerializer;
		this.typeNameOracle = typeNameOracle;
		jsonWriter = this.valueSerializer.JsonWriter;
		odataAnnotationWriter = new JsonLightODataAnnotationWriter(jsonWriter, valueSerializer.JsonLightOutputContext.ODataSimplifiedOptions.EnableWritingODataAnnotationWithoutPrefix);
		writerValidator = this.valueSerializer.MessageWriterSettings.Validator;
	}

	internal void WriteInstanceAnnotations(IEnumerable<ODataInstanceAnnotation> instanceAnnotations, InstanceAnnotationWriteTracker tracker, bool ignoreFilter = false, string propertyName = null)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (ODataInstanceAnnotation instanceAnnotation in instanceAnnotations)
		{
			if (!hashSet.Add(instanceAnnotation.Name))
			{
				throw new ODataException(Strings.JsonLightInstanceAnnotationWriter_DuplicateAnnotationNameInCollection(instanceAnnotation.Name));
			}
			if (!tracker.IsAnnotationWritten(instanceAnnotation.Name) && (!ODataAnnotationNames.IsODataAnnotationName(instanceAnnotation.Name) || ODataAnnotationNames.IsUnknownODataAnnotationName(instanceAnnotation.Name)))
			{
				WriteInstanceAnnotation(instanceAnnotation, ignoreFilter, propertyName);
				tracker.MarkAnnotationWritten(instanceAnnotation.Name);
			}
		}
	}

	internal void WriteInstanceAnnotations(IEnumerable<ODataInstanceAnnotation> instanceAnnotations, string propertyName = null, bool isUndeclaredProperty = false)
	{
		if (isUndeclaredProperty)
		{
			foreach (ODataInstanceAnnotation instanceAnnotation in instanceAnnotations)
			{
				WriteInstanceAnnotation(instanceAnnotation, ignoreFilter: true, propertyName);
			}
			return;
		}
		WriteInstanceAnnotations(instanceAnnotations, new InstanceAnnotationWriteTracker(), ignoreFilter: false, propertyName);
	}

	internal void WriteInstanceAnnotationsForError(IEnumerable<ODataInstanceAnnotation> instanceAnnotations)
	{
		WriteInstanceAnnotations(instanceAnnotations, new InstanceAnnotationWriteTracker(), ignoreFilter: true);
	}

	internal void WriteInstanceAnnotation(ODataInstanceAnnotation instanceAnnotation, bool ignoreFilter = false, string propertyName = null)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		string name = instanceAnnotation.Name;
		ODataValue value = instanceAnnotation.Value;
		if (!ignoreFilter && valueSerializer.MessageWriterSettings.ShouldSkipAnnotation(name))
		{
			return;
		}
		IEdmTypeReference val = MetadataUtils.LookupTypeOfTerm(name, valueSerializer.Model);
		if (value is ODataNullValue)
		{
			if (val != null && !val.IsNullable)
			{
				throw new ODataException(Strings.JsonLightInstanceAnnotationWriter_NullValueNotAllowedForInstanceAnnotation(instanceAnnotation.Name, ExtensionMethods.FullName(val)));
			}
			WriteInstanceAnnotationName(propertyName, name);
			valueSerializer.WriteNullValue();
			return;
		}
		bool flag = val == null;
		if (value is ODataCollectionValue oDataCollectionValue)
		{
			IEdmTypeReference val2 = (IEdmTypeReference)(IEdmCollectionTypeReference)TypeNameOracle.ResolveAndValidateTypeForCollectionValue(valueSerializer.Model, val, oDataCollectionValue, flag, writerValidator);
			string valueTypeNameForWriting = typeNameOracle.GetValueTypeNameForWriting(oDataCollectionValue, val, val2, flag);
			if (valueTypeNameForWriting != null)
			{
				odataAnnotationWriter.WriteODataTypePropertyAnnotation(name, valueTypeNameForWriting);
			}
			WriteInstanceAnnotationName(propertyName, name);
			valueSerializer.WriteCollectionValue(oDataCollectionValue, val, val2, isTopLevelProperty: false, isInUri: false, flag);
			return;
		}
		if (value is ODataUntypedValue value2)
		{
			WriteInstanceAnnotationName(propertyName, name);
			valueSerializer.WriteUntypedValue(value2);
			return;
		}
		ODataPrimitiveValue oDataPrimitiveValue = value as ODataPrimitiveValue;
		IEdmTypeReference val3 = TypeNameOracle.ResolveAndValidateTypeForPrimitiveValue(oDataPrimitiveValue);
		string valueTypeNameForWriting2 = typeNameOracle.GetValueTypeNameForWriting(oDataPrimitiveValue, val, val3, flag);
		if (valueTypeNameForWriting2 != null)
		{
			odataAnnotationWriter.WriteODataTypePropertyAnnotation(name, valueTypeNameForWriting2);
		}
		WriteInstanceAnnotationName(propertyName, name);
		valueSerializer.WritePrimitiveValue(oDataPrimitiveValue.Value, val3, val);
	}

	private void WriteInstanceAnnotationName(string propertyName, string annotationName)
	{
		if (propertyName != null)
		{
			jsonWriter.WritePropertyAnnotationName(propertyName, annotationName);
		}
		else
		{
			jsonWriter.WriteInstanceAnnotationName(annotationName);
		}
	}
}
