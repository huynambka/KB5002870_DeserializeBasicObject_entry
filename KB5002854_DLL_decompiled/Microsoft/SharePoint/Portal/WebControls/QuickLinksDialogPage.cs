using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuickLinksDialogPage : QuickLinksBasePage
{
	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Attributes.Add("AccessKey", StringResourceManager.GetString((LocStringId)852));
		((DialogMaster)((Control)(object)this).Page.Master).StrictMode = true;
		if (base.CurrentLinkType == LinkType.Suggestion)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "addedcolleagues");
			if (!string.IsNullOrEmpty(value))
			{
				((DialogMaster)((Control)(object)this).Page.Master).OkButton.Text = StringResourceManager.GetString((LocStringId)4475);
				SkipButton.Click += SkipButton_Click;
				SkipButton.Visible = true;
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__HIDECANCELBUTTON__", "document.getElementById('CancelButton').style.display = 'none';");
			}
		}
	}

	protected void SkipButton_Click(object sender, EventArgs e)
	{
		CloseDialogAndRefreshPage(string.Empty);
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (ButtonSave())
		{
			string strDialogRetval = string.Empty;
			if (base.CurrentLinkType == LinkType.Colleague && !string.IsNullOrEmpty(m_strAddedColleagues))
			{
				strDialogRetval = SPHttpUtility.EcmaScriptStringLiteralEncode(m_strAddedColleagues);
			}
			CloseDialogAndRefreshPage(strDialogRetval);
		}
	}

	private void CloseDialogAndRefreshPage(string strDialogRetval)
	{
		((Control)(object)this).Page.Response.Clear();
		string text = "\r\n                if (window.parent.frameElement && window.parent.frameElement.commitPopup)\r\n                {\r\n                    window.parent.frameElement.commitPopup('" + strDialogRetval + "');\r\n                }\r\n                else if (window.frameElement && window.frameElement.commitPopup)\r\n                {\r\n                    window.frameElement.commitPopup('" + strDialogRetval + "');\r\n                }\r\n                else\r\n                {\r\n                    window.parent.close();\r\n                }";
		((Control)(object)this).Page.Response.Write("<script type='text/javascript'>" + text + "</script>");
		((Control)(object)this).Page.Response.End();
	}
}
