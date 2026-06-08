using System;
using System.Web;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

internal static class MyTasksDashboardNavigationUtilities
{
	internal static bool DoesUrlContainTasksDashboardPage(string url)
	{
		if (!url.EndsWith("RecentlyAssigned.aspx", StringComparison.OrdinalIgnoreCase) && !url.EndsWith("AllTasks.aspx", StringComparison.OrdinalIgnoreCase) && !url.EndsWith("CompletedTasks.aspx", StringComparison.OrdinalIgnoreCase))
		{
			return url.EndsWith("Highlights.aspx", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static bool IsOnTasksPage(SPWeb web)
	{
		if (web == null || HttpContext.Current == null)
		{
			return false;
		}
		if (!(HttpContext.Current.Handler is IPersonalPage))
		{
			return false;
		}
		string path = HttpContext.Current.Request.Path;
		string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(path);
		return DoesUrlContainTasksDashboardPage(serverRelativeUrlFromUrl);
	}

	internal static SiteMapNode GetTasksNode(SPWeb web, SiteMapNode node)
	{
		if (node == null)
		{
			return null;
		}
		if (IsSiteMapNodeTasksNode(web, node))
		{
			return node;
		}
		if (node.HasChildNodes)
		{
			foreach (SiteMapNode childNode in node.ChildNodes)
			{
				SiteMapNode tasksNode = GetTasksNode(web, childNode);
				if (tasksNode != null)
				{
					return tasksNode;
				}
			}
		}
		return null;
	}

	private static bool IsSiteMapNodeTasksNode(SPWeb web, SiteMapNode node)
	{
		if (node != null)
		{
			SPNavigationNode nodeByUrl = web.Navigation.GetNodeByUrl(node.Url);
			if (nodeByUrl != null && nodeByUrl.Properties.Contains("MyTasksDashboardQuickLaunch"))
			{
				return true;
			}
		}
		return false;
	}
}
