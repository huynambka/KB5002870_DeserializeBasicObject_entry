using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyMultiPointImplementation : GeographyMultiPoint
{
	private GeographyPoint[] points;

	public override bool IsEmpty => points.Length == 0;

	public override ReadOnlyCollection<Geography> Geographies => new ReadOnlyCollection<Geography>(points);

	public override ReadOnlyCollection<GeographyPoint> Points => new ReadOnlyCollection<GeographyPoint>(points);

	internal GeographyMultiPointImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params GeographyPoint[] points)
		: base(coordinateSystem, creator)
	{
		this.points = points ?? new GeographyPoint[0];
	}

	internal GeographyMultiPointImplementation(SpatialImplementation creator, params GeographyPoint[] points)
		: this(CoordinateSystem.DefaultGeography, creator, points)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.MultiPoint);
		for (int i = 0; i < points.Length; i++)
		{
			points[i].SendTo(pipeline);
		}
		pipeline.EndGeography();
	}
}
