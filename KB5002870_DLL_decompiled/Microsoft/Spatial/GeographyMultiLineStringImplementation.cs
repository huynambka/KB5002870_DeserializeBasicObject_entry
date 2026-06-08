using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyMultiLineStringImplementation : GeographyMultiLineString
{
	private GeographyLineString[] lineStrings;

	public override bool IsEmpty => lineStrings.Length == 0;

	public override ReadOnlyCollection<Geography> Geographies => new ReadOnlyCollection<Geography>(lineStrings);

	public override ReadOnlyCollection<GeographyLineString> LineStrings => new ReadOnlyCollection<GeographyLineString>(lineStrings);

	internal GeographyMultiLineStringImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeographyLineString[] lineStrings)
		: base(coordinateSystem, creator)
	{
		this.lineStrings = lineStrings ?? new GeographyLineString[0];
	}

	internal GeographyMultiLineStringImplementation(SpatialImplementation creator, params GeographyLineString[] lineStrings)
		: this(CoordinateSystem.DefaultGeography, creator, lineStrings)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.MultiLineString);
		for (int i = 0; i < lineStrings.Length; i++)
		{
			lineStrings[i].SendTo(pipeline);
		}
		pipeline.EndGeography();
	}
}
