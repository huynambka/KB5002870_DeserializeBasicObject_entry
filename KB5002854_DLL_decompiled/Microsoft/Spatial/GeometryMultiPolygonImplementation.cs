using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeometryMultiPolygonImplementation : GeometryMultiPolygon
{
	private GeometryPolygon[] polygons;

	public override bool IsEmpty => polygons.Length == 0;

	public override ReadOnlyCollection<Geometry> Geometries => new ReadOnlyCollection<Geometry>(polygons);

	public override ReadOnlyCollection<GeometryPolygon> Polygons => new ReadOnlyCollection<GeometryPolygon>(polygons);

	internal GeometryMultiPolygonImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeometryPolygon[] polygons)
		: base(coordinateSystem, creator)
	{
		this.polygons = polygons;
	}

	internal GeometryMultiPolygonImplementation(SpatialImplementation creator, params GeometryPolygon[] polygons)
		: this(CoordinateSystem.DefaultGeometry, creator, polygons)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeometryPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeometry(SpatialType.MultiPolygon);
		for (int i = 0; i < polygons.Length; i++)
		{
			polygons[i].SendTo(pipeline);
		}
		pipeline.EndGeometry();
	}
}
