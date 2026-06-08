using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002381 RID: 9089
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPGridViewRow : GridViewRow
	{
		// Token: 0x17006A2C RID: 27180
		// (get) Token: 0x060163CE RID: 91086 RVA: 0x00885359 File Offset: 0x00883559
		// (set) Token: 0x060163CF RID: 91087 RVA: 0x00885361 File Offset: 0x00883561
		public SPGridView GridView
		{
			get
			{
				return this.gridView;
			}
			set
			{
				this.gridView = value;
			}
		}

		// Token: 0x17006A2D RID: 27181
		// (get) Token: 0x060163D0 RID: 91088 RVA: 0x0088536A File Offset: 0x0088356A
		// (set) Token: 0x060163D1 RID: 91089 RVA: 0x00885381 File Offset: 0x00883581
		public string HeaderText
		{
			get
			{
				return this.ViewState["HeaderText"] as string;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		// Token: 0x17006A2E RID: 27182
		// (get) Token: 0x060163D2 RID: 91090 RVA: 0x00885394 File Offset: 0x00883594
		// (set) Token: 0x060163D3 RID: 91091 RVA: 0x008853AB File Offset: 0x008835AB
		public string HeaderImageUrl
		{
			get
			{
				return this.ViewState["HeaderImageUrl"] as string;
			}
			set
			{
				this.ViewState["HeaderImageUrl"] = value;
			}
		}

		// Token: 0x17006A2F RID: 27183
		// (get) Token: 0x060163D4 RID: 91092 RVA: 0x008853BE File Offset: 0x008835BE
		// (set) Token: 0x060163D5 RID: 91093 RVA: 0x008853D5 File Offset: 0x008835D5
		public string HeaderImageDescription
		{
			get
			{
				return this.ViewState["HeaderImageDescription"] as string;
			}
			set
			{
				this.ViewState["HeaderImageDescription"] = value;
			}
		}

		// Token: 0x17006A30 RID: 27184
		// (get) Token: 0x060163D6 RID: 91094 RVA: 0x008853E8 File Offset: 0x008835E8
		// (set) Token: 0x060163D7 RID: 91095 RVA: 0x008853FF File Offset: 0x008835FF
		public string HeaderDescription
		{
			get
			{
				return this.ViewState["HeaderDescription"] as string;
			}
			set
			{
				this.ViewState["HeaderDescription"] = value;
			}
		}

		// Token: 0x060163D8 RID: 91096 RVA: 0x00885412 File Offset: 0x00883612
		public SPGridViewRow(int rowIndex, int dataItemIndex, DataControlRowType rowType, DataControlRowState rowState, SPGridView gridView, string headerText)
			: base(rowIndex, dataItemIndex, rowType, rowState)
		{
			if (!string.IsNullOrEmpty(headerText))
			{
				this.m_strHeaderText = headerText;
			}
			this.gridView = gridView;
		}

		// Token: 0x060163D9 RID: 91097 RVA: 0x00885438 File Offset: 0x00883638
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!string.IsNullOrEmpty(this.m_strHeaderText))
			{
				this.HeaderText = this.m_strHeaderText;
			}
		}

		// Token: 0x060163DA RID: 91098 RVA: 0x0088545A File Offset: 0x0088365A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs arguments)
		{
			this.PromoteRowAttributes(this);
		}

		// Token: 0x060163DB RID: 91099 RVA: 0x00885464 File Offset: 0x00883664
		private void PromoteRowAttributes(Control currentControl)
		{
			SPGridViewRowAttributeValue spgridViewRowAttributeValue = currentControl as SPGridViewRowAttributeValue;
			if (spgridViewRowAttributeValue != null && !string.IsNullOrEmpty(spgridViewRowAttributeValue.Name))
			{
				base.Attributes.Add(spgridViewRowAttributeValue.Name, spgridViewRowAttributeValue.Value);
			}
			foreach (object obj in currentControl.Controls)
			{
				Control control = (Control)obj;
				this.PromoteRowAttributes(control);
			}
		}

		// Token: 0x060163DC RID: 91100 RVA: 0x008854EC File Offset: 0x008836EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.GridView.AllowGrouping && !string.IsNullOrEmpty(this.HeaderText))
			{
				bool flag = false;
				if (!this.GridView.FirstHeaderRowHasBeenRendered)
				{
					flag = true;
					this.GridView.FirstHeaderRowHasBeenRendered = true;
				}
				if (flag)
				{
					output.Write("<tr><td style=\"width:20px\"></td><td style=\"width:100%\" colspan=\"99\"></td></tr>");
				}
				output.Write("<tr class=\"ms-gb\" ishdr=\"true\" isexp=\"true\"");
				output.Write(">");
				output.Write("<td colspan=\"100\" nowrap=\"nowrap\">");
				bool flag2 = false;
				if (!string.IsNullOrEmpty(this.GridView.GroupMenu.MenuTemplateId) || !string.IsNullOrEmpty(this.HeaderDescription))
				{
					output.Write("<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tr class=\"ms-gb\" ><td>");
					flag2 = true;
				}
				if (this.GridView.AllowGroupCollapse)
				{
					output.Write("<a href=\"javascript:\" onclick=\"ToggleSPGridViewGroup(this, ");
					output.Write(flag2 ? "true" : "false");
					output.Write(")\" title=\"");
					output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("ExpandCollapseAltText", new object[0])));
					output.Write(" ");
					output.Write(SPHttpUtility.HtmlEncode(this.HeaderText));
					output.Write("\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/minus.gif\" border=\"0\" alt=\"");
					output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("ExpandCollapseAltText", new object[0])));
					output.Write(" ");
					output.Write(SPHttpUtility.HtmlEncode(this.HeaderText));
					output.Write("\"/></a>&#160;");
					if (flag)
					{
						output.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/plus.gif\" border=\"0\" alt=\"\" style=\"display:none\" />");
					}
				}
				if (!string.IsNullOrEmpty(this.HeaderImageUrl))
				{
					output.Write("<img src=\"");
					output.Write(SPHttpUtility.HtmlUrlAttributeEncode(this.HeaderImageUrl));
					output.Write("\" border=\"0\" alt=\"");
					if (!string.IsNullOrEmpty(this.HeaderImageDescription))
					{
						output.Write(SPHttpUtility.HtmlEncode(this.HeaderImageDescription));
					}
					output.Write("\" />&#160;");
				}
				if (!string.IsNullOrEmpty(this.GridView.GroupMenu.MenuTemplateId))
				{
					output.Write("</td><td>");
					Menu menu = this.Cells[0].Controls[0] as Menu;
					if (menu != null)
					{
						if (string.IsNullOrEmpty(menu.Text))
						{
							menu.Text = SPHttpUtility.NoEncode(this.HeaderText);
						}
						if (string.IsNullOrEmpty(menu.TextCssClass))
						{
							menu.TextCssClass = "ms-bold";
						}
						menu.Visible = true;
						menu.RenderControl(output);
						menu.Visible = false;
					}
					if (!string.IsNullOrEmpty(this.HeaderDescription))
					{
						output.Write("</td><td class=\"ms-descriptiontext\">");
						output.Write(SPHttpUtility.HtmlEncode(this.HeaderDescription));
					}
					output.Write("</td></tr></table>");
				}
				else
				{
					if (!string.IsNullOrEmpty(this.HeaderDescription))
					{
						output.Write("</td><td class=\"ms-bold\">");
					}
					output.Write(SPHttpUtility.HtmlEncode(this.HeaderText));
					if (!string.IsNullOrEmpty(this.HeaderDescription))
					{
						output.Write("</td><td>");
						output.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"20\" height=\"1\" alt=\"\" /></td>");
						output.Write("<td class=\"ms-descriptiontext\">");
						output.Write(SPHttpUtility.HtmlEncode(this.HeaderDescription));
						output.Write("</td></tr></table>");
					}
				}
				output.WriteLine("</td></tr>");
			}
			base.Render(output);
		}

		// Token: 0x0400E3B0 RID: 58288
		private string m_strHeaderText;

		// Token: 0x0400E3B1 RID: 58289
		private SPGridView gridView;
	}
}
