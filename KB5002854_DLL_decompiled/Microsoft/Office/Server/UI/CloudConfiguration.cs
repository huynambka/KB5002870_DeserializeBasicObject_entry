using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.UI;

public class CloudConfiguration : GlobalAdminPageBase
{
	protected Literal CloudConfig_Audience_Desc;

	protected AudienceEditor CloudConfig_Audience_Editor;

	protected RadioButton CloudConfig_Audience_Everyone;

	protected RadioButton CloudConfig_Audience_Specific;

	protected RadioButton CloudConfig_HybridFeature_BusinessOnly;

	protected Literal CloudConfig_HybridFeature_Business_Desc;

	protected RadioButton CloudConfig_HybridFeature_Full;

	protected Literal CloudConfig_HybridFeature_Full_Desc;

	protected RadioButton CloudConfig_HybridFeature_None;

	protected Literal CloudConfig_HybridFeature_None_Desc;

	protected Literal CloudConfig_HybridPicker_Desc;

	protected Literal CloudConfig_HybridPicker_Desc2;

	protected Literal CloudConfig_PageDesc_Desc;

	protected Literal CloudConfig_PageTitle;

	protected Literal CloudConfig_PageTitleInTitleArea;

	protected Literal CloudConfig_Redirect_Desc2;

	protected InputFormTextBox CloudConfig_Redirect_TextBox;

	protected InputFormCustomValidator CloudConfig_Redirect_TextBox_Validator;

	protected Literal CloudConfig_Section_HybridAdditionalFeature_Desc;

	protected InputFormSection CloudConfig_Section_Redirect;

	protected override void OnInit(EventArgs e)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
	}

	protected void CloudConfig_ButtonSection_OkBtn_Click(object sender, EventArgs e)
	{
	}

	protected virtual void ValidateRedirectUrl(object sender, ServerValidateEventArgs e)
	{
	}
}
