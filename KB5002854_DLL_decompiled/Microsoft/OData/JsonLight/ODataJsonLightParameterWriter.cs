using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightParameterWriter : ODataParameterWriterCore
{
	private readonly ODataJsonLightOutputContext jsonLightOutputContext;

	private readonly ODataJsonLightValueSerializer jsonLightValueSerializer;

	internal ODataJsonLightParameterWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmOperation operation)
		: base(jsonLightOutputContext, operation)
	{
		this.jsonLightOutputContext = jsonLightOutputContext;
		jsonLightValueSerializer = new ODataJsonLightValueSerializer(this.jsonLightOutputContext);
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
		jsonLightValueSerializer.WritePayloadStart();
		jsonLightOutputContext.JsonWriter.StartObjectScope();
	}

	protected override void EndPayload()
	{
		jsonLightOutputContext.JsonWriter.EndObjectScope();
		jsonLightValueSerializer.WritePayloadEnd();
	}

	protected override void WriteValueParameter(string parameterName, object parameterValue, IEdmTypeReference expectedTypeReference)
	{
		jsonLightOutputContext.JsonWriter.WriteName(parameterName);
		if (parameterValue == null)
		{
			jsonLightOutputContext.JsonWriter.WriteValue((string)null);
		}
		else if (parameterValue is ODataEnumValue value)
		{
			jsonLightValueSerializer.WriteEnumValue(value, expectedTypeReference);
		}
		else
		{
			jsonLightValueSerializer.WritePrimitiveValue(parameterValue, expectedTypeReference);
		}
	}

	protected override ODataCollectionWriter CreateFormatCollectionWriter(string parameterName, IEdmTypeReference expectedItemType)
	{
		jsonLightOutputContext.JsonWriter.WriteName(parameterName);
		return new ODataJsonLightCollectionWriter(jsonLightOutputContext, expectedItemType, this);
	}

	protected override ODataWriter CreateFormatResourceWriter(string parameterName, IEdmTypeReference expectedItemType)
	{
		jsonLightOutputContext.JsonWriter.WriteName(parameterName);
		return new ODataJsonLightWriter(jsonLightOutputContext, null, null, writingResourceSet: false, writingParameter: true, writingDelta: false, this);
	}

	protected override ODataWriter CreateFormatResourceSetWriter(string parameterName, IEdmTypeReference expectedItemType)
	{
		jsonLightOutputContext.JsonWriter.WriteName(parameterName);
		return new ODataJsonLightWriter(jsonLightOutputContext, null, null, writingResourceSet: true, writingParameter: true, writingDelta: false, this);
	}
}
