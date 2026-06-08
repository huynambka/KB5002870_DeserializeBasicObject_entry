using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal sealed class VariationEnumerable : IHierarchicalEnumerable, IEnumerable
{
	private SPSite site;

	private PublishingWeb area;

	private string pageUrl;

	private string pageVariationGroupId;

	private string filter;

	private VariationLabel currentLabel;

	internal VariationEnumerable()
	{
	}

	internal VariationEnumerable(SPSite site, PublishingWeb area, string filter)
	{
		this.site = site;
		this.area = area;
		this.filter = filter;
	}

	internal VariationEnumerable(SPSite site, string pageUrl, string variationGroupId, string filter)
	{
		this.site = site;
		this.pageUrl = pageUrl;
		pageVariationGroupId = variationGroupId;
		this.filter = filter;
	}

	internal VariationEnumerable(SPSite site, string filter, VariationLabel currentLabel)
	{
		this.site = site;
		this.filter = filter;
		this.currentLabel = currentLabel;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		ReadOnlyCollection<VariationLabel> spawnedLabels = null;
		if (site != null)
		{
			string siteUrl = site.Url;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(siteUrl, elevatedSite: true);
				variationSettings.Filter = filter;
				spawnedLabels = variationSettings.SpawnedLabels;
			});
			SortedList sortedList = null;
			if (area != null)
			{
				StringCollection variationPublishingWebUrls = area.VariationPublishingWebUrls;
				sortedList = new SortedList(new Comparer(new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)))));
				StringEnumerator enumerator = variationPublishingWebUrls.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						if (VariationSettings.CanUserAccessWeb(current))
						{
							VariationLinkNode variationLinkNode = new VariationLinkNode(current, spawnedLabels);
							if (!variationLinkNode.Name.Equals("UnknownLabel"))
							{
								sortedList.Add(variationLinkNode.Name, new VariationHierarchyData(variationLinkNode));
							}
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			else if (!string.IsNullOrEmpty(pageUrl) && spawnedLabels.Count > 0)
			{
				StringCollection groupedPageUrls = PublishingPage.GetGroupedPageUrls(siteUrl, pageUrl, pageVariationGroupId);
				sortedList = new SortedList(new Comparer(new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)))));
				StringEnumerator enumerator2 = groupedPageUrls.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current2 = enumerator2.Current;
						VariationLinkNode variationLinkNode2 = new VariationLinkNode(current2, spawnedLabels);
						if (!variationLinkNode2.Name.Equals("UnknownLabel"))
						{
							sortedList.Add(variationLinkNode2.Name, new VariationHierarchyData(variationLinkNode2));
						}
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable2)
					{
						disposable2.Dispose();
					}
				}
			}
			else if (area == null && string.IsNullOrEmpty(pageUrl) && site != null)
			{
				sortedList = new SortedList(new Comparer(new CultureInfo(Convert.ToInt32(CommonUtilities.GetCurrentUserOrWebCollationLCID(SPContext.Current.Web)))));
				foreach (VariationLabel item in spawnedLabels)
				{
					if (item.Title != currentLabel.Title && VariationSettings.CanUserAccessWeb(item.TopWebUrl))
					{
						VariationLinkNode variationLinkNode3 = new VariationLinkNode(item.TopWebUrl, spawnedLabels);
						if (!variationLinkNode3.Name.Equals("UnknownLabel"))
						{
							sortedList.Add(variationLinkNode3.Name, new VariationHierarchyData(variationLinkNode3));
						}
					}
				}
			}
			if (sortedList == null)
			{
				sortedList = new SortedList();
			}
			return sortedList.Values.GetEnumerator();
		}
		return new SortedList().GetEnumerator();
	}

	IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object currentNode)
	{
		return (IHierarchyData)currentNode;
	}
}
