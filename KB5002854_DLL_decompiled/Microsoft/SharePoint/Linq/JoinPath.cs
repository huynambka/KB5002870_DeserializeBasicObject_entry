using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Linq;

internal class JoinPath
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct JoinPathEqualityComparer : IEqualityComparer<JoinPath>
	{
		public bool Equals(JoinPath x, JoinPath y)
		{
			return x.Equals(y);
		}

		public int GetHashCode(JoinPath obj)
		{
			return obj.GetHashCode();
		}
	}

	public static readonly JoinPathEqualityComparer Comparer = default(JoinPathEqualityComparer);

	public string Path
	{
		get
		{
			if (!(null == LeftJoin))
			{
				return LeftJoin.Path + LeftFieldName;
			}
			return LeftFieldName;
		}
	}

	public JoinPath LeftJoin { get; private set; }

	public JoinType JoinType { get; private set; }

	public string LeftFieldName { get; private set; }

	public string RightListName { get; private set; }

	public JoinPath(JoinType joinType, JoinPath leftJoinPath, string leftFieldName, string rightListName)
	{
		JoinType = joinType;
		LeftJoin = leftJoinPath;
		LeftFieldName = leftFieldName;
		RightListName = rightListName;
	}

	public JoinPath PrependJoinPath(JoinPath leftJoinPath)
	{
		JoinPath joinPath = new JoinPath(JoinType, LeftJoin, LeftFieldName, RightListName);
		JoinPath joinPath2 = joinPath;
		while (IsValidJoinPath(joinPath2.LeftJoin))
		{
			joinPath2 = joinPath2.LeftJoin;
		}
		joinPath2.LeftJoin = leftJoinPath;
		return joinPath;
	}

	public static bool IsValidJoinPath(JoinPath joinPath)
	{
		if (null != joinPath)
		{
			return !string.IsNullOrEmpty(joinPath.Path);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		JoinPath joinPath = obj as JoinPath;
		if (null == joinPath)
		{
			return false;
		}
		if (JoinType == joinPath.JoinType && LeftFieldName == joinPath.LeftFieldName && RightListName == joinPath.RightListName)
		{
			return LeftJoin == joinPath.LeftJoin;
		}
		return false;
	}

	public static bool operator ==(JoinPath joinPath1, JoinPath joinPath2)
	{
		return joinPath1?.Equals(joinPath2) ?? ((object)null == joinPath2);
	}

	public static bool operator !=(JoinPath joinPath1, JoinPath joinPath2)
	{
		return !(joinPath1 == joinPath2);
	}

	public override int GetHashCode()
	{
		return JoinType.GetHashCode() ^ LeftFieldName.GetHashCode() ^ RightListName.GetHashCode() ^ ((!(null == LeftJoin)) ? LeftJoin.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "<Join Type='{0}' ListAlias='{1}'><Eq><FieldRef{2} Name='{3}' RefType='ID'/><FieldRef List='{4}' Name='ID' /></Eq></Join>", JoinType, Path, (null != LeftJoin) ? (" List='" + LeftJoin.Path + "'") : string.Empty, LeftFieldName, Path);
	}
}
