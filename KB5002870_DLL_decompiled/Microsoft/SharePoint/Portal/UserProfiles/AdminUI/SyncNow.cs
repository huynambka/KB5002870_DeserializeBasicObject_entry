using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SyncNow : ProfileAdminPage
{
	private const string js_ConfirmRunSync = "ConfirmRunSync";

	protected PageLevelError PageLevelError1;

	protected InputFormRadioButton rbIncrementalSync;

	protected InputFormRadioButton rbFullSync;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override bool CheckForProfileSynchronizationRunning()
	{
		return !ProfileAdminPage.CurrentApplicationProxy.NoILMUsed;
	}

	protected override bool CheckForExternalProfileSynchronization()
	{
		return true;
	}

	protected override bool CheckForSyncServiceRunning()
	{
		return !ProfileAdminPage.CurrentApplicationProxy.NoILMUsed;
	}

	protected override void OnLoad(EventArgs e)
	{
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "__ConfirmRunSync__", strConfirmRunSync());
		btnOK.Attributes.Add("onclick", "javascript: return " + SPHttpUtility.NoEncode("ConfirmRunSync") + "();");
		rbIncrementalSync.Checked = true;
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		try
		{
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				if ((SPPersistedObject)(object)ProfileAdminPage.CurrentApplication != (SPPersistedObject)null)
				{
					ProfileAdminPage.CurrentApplication.StartImport(rbFullSync.Checked);
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage();
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage();
	}

	private string strConfirmRunSync()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                function " + SPHttpUtility.NoEncode("ConfirmRunSync") + "()\r\n                {\r\n                    var rbtnFullSyncSelectedControlId = '" + rbFullSync.ClientID + "'\r\n                    var rbtnFullSyncSelected = document.getElementById(rbtnFullSyncSelectedControlId).getElementsByTagName('input');\r\n\r\n                    if(rbtnFullSyncSelected.checked)\r\n                    {\r\n                        return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7988)) + "');\r\n                    }\r\n                    else\r\n                    {\r\n                        return true;\r\n                    }\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}
}
