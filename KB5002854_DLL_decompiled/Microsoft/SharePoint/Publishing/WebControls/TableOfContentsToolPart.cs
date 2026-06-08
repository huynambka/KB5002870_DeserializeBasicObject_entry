using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TableOfContentsToolPart : BaseTableOfContentsToolPart
{
	private CheckBox showPagesCheckBox;

	private CheckBox includeHiddenPagesCheckBox;

	private CheckBox includeHiddenWebsCheckBox;

	private RadioButton sortNavigationRadio;

	private RadioButton sortCustomRadio;

	private DropDownList sortWebsByDropDown;

	private DropDownList sortWebsByDirectionDropDown;

	private DropDownList sortPagesByDropDown;

	private DropDownList sortPagesByDirectionDropDown;

	private string pagesLabelText = Resources.GetString("PagesLabelText");

	private string sortWebsByLabelText = Resources.GetString("SortWebsByLabelText");

	private string sortPagesByLabelText = Resources.GetString("SortPagesByLabelText");

	private string sortDirectionLabelText = Resources.GetString("SortDirectionLabelText");

	private string showContentsNavigationRadioButtonText = Resources.GetString("ShowContentsNavigationRadioButtonText");

	private string showContentsCustomRadioButtonText = Resources.GetString("ShowContentsCustomRadioButtonText");

	private string sortDirectionAscendingDropdownText = Resources.GetString("SortDirectionAscendingDropdownText");

	private string sortDirectionDescendingDropdownText = Resources.GetString("SortDirectionDescendingDropdownText");

	private string sortByTitleDropdownText = Resources.GetString("SortByTitleDropdownText");

	private string sortByCreationDateDropdownText = Resources.GetString("SortByCreationDateDropdownText");

	private string sortByLastModifiedDateDropdownText = Resources.GetString("SortByLastModifiedDateDropdownText");

	private string includeHiddenPagesText = Resources.GetString("TocToolPartIncludeHiddenPages");

	private string includeHiddenWebsText = Resources.GetString("TocToolPartIncludeHiddenWebs");

	private static void ReportWebUrlInputError(Exception e, string webUrl)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		string serverRelativeUrl = web.ServerRelativeUrl;
		string text = ((e != null) ? e.StackTrace : "*no exception available*");
		ULS.SendTraceTag(930036067u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TOC Toolpart: Invalid site url entered: {0}.  Stack Trace: {1}", webUrl, text);
		throw new WebPartPageUserException(Resources.GetFormattedString("SiteUrlInputError", serverRelativeUrl));
	}

	private static void ValidateWebUrl(string webUrl)
	{
		//IL_0029: Expected O, but got Unknown
		SPSite site = SPContext.Current.Site;
		SPWeb val = null;
		try
		{
			val = site.OpenWeb(webUrl);
			_ = val.IsRootWeb;
		}
		catch (ArgumentException e)
		{
			ReportWebUrlInputError(e, webUrl);
		}
		catch (SPException ex)
		{
			SPException e2 = ex;
			ReportWebUrlInputError((Exception)(object)e2, webUrl);
		}
		catch (FileNotFoundException e3)
		{
			ReportWebUrlInputError(e3, webUrl);
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
		}
	}

	protected override void ApplyContentSectionChanges()
	{
		ValidateWebUrl(startFromTextBox.Text);
		base.ApplyContentSectionChanges();
		base.RelatedWebPart.ShowPages = showPagesCheckBox.Checked;
		if (base.RelatedWebPart.ShowPages)
		{
			base.RelatedWebPart.IncludeHiddenPages = includeHiddenPagesCheckBox.Checked;
		}
		base.RelatedWebPart.IncludeHiddenWebs = includeHiddenWebsCheckBox.Checked;
	}

	protected override void ApplyOrganizationSectionChanges()
	{
		base.ApplyOrganizationSectionChanges();
		if (sortNavigationRadio.Checked)
		{
			base.RelatedWebPart.SortWebsBy = (TableOfContentsWebPart.NavigationSortOption)Enum.Parse(typeof(TableOfContentsWebPart.NavigationSortOption), TableOfContentsWebPart.NavigationSortOption.NavigationOrder.ToString());
			base.RelatedWebPart.SortWebsByDirection = (TableOfContentsWebPart.SortDirection)Enum.Parse(typeof(TableOfContentsWebPart.SortDirection), TableOfContentsWebPart.SortDirection.Asc.ToString());
			base.RelatedWebPart.SortPagesBy = (TableOfContentsWebPart.NavigationSortOption)Enum.Parse(typeof(TableOfContentsWebPart.NavigationSortOption), TableOfContentsWebPart.NavigationSortOption.NavigationOrder.ToString());
			base.RelatedWebPart.SortPagesByDirection = (TableOfContentsWebPart.SortDirection)Enum.Parse(typeof(TableOfContentsWebPart.SortDirection), TableOfContentsWebPart.SortDirection.Asc.ToString());
		}
		else
		{
			base.RelatedWebPart.SortWebsBy = (TableOfContentsWebPart.NavigationSortOption)Enum.Parse(typeof(TableOfContentsWebPart.NavigationSortOption), sortWebsByDropDown.SelectedValue);
			base.RelatedWebPart.SortWebsByDirection = (TableOfContentsWebPart.SortDirection)Enum.Parse(typeof(TableOfContentsWebPart.SortDirection), sortWebsByDirectionDropDown.SelectedValue);
			base.RelatedWebPart.SortPagesBy = (TableOfContentsWebPart.NavigationSortOption)Enum.Parse(typeof(TableOfContentsWebPart.NavigationSortOption), sortPagesByDropDown.SelectedValue);
			base.RelatedWebPart.SortPagesByDirection = (TableOfContentsWebPart.SortDirection)Enum.Parse(typeof(TableOfContentsWebPart.SortDirection), sortPagesByDirectionDropDown.SelectedValue);
		}
	}

	protected override void InitializeControlIDs()
	{
		base.InitializeControlIDs();
		showPagesCheckBox.ID = ToolPartQualifier + "showPages";
		includeHiddenPagesCheckBox.ID = ToolPartQualifier + "includeHiddenPages";
		includeHiddenWebsCheckBox.ID = ToolPartQualifier + "includeHiddenWebs";
		sortNavigationRadio.ID = ToolPartQualifier + "sortNavigation";
		sortCustomRadio.ID = ToolPartQualifier + "sortCustom";
	}

	protected override void PopulateContentSection()
	{
		base.PopulateContentSection();
		startFromBrowseButton.Attributes.Add("onClick", "mso_launchTocSitePicker()");
		showPagesCheckBox.Text = SPHttpUtility.HtmlEncode(pagesLabelText);
		showPagesCheckBox.Checked = base.RelatedWebPart.ShowPages;
		includeHiddenPagesCheckBox.Text = SPHttpUtility.HtmlEncode(includeHiddenPagesText);
		includeHiddenPagesCheckBox.Checked = base.RelatedWebPart.IncludeHiddenPages;
		includeHiddenWebsCheckBox.Text = SPHttpUtility.HtmlEncode(includeHiddenWebsText);
		includeHiddenWebsCheckBox.Checked = base.RelatedWebPart.IncludeHiddenWebs;
	}

	protected override void PopulateOrganizationSection()
	{
		base.PopulateOrganizationSection();
		populateSortPagesByDropDown();
		populateSortWebsByDropDown();
		if (base.RelatedWebPart.SortPagesBy == TableOfContentsWebPart.NavigationSortOption.NavigationOrder)
		{
			sortNavigationRadio.Checked = true;
			sortWebsByDropDown.Enabled = false;
			sortWebsByDirectionDropDown.Enabled = false;
			sortPagesByDropDown.Enabled = false;
			sortPagesByDirectionDropDown.Enabled = false;
		}
		else
		{
			sortCustomRadio.Checked = true;
			sortWebsByDropDown.Enabled = true;
			sortWebsByDirectionDropDown.Enabled = true;
			sortPagesByDropDown.Enabled = true;
			sortPagesByDirectionDropDown.Enabled = true;
		}
		populateSortDirectionDropDown(sortWebsByDirectionDropDown, base.RelatedWebPart.SortWebsByDirection);
		populateSortDirectionDropDown(sortPagesByDirectionDropDown, base.RelatedWebPart.SortPagesByDirection);
	}

	protected override void AddToContentSection(Table table)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		showPagesCheckBox = new CheckBox();
		showPagesCheckBox.Attributes.Add("onClick", "mso_enableHiddenPagesControl()");
		tableCell.Controls.Add(CreateCheckBoxControl(showPagesCheckBox));
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		includeHiddenPagesCheckBox = new CheckBox();
		tableCell.Controls.Add(CreateCheckBoxControl(includeHiddenPagesCheckBox));
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		includeHiddenWebsCheckBox = new CheckBox();
		tableCell.Controls.Add(CreateCheckBoxControl(includeHiddenWebsCheckBox));
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
	}

	private static Control CreateCheckBoxControl(CheckBox checkBox)
	{
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Style["border-collapse"] = "collapse";
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(checkBox);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		return table;
	}

	protected override void AddToOrganizationSection(Table table)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		sortNavigationRadio = new RadioButton();
		sortNavigationRadio.Text = SPHttpUtility.HtmlEncode(showContentsNavigationRadioButtonText);
		sortNavigationRadio.GroupName = "sortRadioGroup";
		sortNavigationRadio.Attributes.Add("onClick", "mso_enableOrganizationDropDownControls()");
		tableCell.Controls.Add(sortNavigationRadio);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		sortCustomRadio = new RadioButton();
		sortCustomRadio.Text = SPHttpUtility.HtmlEncode(showContentsCustomRadioButtonText);
		sortCustomRadio.GroupName = "sortRadioGroup";
		sortCustomRadio.Attributes.Add("onClick", "mso_enableOrganizationDropDownControls()");
		tableCell.Controls.Add(sortCustomRadio);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		Table table2 = new Table();
		table2.CellPadding = 2;
		table2.CellSpacing = 5;
		table2.Style["border-collapse"] = "separate";
		tableRow = CreateCustomSortBlankRow();
		table2.Rows.Add(tableRow);
		sortWebsByDropDown = new DropDownList();
		sortWebsByDropDown.ID = ToolPartQualifier + "sortWebsBy";
		tableRow = CreateCustomSortRow(sortWebsByLabelText, sortWebsByDropDown);
		table2.Rows.Add(tableRow);
		sortWebsByDirectionDropDown = new DropDownList();
		sortWebsByDirectionDropDown.ID = ToolPartQualifier + "sortWebsByDirection";
		tableRow = CreateCustomSortDirectionRow(sortWebsByDirectionDropDown);
		table2.Rows.Add(tableRow);
		tableRow = CreateCustomSortBlankRow();
		table2.Rows.Add(tableRow);
		sortPagesByDropDown = new DropDownList();
		sortPagesByDropDown.ID = ToolPartQualifier + "sortPagesBy";
		tableRow = CreateCustomSortRow(sortPagesByLabelText, sortPagesByDropDown);
		table2.Rows.Add(tableRow);
		sortPagesByDirectionDropDown = new DropDownList();
		sortPagesByDirectionDropDown.ID = ToolPartQualifier + "sortPagesByDirection";
		tableRow = CreateCustomSortDirectionRow(sortPagesByDirectionDropDown);
		table2.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(table2);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
	}

	private void populateSortPagesByDropDown()
	{
		sortPagesByDropDown.Items.Clear();
		sortPagesByDropDown.Items.Add(new ListItem(sortByTitleDropdownText, TableOfContentsWebPart.NavigationSortOption.Title.ToString()));
		sortPagesByDropDown.Items.Add(new ListItem(sortByCreationDateDropdownText, TableOfContentsWebPart.NavigationSortOption.CreatedDate.ToString()));
		sortPagesByDropDown.Items.Add(new ListItem(sortByLastModifiedDateDropdownText, TableOfContentsWebPart.NavigationSortOption.LastModifiedDate.ToString()));
		foreach (ListItem item in sortPagesByDropDown.Items)
		{
			if (item.Value == base.RelatedWebPart.SortPagesBy.ToString())
			{
				item.Selected = true;
			}
			else
			{
				item.Selected = false;
			}
		}
	}

	private void populateSortWebsByDropDown()
	{
		sortWebsByDropDown.Items.Clear();
		sortWebsByDropDown.Items.Add(new ListItem(sortByTitleDropdownText, TableOfContentsWebPart.NavigationSortOption.Title.ToString()));
		sortWebsByDropDown.Items.Add(new ListItem(sortByCreationDateDropdownText, TableOfContentsWebPart.NavigationSortOption.CreatedDate.ToString()));
		sortWebsByDropDown.Items.Add(new ListItem(sortByLastModifiedDateDropdownText, TableOfContentsWebPart.NavigationSortOption.LastModifiedDate.ToString()));
		foreach (ListItem item in sortWebsByDropDown.Items)
		{
			if (item.Value == base.RelatedWebPart.SortWebsBy.ToString())
			{
				item.Selected = true;
			}
			else
			{
				item.Selected = false;
			}
		}
	}

	private void populateSortDirectionDropDown(DropDownList sortDirectionDropDown, TableOfContentsWebPart.SortDirection selectedDirection)
	{
		sortDirectionDropDown.Items.Clear();
		ListItem listItem = new ListItem(sortDirectionAscendingDropdownText, TableOfContentsWebPart.SortDirection.Asc.ToString());
		ListItem listItem2 = new ListItem(sortDirectionDescendingDropdownText, TableOfContentsWebPart.SortDirection.Desc.ToString());
		if (selectedDirection == TableOfContentsWebPart.SortDirection.Asc)
		{
			listItem.Selected = true;
		}
		else
		{
			listItem2.Selected = true;
		}
		sortDirectionDropDown.Items.Add(listItem);
		sortDirectionDropDown.Items.Add(listItem2);
	}

	private static TableRow CreateCustomSortRow(string sortXByLabelText, DropDownList sortXByDropDown)
	{
		TableRow tableRow = new TableRow();
		TableCell cell = new TableCell();
		tableRow.Cells.Add(cell);
		cell = new TableCell();
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(sortXByLabelText);
		label.AssociatedControlID = sortXByDropDown.ID;
		cell.Controls.Add(label);
		tableRow.Cells.Add(cell);
		cell = new TableCell();
		cell.Controls.Add(sortXByDropDown);
		tableRow.Cells.Add(cell);
		return tableRow;
	}

	private TableRow CreateCustomSortDirectionRow(DropDownList sortByDirectionDropDown)
	{
		TableRow tableRow = new TableRow();
		TableCell cell = new TableCell();
		tableRow.Cells.Add(cell);
		cell = new TableCell();
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(sortDirectionLabelText);
		label.AssociatedControlID = sortByDirectionDropDown.ID;
		cell.Controls.Add(label);
		tableRow.Cells.Add(cell);
		cell = new TableCell();
		cell.Controls.Add(sortByDirectionDropDown);
		tableRow.Cells.Add(cell);
		return tableRow;
	}

	private static TableRow CreateCustomSortBlankRow()
	{
		TableRow tableRow = new TableRow();
		TableCell cell = new TableCell();
		tableRow.Cells.Add(cell);
		cell = new TableCell();
		tableRow.Cells.Add(cell);
		cell = new TableCell();
		tableRow.Cells.Add(cell);
		return tableRow;
	}

	private void AddShowPagesClientScript()
	{
		string text = "\r\n                function mso_enableHiddenPagesControl()\r\n                {\r\n                   var incHidPagesBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(includeHiddenPagesCheckBox.ClientID) + "');\r\n\r\n                   var shPgChkBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showPagesCheckBox.ClientID) + "');\r\n                   var disableControls = !shPgChkBox.checked;\r\n\r\n                   incHidPagesBox.disabled = disableControls;\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TableOfContentsToolPart), "enableHiddenPagesControl", text);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(TableOfContentsToolPart), "enableHiddenPagesControlOnLoad", "mso_enableHiddenPagesControl();");
	}

	private void AddOrgDropDownClientScript()
	{
		string text = "\r\n                function mso_enableOrganizationDropDownControls()\r\n                {\r\n                   var sortWebsDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sortWebsByDropDown.ClientID) + "');\r\n                   var sortWebsDirDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sortWebsByDirectionDropDown.ClientID) + "');\r\n                   var sortPagesDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sortPagesByDropDown.ClientID) + "');\r\n                   var sortPagesDirDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sortPagesByDirectionDropDown.ClientID) + "');\r\n\r\n                   var sortNavRadio = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sortNavigationRadio.ClientID) + "');\r\n                   var disableControls = sortNavRadio.checked;\r\n\r\n                    sortWebsDropDown.disabled = disableControls;\r\n                    sortWebsDirDropDown.disabled = disableControls;\r\n                    sortPagesDropDown.disabled = disableControls;\r\n                    sortPagesDirDropDown.disabled = disableControls;\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TableOfContentsToolPart), "enableOrganizationDropDownControls", text);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(TableOfContentsToolPart), "enableOrganizationDropDownControlsOnLoad", "mso_enableOrganizationDropDownControls();");
	}

	protected override void RegisterClientScripts()
	{
		base.RegisterClientScripts();
		AddOrgDropDownClientScript();
		AddShowPagesClientScript();
	}
}
