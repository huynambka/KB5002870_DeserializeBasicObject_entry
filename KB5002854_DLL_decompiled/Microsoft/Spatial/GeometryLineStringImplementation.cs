using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeometryLineStringImplementation : GeometryLineString
{
	private GeometryPoint[] points;

	public override bool IsEmpty => points.Length == 0;

	public override ReadOnlyCollection<GeometryPoint> Points => new ReadOnlyCollection<GeometryPoint>(points);

	internal GeometryLineStringImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeometryPoint[] points)
		: base(coordinateSystem, creator)
	{
		this.points = points ?? new GeometryPoint[0];
	}

	internal GeometryLineStringImplementation(SpatialImplementation creator, params GeometryPoint[] points)
		: this(CoordinateSystem.DefaultGeometry, creator, points)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeometryPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeometry(SpatialType.LineString);
		this.SendFigure(pipeline);
		pipeline.EndGeometry();
	}
}
