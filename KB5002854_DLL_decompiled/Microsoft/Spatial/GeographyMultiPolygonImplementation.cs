using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyMultiPolygonImplementation : GeographyMultiPolygon
{
	private GeographyPolygon[] polygons;

	public override bool IsEmpty => polygons.Length == 0;

	public override ReadOnlyCollection<Geography> Geographies => new ReadOnlyCollection<Geography>(polygons);

	public override ReadOnlyCollection<GeographyPolygon> Polygons => new ReadOnlyCollection<GeographyPolygon>(polygons);

	internal GeographyMultiPolygonImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeographyPolygon[] polygons)
		: base(coordinateSystem, creator)
	{
		this.polygons = polygons;
	}

	internal GeographyMultiPolygonImplementation(SpatialImplementation creator, params GeographyPolygon[] polygons)
		: this(CoordinateSystem.DefaultGeography, creator, polygons)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.MultiPolygon);
		for (int i = 0; i < polygons.Length; i++)
		{
			polygons[i].SendTo(pipeline);
		}
		pipeline.EndGeography();
	}
}
