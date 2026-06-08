using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ExportDownload : LayoutsPageBase
{
	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected HtmlAnchor exportDownloadReport;

	protected HtmlAnchor exportDownloadResults;

	protected Button btnClose;

	protected Literal exportDownloadHeader;

	protected Literal exportDownloadDescription;

	protected override void OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack && SPContext.Current.ListItem != null)
		{
			Export export = new Export(SPContext.Current.ListItem, Case.Current);
			if (export != null)
			{
				dlgTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				btnClose.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageClose;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportDownloadHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportDownloadDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadReport.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportDownloadReportLink;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadReport.HRef = export.ResultLink;
				exportDownloadReport.Disabled = !((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)6);
				exportDownloadResults.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportDownloadResultsLink;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadResults.HRef = export.DownloadLink;
				exportDownloadResults.Disabled = !((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)6);
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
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
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { var results = {};\r\n                      results['redirectLink'] = '" + EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList) + "';SP.UI.ModalDialog.get_childDialog().set_returnValue(results);\r\n                      SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK);\r\n                    }\r\n                    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', closeCurrentDialog);");
		}
		else
		{
			SPUtility.Redirect(EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList), (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}
}
