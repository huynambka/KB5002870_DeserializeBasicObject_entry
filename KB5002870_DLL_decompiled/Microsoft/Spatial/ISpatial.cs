namespace Microsoft.Spatial;

public interface ISpatial
{
	CoordinateSystem CoordinateSystem { get; }

	bool IsEmpty { get; }
}
