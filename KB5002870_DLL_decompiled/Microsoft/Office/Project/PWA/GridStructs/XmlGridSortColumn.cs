using System;
using System.ComponentModel;

namespace Microsoft.Office.Project.PWA.GridStructs;

[Serializable]
public struct XmlGridSortColumn
{
	public static XmlGridSortColumn Empty = default(XmlGridSortColumn);

	public string datasrc;

	public ListSortDirection order;

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (datasrc == ((XmlGridSortColumn)obj).datasrc)
		{
			return order == ((XmlGridSortColumn)obj).order;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(XmlGridSortColumn x, XmlGridSortColumn y)
	{
		return x.Equals(y);
	}

	public static bool operator !=(XmlGridSortColumn x, XmlGridSortColumn y)
	{
		return !x.Equals(y);
	}
}
