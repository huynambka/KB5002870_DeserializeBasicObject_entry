using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public abstract class GeometryPoint : Geometry
{
	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "X is meaningful")]
	public abstract double X { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "Y is meaningful")]
	public abstract double Y { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z is meaningful")]
	public abstract double? Z { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "m is meaningful")]
	public abstract double? M { get; }

	protected GeometryPoint(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x and y are meaningful")]
	public static GeometryPoint Create(double x, double y)
	{
		return Create(CoordinateSystem.DefaultGeometry, x, y, null, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y and z are meaningful")]
	public static GeometryPoint Create(double x, double y, double? z)
	{
		return Create(CoordinateSystem.DefaultGeometry, x, y, z, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z and m are meaningful")]
	public static GeometryPoint Create(double x, double y, double? z, double? m)
	{
		return Create(CoordinateSystem.DefaultGeometry, x, y, z, m);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z and m are meaningful")]
	public static GeometryPoint Create(CoordinateSystem coordinateSystem, double x, double y, double? z, double? m)
	{
		SpatialBuilder spatialBuilder = SpatialBuilder.Create();
		GeometryPipeline geometryPipeline = spatialBuilder.GeometryPipeline;
		geometryPipeline.SetCoordinateSystem(coordinateSystem);
		geometryPipeline.BeginGeometry(SpatialType.Point);
		geometryPipeline.BeginFigure(new GeometryPosition(x, y, z, m));
		geometryPipeline.EndFigure();
		geometryPipeline.EndGeometry();
		return (GeometryPoint)spatialBuilder.ConstructedGeometry;
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeometryPoint other)
	{
		bool? flag = BaseEquals(other);
		if (!flag.HasValue)
		{
			if (X == other.X && Y == other.Y && Z == other.Z)
			{
				return M == other.M;
			}
			return false;
		}
		return flag == true;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeometryPoint);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, new double[4]
		{
			IsEmpty ? 0.0 : X,
			IsEmpty ? 0.0 : Y,
			Z ?? 0.0,
			M ?? 0.0
		});
	}
}
