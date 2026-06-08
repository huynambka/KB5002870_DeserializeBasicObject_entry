using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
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
public abstract class BaseTableOfContentsToolPart : LevelHierarchyToolPart
{
	private readonly string tableOfContentsToolpartTitle = Resources.GetString("TableOfContentsToolpartTitle");

	private readonly string startFromLabelText = Resources.GetString("StartFromLabelText");

	private readonly string startFromToolTip = Resources.GetString("StartFromToolTip");

	private string startFromBrowseButtonLabelText = Resources.GetString("TocPickerBrowseButtonLabel");

	private readonly string levelsToShowLabelText = Resources.GetString("LevelsToShowLabelText");

	private string includeContentFromStartingLocationLabelText = Resources.GetString("IncludeContentFromStartingLocationLabelText");

	private string includeContentFromStartingLocationToolTip = Resources.GetString("IncludeContentFromStartingLocationToolTip");

	private HtmlGenericControl contentSection;

	protected TextBox startFromTextBox;

	protected HtmlInputButton startFromBrowseButton;

	protected DropDownList levelsToShowDropDown;

	protected CheckBox includeContentFromStartingLocationCheckBox;

	private HtmlGenericControl organizationSection;

	protected override string ToolPartQualifier => "TableOfContentsToolPart";

	protected new TableOfContentsWebPart RelatedWebPart => base.RelatedWebPart as TableOfContentsWebPart;

	protected override string ToolPartTitle => tableOfContentsToolpartTitle;

	protected static void AddRow(Control ctl, Label label, Table table)
	{
		TableRow tableRow;
		TableCell tableCell;
		if (label != null)
		{
			tableRow = new TableRow();
			tableCell = new TableCell();
			tableCell.Controls.Add(label);
			tableRow.Cells.Add(tableCell);
			table.Rows.Add(tableRow);
		}
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(ctl);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
	}

	protected static void AddBlankRow(Table table)
	{
		TableRow tableRow = new TableRow();
		tableRow.Height = 10;
		TableRow tableRow2 = tableRow;
		tableRow2.Cells.Add(new TableCell
		{
			ColumnSpan = 3
		});
		table.Rows.Add(tableRow2);
	}

	protected virtual void AddToContentSection(Table table)
	{
	}

	private void CreateContentSection()
	{
		Table table = new Table();
		table.CellPadding = 2;
		table.CellSpacing = 2;
		Table table2 = table;
		table2.Style["border-collapse"] = "collapse";
		startFromTextBox = new TextBox
		{
			ID = ToolPartQualifier + "startFrom",
			Width = Unit.Pixel(200)
		};
		startFromBrowseButton = new HtmlInputButton();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.Controls.Add(startFromTextBox);
		htmlGenericControl.Controls.Add(startFromBrowseButton);
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(startFromLabelText);
		label.AssociatedControlID = startFromTextBox.ID;
		Label label2 = label;
		AddRow(htmlGenericControl, label2, table2);
		includeContentFromStartingLocationCheckBox = new CheckBox
		{
			ID = ToolPartQualifier + "includeContentFromStartingLocation",
			Checked = true,
			ToolTip = includeContentFromStartingLocationToolTip
		};
		AddRow(includeContentFromStartingLocationCheckBox, null, table2);
		levelsToShowDropDown = new DropDownList
		{
			ID = ToolPartQualifier + "levelsToShow"
		};
		Label label3 = new Label();
		label3.Text = SPHttpUtility.HtmlEncode(levelsToShowLabelText);
		label3.AssociatedControlID = levelsToShowDropDown.ID;
		label2 = label3;
		AddRow(levelsToShowDropDown, label2, table2);
		AddToContentSection(table2);
		AddBlankRow(table2);
		contentSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, Resources.GetString("ExpandCategoryContent"), Resources.GetString("CollapseCategoryContent"), Resources.GetString("CategoryContent"), "contentSection", string.Empty, removeUserSectionTitleBorder: false);
		contentSection.Controls.Add(table2);
	}

	private void RegisterSiteSmtPickerControlClientScript()
	{
		string text = "\r\n                function mso_launchTocSitePicker()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var siteTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(startFromTextBox.ClientID) + "');\r\n                    if (siteTextBox == null) return;\r\n\r\n                    var callback = function(results)\r\n                    {\r\n                        if (results == null\r\n                        || results[1] == null) return;\r\n                    \r\n                        siteTextBox.value = results[1];\r\n                    };\r\n                    LaunchPickerTreeDialog('CbqPickerSelectSiteTitle','CbqPickerSelectSiteText','websOnly','','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.ServerRelativeUrl) + "','','','','/_layouts/images/smt_icon.gif','', callback, '', '');\r\n                    \r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TableOfContentsToolPart), "mso_launchTocSitePicker", text);
	}

	protected virtual void PopulateContentSection()
	{
		startFromTextBox.Text = SPHttpUtility.HtmlEncode(RelatedWebPart.AnchorLocation);
		startFromTextBox.ToolTip = startFromToolTip;
		startFromBrowseButton.Value = startFromBrowseButtonLabelText;
		includeContentFromStartingLocationCheckBox.Checked = RelatedWebPart.IncludeContentFromStartingLocation;
		includeContentFromStartingLocationCheckBox.Text = SPHttpUtility.HtmlEncode(includeContentFromStartingLocationLabelText);
		levelsToShowDropDown.Items.Clear();
		for (int i = 1; i <= 3; i = checked(i + 1))
		{
			string text = i.ToString(CultureInfo.InvariantCulture);
			ListItem listItem = new ListItem(text, text);
			if (i == RelatedWebPart.LevelsToShow)
			{
				listItem.Selected = true;
			}
			levelsToShowDropDown.Items.Add(listItem);
		}
	}

	protected virtual void ApplyContentSectionChanges()
	{
		RelatedWebPart.AnchorLocation = startFromTextBox.Text;
		RelatedWebPart.IncludeContentFromStartingLocation = includeContentFromStartingLocationCheckBox.Checked;
		if (!int.TryParse(levelsToShowDropDown.SelectedValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			result = 2;
		}
		RelatedWebPart.LevelsToShow = result;
	}

	protected virtual void AddToOrganizationSection(Table table)
	{
	}

	protected virtual void CreateOrganizationSection()
	{
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		Table table2 = table;
		table2.Style["border-collapse"] = "collapse";
		AddToOrganizationSection(table2);
		organizationSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, Resources.GetString("ExpandCategoryOrganization"), Resources.GetString("CollapseCategoryOrganization"), Resources.GetString("CategoryOrganization"), "organizationSection", string.Empty, removeUserSectionTitleBorder: true);
		organizationSection.Controls.Add(table2);
	}

	protected virtual void PopulateOrganizationSection()
	{
	}

	protected virtual void ApplyOrganizationSectionChanges()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void ApplyChanges()
	{
		ApplyContentSectionChanges();
		ApplyPresentationSectionChanges();
		ApplyOrganizationSectionChanges();
		((ToolPart)this).ApplyChanges();
	}

	private void CreateSections()
	{
		CreateContentSection();
		CreatePresentationSection();
		CreateOrganizationSection();
	}

	private void PopulateSections()
	{
		PopulateContentSection();
		PopulatePresentationSection();
		PopulateOrganizationSection();
	}

	protected override void InitializeControlIDs()
	{
		base.InitializeControlIDs();
		startFromBrowseButton.ID = ToolPartQualifier + "startFromBrowseButton";
		includeContentFromStartingLocationCheckBox.ID = ToolPartQualifier + "includeContentFromStartingLocation";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		CreateSections();
		InitializeControlIDs();
		PopulateSections();
		((Control)(object)this).CreateChildControls();
	}

	protected virtual void RegisterClientScripts()
	{
		ScriptLink.Register(((Control)(object)this).Page, "PickerTreeDialog.js", SPUtility.ContextCompatibilityLevel < 15);
		RegisterSiteSmtPickerControlClientScript();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		RegisterClientScripts();
		ApplyStateField(contentSection, "contentSection");
		ApplyStateField(presentationSection, "presentationSection");
		if (organizationSection != null)
		{
			ApplyStateField(organizationSection, "organizationSection");
		}
		((EditorPart)(object)this).OnPreRender(e);
	}
}
