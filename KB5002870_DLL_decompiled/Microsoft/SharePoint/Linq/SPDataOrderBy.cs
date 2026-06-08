using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Linq;

internal class SPDataOrderBy
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct SPDataOrderByEqualityComparer : IEqualityComparer<SPDataOrderBy>
	{
		public bool Equals(SPDataOrderBy x, SPDataOrderBy y)
		{
			return x.Equals(y);
		}

		public int GetHashCode(SPDataOrderBy obj)
		{
			return obj.GetHashCode();
		}
	}

	public static readonly SPDataOrderByEqualityComparer Comparer = default(SPDataOrderByEqualityComparer);

	public bool Descending { get; set; }

	public FieldRef Field { get; set; }

	public SPDataOrderBy(FieldRef field, bool descending)
	{
		Descending = descending;
		Field = field;
	}

	public override bool Equals(object obj)
	{
		SPDataOrderBy sPDataOrderBy = obj as SPDataOrderBy;
		if (null == sPDataOrderBy)
		{
			return false;
		}
		if (Descending == sPDataOrderBy.Descending)
		{
			return Field == sPDataOrderBy.Field;
		}
		return false;
	}

	public static bool operator ==(SPDataOrderBy orderBy1, SPDataOrderBy orderBy2)
	{
		return orderBy1?.Equals(orderBy2) ?? ((object)null == orderBy2);
	}

	public static bool operator !=(SPDataOrderBy orderBy1, SPDataOrderBy orderBy2)
	{
		return !(orderBy1 == orderBy2);
	}

	public override int GetHashCode()
	{
		return Descending.GetHashCode() ^ Field.GetHashCode();
	}
}
