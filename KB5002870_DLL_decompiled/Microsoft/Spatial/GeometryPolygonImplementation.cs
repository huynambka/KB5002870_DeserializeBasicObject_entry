using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeometryPolygonImplementation : GeometryPolygon
{
	private GeometryLineString[] rings;

	public override bool IsEmpty => rings.Length == 0;

	public override ReadOnlyCollection<GeometryLineString> Rings => new ReadOnlyCollection<GeometryLineString>(rings);

	internal GeometryPolygonImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeometryLineString[] rings)
		: base(coordinateSystem, creator)
	{
		this.rings = rings ?? new GeometryLineString[0];
	}

	internal GeometryPolygonImplementation(SpatialImplementation creator, params GeometryLineString[] rings)
		: this(CoordinateSystem.DefaultGeometry, creator, rings)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeometryPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeometry(SpatialType.Polygon);
		for (int i = 0; i < rings.Length; i++)
		{
			rings[i].SendFigure(pipeline);
		}
		pipeline.EndGeometry();
	}
}
