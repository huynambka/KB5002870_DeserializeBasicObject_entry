using System;
using System.Runtime.InteropServices;

namespace Cobalt.Base.Graphing;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct SingleRootId : IEquatable<SingleRootId>, IComparable<SingleRootId>
{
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
		return Equals((SingleRootId)right);
	}

	public bool Equals(SingleRootId other)
	{
		return true;
	}

	public int CompareTo(SingleRootId other)
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 1;
	}

	public static bool operator ==(SingleRootId compare1, SingleRootId compare2)
	{
		return true;
	}

	public static bool operator !=(SingleRootId compare1, SingleRootId compare2)
	{
		return false;
	}

	public override string ToString()
	{
		return "SingleRootId";
	}
}
