using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreSetCredentialsPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SecureStoreSetCredentialsSslWarning : LayoutsPageBase
{
	protected PageLevelError pageLevelError;

	protected ButtonSection BtnSectionBottom;

	protected LinkButton ButtonOK;

	protected Image ImageBack;

	protected Button OkButton;

	protected bool IsRedirectionEnabled => SecureStoreSetCredentials.GetRedirectionEnabled(((Control)(object)this).Page);

	protected override void OnInit(EventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (SPUtility.ContextCompatibilityLevel == 14)
		{
			DialogMaster val = (DialogMaster)((Control)(object)this).Page.Master;
			val.OkButton.Click += OkButton_Click;
			val.OkButton.Visible = false;
		}
		else
		{
			OkButton.Visible = false;
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			RegisterScriptToCloseDialog(((Control)(object)this).Page, returnOne: false);
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			RegisterScriptToCloseDialog(((Control)(object)this).Page, returnOne: true);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!IsRedirectionEnabled)
		{
			ButtonOK.Visible = false;
			ImageBack.Visible = false;
		}
	}

	internal static void RegisterScriptToCloseDialog(Page page, bool returnOne)
	{
		ScriptLink.RegisterScriptAfterUI(page, "SP.UI.Dialog.js", false, false);
		if (returnOne)
		{
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "__closeCurrentDialog_1", "var closeCurrentDialog =  function() \r\n                                                { \r\n                                                    SP.UI.ModalDialog.commonModalDialogClose(1, null); \r\n                                                } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "__closeCurrentDialog_0", "var closeCurrentDialog =  function() \r\n                                                { \r\n                                                    SP.UI.ModalDialog.commonModalDialogClose(0, null); \r\n                                                } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
		}
	}
}
