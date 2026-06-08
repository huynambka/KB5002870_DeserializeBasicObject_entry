using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class CloseCaseDialog : LayoutsPageBase
{
	protected Panel closedPanel;

	protected Button closeCaseButton;

	protected Button CancelButton;

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)1073741824);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		closeCaseButton.Click += closeCaseButton_Click;
		CancelButton.Click += CancelButton_Click;
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void closeCaseButton_Click(object sender, EventArgs e)
	{
		Case current = Case.Current;
		if (current.CaseClosed)
		{
			current.OpenCase();
			CloseForm();
		}
		else
		{
			current.CloseCase();
			CloseForm();
		}
	}

	private void CancelButton_Click(object sender, EventArgs e)
	{
		CloseForm();
	}

	private void CloseForm()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { SP.UI.ModalDialog.commonModalDialogClose(1, null); } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		string text = "EnsureSP";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, GetJavascriptBlock());
		}
		Case current = Case.Current;
		DateTime? closeDate = current.CloseDate;
		if (current.CaseClosed)
		{
			closeCaseButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryOpenCaseButtonText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			closedPanel.CssClass = string.Empty;
			if (closeDate.HasValue)
			{
				Literal literal = new Literal();
				literal.Text = string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCaseClosedDateMessage;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { closeDate.ToString() });
				closedPanel.Controls.Add(literal);
			}
		}
		else
		{
			closeCaseButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCloseCaseButtonText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			closedPanel.CssClass = "ms-hide";
		}
	}

	private static string GetJavascriptBlock()
	{
		return "function ensureSP()\r\n            {\r\n                EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('ensureSP');";
	}
}
