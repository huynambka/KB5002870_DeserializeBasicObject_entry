using System;
using System.ComponentModel;

namespace Microsoft.Office.Project.PWA.GridStructs;

[Serializable]
public struct XmlGridGroupColumn
{
	public static XmlGridGroupColumn Empty = default(XmlGridGroupColumn);

	public string datasrc;

	public ListSortDirection order;

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (datasrc == ((XmlGridGroupColumn)obj).datasrc)
		{
			return order == ((XmlGridGroupColumn)obj).order;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(XmlGridGroupColumn x, XmlGridGroupColumn y)
	{
		return x.Equals(y);
	}

	public static bool operator !=(XmlGridGroupColumn x, XmlGridGroupColumn y)
	{
		return !x.Equals(y);
	}
}
