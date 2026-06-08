using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AnalysisProjectsDlgPage : PJDlgPage
{
	protected Label lblNoView;

	protected RichItemSwapper idRichItemSwapper;

	internal override ClientApi? JsApiType => ClientApi.AnalysisProjectsDialog;

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		InitRichItemSwapper();
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.core.js"), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, "SP.UI.Dialog.js", false);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CssRegistration.Register((Control)(object)this, JSGrid.CssRef, true, (string)null);
	}

	private void InitRichItemSwapper()
	{
		idRichItemSwapper.SourceListLabel = PJUtility.GetLocalizedString("OPTIMIZER_SELECT_PROJECTS_RICHITEMSWAPPER_SOURCE_LIST_LABEL");
		idRichItemSwapper.TargetListLabel = PJUtility.GetLocalizedString("OPTIMIZER_SELECT_PROJECTS_RICHITEMSWAPPER_TARGET_LIST_LABEL");
		idRichItemSwapper.TargetListHardLimit = 800;
		idRichItemSwapper.SourceListWidth = new Unit("450px");
		idRichItemSwapper.TargetListWidth = idRichItemSwapper.SourceListWidth;
		idRichItemSwapper.ListHeight = new Unit("400px");
		LoadViewsDropdown();
	}

	private void LoadViewsDropdown()
	{
		DropDownList dropDownList = new DropDownList();
		dropDownList.ID = "idDDView";
		dropDownList.Attributes.Add("onchange", "ChangeView();");
		dropDownList.DataSource = GetViewDataSource();
		dropDownList.DataTextField = "Text";
		dropDownList.DataValueField = "Value";
		dropDownList.DataBind();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("label");
		htmlGenericControl.InnerHtml = PJUtility.GetLocalizedString("PORTFOLIOSTRATEGY_ANALYSISPROJECTSDLG_VIEW_LABEL");
		Literal literal = new Literal();
		literal.Text = PJUtility.GetLocalizedString("SHARED_NON_BREAKING_SPACE_TEXT");
		idRichItemSwapper.SourcePanelContainer.Controls.Add(htmlGenericControl);
		idRichItemSwapper.SourcePanelContainer.Controls.Add(literal);
		idRichItemSwapper.SourcePanelContainer.Controls.Add(dropDownList);
		AddClientIDReference(dropDownList);
		htmlGenericControl.Attributes.Add("for", dropDownList.ClientID);
		lblNoView.Visible = dropDownList.Items.Count == 0;
	}

	private DataTable GetViewDataSource()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		DataSet dataSet = base.PjContext.PSI.PWAWebService.ViewGetViewReportsByType(ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION, Guid.Empty);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[0] = row["WVIEW_UID"].ToString();
			dataRow2[1] = PJUtility.TruncateWithElipse(row["WVIEW_NAME"].ToString(), 40);
			dataTable.Rows.Add(dataRow2);
		}
		return dataTable;
	}
}
