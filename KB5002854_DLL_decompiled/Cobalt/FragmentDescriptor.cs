using System;

namespace Cobalt;

public class FragmentDescriptor : IEquatable<FragmentDescriptor>
{
	public ulong DataElementSize { get; private set; }

	public Range FragmentRange { get; private set; }

	public FragmentDescriptor(ulong dataElementSize, Range fragmentRange)
	{
		if (fragmentRange.Max > dataElementSize)
		{
			throw new ErrorExceptionTag(23659924u, ErrorValue.FragmentInvalid);
		}
		DataElementSize = dataElementSize;
		FragmentRange = fragmentRange;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((FragmentDescriptor)right);
	}

	public bool Equals(FragmentDescriptor other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (DataElementSize == other.DataElementSize)
		{
			return FragmentRange.Equals(other.FragmentRange);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
