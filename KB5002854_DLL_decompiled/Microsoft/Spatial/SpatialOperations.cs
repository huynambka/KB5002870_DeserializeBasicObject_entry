using System;

namespace Microsoft.Spatial;

public abstract class SpatialOperations
{
	public virtual double Distance(Geometry operand1, Geometry operand2)
	{
		throw new NotImplementedException();
	}

	public virtual double Distance(Geography operand1, Geography operand2)
	{
		throw new NotImplementedException();
	}

	public virtual double Length(Geometry operand)
	{
		throw new NotImplementedException();
	}

	public virtual double Length(Geography operand)
	{
		throw new NotImplementedException();
	}

	public virtual bool Intersects(Geometry operand1, Geometry operand2)
	{
		throw new NotImplementedException();
	}

	public virtual bool Intersects(Geography operand1, Geography operand2)
	{
		throw new NotImplementedException();
	}
}
