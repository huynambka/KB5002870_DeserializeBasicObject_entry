using System.Collections;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal class ODataJsonLightValueSerializer : ODataJsonLightSerializer
{
	private int recursionDepth;

	internal ODataJsonLightValueSerializer(ODataJsonLightPropertySerializer propertySerializer, bool initContextUriBuilder = false)
		: base(propertySerializer.JsonLightOutputContext, initContextUriBuilder)
	{
	}

	internal ODataJsonLightValueSerializer(ODataJsonLightOutputContext outputContext, bool initContextUriBuilder = false)
		: base(outputContext, initContextUriBuilder)
	{
	}

	public virtual void WriteNullValue()
	{
		base.JsonWriter.WriteValue((string)null);
	}

	public virtual void WriteEnumValue(ODataEnumValue value, IEdmTypeReference expectedTypeReference)
	{
		if (value.Value == null)
		{
			WriteNullValue();
		}
		else
		{
			base.JsonWriter.WritePrimitiveValue(value.Value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:LiteralsShouldBeSpelledCorrectly", Justification = "Names are correct. String can't be localized after string freeze.")]
	public virtual void WriteCollectionValue(ODataCollectionValue collectionValue, IEdmTypeReference metadataTypeReference, IEdmTypeReference valueTypeReference, bool isTopLevelProperty, bool isInUri, bool isOpenPropertyType)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		IncreaseRecursionDepth();
		string typeName = collectionValue.TypeName;
		if (isTopLevelProperty)
		{
			if (typeName == null)
			{
				throw new ODataException(Strings.ODataJsonLightValueSerializer_MissingTypeNameOnCollection);
			}
		}
		else if (metadataTypeReference == null && !base.WritingResponse && typeName == null && base.Model.IsUserModel())
		{
			throw new ODataException(Strings.ODataJsonLightPropertyAndValueSerializer_NoExpectedTypeOrTypeNameSpecifiedForCollectionValueInRequest);
		}
		if (valueTypeReference == null)
		{
			valueTypeReference = TypeNameOracle.ResolveAndValidateTypeForCollectionValue(base.Model, metadataTypeReference, collectionValue, isOpenPropertyType, WriterValidator);
		}
		bool flag = false;
		if (isInUri)
		{
			typeName = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(collectionValue, metadataTypeReference, valueTypeReference, isOpenPropertyType);
			if (!string.IsNullOrEmpty(typeName))
			{
				flag = true;
				base.JsonWriter.StartObjectScope();
				base.ODataAnnotationWriter.WriteODataTypeInstanceAnnotation(typeName);
				base.JsonWriter.WriteValuePropertyName();
			}
		}
		base.JsonWriter.StartArrayScope();
		IEnumerable items = collectionValue.Items;
		if (items != null)
		{
			IEdmTypeReference val = ((valueTypeReference == null) ? null : ExtensionMethods.ElementType((IEdmCollectionTypeReference)valueTypeReference));
			foreach (object item in items)
			{
				ValidationUtils.ValidateCollectionItem(item, val.IsNullable());
				if (item is ODataEnumValue value)
				{
					WriteEnumValue(value, val);
				}
				else if (item is ODataUntypedValue value2)
				{
					WriteUntypedValue(value2);
				}
				else if (item != null)
				{
					WritePrimitiveValue(item, val);
				}
				else
				{
					WriteNullValue();
				}
			}
		}
		base.JsonWriter.EndArrayScope();
		if (flag)
		{
			base.JsonWriter.EndObjectScope();
		}
		DecreaseRecursionDepth();
	}

	public virtual void WritePrimitiveValue(object value, IEdmTypeReference expectedTypeReference)
	{
		WritePrimitiveValue(value, null, expectedTypeReference);
	}

	public virtual void WritePrimitiveValue(object value, IEdmTypeReference actualTypeReference, IEdmTypeReference expectedTypeReference)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		if (actualTypeReference == null)
		{
			value = base.Model.ConvertToUnderlyingTypeIfUIntValue(value, expectedTypeReference);
			actualTypeReference = (IEdmTypeReference)(object)EdmLibraryExtensions.GetPrimitiveTypeReference(value.GetType());
		}
		ODataPayloadValueConverter payloadValueConverter = base.JsonLightOutputContext.PayloadValueConverter;
		if (expectedTypeReference != null && (object)payloadValueConverter.GetType() == typeof(ODataPayloadValueConverter))
		{
			WriterValidator.ValidateIsExpectedPrimitiveType(value, (IEdmPrimitiveTypeReference)actualTypeReference, expectedTypeReference);
		}
		value = payloadValueConverter.ConvertToPayloadValue(value, expectedTypeReference);
		if (actualTypeReference != null && EdmTypeSemantics.IsSpatial(actualTypeReference))
		{
			PrimitiveConverter.Instance.WriteJsonLight(value, base.JsonWriter);
		}
		else
		{
			base.JsonWriter.WritePrimitiveValue(value);
		}
	}

	public virtual void WriteUntypedValue(ODataUntypedValue value)
	{
		if (string.IsNullOrEmpty(value.RawValue))
		{
			throw new ODataException(Strings.ODataJsonLightValueSerializer_MissingRawValueOnUntyped);
		}
		base.JsonWriter.WriteRawValue(value.RawValue);
	}

	[Conditional("DEBUG")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "The this is needed in DEBUG build.")]
	internal void AssertRecursionDepthIsZero()
	{
	}

	private void IncreaseRecursionDepth()
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
	}

	private void DecreaseRecursionDepth()
	{
		recursionDepth--;
	}
}
