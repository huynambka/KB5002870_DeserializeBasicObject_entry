using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public abstract class GeographyPoint : Geography
{
	public abstract double Latitude { get; }

	public abstract double Longitude { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z is meaningful")]
	public abstract double? Z { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "m is meaningful")]
	public abstract double? M { get; }

	protected GeographyPoint(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	public static GeographyPoint Create(double latitude, double longitude)
	{
		return Create(CoordinateSystem.DefaultGeography, latitude, longitude, null, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z is meaningful")]
	public static GeographyPoint Create(double latitude, double longitude, double? z)
	{
		return Create(CoordinateSystem.DefaultGeography, latitude, longitude, z, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	public static GeographyPoint Create(double latitude, double longitude, double? z, double? m)
	{
		return Create(CoordinateSystem.DefaultGeography, latitude, longitude, z, m);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "z and m are meaningful")]
	public static GeographyPoint Create(CoordinateSystem coordinateSystem, double latitude, double longitude, double? z, double? m)
	{
		SpatialBuilder spatialBuilder = SpatialBuilder.Create();
		GeographyPipeline geographyPipeline = spatialBuilder.GeographyPipeline;
		geographyPipeline.SetCoordinateSystem(coordinateSystem);
		geographyPipeline.BeginGeography(SpatialType.Point);
		geographyPipeline.BeginFigure(new GeographyPosition(latitude, longitude, z, m));
		geographyPipeline.EndFigure();
		geographyPipeline.EndGeography();
		return (GeographyPoint)spatialBuilder.ConstructedGeography;
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeographyPoint other)
	{
		bool? flag = BaseEquals(other);
		if (!flag.HasValue)
		{
			if (Latitude == other.Latitude && Longitude == other.Longitude && Z == other.Z)
			{
				return M == other.M;
			}
			return false;
		}
		return flag == true;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeographyPoint);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, new double[4]
		{
			IsEmpty ? 0.0 : Latitude,
			IsEmpty ? 0.0 : Longitude,
			Z ?? 0.0,
			M ?? 0.0
		});
	}
}
