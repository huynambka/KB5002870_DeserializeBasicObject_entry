using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightCollectionWriter : ODataCollectionWriterCore
{
	private readonly ODataJsonLightOutputContext jsonLightOutputContext;

	private readonly ODataJsonLightCollectionSerializer jsonLightCollectionSerializer;

	internal ODataJsonLightCollectionWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmTypeReference itemTypeReference)
		: base(jsonLightOutputContext, itemTypeReference)
	{
		this.jsonLightOutputContext = jsonLightOutputContext;
		jsonLightCollectionSerializer = new ODataJsonLightCollectionSerializer(this.jsonLightOutputContext, writingTopLevelCollection: true);
	}

	internal ODataJsonLightCollectionWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmTypeReference expectedItemType, IODataReaderWriterListener listener)
		: base(jsonLightOutputContext, expectedItemType, listener)
	{
		this.jsonLightOutputContext = jsonLightOutputContext;
		jsonLightCollectionSerializer = new ODataJsonLightCollectionSerializer(this.jsonLightOutputContext, writingTopLevelCollection: false);
	}

	protected override void VerifyNotDisposed()
	{
		jsonLightOutputContext.VerifyNotDisposed();
	}

	protected override void FlushSynchronously()
	{
		jsonLightOutputContext.Flush();
	}

	protected override Task FlushAsynchronously()
	{
		return jsonLightOutputContext.FlushAsync();
	}

	protected override void StartPayload()
	{
		jsonLightCollectionSerializer.WritePayloadStart();
	}

	protected override void EndPayload()
	{
		jsonLightCollectionSerializer.WritePayloadEnd();
	}

	protected override void StartCollection(ODataCollectionStart collectionStart)
	{
		jsonLightCollectionSerializer.WriteCollectionStart(collectionStart, base.ItemTypeReference);
	}

	protected override void EndCollection()
	{
		jsonLightCollectionSerializer.WriteCollectionEnd();
	}

	protected override void WriteCollectionItem(object item, IEdmTypeReference expectedItemType)
	{
		if (item == null)
		{
			jsonLightOutputContext.WriterValidator.ValidateNullCollectionItem(expectedItemType);
			jsonLightOutputContext.JsonWriter.WriteValue((string)null);
		}
		else if (item is ODataEnumValue oDataEnumValue)
		{
			if (oDataEnumValue.Value == null)
			{
				jsonLightCollectionSerializer.WriteNullValue();
			}
			else
			{
				jsonLightCollectionSerializer.WritePrimitiveValue(oDataEnumValue.Value, (IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true));
			}
		}
		else
		{
			jsonLightCollectionSerializer.WritePrimitiveValue(item, expectedItemType);
		}
	}
}
