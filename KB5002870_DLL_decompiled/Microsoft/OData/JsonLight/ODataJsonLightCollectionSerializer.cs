using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightCollectionSerializer : ODataJsonLightValueSerializer
{
	private readonly bool writingTopLevelCollection;

	internal ODataJsonLightCollectionSerializer(ODataJsonLightOutputContext jsonLightOutputContext, bool writingTopLevelCollection)
		: base(jsonLightOutputContext, initContextUriBuilder: true)
	{
		this.writingTopLevelCollection = writingTopLevelCollection;
	}

	internal void WriteCollectionStart(ODataCollectionStart collectionStart, IEdmTypeReference itemTypeReference)
	{
		if (writingTopLevelCollection)
		{
			base.JsonWriter.StartObjectScope();
			WriteContextUriProperty(ODataPayloadKind.Collection, () => ODataContextUrlInfo.Create(collectionStart.SerializationInfo, itemTypeReference));
			if (collectionStart.Count.HasValue)
			{
				base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.count");
				base.JsonWriter.WriteValue(collectionStart.Count.Value);
			}
			if (collectionStart.NextPageLink != null)
			{
				base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.nextLink");
				base.JsonWriter.WriteValue(UriToString(collectionStart.NextPageLink));
			}
			base.JsonWriter.WriteValuePropertyName();
		}
		base.JsonWriter.StartArrayScope();
	}

	internal void WriteCollectionEnd()
	{
		base.JsonWriter.EndArrayScope();
		if (writingTopLevelCollection)
		{
			base.JsonWriter.EndObjectScope();
		}
	}
}
