using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeometryMultiLineStringImplementation : GeometryMultiLineString
{
	private GeometryLineString[] lineStrings;

	public override bool IsEmpty => lineStrings.Length == 0;

	public override ReadOnlyCollection<Geometry> Geometries => new ReadOnlyCollection<Geometry>(lineStrings);

	public override ReadOnlyCollection<GeometryLineString> LineStrings => new ReadOnlyCollection<GeometryLineString>(lineStrings);

	internal GeometryMultiLineStringImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeometryLineString[] lineStrings)
		: base(coordinateSystem, creator)
	{
		this.lineStrings = lineStrings ?? new GeometryLineString[0];
	}

	internal GeometryMultiLineStringImplementation(SpatialImplementation creator, params GeometryLineString[] lineStrings)
		: this(CoordinateSystem.DefaultGeometry, creator, lineStrings)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeometryPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeometry(SpatialType.MultiLineString);
		for (int i = 0; i < lineStrings.Length; i++)
		{
			lineStrings[i].SendTo(pipeline);
		}
		pipeline.EndGeometry();
	}
}
