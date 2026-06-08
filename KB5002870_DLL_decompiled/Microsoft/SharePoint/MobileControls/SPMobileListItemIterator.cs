using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileListItemIterator : SPMobileComponent
{
	private string m_QueryString = string.Empty;

	public override string DefaultTemplateName => SPMobileUtility.GetViewMode() switch
	{
		SPMobilePageViewMode.Simple => "MobileSimpleViewListItemIterator", 
		SPMobilePageViewMode.Detail => "MobileListItemIterator", 
		SPMobilePageViewMode.Thumbnail => "MobileThumbnailViewListItemIterator", 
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
			string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
			string text = SPMobileUtility.GetFilterValueQueryString();
			if (!string.IsNullOrEmpty(filterFieldQueryString) && !string.IsNullOrEmpty(text))
			{
				SPField fieldByInternalName = List.Fields.GetFieldByInternalName(filterFieldQueryString, bThrowException: false);
				if (fieldByInternalName is SPFieldBoolean)
				{
					if (SPUtility.StsCompareStrings(text, SPResource.GetString("Yes")))
					{
						text = "1";
					}
					else if (SPUtility.StsCompareStrings(text, SPResource.GetString("No")))
					{
						text = "0";
					}
				}
				string query = sPQuery.Query;
				string text2 = ((fieldByInternalName is SPFieldMultiLineText) ? "Note" : "Text");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Contains>");
				stringBuilder.Append("<FieldRef Name='" + SPHttpUtility.HtmlEncode(filterFieldQueryString) + "'/>");
				stringBuilder.Append("<Value Type='" + text2 + "'>" + SPHttpUtility.HtmlEncode(text) + "</Value>");
				stringBuilder.Append("</Contains>");
				string text3 = "<Where>";
				string text4 = "</Where>";
				if (query.IndexOf(text3, StringComparison.Ordinal) == -1)
				{
					query = text3 + stringBuilder.ToString() + text4 + query;
				}
				else
				{
					string text5 = query.Replace(text3, "<Where><And>" + stringBuilder.ToString());
					query = text5.Replace(text4, "</And></Where>");
				}
				sPQuery.Query = query;
			}
			return sPQuery;
		}
	}

	internal void InstantiateItemSeparator()
	{
		SPMobileUtility.InstantiateSeparatorTemplate(ListItemSeparatorTemplateName, Controls, weightless: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		bool flag = false;
		foreach (SPListItem item in QueryListItems())
		{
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
			}
		}
		if (!flag)
		{
			string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
			if (!string.IsNullOrEmpty(filterFieldQueryString))
			{
				Controls.Add(new Label
				{
					Text = SPResource.GetString("MobileNoItemWithFilterText")
				});
			}
		}
	}

	protected virtual SPListItemCollection QueryListItems()
	{
		return List.GetItems(ListItemQuery);
	}
}
