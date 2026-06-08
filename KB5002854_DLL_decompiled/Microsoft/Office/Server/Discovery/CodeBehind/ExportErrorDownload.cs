using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ExportErrorDownload : LayoutsPageBase
{
	private const string SelectedSourcesQueryStringName = "sourceIds";

	protected HtmlAnchor exportDownloadReport;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			exportDownloadReport.HRef = Export.InMemoryDownloadLink(Case.Current, ((Page)this).Request.QueryString["sourceIds"]);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public void CloseBtn_Click(object sender, EventArgs e)
	{
		CloseFormOnReturn();
	}

	private void CloseFormOnReturn()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    {\r\n                      SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK);\r\n                    }\r\n                    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', closeCurrentDialog);");
		}
		else
		{
			SPUtility.Redirect(EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoverySourcesList), (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}
}
