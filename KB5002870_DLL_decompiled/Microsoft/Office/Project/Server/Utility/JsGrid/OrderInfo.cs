using System.Collections.Generic;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class OrderInfo
{
	public FieldOrderCollection SortInfo { get; private set; }

	public FieldOrderCollection GroupInfo { get; private set; }

	public OrderInfo(IEnumerable<string> sortColNames, IEnumerable<bool> sortColOrders, IEnumerable<string> groupColNames, IEnumerable<bool> groupColOrders)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_003e: Expected O, but got Unknown
		if (sortColNames != null)
		{
			SortInfo = ((sortColOrders != null) ? new FieldOrderCollection(sortColNames, sortColOrders) : new FieldOrderCollection(sortColNames));
		}
		if (groupColNames != null)
		{
			GroupInfo = ((groupColOrders != null) ? new FieldOrderCollection(groupColNames, groupColOrders) : new FieldOrderCollection(groupColNames));
		}
	}

	public OrderInfo(string sortColName, int isDescending, IEnumerable<string> groupColNames, IEnumerable<bool> groupColOrders)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(sortColName))
		{
			SortInfo = new FieldOrderCollection((IEnumerable<string>)new string[1] { sortColName }, (IEnumerable<bool>)new bool[1] { isDescending > 0 });
		}
		if (groupColNames != null)
		{
			GroupInfo = ((groupColOrders != null) ? new FieldOrderCollection(groupColNames, groupColOrders) : new FieldOrderCollection(groupColNames));
		}
	}

	public OrderInfo(FieldOrderCollection sortInfo, FieldOrderCollection groupInfo)
	{
		SortInfo = sortInfo;
		GroupInfo = groupInfo;
	}
}
