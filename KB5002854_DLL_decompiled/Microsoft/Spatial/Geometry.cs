namespace Microsoft.Spatial;

public abstract class Geometry : ISpatial
{
	private SpatialImplementation creator;

	private CoordinateSystem coordinateSystem;

	public CoordinateSystem CoordinateSystem
	{
		get
		{
			return coordinateSystem;
		}
		internal set
		{
			coordinateSystem = value;
		}
	}

	public abstract bool IsEmpty { get; }

	internal SpatialImplementation Creator
	{
		get
		{
			return creator;
		}
		set
		{
			creator = value;
		}
	}

	protected Geometry(CoordinateSystem coordinateSystem, SpatialImplementation creator)
	{
		Util.CheckArgumentNull(coordinateSystem, "coordinateSystem");
		Util.CheckArgumentNull(creator, "creator");
		this.coordinateSystem = coordinateSystem;
		this.creator = creator;
	}

	public virtual void SendTo(GeometryPipeline chain)
	{
		Util.CheckArgumentNull(chain, "chain");
		chain.SetCoordinateSystem(coordinateSystem);
	}

	internal bool? BaseEquals(Geometry other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (!coordinateSystem.Equals(other.coordinateSystem))
		{
			return false;
		}
		if (IsEmpty || other.IsEmpty)
		{
			return IsEmpty && other.IsEmpty;
		}
		return null;
	}
}
