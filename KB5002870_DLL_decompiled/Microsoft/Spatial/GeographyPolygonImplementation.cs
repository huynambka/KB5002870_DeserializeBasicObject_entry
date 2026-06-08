using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyPolygonImplementation : GeographyPolygon
{
	private GeographyLineString[] rings;

	public override bool IsEmpty => rings.Length == 0;

	public override ReadOnlyCollection<GeographyLineString> Rings => new ReadOnlyCollection<GeographyLineString>(rings);

	internal GeographyPolygonImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeographyLineString[] rings)
		: base(coordinateSystem, creator)
	{
		this.rings = rings ?? new GeographyLineString[0];
	}

	internal GeographyPolygonImplementation(SpatialImplementation creator, params GeographyLineString[] rings)
		: this(CoordinateSystem.DefaultGeography, creator, rings)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.Polygon);
		for (int i = 0; i < rings.Length; i++)
		{
			rings[i].SendFigure(pipeline);
		}
		pipeline.EndGeography();
	}
}
