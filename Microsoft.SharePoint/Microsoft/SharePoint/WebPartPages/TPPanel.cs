using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F77 RID: 12151
	internal sealed class TPPanel : Panel
	{
		// Token: 0x170097B5 RID: 38837
		// (get) Token: 0x0601D736 RID: 120630 RVA: 0x00A2325A File Offset: 0x00A2145A
		private string StateFieldName
		{
			get
			{
				return this._control.Attributes["id"] + "_STATEFIELD";
			}
		}

		// Token: 0x0601D737 RID: 120631 RVA: 0x00A2327C File Offset: 0x00A2147C
		private void ApplyExpandedState()
		{
			if (!this.ExpandCollapseSupported)
			{
				return;
			}
			string text;
			string text2;
			if (this._expanded)
			{
				text = this._altTextCollapse;
				text2 = this.MinusImageUrl;
				this._control.Style["display"] = "";
			}
			else
			{
				text = this._altTextExpand;
				text2 = this.PlusImageUrl;
				this._control.Style["display"] = "none";
			}
			this._expandCollapseImgControl.Text = string.Format("<a id=\"{5}\" href=\"#\" onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' style='cursor:hand' onclick=\"{0}\" title=\"{1}\" >&#160;<img id=\"{2}\" alt=\"{3}\" border=\"0\" src=\"{4}\" />&#160;</a>", new object[]
			{
				this._expandCollapseCmd,
				SPHttpUtility.HtmlEncode(text),
				this._expandCollapseImgName,
				SPHttpUtility.HtmlEncode(text),
				SPHttpUtility.NoEncode(text2),
				this._expandCollapseImgAnchorName
			});
			this._expandCollapseAnchorControl.Text = string.Format("<a tabindex=\"-1\"  onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' id=\"{0}\" style='cursor:hand' onclick=\"{1}\" title=\"{2}\" > &#160;{3}</a>", new object[]
			{
				this._expandCollapseAnchorName,
				this._expandCollapseCmd,
				SPHttpUtility.HtmlEncode(text),
				SPHttpUtility.HtmlEncode(this._displayName)
			});
		}

		// Token: 0x170097B6 RID: 38838
		// (get) Token: 0x0601D738 RID: 120632 RVA: 0x00A23385 File Offset: 0x00A21585
		// (set) Token: 0x0601D739 RID: 120633 RVA: 0x00A2338D File Offset: 0x00A2158D
		internal bool Expanded
		{
			get
			{
				return this._expanded;
			}
			set
			{
				if (!this.ExpandCollapseSupported)
				{
					return;
				}
				this._expanded = value;
				this._expandedWasSet = true;
			}
		}

		// Token: 0x170097B7 RID: 38839
		// (get) Token: 0x0601D73A RID: 120634 RVA: 0x00A233A6 File Offset: 0x00A215A6
		private bool ExpandCollapseSupported
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601D73B RID: 120635 RVA: 0x00A233AC File Offset: 0x00A215AC
		public TPPanel(string displayName, WebControl control, bool expandedByDefault)
		{
			this._control = control;
			this._displayName = displayName;
			this.ExpandedByDefault = expandedByDefault;
			this._expanded = this.ExpandedByDefault;
			if (this.ExpandCollapseSupported)
			{
				base.PreRender += this.TPPanelPreRender;
				this._altTextExpand = WebPartPageResource.GetStringTemp("ExpandPanel", this._displayName);
				this._altTextCollapse = WebPartPageResource.GetStringTemp("CollapsePanel", this._displayName);
				this._expandCollapseAnchorName = this._control.Attributes["id"] + "_ANCHOR";
				this._expandCollapseImgName = this._control.Attributes["id"] + "_IMAGE";
				this._expandCollapseImgAnchorName = this._control.Attributes["id"] + "_IMAGEANCHOR";
				this._expandCollapseCmd = string.Format("javascript:MSOTlPn_ToggleDisplay('{0}', '{1}', '{2}', '{3}', '{4}','{5}'); return false;", new object[]
				{
					this._control.Attributes["id"],
					this._expandCollapseImgName,
					this._expandCollapseAnchorName,
					SPHttpUtility.EcmaScriptStringLiteralEncode(this._altTextExpand),
					SPHttpUtility.EcmaScriptStringLiteralEncode(this._altTextCollapse),
					this._expandCollapseImgAnchorName
				});
			}
			this.EnsureChildControls();
		}

		// Token: 0x0601D73C RID: 120636 RVA: 0x00A23528 File Offset: 0x00A21728
		protected override void CreateChildControls()
		{
			Table table = new Table();
			table.CellPadding = 0;
			table.CellSpacing = 0;
			table.Width = TPPanel.TableWidth;
			table.EnableViewState = false;
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.Attributes["class"] = "UserSectionTitle";
			if (this.ExpandCollapseSupported)
			{
				this._expandCollapseImgControl = new LiteralControl();
				htmlGenericControl.Controls.Add(this._expandCollapseImgControl);
				this._expandCollapseAnchorControl = new LiteralControl();
				htmlGenericControl.Controls.Add(this._expandCollapseAnchorControl);
			}
			else
			{
				htmlGenericControl.Controls.Add(new LiteralControl("<label><b>&nbsp;" + SPHttpUtility.HtmlEncode(this._displayName) + "</b></label>"));
			}
			table.Rows.Add(tableRow);
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(htmlGenericControl);
			this.Controls.Add(table);
			this.Controls.Add(this._control);
		}

		// Token: 0x0601D73D RID: 120637 RVA: 0x00A23638 File Offset: 0x00A21838
		private void TPPanelPreRender(object sender, EventArgs eventArgs)
		{
			if (!this._expandedWasSet && SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.StateFieldName, SPRequestParameterSource.Form) != null)
			{
				this.Expanded = SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.StateFieldName, SPRequestParameterSource.Form) != "0";
			}
			this.ApplyExpandedState();
			this.Page.ClientScript.RegisterHiddenField(this.StateFieldName, this.Expanded ? "1" : "0");
			this._expandedWasSet = false;
		}

		// Token: 0x04018ABF RID: 101055
		private const string ToggleDisplayFunctionName = "MSOTlPn_ToggleDisplay";

		// Token: 0x04018AC0 RID: 101056
		private const string ToggleDisplayFunctionTemplate = "javascript:MSOTlPn_ToggleDisplay('{0}', '{1}', '{2}', '{3}', '{4}','{5}'); return false;";

		// Token: 0x04018AC1 RID: 101057
		private const string ExpandCollapseKeydownHandler = "onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);'";

		// Token: 0x04018AC2 RID: 101058
		private const string ImageControlTemplate = "<a id=\"{5}\" href=\"#\" onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' style='cursor:hand' onclick=\"{0}\" title=\"{1}\" >&#160;<img id=\"{2}\" alt=\"{3}\" border=\"0\" src=\"{4}\" />&#160;</a>";

		// Token: 0x04018AC3 RID: 101059
		private const string AnchorControlTemplate = "<a tabindex=\"-1\"  onkeydown='WebPartMenuKeyboardClick(this, 13, 32, event);' id=\"{0}\" style='cursor:hand' onclick=\"{1}\" title=\"{2}\" > &#160;{3}</a>";

		// Token: 0x04018AC4 RID: 101060
		internal const string StateFieldSuffix = "_STATEFIELD";

		// Token: 0x04018AC5 RID: 101061
		internal const string Nbsp = "&#160;";

		// Token: 0x04018AC6 RID: 101062
		private static readonly Unit TableWidth = Unit.Percentage(100.0);

		// Token: 0x04018AC7 RID: 101063
		private LiteralControl _expandCollapseImgControl;

		// Token: 0x04018AC8 RID: 101064
		private LiteralControl _expandCollapseAnchorControl;

		// Token: 0x04018AC9 RID: 101065
		private bool _expanded;

		// Token: 0x04018ACA RID: 101066
		private bool _expandedWasSet;

		// Token: 0x04018ACB RID: 101067
		public bool ExpandedByDefault;

		// Token: 0x04018ACC RID: 101068
		private WebControl _control;

		// Token: 0x04018ACD RID: 101069
		private string _expandCollapseCmd;

		// Token: 0x04018ACE RID: 101070
		private string _expandCollapseImgName;

		// Token: 0x04018ACF RID: 101071
		private string _expandCollapseImgAnchorName;

		// Token: 0x04018AD0 RID: 101072
		private string _expandCollapseAnchorName;

		// Token: 0x04018AD1 RID: 101073
		private string _altTextExpand;

		// Token: 0x04018AD2 RID: 101074
		private string _altTextCollapse;

		// Token: 0x04018AD3 RID: 101075
		private string _displayName;

		// Token: 0x04018AD4 RID: 101076
		private string PlusImageUrl = Utility.MakeLayoutsRootServerRelative("images/TPMax2.gif");

		// Token: 0x04018AD5 RID: 101077
		private string MinusImageUrl = Utility.MakeLayoutsRootServerRelative("images/TPMin2.gif");
	}
}
