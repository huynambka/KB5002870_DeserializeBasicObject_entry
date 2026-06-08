using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListManagedPropertiesPage : SchemaToolbarAdminPageBase, IListManagedPropertiesPage, IPostBackEventHandler
{
	protected ToolBarButton newPropertyButton;

	protected SPGridView ListManagedProperties;

	protected SPGridViewPager Pager;

	protected Label propertyCount;

	protected Label pageLevelErrorLabel;

	protected Label pagePropertyRangeLabel;

	protected TextBox managedPropertyTextBox;

	protected MenuItemTemplate editMapPropertyMenuItem;

	protected MenuItemTemplate deleteMenuItem;

	protected MenuItemTemplate aboutImplicitPropertyMenuItem;

	protected ImageButton btnDefaults;

	protected ImageButton previousButton;

	protected ImageButton nextButton;

	protected TextBox firstPropertyNameHiddenTextBox;

	protected TextBox lastPropertyNameHiddenTextBox;

	protected TextBox previousFirstPropertyNameHiddenTextBox;

	protected TextBox previousLastPropertyNameHiddenTextBox;

	protected TextBox firstPropertyNumberHiddenTextBox;

	protected TextBox lastPropertyNumberHiddenTextBox;

	protected TextBox traverseDirectionForwardHiddenTextBox;

	private ListManagedPropertiesPageHelper helper;

	SchemaManager IListManagedPropertiesPage.SchemaMgr => SchemaManager;

	TextBox IListManagedPropertiesPage.ManagedPropertyTextBox => managedPropertyTextBox;

	ToolBarButton IListManagedPropertiesPage.NewPropertyButton
	{
		get
		{
			return newPropertyButton;
		}
		set
		{
			newPropertyButton = value;
		}
	}

	TextBox IListManagedPropertiesPage.FirstPropertyNameHiddenTextBox => firstPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.LastPropertyNameHiddenTextBox => lastPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.PreviousFirstPropertyNameHiddenTextBox => previousFirstPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.PreviousLastPropertyNameHiddenTextBox => previousLastPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.FirstPropertyNumberHiddenTextBox => firstPropertyNumberHiddenTextBox;

	TextBox IListManagedPropertiesPage.LastPropertyNumberHiddenTextBox => lastPropertyNumberHiddenTextBox;

	TextBox IListManagedPropertiesPage.TraverseDirectionForwardHiddenTextBox => traverseDirectionForwardHiddenTextBox;

	ImageButton IListManagedPropertiesPage.PreviousButton => previousButton;

	ImageButton IListManagedPropertiesPage.NextButton => nextButton;

	SPGridView IListManagedPropertiesPage.ListManagedProperties
	{
		get
		{
			return ListManagedProperties;
		}
		set
		{
			ListManagedProperties = value;
		}
	}

	ToolBar IListManagedPropertiesPage.LinksToolBar => LinksToolBar;

	MenuItemTemplate IListManagedPropertiesPage.EditMapPropertyMenuItem
	{
		get
		{
			return editMapPropertyMenuItem;
		}
		set
		{
			editMapPropertyMenuItem = value;
		}
	}

	MenuItemTemplate IListManagedPropertiesPage.DeleteMenuItem
	{
		get
		{
			return deleteMenuItem;
		}
		set
		{
			deleteMenuItem = value;
		}
	}

	MenuItemTemplate IListManagedPropertiesPage.AboutImplicitPropertyMenuItem
	{
		get
		{
			return aboutImplicitPropertyMenuItem;
		}
		set
		{
			aboutImplicitPropertyMenuItem = value;
		}
	}

	ImageButton IListManagedPropertiesPage.BtnDefaults => btnDefaults;

	Label IListManagedPropertiesPage.PropertyCount
	{
		get
		{
			return propertyCount;
		}
		set
		{
			propertyCount = value;
		}
	}

	Label IListManagedPropertiesPage.PagePropertyRangeLabel
	{
		get
		{
			return pagePropertyRangeLabel;
		}
		set
		{
			pagePropertyRangeLabel = value;
		}
	}

	SPGridViewPager IListManagedPropertiesPage.Pager => Pager;

	Label IListManagedPropertiesPage.PageLevelErrorLabel
	{
		get
		{
			return pageLevelErrorLabel;
		}
		set
		{
			pageLevelErrorLabel = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		helper = new ListManagedPropertiesPageHelper(this, base.FormatPageUrl, _PageLevel);
		previousButton.Click += helper.PreviousButtonClicked;
		nextButton.Click += helper.NextButtonClicked;
		btnDefaults.Click += helper.SearchButtonClicked;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		helper.OnPreRender((Control)(object)this);
		SetActiveToolbar(SchemaUtilities.SchemaPageType.ManagedProperties);
		newPropertyButton.NavigateUrl = FormatPageUrl("managedproperty.aspx");
		string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_ManagedProperties_Label));
		pageHeader.Text = text;
		pageTitle.Text = text;
		SearchObjectLevel? pageLevel = _PageLevel;
		if (pageLevel.GetValueOrDefault() == SearchObjectLevel.SPWeb && pageLevel.HasValue)
		{
			((Control)(object)newPropertyButton).Visible = false;
			((Control)(object)deleteMenuItem).Visible = false;
			editMapPropertyMenuItem.ImageUrl = LayoutsPageBase.MakeImageUrl("blank.gif");
			editMapPropertyMenuItem.Text = StringResourceManager.GetString(LocStringId.ManagedPropertyList_Menu_ViewProperty_Text);
			editMapPropertyMenuItem.Title = StringResourceManager.GetString(LocStringId.ManagedPropertyList_Menu_ViewProperty_Text);
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		helper.RaisePostBackEvent(eventArgument);
	}
}
