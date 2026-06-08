using System;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightParameterDeserializer : ODataJsonLightPropertyAndValueDeserializer
{
	private static readonly Func<string, object> propertyAnnotationValueReader = delegate
	{
		throw new ODataException(Strings.ODataJsonLightParameterDeserializer_PropertyAnnotationForParameters);
	};

	private readonly ODataJsonLightParameterReader parameterReader;

	internal ODataJsonLightParameterDeserializer(ODataJsonLightParameterReader parameterReader, ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
		this.parameterReader = parameterReader;
	}

	internal bool ReadNextParameter(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		bool parameterRead = false;
		if (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			bool foundCustomInstanceAnnotation = false;
			ProcessProperty(propertyAndAnnotationCollector, propertyAnnotationValueReader, delegate(PropertyParsingResult propertyParsingResult, string parameterName)
			{
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_0086: Unknown result type (might be due to invalid IL or missing references)
				//IL_0087: Unknown result type (might be due to invalid IL or missing references)
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ae: Expected I4, but got Unknown
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c4: Invalid comparison between Unknown and I4
				//IL_01df: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
				switch (propertyParsingResult)
				{
				case PropertyParsingResult.ODataInstanceAnnotation:
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(parameterName));
				case PropertyParsingResult.CustomInstanceAnnotation:
					base.JsonReader.SkipValue();
					foundCustomInstanceAnnotation = true;
					break;
				case PropertyParsingResult.PropertyWithoutValue:
					throw new ODataException(Strings.ODataJsonLightParameterDeserializer_PropertyAnnotationWithoutPropertyForParameters(parameterName));
				case PropertyParsingResult.MetadataReferenceProperty:
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(parameterName));
				case PropertyParsingResult.PropertyWithValue:
				{
					IEdmTypeReference parameterTypeReference = parameterReader.GetParameterTypeReference(parameterName);
					EdmTypeKind val = ExtensionMethods.TypeKind(parameterTypeReference);
					EdmTypeKind val2 = val;
					object obj;
					ODataParameterReaderState state;
					switch (val2 - 1)
					{
					case 0:
					{
						IEdmPrimitiveTypeReference val3 = EdmTypeSemantics.AsPrimitive(parameterTypeReference);
						if ((int)ExtensionMethods.PrimitiveKind(val3) == 14)
						{
							throw new ODataException(Strings.ODataJsonLightParameterDeserializer_UnsupportedPrimitiveParameterType(parameterName, ExtensionMethods.PrimitiveKind(val3)));
						}
						obj = ReadNonEntityValue(null, (IEdmTypeReference)(object)val3, null, null, validateNullValue: true, isTopLevelPropertyValue: false, insideComplexValue: false, parameterName);
						state = ODataParameterReaderState.Value;
						break;
					}
					case 5:
					{
						IEdmEnumTypeReference expectedValueTypeReference = EdmTypeSemantics.AsEnum(parameterTypeReference);
						obj = ReadNonEntityValue(null, (IEdmTypeReference)(object)expectedValueTypeReference, null, null, validateNullValue: true, isTopLevelPropertyValue: false, insideComplexValue: false, parameterName);
						state = ODataParameterReaderState.Value;
						break;
					}
					case 6:
					{
						IEdmTypeDefinitionReference expectedValueTypeReference2 = EdmTypeSemantics.AsTypeDefinition(parameterTypeReference);
						obj = ReadNonEntityValue(null, (IEdmTypeReference)(object)expectedValueTypeReference2, null, null, validateNullValue: true, isTopLevelPropertyValue: false, insideComplexValue: false, parameterName);
						state = ODataParameterReaderState.Value;
						break;
					}
					case 1:
					case 2:
						obj = null;
						state = ODataParameterReaderState.Resource;
						break;
					case 3:
						obj = null;
						if (base.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
						{
							obj = base.JsonReader.ReadPrimitiveValue();
							if (obj != null)
							{
								throw new ODataException(Strings.ODataJsonLightParameterDeserializer_NullCollectionExpected(JsonNodeType.PrimitiveValue, obj));
							}
							state = ODataParameterReaderState.Value;
						}
						else
						{
							state = ((!EdmTypeSemantics.IsStructured(((IEdmCollectionType)parameterTypeReference.Definition).ElementType)) ? ODataParameterReaderState.Collection : ODataParameterReaderState.ResourceSet);
						}
						break;
					default:
						throw new ODataException(Strings.ODataJsonLightParameterDeserializer_UnsupportedParameterTypeKind(parameterName, ExtensionMethods.TypeKind(parameterTypeReference)));
					}
					parameterRead = true;
					parameterReader.EnterScope(state, parameterName, obj);
					break;
				}
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightParameterDeserializer_ReadNextParameter));
				case PropertyParsingResult.EndOfObject:
					break;
				}
			});
			if (foundCustomInstanceAnnotation)
			{
				return ReadNextParameter(propertyAndAnnotationCollector);
			}
		}
		if (!parameterRead && base.JsonReader.NodeType == JsonNodeType.EndObject)
		{
			base.JsonReader.ReadEndObject();
			ReadPayloadEnd(isReadingNestedPayload: false);
			if (parameterReader.State != ODataParameterReaderState.Start)
			{
				parameterReader.PopScope(parameterReader.State);
			}
			parameterReader.PopScope(ODataParameterReaderState.Start);
			parameterReader.EnterScope(ODataParameterReaderState.Completed, null, null);
		}
		return parameterRead;
	}
}
