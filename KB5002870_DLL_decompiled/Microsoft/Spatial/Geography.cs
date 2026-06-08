using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class Geography : ISpatial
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

	protected Geography(CoordinateSystem coordinateSystem, SpatialImplementation creator)
	{
		Util.CheckArgumentNull(coordinateSystem, "coordinateSystem");
		Util.CheckArgumentNull(creator, "creator");
		this.coordinateSystem = coordinateSystem;
		this.creator = creator;
	}

	public virtual void SendTo(GeographyPipeline chain)
	{
		Util.CheckArgumentNull(chain, "chain");
		chain.SetCoordinateSystem(coordinateSystem);
	}

	internal static int ComputeHashCodeFor<T>(CoordinateSystem coords, IEnumerable<T> fields)
	{
		int hashCode = coords.GetHashCode();
		Func<int, T, int> func = (int current, T field) => (current * 397) ^ field.GetHashCode();
		return fields.Aggregate(hashCode, func);
	}

	internal bool? BaseEquals(Geography other)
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
