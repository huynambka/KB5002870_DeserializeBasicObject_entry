using System;

namespace Cobalt;

public abstract class IndexEntryBase : IEquatable<IndexEntryBase>
{
	public abstract DataElementGraphNodeId NodeId { get; }

	public SerialNumber SerialNumber { get; private set; }

	protected IndexEntryBase(SerialNumber serialNumber)
	{
		SerialNumber = serialNumber;
	}

	public abstract bool Equals(IndexEntryBase other);

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((IndexEntryBase)obj);
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}
}
