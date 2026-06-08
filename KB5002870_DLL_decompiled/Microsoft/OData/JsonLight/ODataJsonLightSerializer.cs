using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal class ODataJsonLightSerializer : ODataSerializer
{
	protected readonly ODataContextUriBuilder ContextUriBuilder;

	private readonly ODataJsonLightOutputContext jsonLightOutputContext;

	private readonly SimpleLazy<JsonLightInstanceAnnotationWriter> instanceAnnotationWriter;

	private readonly SimpleLazy<JsonLightODataAnnotationWriter> odataAnnotationWriter;

	private bool allowRelativeUri;

	internal ODataJsonLightOutputContext JsonLightOutputContext => jsonLightOutputContext;

	internal IJsonWriter JsonWriter => jsonLightOutputContext.JsonWriter;

	internal JsonLightInstanceAnnotationWriter InstanceAnnotationWriter => instanceAnnotationWriter.Value;

	internal JsonLightODataAnnotationWriter ODataAnnotationWriter => odataAnnotationWriter.Value;

	internal ODataJsonLightSerializer(ODataJsonLightOutputContext jsonLightOutputContext, bool initContextUriBuilder = false)
		: base(jsonLightOutputContext)
	{
		ODataJsonLightSerializer oDataJsonLightSerializer = this;
		this.jsonLightOutputContext = jsonLightOutputContext;
		Func<JsonLightInstanceAnnotationWriter> factory = () => new JsonLightInstanceAnnotationWriter(new ODataJsonLightValueSerializer(jsonLightOutputContext), jsonLightOutputContext.TypeNameOracle);
		instanceAnnotationWriter = new SimpleLazy<JsonLightInstanceAnnotationWriter>(factory);
		odataAnnotationWriter = new SimpleLazy<JsonLightODataAnnotationWriter>(() => new JsonLightODataAnnotationWriter(jsonLightOutputContext.JsonWriter, oDataJsonLightSerializer.JsonLightOutputContext.ODataSimplifiedOptions.EnableWritingODataAnnotationWithoutPrefix));
		if (initContextUriBuilder)
		{
			ContextUriBuilder = jsonLightOutputContext.CreateContextUriBuilder();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "This method is an instance method for consistency with other formats.")]
	internal void WritePayloadStart()
	{
		ODataJsonWriterUtils.StartJsonPaddingIfRequired(JsonWriter, base.MessageWriterSettings);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "This method is an instance method for consistency with other formats.")]
	internal void WritePayloadEnd()
	{
		ODataJsonWriterUtils.EndJsonPaddingIfRequired(JsonWriter, base.MessageWriterSettings);
	}

	internal ODataContextUrlInfo WriteContextUriProperty(ODataPayloadKind payloadKind, Func<ODataContextUrlInfo> contextUrlInfoGen = null, ODataContextUrlInfo parentContextUrlInfo = null, string propertyName = null)
	{
		if (jsonLightOutputContext.ContextUrlLevel == ODataContextUrlLevel.None)
		{
			return null;
		}
		Uri uri = null;
		ODataContextUrlInfo oDataContextUrlInfo = null;
		if (contextUrlInfoGen != null)
		{
			oDataContextUrlInfo = contextUrlInfoGen();
		}
		if (jsonLightOutputContext.ContextUrlLevel == ODataContextUrlLevel.OnDemand && oDataContextUrlInfo != null && oDataContextUrlInfo.IsHiddenBy(parentContextUrlInfo))
		{
			return null;
		}
		uri = ContextUriBuilder.BuildContextUri(payloadKind, oDataContextUrlInfo);
		if (uri != null)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				ODataAnnotationWriter.WriteInstanceAnnotationName("odata.context");
			}
			else
			{
				ODataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.context");
			}
			JsonWriter.WritePrimitiveValue(uri.AbsoluteUri);
			allowRelativeUri = true;
			return oDataContextUrlInfo;
		}
		return null;
	}

	internal void WriteTopLevelPayload(Action payloadWriterAction)
	{
		WritePayloadStart();
		payloadWriterAction();
		WritePayloadEnd();
	}

	internal void WriteTopLevelError(ODataError error, bool includeDebugInformation)
	{
		WriteTopLevelPayload(delegate
		{
			ODataJsonWriterUtils.WriteError(JsonLightOutputContext.JsonWriter, InstanceAnnotationWriter.WriteInstanceAnnotationsForError, error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth, writingJsonLight: true);
		});
	}

	internal string UriToString(Uri uri)
	{
		Uri metadataDocumentUri = jsonLightOutputContext.MessageWriterSettings.MetadataDocumentUri;
		Uri uri2;
		if (jsonLightOutputContext.PayloadUriConverter != null)
		{
			uri2 = jsonLightOutputContext.PayloadUriConverter.ConvertPayloadUri(metadataDocumentUri, uri);
			if (uri2 != null)
			{
				return UriUtils.UriToString(uri2);
			}
		}
		uri2 = uri;
		if (!uri2.IsAbsoluteUri)
		{
			if (!allowRelativeUri)
			{
				if (metadataDocumentUri == null)
				{
					throw new ODataException(Strings.ODataJsonLightSerializer_RelativeUriUsedWithoutMetadataDocumentUriOrMetadata(UriUtils.UriToString(uri2)));
				}
				uri2 = UriUtils.UriToAbsoluteUri(metadataDocumentUri, uri);
			}
			else
			{
				uri2 = UriUtils.EnsureEscapedRelativeUri(uri2);
			}
		}
		return UriUtils.UriToString(uri2);
	}
}
