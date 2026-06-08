using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SelectManagedPropertyPage : SchemaAdminPageBase, ISelectManagedPropertyPage
{
	protected TextBox findStringHiddenTextBox;

	protected TextBox managedPropertyNameTextBox;

	protected InputFormControl helpLabel;

	protected ListBox propertiesListBox;

	protected InputFormCustomValidator selectedPropertyValidator;

	protected Button okButton;

	protected Button cancelButton;

	protected Button findButton;

	private string crawledPropertyName;

	private SelectManagedPropertyPageHelper helper;

	private string findString;

	SchemaManager ISelectManagedPropertyPage.SchemaMgr => SchemaManager;

	InputFormControl ISelectManagedPropertyPage.HelpLabel => helpLabel;

	ListBox ISelectManagedPropertyPage.PropertiesListBox => propertiesListBox;

	InputFormCustomValidator ISelectManagedPropertyPage.SelectedPropertyValidator => selectedPropertyValidator;

	Button ISelectManagedPropertyPage.OkButton => okButton;

	Button ISelectManagedPropertyPage.CancelButton => cancelButton;

	string ISelectManagedPropertyPage.CrawledPropertyName => crawledPropertyName;

	string ISelectManagedPropertyPage.FindString => findString;

	TextBox ISelectManagedPropertyPage.FindStringHiddenTextBox => findStringHiddenTextBox;

	TextBox ISelectManagedPropertyPage.ManagedPropertyNameTextBox => managedPropertyNameTextBox;

	Button ISelectManagedPropertyPage.FindButton => findButton;

	public SelectManagedPropertyPage()
	{
		crawledPropertyName = null;
		findString = null;
		helper = new SelectManagedPropertyPageHelper(this, (Control)(object)this, base.FormatPageUrl);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		crawledPropertyName = HttpContext.Current.Request.QueryString["property"];
		_ = HttpContext.Current.Request.QueryString["type"];
		if (!((Page)(object)this).IsPostBack)
		{
			helpLabel.LabelText = SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SelectManagedProperty_Help_FormatText, crawledPropertyName);
			helper.RepopulateProperties();
			((Page)(object)this).SetFocus((Control)propertiesListBox);
		}
		findString = managedPropertyNameTextBox.Text;
		helper.CreateClientScript();
		findButton.Click += helper.FindButtonClicked;
		okButton.Click += helper.OkButtonClicked;
		cancelButton.Click += helper.OnClickCancel;
		((CustomValidator)(object)selectedPropertyValidator).ServerValidate += helper.ValidateSelectedProperty;
	}
}
