using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Office.Project.PWA.StatusingLib;

namespace Microsoft.Office.Project.PWA.GridStructs;

public sealed class XmlGridRowComparer : IComparer<XmlGridRow>
{
	private string[] _sortcols;

	private short[] _sortdirs;

	public XmlGridRowComparer(XmlGridGroupColumn[] groupcols, XmlGridSortColumn[] sortcols)
	{
		_sortcols = new string[groupcols.Length + sortcols.Length];
		_sortdirs = new short[groupcols.Length + sortcols.Length];
		short num = 0;
		for (int i = 0; i < groupcols.Length; i++)
		{
			XmlGridGroupColumn xmlGridGroupColumn = groupcols[i];
			_sortdirs[num] = (short)((xmlGridGroupColumn.order == ListSortDirection.Ascending) ? 1 : (-1));
			_sortcols[num++] = xmlGridGroupColumn.datasrc;
		}
		for (int j = 0; j < sortcols.Length; j++)
		{
			XmlGridSortColumn xmlGridSortColumn = sortcols[j];
			_sortdirs[num] = (short)((xmlGridSortColumn.order == ListSortDirection.Ascending) ? 1 : (-1));
			_sortcols[num++] = xmlGridSortColumn.datasrc;
		}
	}

	private static bool IsNullValue(object val)
	{
		if (val != null)
		{
			return val == DBNull.Value;
		}
		return true;
	}

	private int CompareValues(object val1, object val2, short sortdir)
	{
		int num = 0;
		if (IsNullValue(val1) || IsNullValue(val2))
		{
			if (!IsNullValue(val1) || !IsNullValue(val2))
			{
				if (!IsNullValue(val1))
				{
					return sortdir;
				}
				return -1 * sortdir;
			}
			return 0;
		}
		if (val1 is string text && (num = text.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is int num2 && (num = num2.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is DateTime dateTime && (num = dateTime.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is bool flag && (num = flag.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is byte b && (num = b.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is double num3 && (num = num3.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is short num4 && (num = num4.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is decimal num5 && (num = num5.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		if (val1 is Guid guid && (num = guid.CompareTo(val2)) != 0)
		{
			return num * sortdir;
		}
		StatusingMultiValueField statusingMultiValueField = val1 as StatusingMultiValueField;
		StatusingMultiValueField statusingMultiValueField2 = val2 as StatusingMultiValueField;
		if (statusingMultiValueField != null && statusingMultiValueField2 != null)
		{
			for (int i = 0; i < statusingMultiValueField.Count && i < statusingMultiValueField2.Count; i++)
			{
				num = CompareValues(statusingMultiValueField[i], statusingMultiValueField2[i], sortdir);
				if (num != 0)
				{
					return num;
				}
			}
			if (statusingMultiValueField.Count != statusingMultiValueField2.Count)
			{
				return (statusingMultiValueField.Count - statusingMultiValueField2.Count) * sortdir;
			}
		}
		return num;
	}

	public int Compare(XmlGridRow x, XmlGridRow y)
	{
		if (x == null || y == null)
		{
			throw new ArgumentNullException();
		}
		if (x == y)
		{
			return 0;
		}
		int num = 0;
		for (short num2 = 0; num2 < _sortcols.Length; num2++)
		{
			object obj = x[_sortcols[num2]];
			object obj2 = y[_sortcols[num2]];
			if ((x.IsGroupHeader || y.IsGroupHeader) && (IsNullValue(obj) || IsNullValue(obj2)))
			{
				if (!IsNullValue(obj) || !IsNullValue(obj2))
				{
					if (!IsNullValue(obj))
					{
						return 1;
					}
					return -1;
				}
				return x.GroupOffset - y.GroupOffset;
			}
			num = CompareValues(obj, obj2, _sortdirs[num2]);
			if (num != 0)
			{
				return num;
			}
		}
		if (num != 0 || x.GroupOffset == y.GroupOffset)
		{
			return num;
		}
		return x.GroupOffset - y.GroupOffset;
	}

	public bool Equals(XmlGridRow x, XmlGridRow y)
	{
		if (x == null && y == null)
		{
			return true;
		}
		if (x == null || y == null)
		{
			return false;
		}
		string[] sortcols = _sortcols;
		foreach (string key in sortcols)
		{
			if (x[key] != y[key])
			{
				return false;
			}
		}
		return true;
	}

	public int GetHashCode(XmlGridRow obj)
	{
		if (obj == null || obj.RowID == null)
		{
			throw new ArgumentNullException();
		}
		return obj.RowID.GetHashCode();
	}
}
