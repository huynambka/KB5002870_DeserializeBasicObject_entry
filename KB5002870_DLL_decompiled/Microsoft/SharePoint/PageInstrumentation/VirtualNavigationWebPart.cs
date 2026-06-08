using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Microsoft.SharePoint.PageInstrumentation;

internal abstract class VirtualNavigationWebPart
{
	public enum NavigationDirection
	{
		TopNavigation,
		LeftNavigation,
		Other
	}

	private Guid DefaultListId = new Guid("3CB4AAAB-8799-4c15-99A2-031C672FFC4F");

	private string DefaultListType = "Menu";

	protected static readonly string TopNavigationWebPartId = "2AC7AE1A-3395-475a-A73A-1E0ECF21DA50";

	protected static readonly string LeftNavigationWebPartId = "7B4BAE1E-32F3-4a9c-8240-73F1F6C545E5";

	private static readonly Dictionary<int, string> KeyToIdMapping = new Dictionary<int, string>
	{
		{ 1002, TopNavigationWebPartId },
		{ 1025, LeftNavigationWebPartId }
	};

	public abstract string Id { get; }

	public abstract string Name { get; }

	public abstract NavigationDirection Direction { get; }

	public virtual string ListType => DefaultListType;

	public virtual Guid ListId => DefaultListId;

	public PageImpressionManager PageImpressionManager { get; protected set; }

	public PageImpressionWebPart PageImpressionWebPart { get; private set; }

	public static bool ProvisionInstance(string startingNode, Page page, out VirtualNavigationWebPart instance)
	{
		instance = null;
		if (string.IsNullOrEmpty(startingNode) || !startingNode.StartsWith("sid:", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!int.TryParse(startingNode.Substring(4), out var result))
		{
			return false;
		}
		if (!KeyToIdMapping.TryGetValue(result, out var _))
		{
			return false;
		}
		if (page == null)
		{
			return false;
		}
		PageImpressionManager current = PageImpressionManager.GetCurrent(page);
		if (current == null || current.Page == null)
		{
			return false;
		}
		if (result == 1002)
		{
			instance = new TopVirtualNavigationWebPart(current);
		}
		else
		{
			instance = new LeftVirtualNavigationWebPart(current);
		}
		if (instance == null)
		{
			return false;
		}
		PageImpressionWebPart pageImpressionWebPart = current.Page.AddWebPart(instance.Id, instance.GetType().Name);
		instance.RegisterPageImpressionWebPart(pageImpressionWebPart);
		return true;
	}

	internal bool RegisterPageImpressionWebPart(PageImpressionWebPart pageImpressionWebPart)
	{
		if (pageImpressionWebPart == null)
		{
			return false;
		}
		PageImpressionWebPart = pageImpressionWebPart;
		return true;
	}

	internal PageImpressionList AddList()
	{
		if (PageImpressionWebPart == null)
		{
			return null;
		}
		PageImpressionList pageImpressionList = PageImpressionWebPart.AddList(ListId, trackReferenceToClickInfoMap: false);
		pageImpressionList.ListType = ListType;
		return pageImpressionList;
	}
}
