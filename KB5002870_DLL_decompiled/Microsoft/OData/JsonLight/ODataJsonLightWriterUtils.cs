using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal static class ODataJsonLightWriterUtils
{
	internal static void WriteValuePropertyName(this IJsonWriter jsonWriter)
	{
		jsonWriter.WriteName("value");
	}

	internal static void WritePropertyAnnotationName(this IJsonWriter jsonWriter, string propertyName, string annotationName)
	{
		jsonWriter.WriteName(propertyName + '@' + annotationName);
	}

	internal static void WriteInstanceAnnotationName(this IJsonWriter jsonWriter, string annotationName)
	{
		jsonWriter.WriteName('@' + annotationName);
	}
}
