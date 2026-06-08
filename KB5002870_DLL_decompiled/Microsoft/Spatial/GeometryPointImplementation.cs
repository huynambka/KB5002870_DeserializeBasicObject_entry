using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeometryPointImplementation : GeometryPoint
{
	private double x;

	private double y;

	private double? z;

	private double? m;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "X is meaningful")]
	public override double X
	{
		get
		{
			if (IsEmpty)
			{
				throw new NotSupportedException(Strings.Point_AccessCoordinateWhenEmpty);
			}
			return x;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "Y is meaningful")]
	public override double Y
	{
		get
		{
			if (IsEmpty)
			{
				throw new NotSupportedException(Strings.Point_AccessCoordinateWhenEmpty);
			}
			return y;
		}
	}

	public override bool IsEmpty => double.IsNaN(x);

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	public override double? Z => z;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	public override double? M => m;

	internal GeometryPointImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
		x = double.NaN;
		y = double.NaN;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "zvalue and mvalue are spelled correctly")]
	internal GeometryPointImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, double x, double y, double? z, double? m)
		: base(coordinateSystem, creator)
	{
		if (double.IsNaN(x) || double.IsInfinity(x))
		{
			throw new ArgumentException(Strings.InvalidPointCoordinate(x, "x"));
		}
		if (double.IsNaN(y) || double.IsInfinity(y))
		{
			throw new ArgumentException(Strings.InvalidPointCoordinate(y, "y"));
		}
		this.x = x;
		this.y = y;
		this.z = z;
		this.m = m;
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeometryPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeometry(SpatialType.Point);
		if (!IsEmpty)
		{
			pipeline.BeginFigure(new GeometryPosition(x, y, z, m));
			pipeline.EndFigure();
		}
		pipeline.EndGeometry();
	}
}
