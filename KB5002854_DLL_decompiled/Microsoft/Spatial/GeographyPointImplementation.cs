using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyPointImplementation : GeographyPoint
{
	private double latitude;

	private double longitude;

	private double? z;

	private double? m;

	public override double Latitude
	{
		get
		{
			if (IsEmpty)
			{
				throw new NotSupportedException(Strings.Point_AccessCoordinateWhenEmpty);
			}
			return latitude;
		}
	}

	public override double Longitude
	{
		get
		{
			if (IsEmpty)
			{
				throw new NotSupportedException(Strings.Point_AccessCoordinateWhenEmpty);
			}
			return longitude;
		}
	}

	public override bool IsEmpty => double.IsNaN(latitude);

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	public override double? Z => z;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	public override double? M => m;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "zvalue and mvalue are spelled correctly")]
	internal GeographyPointImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, double latitude, double longitude, double? zvalue, double? mvalue)
		: base(coordinateSystem, creator)
	{
		if (double.IsNaN(latitude) || double.IsInfinity(latitude))
		{
			throw new ArgumentException(Strings.InvalidPointCoordinate(latitude, "latitude"));
		}
		if (double.IsNaN(longitude) || double.IsInfinity(longitude))
		{
			throw new ArgumentException(Strings.InvalidPointCoordinate(longitude, "longitude"));
		}
		this.latitude = latitude;
		this.longitude = longitude;
		z = zvalue;
		m = mvalue;
	}

	internal GeographyPointImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
		latitude = double.NaN;
		longitude = double.NaN;
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.Point);
		if (!IsEmpty)
		{
			pipeline.BeginFigure(new GeographyPosition(latitude, longitude, z, m));
			pipeline.EndFigure();
		}
		pipeline.EndGeography();
	}
}
