using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PWSListTemplatePart : PWAPart
{
	private const string ColNameProjId = "ProjId";

	private const string ColNameProjName = "ProjName";

	private const string ColNameActive = "Active";

	private const string ColNamePostponed = "Postponed";

	private const string ColNameClosed = "Closed";

	protected XmlGrid _XmlGrid;

	protected HtmlGenericControl _MsgDiv;

	private DataTable _Data;

	protected abstract PWSListTemplateType _PWSListTemplateType { get; }

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		_XmlGrid = TemplateContainer.FindControl("Grid") as XmlGrid;
		_MsgDiv = TemplateContainer.FindControl("MsgDiv") as HtmlGenericControl;
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		InitGrid();
		base.PWA_OnLoad(e);
	}

	private void InitGrid()
	{
		_Data = PjContext.PSI.PWAWebService.ProjectReadIssueAndRiskDataFromReportingStore(_PWSListTemplateType);
		if (!((Control)(object)this).Page.IsPostBack || _XmlGrid.GridStructure == null)
		{
			_XmlGrid.GridStructure = GetGridStruct(_PWSListTemplateType);
			_XmlGrid.HeaderStyle.Height = new Unit(22);
		}
		_XmlGrid.DataSource = _Data;
		_XmlGrid.AllowSorting = true;
		_XmlGrid.BackImageUrl = string.Empty;
		_MsgDiv.Visible = _Data.Rows.Count == 0;
	}

	private XmlGridStructure GetGridStruct(PWSListTemplateType templateType)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("ProjName", PJUtility.GetLocalizedString("PWS_ISSUE_RISK_CTR_GRID_COL_LBL_NAME"), "ProjName", editable: false, PjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Active", PJUtility.GetLocalizedString("PWS_ISSUE_RISK_CTR_GRID_COL_LBL_ACTIVE"), "Active", editable: false, PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("Postponed", PJUtility.GetLocalizedString("PWS_ISSUE_RISK_CTR_GRID_COL_LBL_POSTPONED"), "Postponed", editable: false, PjContext);
		XmlGridTextColumn xmlGridTextColumn3 = new XmlGridTextColumn("Closed", PJUtility.GetLocalizedString("PWS_ISSUE_RISK_CTR_GRID_COL_LBL_CLOSED"), "Closed", editable: false, PjContext);
		xmlGridStructure.KeyColumn = "ProjId";
		xmlGridTextColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		xmlGridTextColumn2.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		xmlGridTextColumn3.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(xmlGridTextColumn3);
		xmlGridStructure.AddSortColumn("ProjName", ListSortDirection.Ascending);
		if (_Data.Columns["ProjId"] != null)
		{
			string text = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? (", unescape('" + PJUtility.PJEscape(PsiUrl) + "'))") : (", unescape(\"" + PJUtility.PJEscape(PsiUrl) + "\"))"));
			string[] array = new string[5]
			{
				"javascript:Project_OnClick('{",
				_Data.Columns["ProjId"].Ordinal.ToString(CultureInfo.InvariantCulture),
				"}',",
				null,
				null
			};
			int num = (int)templateType;
			array[3] = num.ToString(CultureInfo.InvariantCulture);
			array[4] = text;
			xmlGridLinkColumn.Url = string.Concat(array);
		}
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.None;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		base.PWA_OnPreRender(e);
		string text = "\r\n   function Project_OnClick(projUid, listType, pwaSitePath)\r\n   {\r\n      PJ_NavigatePWACommonDirectoryPage(\r\n         'WSSNav.aspx?View=MyItems&Project=' + projUid\r\n         + '&WSSListType=' + listType\r\n         + '&Source=<%=PJEscape(Microsoft.SharePoint.Administration.SPAlternateUrl.ContextUri.AbsoluteUri)%>',\r\n         pwaSitePath);\r\n   }\r\n";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), ((Control)(object)this).ID + _PWSListTemplateType.ToString() + "_IssueRiskClientScript", text);
	}
}
