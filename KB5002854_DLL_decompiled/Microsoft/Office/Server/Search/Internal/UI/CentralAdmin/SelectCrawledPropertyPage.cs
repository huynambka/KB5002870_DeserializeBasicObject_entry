using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SelectCrawledPropertyPage : SchemaAdminPageBase, ISelectCrawledPropertyPage
{
	protected TextBox findStringHiddenTextBox;

	protected TextBox firstPropertyHiddenTextBox;

	protected TextBox lastPropertyHiddenTextBox;

	protected InputFormControl helpLabel;

	protected DropDownList categoriesDropDownList;

	protected TextBox crawledPropertyNameTextBox;

	protected Button findButton;

	protected ListBox propertiesListBox;

	protected InputFormCustomValidator selectedPropertyValidator;

	protected ImageButton previousButton;

	protected ImageButton nextButton;

	protected Button cancelButton;

	protected Button okButton;

	private string managedPropertyName;

	private ManagedDataType type;

	private CategoryInfo category;

	private string findString;

	private SelectCrawledPropertyPageHelper helper;

	SchemaManager ISelectCrawledPropertyPage.SchemaMgr => SchemaManager;

	CategoryInfo ISelectCrawledPropertyPage.Category => category;

	ListBox ISelectCrawledPropertyPage.PropertiesListBox => propertiesListBox;

	TextBox ISelectCrawledPropertyPage.FirstPropertyHiddenTextBox => firstPropertyHiddenTextBox;

	TextBox ISelectCrawledPropertyPage.LastPropertyHiddenTextBox => lastPropertyHiddenTextBox;

	string ISelectCrawledPropertyPage.FindString => findString;

	ManagedDataType ISelectCrawledPropertyPage.Type => type;

	ImageButton ISelectCrawledPropertyPage.PreviousButton => previousButton;

	ImageButton ISelectCrawledPropertyPage.NextButton => nextButton;

	Button ISelectCrawledPropertyPage.FindButton => findButton;

	DropDownList ISelectCrawledPropertyPage.CategoriesDropDownList => categoriesDropDownList;

	TextBox ISelectCrawledPropertyPage.FindStringHiddenTextBox => findStringHiddenTextBox;

	TextBox ISelectCrawledPropertyPage.CrawledPropertyNameTextBox => crawledPropertyNameTextBox;

	Button ISelectCrawledPropertyPage.CancelButton => cancelButton;

	InputFormCustomValidator ISelectCrawledPropertyPage.SelectedPropertyValidator => selectedPropertyValidator;

	string ISelectCrawledPropertyPage.ManagedPropertyName => managedPropertyName;

	public SelectCrawledPropertyPage()
	{
		managedPropertyName = null;
		type = ManagedDataType.Text;
		category = null;
		findString = null;
		helper = new SelectCrawledPropertyPageHelper(this, (Control)(object)this);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CategoryInfoCollection allCategories = SchemaManager.GetAllCategories();
		managedPropertyName = HttpContext.Current.Request.QueryString["property"];
		string s = HttpContext.Current.Request.QueryString["type"];
		type = (ManagedDataType)int.Parse(s, CultureInfo.InvariantCulture);
		if (!((Page)(object)this).IsPostBack)
		{
			string name = ((managedPropertyName != null) ? managedPropertyName : Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedProperty_NewPropertyName_Text));
			helpLabel.LabelText = SchemaUtilities.FormatString(LocStringId.SelectCrawledProperty_Help_FormatText, SchemaUtilities.GetAsFriendlyName(name, type));
			categoriesDropDownList.Items.Add(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SelectCrawledProperty_AllCategories_Text));
			foreach (CategoryInfo item in allCategories)
			{
				categoriesDropDownList.Items.Add(item.Name);
			}
			helper.RepopulateProperties(RepopulateMode.FromBeginning, FocusControl.CategoryDropDown);
		}
		int selectedIndex = categoriesDropDownList.SelectedIndex;
		if (selectedIndex > 0)
		{
			category = allCategories[categoriesDropDownList.Items[selectedIndex].Text];
		}
		else
		{
			category = null;
		}
		findString = findStringHiddenTextBox.Text;
		crawledPropertyNameTextBox.Text = findString;
		categoriesDropDownList.SelectedIndexChanged += helper.CategoriesDropDownListSelectedIndexChanged;
		findButton.Click += helper.FindButtonClicked;
		previousButton.Click += helper.PreviousButtonClicked;
		nextButton.Click += helper.NextButtonClicked;
		okButton.Click += helper.OkButtonClicked;
		cancelButton.Click += helper.OnClickCancel;
	}
}
