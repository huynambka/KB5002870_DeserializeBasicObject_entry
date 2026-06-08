using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyFullGlobeImplementation : GeographyFullGlobe
{
	public override bool IsEmpty => false;

	internal GeographyFullGlobeImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	internal GeographyFullGlobeImplementation(SpatialImplementation creator)
		: this(CoordinateSystem.DefaultGeography, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.FullGlobe);
		pipeline.EndGeography();
	}
}
