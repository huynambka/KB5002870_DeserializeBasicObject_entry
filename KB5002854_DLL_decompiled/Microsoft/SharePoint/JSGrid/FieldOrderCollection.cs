using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FieldOrderCollection : List<FieldOrder>
{
	public void AppendFromParallelArrays(IEnumerable<string> colNames, IEnumerable<bool> isDescending)
	{
		if (colNames == null || isDescending == null)
		{
			return;
		}
		List<string> list = new List<string>(colNames);
		List<bool> list2 = new List<bool>(isDescending);
		for (int i = 0; i < list.Count; i++)
		{
			if (!string.IsNullOrEmpty(list[i]))
			{
				Add(new FieldOrder(list[i], list2[i]));
			}
		}
	}

	public void AppendFromCollection(IEnumerable<string> colNames)
	{
		if (colNames == null)
		{
			return;
		}
		foreach (string colName in colNames)
		{
			Add(new FieldOrder(colName, isDescending: false));
		}
	}

	public FieldOrderCollection()
	{
	}

	public FieldOrderCollection(IEnumerable<string> col)
	{
		AppendFromCollection(col);
	}

	public FieldOrderCollection(IEnumerable<string> colNameArray, IEnumerable<bool> isDescendingArray)
	{
		AppendFromParallelArrays(colNameArray, isDescendingArray);
	}

	public FieldOrderCollection(IEnumerable<FieldOrder> collection)
		: base(collection)
	{
	}
}
