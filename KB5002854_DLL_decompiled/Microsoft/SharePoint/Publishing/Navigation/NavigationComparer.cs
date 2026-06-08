using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class NavigationComparer : IComparer<PortalSiteMapNode>
{
	private OrderingMethod ordering;

	private AutomaticSortingMethod method;

	private bool ascending;

	private int lcid;

	public NavigationComparer(OrderingMethod ordering, AutomaticSortingMethod method, bool ascending, int lcid)
	{
		this.ordering = ordering;
		this.method = method;
		this.ascending = ascending;
		this.lcid = lcid;
	}

	public void SortNavigationNodes(List<PortalSiteMapNode> nodes)
	{
		if (nodes == null || ordering == OrderingMethod.Manual)
		{
			return;
		}
		List<PortalSiteMapNode> list = new List<PortalSiteMapNode>();
		checked
		{
			for (int num = nodes.Count - 1; num >= 0; num--)
			{
				if (nodes[num] != null && nodes[num].Type == NodeTypes.Page)
				{
					list.Add(nodes[num]);
					nodes.RemoveAt(num);
				}
			}
			if (ordering == OrderingMethod.Automatic)
			{
				nodes.Sort(this);
			}
			list.Sort(this);
			foreach (PortalSiteMapNode item in list)
			{
				nodes.Add(item);
			}
		}
	}

	public void SortNavigationNodesDeprecated(List<PortalSiteMapNode> nodes)
	{
		if (nodes == null || ordering == OrderingMethod.Manual)
		{
			return;
		}
		List<PortalSiteMapNode> list = new List<PortalSiteMapNode>();
		if (ordering == OrderingMethod.Automatic)
		{
			nodes.Sort(this);
		}
		checked
		{
			for (int num = nodes.Count - 1; num >= 0; num--)
			{
				if (nodes[num] != null && nodes[num].Type == NodeTypes.Page)
				{
					list.Add(nodes[num]);
					nodes.RemoveAt(num);
				}
			}
			if (ordering == OrderingMethod.ManualWithAutomaticPageSorting)
			{
				list.Sort(this);
			}
			foreach (PortalSiteMapNode item in list)
			{
				nodes.Add(item);
			}
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public int Compare(PortalSiteMapNode x, PortalSiteMapNode y)
	{
		int num = CompareProperties(x, y);
		if (!ascending)
		{
			num = checked(-num);
		}
		return num;
	}

	public int CompareProperties(PortalSiteMapNode x, PortalSiteMapNode y)
	{
		return method switch
		{
			AutomaticSortingMethod.Title => CompareTitles(x, y, lcid), 
			AutomaticSortingMethod.CreatedDate => CompareCreatedDates(x, y, lcid), 
			AutomaticSortingMethod.LastModifiedDate => CompareModifiedDates(x, y, lcid), 
			_ => 0, 
		};
	}

	private static int CompareTitles(PortalSiteMapNode x, PortalSiteMapNode y, int lcid)
	{
		return string.Compare(x.Title, y.Title, ignoreCase: true, CultureInfo.GetCultureInfo(lcid));
	}

	private static int CompareCreatedDates(PortalSiteMapNode x, PortalSiteMapNode y, int lcid)
	{
		int num = DateTime.Compare(x.CreatedDate, y.CreatedDate);
		if (num == 0)
		{
			num = CompareTitles(x, y, lcid);
		}
		return num;
	}

	private static int CompareModifiedDates(PortalSiteMapNode x, PortalSiteMapNode y, int lcid)
	{
		int num = DateTime.Compare(x.LastModifiedDate, y.LastModifiedDate);
		if (num == 0)
		{
			num = CompareTitles(x, y, lcid);
		}
		return num;
	}
}
