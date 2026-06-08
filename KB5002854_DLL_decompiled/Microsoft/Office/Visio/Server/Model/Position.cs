using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal struct Position : IPositionProvider
{
	private sealed class Comparer : IComparer<Position>
	{
		public int Compare(Position x, Position y)
		{
			return x.CompareTo(y);
		}
	}

	internal const int InvalidIndex = 65535;

	public static readonly Position Invalid = new Position(65535, 65535);

	public static readonly IComparer<Position> DefaultComparer = new Comparer();

	private readonly ushort group;

	private readonly ushort index;

	public int Group => group;

	public int Index => index;

	Position IPositionProvider.Position => this;

	internal Position(int group, int index)
	{
		ArgumentHelper.CheckUShort(group, "group");
		ArgumentHelper.CheckUShort(index, "index");
		this.group = (ushort)group;
		this.index = (ushort)index;
	}

	public static bool IsValid(Position position)
	{
		if (position.group != ushort.MaxValue)
		{
			return position.index != ushort.MaxValue;
		}
		return false;
	}

	public bool Equals(Position position)
	{
		if (group == position.group)
		{
			return index == position.index;
		}
		return false;
	}

	public int CompareTo(Position other)
	{
		checked
		{
			int num = group - other.group;
			if (num != 0)
			{
				return num;
			}
			return index - other.index;
		}
	}

	public override int GetHashCode()
	{
		return (group << 16) | index;
	}
}
