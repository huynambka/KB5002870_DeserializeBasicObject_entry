namespace Microsoft.Spatial;

internal sealed class WrappedGeoJsonWriter : GeoJsonWriterBase
{
	private readonly IGeoJsonWriter writer;

	public WrappedGeoJsonWriter(IGeoJsonWriter writer)
	{
		this.writer = writer;
	}

	protected override void StartObjectScope()
	{
		writer.StartObjectScope();
	}

	protected override void StartArrayScope()
	{
		writer.StartArrayScope();
	}

	protected override void AddPropertyName(string name)
	{
		writer.AddPropertyName(name);
	}

	protected override void AddValue(string value)
	{
		writer.AddValue(value);
	}

	protected override void AddValue(double value)
	{
		writer.AddValue(value);
	}

	protected override void EndArrayScope()
	{
		writer.EndArrayScope();
	}

	protected override void EndObjectScope()
	{
		writer.EndObjectScope();
	}
}
