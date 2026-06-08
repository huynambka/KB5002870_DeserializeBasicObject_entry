using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class FieldPickerDlgPage : PJDlgPage
{
	protected const string TEXT_FIELD_NAME = "Text";

	protected const string VALUE_FIELD_NAME = "Value";

	protected PWAButton idOkBtn;

	protected PWAButton idCancelBtn;

	protected ItemSwapper itemSwapperFields;

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		itemSwapperFields.LblAlphaList.Text = PJUtility.GetLocalizedString("LIBRARY_FIELD_PICKER_FIELDS");
		itemSwapperFields.LblBetaList.Text = PJUtility.GetLocalizedString("LIBRARY_FIELD_PICKER_SELECTED_FIELDS");
		itemSwapperFields.AlphaSelect.Items.Clear();
		ViewFieldList viewFieldList = PJContext.Current.PSI.PWAWebService.ViewGetAllPortfolioFieldsAndTypesTyped2();
		ProjectFieldPartBase.FixViewDataSetForMissingFields(viewFieldList);
		foreach (ViewField item in viewFieldList)
		{
			if (item.FieldType != ViewConstants.FieldType.LocalCustomField)
			{
				itemSwapperFields.AlphaSelect.Items.Add(new ListItem(item.ConvString, item.Uid.ToString()));
			}
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
	}
}
