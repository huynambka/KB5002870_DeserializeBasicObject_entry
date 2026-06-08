using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightPayloadKindDetectionDeserializer : ODataJsonLightPropertyAndValueDeserializer
{
	internal ODataJsonLightPayloadKindDetectionDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
	}

	internal IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataPayloadKindDetectionInfo detectionInfo)
	{
		base.JsonReader.DisableInStreamErrorDetection = true;
		try
		{
			ReadPayloadStart(ODataPayloadKind.Unsupported, null, isReadingNestedPayload: false, allowEmptyPayload: false);
			return DetectPayloadKindImplementation(detectionInfo);
		}
		catch (ODataException)
		{
			return Enumerable.Empty<ODataPayloadKind>();
		}
		finally
		{
			base.JsonReader.DisableInStreamErrorDetection = false;
		}
	}

	internal Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataPayloadKindDetectionInfo detectionInfo)
	{
		base.JsonReader.DisableInStreamErrorDetection = true;
		return ReadPayloadStartAsync(ODataPayloadKind.Unsupported, null, isReadingNestedPayload: false, allowEmptyPayload: false).FollowOnSuccessWith((Task t) => DetectPayloadKindImplementation(detectionInfo)).FollowOnFaultAndCatchExceptionWith((ODataException t) => Enumerable.Empty<ODataPayloadKind>()).FollowAlwaysWith(delegate
		{
			base.JsonReader.DisableInStreamErrorDetection = false;
		});
	}

	private IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(ODataPayloadKindDetectionInfo detectionInfo)
	{
		if (base.ContextUriParseResult != null)
		{
			return base.ContextUriParseResult.DetectedPayloadKinds;
		}
		ODataError error = null;
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			string text = base.JsonReader.ReadPropertyName();
			if (!ODataJsonLightDeserializer.TryParsePropertyAnnotation(text, out var _, out var _))
			{
				if (ODataJsonLightReaderUtils.IsAnnotationProperty(text))
				{
					if (text != null && text.StartsWith('@' + "odata.", StringComparison.Ordinal))
					{
						return Enumerable.Empty<ODataPayloadKind>();
					}
					base.JsonReader.SkipValue();
					continue;
				}
				if (string.CompareOrdinal("error", text) == 0)
				{
					if (error != null || !base.JsonReader.StartBufferingAndTryToReadInStreamErrorPropertyValue(out error))
					{
						return Enumerable.Empty<ODataPayloadKind>();
					}
					base.JsonReader.SkipValue();
					continue;
				}
				return Enumerable.Empty<ODataPayloadKind>();
			}
			return Enumerable.Empty<ODataPayloadKind>();
		}
		if (error == null)
		{
			return Enumerable.Empty<ODataPayloadKind>();
		}
		return new ODataPayloadKind[1] { ODataPayloadKind.Error };
	}
}
