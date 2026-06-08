using System;
using System.Globalization;
using System.Security.Permissions;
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
public sealed class SPMobileCategoryPicker : SPMobileComponent
{
	private SPMobileSafeSelectionList m_CategorySelectionListControl;

	internal string TargetCategory => MoblogUtility.GetCategory();

	private SPListItemCollection CategoriesListItems
	{
		get
		{
			SPList categoriesList = MoblogUtility.GetCategoriesList(MobileContext);
			if (categoriesList == null)
			{
				return null;
			}
			int rowLimit = SPMobileUtility.GetRowLimit(Web);
			string text = "<FieldRef Name='Title'/>";
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = (uint)rowLimit;
			sPQuery.ViewFields = text;
			sPQuery.Query = "<OrderBy>" + text + "</OrderBy>";
			return categoriesList.GetItems(sPQuery);
		}
	}

	internal string AllCategoriesText => SPResource.GetString("MobileAllCategoriesText");

	internal string AllCategoriesValue
	{
		get
		{
			int num = -1;
			return Convert.ToString(num, CultureInfo.InvariantCulture);
		}
	}

	private MobileListItem AllCategoriesItem => new MobileListItem(AllCategoriesText, AllCategoriesValue);

	internal SPMobileSafeSelectionList CategorySelectionListControl
	{
		get
		{
			if (m_CategorySelectionListControl == null)
			{
				m_CategorySelectionListControl = new SPMobileSafeSelectionList();
				m_CategorySelectionListControl.BreakAfter = BreakAfter;
			}
			return m_CategorySelectionListControl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		CategorySelectionListControl.Items.Clear();
		foreach (SPListItem categoriesListItem in CategoriesListItems)
		{
			if (!AllCategoriesText.Equals(categoriesListItem.Title))
			{
				MobileListItem mobileListItem = new MobileListItem();
				mobileListItem.Text = GetEllipsisString(categoriesListItem.Title);
				mobileListItem.Value = Convert.ToString(mobileListItem.ID, CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(TargetCategory))
				{
					mobileListItem.Selected = TargetCategory.Equals(mobileListItem.Text);
				}
				CategorySelectionListControl.Items.Add(mobileListItem);
			}
		}
		CategorySelectionListControl.Items.Insert(0, AllCategoriesItem);
		Controls.Add(CategorySelectionListControl);
	}
}
