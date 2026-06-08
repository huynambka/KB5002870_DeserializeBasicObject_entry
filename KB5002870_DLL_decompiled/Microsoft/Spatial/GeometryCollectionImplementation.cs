using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeometryCollectionImplementation : GeometryCollection
{
	private Geometry[] geometryArray;

	public override bool IsEmpty => geometryArray.Length == 0;

	public override ReadOnlyCollection<Geometry> Geometries => new ReadOnlyCollection<Geometry>(geometryArray);

	internal GeometryCollectionImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params Geometry[] geometry)
		: base(coordinateSystem, creator)
	{
		geometryArray = geometry ?? new Geometry[0];
	}

	internal GeometryCollectionImplementation(SpatialImplementation creator, params Geometry[] geometry)
		: this(CoordinateSystem.DefaultGeometry, creator, geometry)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeometryPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeometry(SpatialType.Collection);
		for (int i = 0; i < geometryArray.Length; i++)
		{
			geometryArray[i].SendTo(pipeline);
		}
		pipeline.EndGeometry();
	}
}
