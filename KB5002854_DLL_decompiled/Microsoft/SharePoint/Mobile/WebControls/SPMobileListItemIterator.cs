using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileListItemIterator : SPMobileComponent
{
	private static SPListItemCollection ListItemAll = new SPListItemCollection();

	private static List<SPListItem> ListPageItems = new List<SPListItem>();

	private string m_QueryString = string.Empty;

	public override string DefaultTemplateName => (SPMobilePageViewMode)SPMobileUtility.GetViewMode() switch
	{
		SPMobilePageViewMode.Simple => "Adv_MobileSimpleViewListItemIterator", 
		SPMobilePageViewMode.Detail => "Adv_MobileListItemIterator", 
		SPMobilePageViewMode.Thumbnail => "Adv_MobileThumbnailViewListItemIterator", 
		_ => base.DefaultTemplateName, 
	};

	public virtual string ListItemSeparatorTemplateName { get; set; }

	protected int RowLimit => SPMobileUtility.GetRowLimit(Web);

	public virtual string QueryString
	{
		get
		{
			if (string.IsNullOrEmpty(m_QueryString) && View != null)
			{
				return View.Query;
			}
			return m_QueryString;
		}
		set
		{
			m_QueryString = value;
		}
	}

	internal virtual SPQuery ListItemQuery
	{
		get
		{
			SPQuery sPQuery = new SPQuery(View);
			sPQuery.RowLimit = (uint)RowLimit;
			if (List.RootFolderUrl != MobileContext.CurrentFolderUrl)
			{
				sPQuery.Folder = MobileContext.CurrentFolder;
			}
			return sPQuery;
		}
	}

	internal void InstantiateItemSeparator()
	{
		SPMobileUtility.InstantiateSeparatorTemplateAdv(ListItemSeparatorTemplateName, Controls);
	}

	internal static int GetListItemCount()
	{
		if (ListItemAll == null)
		{
			return 0;
		}
		return ListItemAll.Count;
	}

	internal static IEnumerable<SPListItem> GetPageItems()
	{
		return ListPageItems;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		bool flag = false;
		int num = 1;
		int? num2 = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "PageFirstRow");
		if (num2.HasValue)
		{
			num = num2.Value;
		}
		ListItemAll = QueryListItems();
		int count = ListItemAll.Count;
		ListPageItems.Clear();
		if (num < 0)
		{
			num = 1;
		}
		if (num > count)
		{
			num = count;
		}
		int num3 = num - 1;
		for (int i = num3; i >= 0 && i < count && i < num3 + 20; i++)
		{
			SPListItem item = ListItemAll[i];
			if (AllowView(item))
			{
				if (flag)
				{
					InstantiateItemSeparator();
				}
				else
				{
					flag = true;
				}
				TemplateName = DefaultTemplateName;
				SPMobileTemplateContainer sPMobileTemplateContainer = new SPMobileTemplateContainer();
				sPMobileTemplateContainer.Item = item;
				Template.InstantiateIn(sPMobileTemplateContainer);
				Controls.Add(sPMobileTemplateContainer);
				ListPageItems.Add(item);
			}
		}
	}

	protected virtual SPListItemCollection QueryListItems()
	{
		return List.GetItems(ListItemQuery);
	}
}
