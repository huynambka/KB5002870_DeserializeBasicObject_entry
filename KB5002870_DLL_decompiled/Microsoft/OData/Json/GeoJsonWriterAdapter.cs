using Microsoft.Spatial;

namespace Microsoft.OData.Json;

internal sealed class GeoJsonWriterAdapter : IGeoJsonWriter
{
	private readonly IJsonWriter writer;

	internal GeoJsonWriterAdapter(IJsonWriter writer)
	{
		this.writer = writer;
	}

	void IGeoJsonWriter.StartObjectScope()
	{
		writer.StartObjectScope();
	}

	void IGeoJsonWriter.EndObjectScope()
	{
		writer.EndObjectScope();
	}

	void IGeoJsonWriter.StartArrayScope()
	{
		writer.StartArrayScope();
	}

	void IGeoJsonWriter.EndArrayScope()
	{
		writer.EndArrayScope();
	}

	void IGeoJsonWriter.AddPropertyName(string name)
	{
		writer.WriteName(name);
	}

	void IGeoJsonWriter.AddValue(double value)
	{
		writer.WriteValue(value);
	}

	void IGeoJsonWriter.AddValue(string value)
	{
		writer.WriteValue(value);
	}
}
