using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class JsonLightODataAnnotationWriter
{
	private static readonly int ODataAnnotationPrefixLength = "odata.".Length;

	private readonly IJsonWriter jsonWriter;

	private readonly bool enableWritingODataAnnotationWithoutPrefix;

	public JsonLightODataAnnotationWriter(IJsonWriter jsonWriter, bool enableWritingODataAnnotationWithoutPrefix)
	{
		this.jsonWriter = jsonWriter;
		this.enableWritingODataAnnotationWithoutPrefix = enableWritingODataAnnotationWithoutPrefix;
	}

	public void WriteODataTypeInstanceAnnotation(string typeName, bool writeRawValue = false)
	{
		WriteInstanceAnnotationName("odata.type");
		if (writeRawValue)
		{
			jsonWriter.WriteValue(typeName);
		}
		else
		{
			jsonWriter.WriteValue(PrefixTypeName(WriterUtils.RemoveEdmPrefixFromTypeName(typeName)));
		}
	}

	public void WriteODataTypePropertyAnnotation(string propertyName, string typeName)
	{
		WritePropertyAnnotationName(propertyName, "odata.type");
		jsonWriter.WriteValue(PrefixTypeName(WriterUtils.RemoveEdmPrefixFromTypeName(typeName)));
	}

	public void WritePropertyAnnotationName(string propertyName, string annotationName)
	{
		jsonWriter.WritePropertyAnnotationName(propertyName, SimplifyODataAnnotationName(annotationName));
	}

	public void WriteInstanceAnnotationName(string annotationName)
	{
		jsonWriter.WriteInstanceAnnotationName(SimplifyODataAnnotationName(annotationName));
	}

	private static string PrefixTypeName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return typeName;
		}
		return "#" + typeName;
	}

	private string SimplifyODataAnnotationName(string annotationName)
	{
		if (!enableWritingODataAnnotationWithoutPrefix)
		{
			return annotationName;
		}
		return annotationName.Substring(ODataAnnotationPrefixLength);
	}
}
