using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal struct PositionTreePath : ITreePath
{
	private sealed class Comparer : IComparer<PositionTreePath>
	{
		public int Compare(PositionTreePath x, PositionTreePath y)
		{
			return x.CompareTo(y);
		}
	}

	public static readonly PositionTreePath Empty = default(PositionTreePath);

	public static readonly IComparer<PositionTreePath> DefaultComparer = new Comparer();

	private Position position0;

	private Position position1;

	private Position position2;

	private byte length;

	public int Length => length;

	public Position this[int index]
	{
		get
		{
			return index switch
			{
				0 => position0, 
				1 => position1, 
				2 => position2, 
				_ => throw new ArgumentException(null, "index"), 
			};
		}
		internal set
		{
			switch (index)
			{
			case 0:
				position0 = value;
				break;
			case 1:
				position1 = value;
				break;
			case 2:
				position2 = value;
				break;
			default:
				throw new ArgumentException(null, "index");
			}
		}
	}

	object ITreePath.this[int index] => this[index];

	public PositionTreePath(Position position0)
	{
		this.position0 = position0;
		position1 = Position.Invalid;
		position2 = Position.Invalid;
		length = 1;
	}

	public PositionTreePath(Position position0, Position position1)
	{
		this.position0 = position0;
		this.position1 = position1;
		position2 = Position.Invalid;
		length = 2;
	}

	public PositionTreePath(Position position0, Position position1, Position position2)
	{
		this.position0 = position0;
		this.position1 = position1;
		this.position2 = position2;
		length = 3;
	}

	internal PositionTreePath(int length)
	{
		position0 = Position.Invalid;
		position1 = Position.Invalid;
		position2 = Position.Invalid;
		this.length = checked((byte)length);
	}

	public PositionTreePath Append(Position position)
	{
		return length switch
		{
			0 => new PositionTreePath(position), 
			1 => new PositionTreePath(position0, position), 
			2 => new PositionTreePath(position0, position1, position), 
			_ => throw new ArgumentException(null, "position"), 
		};
	}

	public PositionTreePath Trim(int treePathLength)
	{
		if (treePathLength > length)
		{
			throw new ArgumentException(null, "treePathLength");
		}
		return treePathLength switch
		{
			0 => Empty, 
			1 => new PositionTreePath(position0), 
			2 => new PositionTreePath(position0, position1), 
			3 => new PositionTreePath(position0, position1, position2), 
			_ => throw new InvalidOperationException(), 
		};
	}

	ITreePath ITreePath.Append(object item)
	{
		return Append((Position)item);
	}

	public int CompareTo(PositionTreePath other)
	{
		int num = checked(length - other.length);
		if (num != 0)
		{
			return num;
		}
		switch (length)
		{
		case 0:
			return 0;
		case 1:
			return position0.CompareTo(other.position0);
		case 2:
			num = position0.CompareTo(other.position0);
			if (num != 0)
			{
				return num;
			}
			return position1.CompareTo(other.position1);
		case 3:
			num = position0.CompareTo(other.position0);
			if (num != 0)
			{
				return num;
			}
			num = position1.CompareTo(other.position1);
			if (num != 0)
			{
				return num;
			}
			return position2.CompareTo(other.position2);
		default:
			throw new InvalidOperationException();
		}
	}

	public override int GetHashCode()
	{
		return position0.GetHashCode() ^ position1.GetHashCode() ^ position2.GetHashCode();
	}

	internal object[] GetItems()
	{
		return length switch
		{
			0 => new object[0], 
			1 => new object[1] { position0 }, 
			2 => new object[2] { position0, position1 }, 
			3 => new object[3] { position0, position1, position2 }, 
			_ => throw new InvalidOperationException(), 
		};
	}
}
