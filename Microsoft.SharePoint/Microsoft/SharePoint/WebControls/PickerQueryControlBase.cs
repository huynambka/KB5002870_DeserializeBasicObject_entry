using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D6E RID: 3438
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PickerQueryControlBase : WebControl, INamingContainer, ICallbackEventHandler
	{
		// Token: 0x17002C86 RID: 11398
		// (get) Token: 0x06009436 RID: 37942 RVA: 0x003F9E30 File Offset: 0x003F8030
		// (set) Token: 0x06009437 RID: 37943 RVA: 0x003F9E38 File Offset: 0x003F8038
		public PickerDialog PickerDialog
		{
			get
			{
				return this.mDialogControl;
			}
			set
			{
				this.mDialogControl = value;
			}
		}

		// Token: 0x17002C87 RID: 11399
		// (get) Token: 0x06009438 RID: 37944 RVA: 0x003F9E41 File Offset: 0x003F8041
		// (set) Token: 0x06009439 RID: 37945 RVA: 0x003F9E49 File Offset: 0x003F8049
		public DropDownList ColumnList
		{
			get
			{
				return this.mColumnList;
			}
			set
			{
				this.mColumnList = value;
			}
		}

		// Token: 0x17002C88 RID: 11400
		// (get) Token: 0x0600943A RID: 37946 RVA: 0x003F9E52 File Offset: 0x003F8052
		// (set) Token: 0x0600943B RID: 37947 RVA: 0x003F9E81 File Offset: 0x003F8081
		public string QueryText
		{
			get
			{
				if (this.ViewState["QUERYTEXT"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["QUERYTEXT"];
			}
			set
			{
				this.ViewState["QUERYTEXT"] = value;
			}
		}

		// Token: 0x0600943C RID: 37948 RVA: 0x003F9E94 File Offset: 0x003F8094
		protected virtual int IssueQuery(string search, string groupName, int pageIndex, int pageSize)
		{
			return 0;
		}

		// Token: 0x0600943D RID: 37949 RVA: 0x003F9E97 File Offset: 0x003F8097
		protected virtual int IssueQuery(string search, string groupName, string providerID, string hierarchynodeID, int pageIndex, int pageSize)
		{
			return 0;
		}

		// Token: 0x0600943E RID: 37950 RVA: 0x003F9E9C File Offset: 0x003F809C
		protected void ExecuteQuery(string group, string search)
		{
			this.PickerDialog.ErrorMessage = string.Empty;
			SPControl.GetContextWeb(this.Context);
			this.itemCount = 0;
			this.itemCount = this.IssueQuery(search, group, this.PickerDialog.ResultControl.CurrentPageIndex, this.PickerDialog.ResultControl.PageSize);
		}

		// Token: 0x0600943F RID: 37951 RVA: 0x003F9EFC File Offset: 0x003F80FC
		protected void ExecuteQuery(string group, string search, string providerID, string hierarchynodeid)
		{
			this.PickerDialog.ErrorMessage = string.Empty;
			SPControl.GetContextWeb(this.Context);
			this.itemCount = 0;
			this.itemCount = this.IssueQuery(search, group, providerID, hierarchynodeid, this.PickerDialog.ResultControl.CurrentPageIndex, this.PickerDialog.ResultControl.PageSize);
		}

		// Token: 0x06009440 RID: 37952 RVA: 0x003F9F5D File Offset: 0x003F815D
		public virtual PickerEntity GetEntity(DataRow dr)
		{
			return new PickerEntity();
		}

		// Token: 0x06009441 RID: 37953 RVA: 0x003F9F64 File Offset: 0x003F8164
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			base.CreateChildControls();
			Table table = new Table();
			table.Width = Unit.Percentage(100.0);
			table.Attributes.Add("cellspacing", "0");
			table.Attributes.Add("cellpadding", "0");
			TableRow tableRow = new TableRow();
			tableRow.Width = Unit.Percentage(100.0);
			Label label = new Label();
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-descriptiontext";
			tableCell.Attributes.Add("style", "white-space:nowrap");
			string text = SPHttpUtility.HtmlEncode(SPResource.GetString("PickerDialogDefaultSearchLabel", new object[0]));
			text = string.Format(CultureInfo.InvariantCulture, "<b>{0}</b>&#160;", new object[] { text });
			label.Text = text;
			tableCell.Controls.Add(label);
			this.ColumnList = new DropDownList();
			this.ColumnList.ID = "columnList";
			this.ColumnList.CssClass = "ms-pickerdropdown";
			tableCell.Controls.Add(this.ColumnList);
			tableRow.Cells.Add(tableCell);
			tableCell = new TableCell();
			tableCell.Width = Unit.Percentage(100.0);
			this.QueryTextBox = new InputFormTextBox();
			this.QueryTextBox.ID = "queryTextBox";
			this.QueryTextBox.CssClass = "ms-pickersearchbox";
			this.QueryTextBox.AccessKey = SPResource.GetString("PickerDialogSearchAccessKey", new object[0]);
			this.QueryTextBox.Width = Unit.Percentage(100.0);
			this.QueryTextBox.MaxLength = 1000;
			tableCell.Controls.Add(this.QueryTextBox);
			tableRow.Cells.Add(tableCell);
			label.AssociatedControlID = "queryTextBox";
			tableCell = new TableCell();
			this.QueryButton = new ImageButton();
			this.QueryButton.ID = "queryButton";
			if (!this.PickerDialog.ResultTypeIsJson || !this.PickerDialog.HierarchyDisplayEnabled)
			{
				this.QueryButton.OnClientClick = "executeQuery();return false;";
			}
			this.QueryButton.ToolTip = SPResource.GetString("PickerDialogSearchToolTip", new object[0]);
			this.QueryButton.AlternateText = SPResource.GetString("PickerDialogSearchToolTip", new object[0]);
			if (contextWeb.RegionalSettings.IsRightToLeft)
			{
				this.QueryButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gortl.gif";
			}
			else
			{
				this.QueryButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gosearch.gif";
			}
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.Attributes.Add("class", "ms-searchimage");
			htmlGenericControl.Controls.Add(this.QueryButton);
			tableCell.Controls.Add(htmlGenericControl);
			tableRow.Cells.Add(tableCell);
			if (this.PickerDialog.ResultTypeIsJson && this.PickerDialog.DetailedViewEnabled)
			{
				tableCell = new TableCell();
				this.ViewPicker = new DropDownList();
				this.ViewPicker.ID = "viewPicker";
				this.ViewPicker.CssClass = "ms-pickerdropdown";
				this.ViewPicker.Items.Add(new ListItem(SPResource.GetString("ListView", new object[0]), ""));
				this.ViewPicker.Items.Add(new ListItem(SPResource.GetString("DetailedView", new object[0]), ""));
				tableCell.Controls.Add(this.ViewPicker);
				tableRow.Cells.Add(tableCell);
			}
			table.Rows.Add(tableRow);
			this.Controls.Add(table);
		}

		// Token: 0x06009442 RID: 37954 RVA: 0x003FA35C File Offset: 0x003F855C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			string text = string.Empty;
			if (this.PickerDialog.ResultTypeIsJson)
			{
				text = this.Page.ClientScript.GetCallbackEventReference(this, "search", "PeoplePickerDialogHandleQueryResult", "pickerDlgCtx", "PickerDialogHandleQueryError", true);
			}
			else
			{
				text = this.Page.ClientScript.GetCallbackEventReference(this, "search", "PickerDialogHandleQueryResult", "pickerDlgCtx", "PickerDialogHandleQueryError", true);
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "__SEARCH__", string.Concat(new string[]
			{
				"\r\n                var pickerDlgCtx = new PickerDialogCallbackContext();\r\n                pickerDlgCtx.resultTableId = 'resultTable';",
				(this.ViewPicker == null) ? "" : ("pickerDlgCtx.viewPickerId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ViewPicker.ClientID) + "';"),
				"\r\n                pickerDlgCtx.queryTextBoxElementId = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.QueryTextBox.ClientID),
				"';\r\n                pickerDlgCtx.errorElementId = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.PickerDialog.ErrorLabel.ClientID),
				"';\r\n                pickerDlgCtx.htmlMessageElementId = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.PickerDialog.HtmlMessageLabel.ClientID),
				"';\r\n                pickerDlgCtx.queryButtonElementId = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.QueryButton.ClientID),
				"';\r\n                pickerDlgCtx.dialogControlElementId = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.mDialogControl.EditorControl.ClientID),
				"';\r\n\r\n                function executeQuery()\r\n                {\r\n                    var query=document.getElementById('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.QueryTextBox.ClientID),
				"');\r\n                    var list=document.getElementById('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ColumnList.ClientID),
				"');\r\n                    var search='';\r\n                    var multiParts = new Array();\r\n                    if(list!=null)\r\n                        multiParts.push(list.value);\r\n                    else\r\n                        multiParts.push('');\r\n                    multiParts.push(query.value);\r\n                    var hierarchynodeid = Microsoft.SharePoint.ApplicationPages.GenericPicker.getHierarchyNodeID();\r\n                    if(hierarchynodeid == null)\r\n                        hierarchynodeid = ('');\r\n                    multiParts.push(hierarchynodeid);\r\n                    var providerid = Microsoft.SharePoint.ApplicationPages.GenericPicker.getClaimsID();\r\n                    if(providerid == null)\r\n                        providerid = ('');\r\n                    multiParts.push(providerid); \r\n                    search = ConvertMultiColumnValueToString(multiParts);\r\n                    PickerDialogSetClearState();\r\n                    PickerDialogShowWait(pickerDlgCtx);\r\n                    ",
				text,
				";\r\n                }\r\n"
			}));
			this.QueryTextBox.Text = this.QueryText;
			this.QueryTextBox.Attributes.Add("onkeydown", "var e=event; if(!e) e=window.event; if(!browseris.safari && e.keyCode==13) { document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.QueryButton.ClientID) + "').click(); return false; }");
			if (this.QueryTextBox.Text.Length > 0 && !this.Page.IsPostBack)
			{
				string text2 = string.Empty;
				if (this.ColumnList.SelectedItem != null)
				{
					text2 = this.ColumnList.SelectedItem.Value;
				}
				this.ExecuteQuery(text2, this.QueryText);
			}
			string text3 = string.Empty;
			PeoplePickerDialog peoplePickerDialog = this.PickerDialog as PeoplePickerDialog;
			if (peoplePickerDialog != null && peoplePickerDialog.ResultTypeIsJson)
			{
				string text4 = peoplePickerDialog.StrJsonHierarchyTreeFromSPGroup();
				if (!string.IsNullOrEmpty(text4))
				{
					text3 = "g_strJsonSPGroup='" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "';_spBodyOnLoadFunctionNames.push('RenderGroupOnStartup');";
					ScriptLink.RegisterOnDemand(this.Page, "PickerScriptResources.resx", false);
					ScriptLink.RegisterOnDemand(this.Page, "SP.Core.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "PickerHierarchyControl.js", false);
				}
			}
			SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "SetFocus", string.Concat(new string[]
			{
				"var objQueryTextBox = document.getElementById('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.QueryTextBox.ClientID),
				"'); \r\n                                if (objQueryTextBox != null)\r\n                                {\r\n                                    try\r\n                                    {\r\n                                        objQueryTextBox.focus();\r\n                                    }\r\n                                    catch(e)\r\n                                    {\r\n                                    }\r\n                                }",
				text3,
				"\r\n                                "
			}));
		}

		// Token: 0x06009443 RID: 37955 RVA: 0x003FA6A0 File Offset: 0x003F88A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaiseCallbackEvent(string eventArgument)
		{
			this.inputArgument = eventArgument;
		}

		// Token: 0x06009444 RID: 37956 RVA: 0x003FA6A9 File Offset: 0x003F88A9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetCallbackResult()
		{
			return this.InvokeCallbackEvent(this.inputArgument);
		}

		// Token: 0x06009445 RID: 37957 RVA: 0x003FA6B8 File Offset: 0x003F88B8
		private string InvokeCallbackEvent(string eventArgument)
		{
			this.EnsureChildControls();
			string text = string.Empty;
			string text2 = string.Empty;
			string text3;
			string text4;
			if (string.IsNullOrEmpty(eventArgument))
			{
				text3 = string.Empty;
				text4 = string.Empty;
			}
			else
			{
				List<string> list = SPUtility.ParseMultiColumnValue(eventArgument);
				if (list.Count < 2)
				{
					throw new ArgumentException();
				}
				text3 = list[0];
				text4 = list[1];
				if (list.Count == 4)
				{
					text = list[2];
					text2 = list[3];
					if (string.Compare(text2, PickerDialog.DefaultTreeName, StringComparison.Ordinal) == 0)
					{
						text2 = "";
					}
				}
			}
			this.PickerDialog.ResultControl.CurrentPageIndex = 1;
			if (this.PickerDialog.ResultTypeIsJson)
			{
				this.ExecuteQuery(text3, text4, text2, text);
			}
			else
			{
				this.ExecuteQuery(text3, text4);
			}
			return SPUtility.ConvertMultiColumnValueToString(new List<string>
			{
				this.itemCount.ToString(CultureInfo.InvariantCulture),
				this.PickerDialog.ErrorMessage,
				this.PickerDialog.HtmlMessage,
				this.PickerDialog.ResultControl.GenerateResults()
			}, true);
		}

		// Token: 0x04005263 RID: 21091
		private const string strQueryText = "QUERYTEXT";

		// Token: 0x04005264 RID: 21092
		private string inputArgument;

		// Token: 0x04005265 RID: 21093
		private int itemCount;

		// Token: 0x04005266 RID: 21094
		protected DropDownList mColumnList;

		// Token: 0x04005267 RID: 21095
		protected DropDownList ViewPicker;

		// Token: 0x04005268 RID: 21096
		protected PickerDialog mDialogControl;

		// Token: 0x04005269 RID: 21097
		protected ImageButton QueryButton;

		// Token: 0x0400526A RID: 21098
		protected ImageButton TreeToggleButton;

		// Token: 0x0400526B RID: 21099
		protected TextBox QueryTextBox;
	}
}
