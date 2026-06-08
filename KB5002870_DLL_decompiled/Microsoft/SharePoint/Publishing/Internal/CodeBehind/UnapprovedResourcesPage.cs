using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class UnapprovedResourcesPage : UnsecuredLayoutsPageBase
{
	private string pageTitle;

	protected HtmlTableCell bodyText;

	protected Label fileTitle;

	public string PageTitle => pageTitle;

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		pageTitle = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PageDetails"));
		MasterPage master = ((Control)(object)this).Page.Master;
		DialogMaster val = (DialogMaster)(object)((master is DialogMaster) ? master : null);
		if (val != null)
		{
			val.OkButton.OnClientClick = "doCancel()";
			val.OkButton.Focus();
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ClientCancelButtonSuppressor", "document.getElementById('CancelButton').style.display = 'none';var cancelButton = document.getElementById('CancelButton');var cancelButtonTd = cancelButton.parentElement;cancelButtonTd.style.display = 'none';");
	}
}
