using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002293 RID: 8851
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FeatureLinkSections : Table
	{
		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06015BA7 RID: 88999 RVA: 0x00853044 File Offset: 0x00851244
		// (remove) Token: 0x06015BA8 RID: 89000 RVA: 0x0085307C File Offset: 0x0085127C
		public event EventHandler<AddLinkEventArgs> AddLink;

		// Token: 0x06015BA9 RID: 89001 RVA: 0x008530B1 File Offset: 0x008512B1
		protected virtual void OnAddLink(AddLinkEventArgs e)
		{
			if (this.AddLink != null)
			{
				this.AddLink(this, e);
			}
		}

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06015BAA RID: 89002 RVA: 0x008530C8 File Offset: 0x008512C8
		// (remove) Token: 0x06015BAB RID: 89003 RVA: 0x00853100 File Offset: 0x00851300
		public event EventHandler<AddGroupEventArgs> AddGroup;

		// Token: 0x06015BAC RID: 89004 RVA: 0x00853135 File Offset: 0x00851335
		protected virtual void OnAddGroup(AddGroupEventArgs e)
		{
			if (this.AddGroup != null)
			{
				this.AddGroup(this, e);
			}
		}

		// Token: 0x17006747 RID: 26439
		// (get) Token: 0x06015BAD RID: 89005 RVA: 0x0085314C File Offset: 0x0085134C
		// (set) Token: 0x06015BAE RID: 89006 RVA: 0x00853177 File Offset: 0x00851377
		public int Columns
		{
			get
			{
				if (this.ViewState["Columns"] == null)
				{
					return 2;
				}
				return (int)this.ViewState["Columns"];
			}
			set
			{
				if (value > 0)
				{
					this.ViewState["Columns"] = value;
				}
			}
		}

		// Token: 0x17006748 RID: 26440
		// (get) Token: 0x06015BAF RID: 89007 RVA: 0x00853193 File Offset: 0x00851393
		// (set) Token: 0x06015BB0 RID: 89008 RVA: 0x008531BF File Offset: 0x008513BF
		public int ColumnSpacing
		{
			get
			{
				if (this.ViewState["ColumnSpacing"] == null)
				{
					return 16;
				}
				return (int)this.ViewState["ColumnSpacing"];
			}
			set
			{
				if (value > 0)
				{
					this.ViewState["ColumnSpacing"] = value;
				}
			}
		}

		// Token: 0x17006749 RID: 26441
		// (get) Token: 0x06015BB1 RID: 89009 RVA: 0x008531DC File Offset: 0x008513DC
		// (set) Token: 0x06015BB2 RID: 89010 RVA: 0x00853209 File Offset: 0x00851409
		public string Location
		{
			get
			{
				string text = this.ViewState["Location"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Location"] = value;
			}
		}

		// Token: 0x1700674A RID: 26442
		// (get) Token: 0x06015BB3 RID: 89011 RVA: 0x0085321C File Offset: 0x0085141C
		// (set) Token: 0x06015BB4 RID: 89012 RVA: 0x00853249 File Offset: 0x00851449
		public string GroupId
		{
			get
			{
				string text = this.ViewState["GroupId"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["GroupId"] = value;
			}
		}

		// Token: 0x1700674B RID: 26443
		// (get) Token: 0x06015BB5 RID: 89013 RVA: 0x0085325C File Offset: 0x0085145C
		// (set) Token: 0x06015BB6 RID: 89014 RVA: 0x00853273 File Offset: 0x00851473
		public string FeatureScope
		{
			get
			{
				return this.ViewState["FeatureScope"] as string;
			}
			set
			{
				this.ViewState["FeatureScope"] = value;
			}
		}

		// Token: 0x1700674C RID: 26444
		// (get) Token: 0x06015BB7 RID: 89015 RVA: 0x00853288 File Offset: 0x00851488
		// (set) Token: 0x06015BB8 RID: 89016 RVA: 0x008532C4 File Offset: 0x008514C4
		public string LinkSectionPath
		{
			get
			{
				string text = this.ViewState["LinkSectionPath"] as string;
				if (text != null)
				{
					return text;
				}
				return "~/" + SPUtility.ContextControlTemplatesFolder + "/";
			}
			set
			{
				this.ViewState["LinkSectionPath"] = value;
			}
		}

		// Token: 0x1700674D RID: 26445
		// (get) Token: 0x06015BB9 RID: 89017 RVA: 0x008532D7 File Offset: 0x008514D7
		// (set) Token: 0x06015BBA RID: 89018 RVA: 0x00853302 File Offset: 0x00851502
		public bool VerticallyAlignSections
		{
			get
			{
				return this.ViewState["VerticallyAlignSections"] != null && (bool)this.ViewState["VerticallyAlignSections"];
			}
			set
			{
				this.ViewState["VerticallyAlignSections"] = value;
			}
		}

		// Token: 0x1700674E RID: 26446
		// (get) Token: 0x06015BBB RID: 89019 RVA: 0x0085331C File Offset: 0x0085151C
		// (set) Token: 0x06015BBC RID: 89020 RVA: 0x00853349 File Offset: 0x00851549
		public string LinkSectionControl
		{
			get
			{
				string text = this.ViewState["LinkSectionControl"] as string;
				if (text != null)
				{
					return text;
				}
				return "LinkSection.ascx";
			}
			set
			{
				this.ViewState["LinkSectionControl"] = value;
			}
		}

		// Token: 0x06015BBD RID: 89021 RVA: 0x0085335C File Offset: 0x0085155C
		private Control AddColumnCell(TableRow row, int columnIndex)
		{
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-linksection-columnBox";
			row.Cells.Add(tableCell);
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("table");
			tableCell.Controls.Add(htmlGenericControl);
			htmlGenericControl.Attributes["class"] = "ms-linksection-column";
			if (columnIndex != this.Columns - 1)
			{
				row.Cells.Add(new TableCell());
			}
			return htmlGenericControl;
		}

		// Token: 0x06015BBE RID: 89022 RVA: 0x008533D0 File Offset: 0x008515D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			IList<LinkSection> list = this.ReadLinkSections();
			TableRow tableRow = null;
			this.Columns = Math.Min(this.Columns, list.Count);
			if (!this.VerticallyAlignSections)
			{
				tableRow = new TableRow();
				this.Rows.Add(tableRow);
				for (int i = 0; i < this.Columns; i++)
				{
					this.AddColumnCell(tableRow, i);
				}
			}
			int num = 0;
			foreach (LinkSection linkSection in list)
			{
				if (linkSection.Visible)
				{
					int num2 = num % this.Columns;
					Control control;
					if (!this.VerticallyAlignSections)
					{
						int num3 = num2 * 2;
						control = tableRow.Cells[num3].Controls[0];
					}
					else
					{
						if (num2 == 0)
						{
							tableRow = new TableRow();
							this.Rows.Add(tableRow);
						}
						control = this.AddColumnCell(tableRow, num2);
					}
					control.Controls.Add(linkSection);
					num++;
				}
			}
			int num4 = Math.Min(this.Columns, num);
			this.Columns = num4;
		}

		// Token: 0x06015BBF RID: 89023 RVA: 0x00853504 File Offset: 0x00851704
		protected virtual IList<LinkSection> ReadLinkSections()
		{
			return this.GetAllGroups();
		}

		// Token: 0x06015BC0 RID: 89024 RVA: 0x0085350C File Offset: 0x0085170C
		private IList<LinkSection> GetAllGroups()
		{
			List<LinkSection> list = new List<LinkSection>();
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPCustomActionGroupElement> list2 = availableProvider.QueryForCustomActionGroups(contextWeb, this.FeatureScope, this.Location);
			foreach (SPCustomActionGroupElement spcustomActionGroupElement in list2)
			{
				List<SPCustomActionElement> list3 = availableProvider.QueryForCustomActions(contextWeb, null, this.FeatureScope, this.Location, spcustomActionGroupElement.Id);
				LinkSection linkSection = (LinkSection)this.Page.LoadControl(this.LinkSectionPath + this.LinkSectionControl);
				bool flag = false;
				if (!string.IsNullOrEmpty(spcustomActionGroupElement.UrlAction))
				{
					flag = true;
					HyperLink hyperLink = FeatureLinkSections.ActionGroupToHyperlink(spcustomActionGroupElement);
					hyperLink.ToolTip = SPHttpUtility.NoEncode(spcustomActionGroupElement.Description);
					linkSection.Template_Title = new LinkSectionGenericTemplate(hyperLink);
					LinkSectionHyperlinkedImageTemplate linkSectionHyperlinkedImageTemplate = new LinkSectionHyperlinkedImageTemplate();
					linkSectionHyperlinkedImageTemplate.Image.ImageUrl = SPHttpUtility.UrlPathEncode(spcustomActionGroupElement.ImageUrl, false);
					string text = SPHttpUtility.NoEncode(spcustomActionGroupElement.Description);
					if (text == null)
					{
						text = string.Empty;
					}
					linkSectionHyperlinkedImageTemplate.Image.Attributes.Add("alt", text);
					linkSectionHyperlinkedImageTemplate.Link.NavigateUrl = SPHttpUtility.UrlPathEncode(spcustomActionGroupElement.UrlAction, false);
					linkSection.Template_Image = linkSectionHyperlinkedImageTemplate;
				}
				else
				{
					LinkSectionImageTemplate linkSectionImageTemplate = new LinkSectionImageTemplate();
					linkSectionImageTemplate.Image.ImageUrl = SPHttpUtility.UrlPathEncode(spcustomActionGroupElement.ImageUrl, false);
					linkSectionImageTemplate.Image.Attributes.Add("alt", string.Empty);
					linkSection.Template_Image = linkSectionImageTemplate;
				}
				linkSection.Title = SPHttpUtility.NoEncode(spcustomActionGroupElement.Title);
				linkSection.Description = SPHttpUtility.NoEncode(spcustomActionGroupElement.Description);
				linkSection.ID = SPHttpUtility.HtmlEncode(spcustomActionGroupElement.Id);
				foreach (SPCustomActionElement spcustomActionElement in list3)
				{
					HyperLink hyperLink2 = FeatureLinkHelper.ActionToHyperLink(spcustomActionElement);
					if (DeltaPage.IsRenderingDelta(this.Page))
					{
						hyperLink2.Attributes["onclick"] = "return STSNavigate(this.href);";
					}
					this.OnAddLink(new AddLinkEventArgs(hyperLink2, spcustomActionElement));
					if (hyperLink2.Visible)
					{
						hyperLink2.TabIndex = this.TabIndex;
						linkSection.Links.Controls.Add(hyperLink2);
					}
				}
				linkSection.Visible = linkSection.Visible || linkSection.Links.Controls.Count > 0 || flag;
				this.OnAddGroup(new AddGroupEventArgs(linkSection, spcustomActionGroupElement));
				list.Add(linkSection);
			}
			return list;
		}

		// Token: 0x06015BC1 RID: 89025 RVA: 0x008537F4 File Offset: 0x008519F4
		internal static HyperLink ActionGroupToHyperlink(SPCustomActionGroupElement group)
		{
			HyperLink hyperLink = new HyperLink();
			string serverRelativeUrlAction = group.ServerRelativeUrlAction;
			hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(serverRelativeUrlAction, false);
			hyperLink.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(group.Title);
			hyperLink.ID = SPHttpUtility.HtmlEncode(group.Id);
			return hyperLink;
		}
	}
}
