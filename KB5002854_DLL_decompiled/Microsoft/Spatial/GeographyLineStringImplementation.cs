using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyLineStringImplementation : GeographyLineString
{
	private GeographyPoint[] points;

	public override bool IsEmpty => points.Length == 0;

	public override ReadOnlyCollection<GeographyPoint> Points => new ReadOnlyCollection<GeographyPoint>(points);

	internal GeographyLineStringImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeographyPoint[] points)
		: base(coordinateSystem, creator)
	{
		this.points = points ?? new GeographyPoint[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.LineString);
		this.SendFigure(pipeline);
		pipeline.EndGeography();
	}
}
