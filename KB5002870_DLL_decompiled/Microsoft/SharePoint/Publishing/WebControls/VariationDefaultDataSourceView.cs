using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VariationDefaultDataSourceView : VariationDataSourceView
{
	public VariationDefaultDataSourceView(IDataSource owner, string name)
		: base(owner, name)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		return GetVariations(base.Filter);
	}

	internal static IEnumerable GetVariations(string filter)
	{
		string path = HttpContext.Current.Request.Path;
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedPage cachedPage = managerForContextSite.ObjectFactory.CreateListItemFromUrl(path, SPContext.Current.Web) as ICachedPage;
		string text = "";
		if (cachedPage != null)
		{
			text = cachedPage[FieldId.VariationGroupId] as string;
		}
		else
		{
			PublishingPage currentPage = GetCurrentPage();
			if (currentPage != null)
			{
				text = currentPage.VariationGroupId;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			SPSite site = SPContext.Current.Web.Site;
			return new VariationEnumerable(site, CommonUtilities.ConvertToAbsoluteUrl(path, site), text, filter);
		}
		return new VariationEnumerable();
	}

	private static PublishingPage GetCurrentPage()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		SPListItem listItem = context.ListItem;
		if (listItem != null)
		{
			try
			{
				return PublishingPage.GetPublishingPage(listItem);
			}
			catch (ArgumentException)
			{
			}
		}
		return null;
	}
}
