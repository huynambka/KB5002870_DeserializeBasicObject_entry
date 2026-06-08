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
public class ManagedPropertySearchableSettingsPage : SchemaToolbarAdminPageBase, IManagedPropertySearchableSettingsPage
{
	protected Button okButton;

	protected Button cancelButton;

	protected DropDownList fullTextIndexDropDownList;

	protected DropDownList weightGroupDropDownList;

	protected InputFormControl helpLabel;

	private ManagedPropertyInfo property;

	private ManagedDataType type;

	private string managedPropertyName;

	private readonly ManagedPropertySearchableSettingsPageHelper helper;

	Button IManagedPropertySearchableSettingsPage.OkButton
	{
		get
		{
			return okButton;
		}
		set
		{
			okButton = value;
		}
	}

	Button IManagedPropertySearchableSettingsPage.CancelButton
	{
		get
		{
			return cancelButton;
		}
		set
		{
			cancelButton = value;
		}
	}

	DropDownList IManagedPropertySearchableSettingsPage.FullTextIndexDropDownList => fullTextIndexDropDownList;

	DropDownList IManagedPropertySearchableSettingsPage.WeightGroupDropDownList => weightGroupDropDownList;

	ManagedPropertyInfo IManagedPropertySearchableSettingsPage.Property
	{
		get
		{
			return property;
		}
		set
		{
			property = value;
		}
	}

	ManagedDataType IManagedPropertySearchableSettingsPage.Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	SchemaManager IManagedPropertySearchableSettingsPage.SchemaMgr => SchemaManager;

	string IManagedPropertySearchableSettingsPage.ManagedPropertyName => managedPropertyName;

	public ManagedPropertySearchableSettingsPage()
	{
		property = null;
		type = ManagedDataType.Text;
		helper = new ManagedPropertySearchableSettingsPageHelper(this, (Control)(object)this);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		managedPropertyName = HttpContext.Current.Request.QueryString["property"];
		string s = HttpContext.Current.Request.QueryString["type"];
		type = (ManagedDataType)int.Parse(s, CultureInfo.InvariantCulture);
		if (!((Page)(object)this).IsPostBack)
		{
			string name;
			if (managedPropertyName == null)
			{
				name = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedProperty_NewPropertyName_Text);
			}
			else
			{
				name = managedPropertyName;
				property = SchemaManager.GetManagedProperty(name);
			}
			helpLabel.LabelText = SchemaUtilities.FormatString(LocStringId.ManagedPropertySearchableSettings_Help_FormatText, SchemaUtilities.GetAsFriendlyName(name, type));
			helper.CreateClientScript();
			helper.FillFullTextIndexDropDown();
			helper.FillWeightGroupDropDown();
		}
		fullTextIndexDropDownList.Focus();
		okButton.Click += helper.OkButtonClicked;
		cancelButton.Click += helper.OnClickCancel;
	}
}
