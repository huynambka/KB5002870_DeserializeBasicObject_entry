using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ValidationSettingsPage : ListPageBase
{
	protected InputFormSection FormulaSection;

	protected InputFormSection MessageSection;

	protected TextBox FormulaTextBox;

	protected TextBox MessageTextBox;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_ = SPContext.Current.List;
			if (base.List.HasExternalDataSource)
			{
				string text = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_ValidationSettingsNotSupported", new object[0]);
				throw new SPException(text);
			}
			FormulaTextBox.Text = base.List.ValidationFormula;
			MessageTextBox.Text = base.List.ValidationMessage;
		}
	}

	protected void BtnSaveValidationSettings_Click(object sender, EventArgs e)
	{
		base.List.ValidationFormula = FormulaTextBox.Text;
		base.List.ValidationMessage = MessageTextBox.Text;
		base.List.Update();
		SPUtility.Redirect(base.ListEditPageLayoutsRelativeUrl, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void WriteFieldNames()
	{
		BasicFieldEditPage.WriteFieldNamesForFormulaColumnPicker(((Page)(object)this).Response.Output, base.List.Fields, null);
	}
}
