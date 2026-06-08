using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200228F RID: 8847
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FeatureLinks : WebControl
	{
		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06015B90 RID: 88976 RVA: 0x00852914 File Offset: 0x00850B14
		// (remove) Token: 0x06015B91 RID: 88977 RVA: 0x0085294C File Offset: 0x00850B4C
		public event EventHandler<AddLinkEventArgs> AddLink;

		// Token: 0x06015B92 RID: 88978 RVA: 0x00852981 File Offset: 0x00850B81
		protected virtual void OnAddLink(AddLinkEventArgs e)
		{
			if (this.AddLink != null)
			{
				this.AddLink(this, e);
			}
		}

		// Token: 0x1700673E RID: 26430
		// (get) Token: 0x06015B93 RID: 88979 RVA: 0x00852998 File Offset: 0x00850B98
		// (set) Token: 0x06015B94 RID: 88980 RVA: 0x008529C5 File Offset: 0x00850BC5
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

		// Token: 0x1700673F RID: 26431
		// (get) Token: 0x06015B95 RID: 88981 RVA: 0x008529D8 File Offset: 0x00850BD8
		// (set) Token: 0x06015B96 RID: 88982 RVA: 0x00852A05 File Offset: 0x00850C05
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

		// Token: 0x17006740 RID: 26432
		// (get) Token: 0x06015B97 RID: 88983 RVA: 0x00852A18 File Offset: 0x00850C18
		// (set) Token: 0x06015B98 RID: 88984 RVA: 0x00852A20 File Offset: 0x00850C20
		public FeatureLinks.Mode DisplayMode
		{
			get
			{
				return this.m_displayMode;
			}
			set
			{
				this.m_displayMode = value;
			}
		}

		// Token: 0x17006741 RID: 26433
		// (get) Token: 0x06015B99 RID: 88985 RVA: 0x00852A29 File Offset: 0x00850C29
		// (set) Token: 0x06015B9A RID: 88986 RVA: 0x00852A40 File Offset: 0x00850C40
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

		// Token: 0x17006742 RID: 26434
		// (get) Token: 0x06015B9B RID: 88987 RVA: 0x00852A54 File Offset: 0x00850C54
		// (set) Token: 0x06015B9C RID: 88988 RVA: 0x00852A90 File Offset: 0x00850C90
		public string LinksTablePath
		{
			get
			{
				string text = this.ViewState["LinksTablePath"] as string;
				if (text != null)
				{
					return text;
				}
				return "~/" + SPUtility.ContextControlTemplatesFolder + "/";
			}
			set
			{
				this.ViewState["LinksTablePath"] = value;
			}
		}

		// Token: 0x06015B9D RID: 88989 RVA: 0x00852AA4 File Offset: 0x00850CA4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			SPList list = SPContext.Current.List;
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPCustomActionElement> list2 = availableProvider.QueryForCustomActions(SPControl.GetContextWeb(this.Context), list, this.FeatureScope, this.Location, this.GroupId);
			if (list2.Count > 0)
			{
				SPListTemplateType listTemplate = SPContext.Current.ListTemplate;
				int num = (int)listTemplate;
				string text = num.ToString(NumberFormatInfo.InvariantInfo);
				LinksTable linksTable = null;
				if (this.m_displayMode == FeatureLinks.Mode.LinksPage)
				{
					linksTable = (LinksTable)this.Page.LoadControl(this.LinksTablePath + "LinksTable.ascx");
					this.Controls.Add(linksTable);
				}
				foreach (SPCustomActionElement spcustomActionElement in list2)
				{
					bool flag = listTemplate == SPListTemplateType.InvalidType || spcustomActionElement.RegistrationType == null || spcustomActionElement.RegistrationId == null || !SPUtility.StsCompareStrings(spcustomActionElement.RegistrationType, "List") || SPUtility.StsCompareStrings(spcustomActionElement.RegistrationId, text);
					if (!flag && spcustomActionElement.RegistrationType != null && spcustomActionElement.RegistrationId != null && list != null && list.HasListScopedUserCustomActions && SPUtility.StsCompareStrings(spcustomActionElement.RegistrationType, "List") && SPUtility.StsCompareStrings(spcustomActionElement.RegistrationId, list.InternalName))
					{
						flag = true;
					}
					if (flag)
					{
						HyperLink hyperLink = FeatureLinkHelper.ActionToHyperLink(spcustomActionElement);
						this.OnAddLink(new AddLinkEventArgs(hyperLink, spcustomActionElement));
						if (hyperLink.Visible)
						{
							hyperLink.TabIndex = this.TabIndex;
							if (this.m_displayMode == FeatureLinks.Mode.CreatePage)
							{
								if (contextWeb != null && contextWeb.UIVersion < 4)
								{
									hyperLink.Attributes["title"] = string.Empty;
									HtmlTable htmlTable = new HtmlTable();
									htmlTable.Style.Add(HtmlTextWriterStyle.Padding, "3px 0px 3px 4px;");
									htmlTable.Attributes.Add("class", "ms-itemstatic");
									htmlTable.Attributes.Add("onclick", "javascript:NavigateInnerHref(event)");
									htmlTable.Border = 0;
									htmlTable.CellPadding = 0;
									htmlTable.CellSpacing = 0;
									htmlTable.Width = "100%";
									string text2 = spcustomActionElement.ImageUrl;
									if (string.IsNullOrEmpty(text2))
									{
										text2 = AdminPageNames.BlankImage;
									}
									htmlTable.Attributes.Add("onmouseover", string.Format(CultureInfo.InvariantCulture, "this.className='ms-itemhover';ShowListInformation('{0}','{1}','{2}');", new object[]
									{
										SPHttpUtility.EcmaScriptStringLiteralEncode(spcustomActionElement.Title),
										SPHttpUtility.EcmaScriptStringLiteralEncode(spcustomActionElement.Description),
										SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
									}));
									htmlTable.Attributes.Add("onmouseout", "this.className='ms-itemstatic';HideListInformation();");
									HtmlTableRow htmlTableRow = new HtmlTableRow();
									HtmlTableCell htmlTableCell = new HtmlTableCell();
									htmlTableCell.VAlign = "top";
									htmlTableCell.NoWrap = true;
									htmlTableCell.Attributes.Add("class", "ms-descriptiontext");
									htmlTableCell.Style.Add(HtmlTextWriterStyle.PaddingTop, "1px");
									HtmlImage htmlImage = new HtmlImage();
									htmlImage.Src = "/" + SPUtility.ContextLayoutsFolder + "/images/setrect.gif";
									htmlImage.Width = 5;
									htmlImage.Height = 5;
									htmlImage.Alt = string.Empty;
									htmlTableCell.Controls.Add(htmlImage);
									htmlTableCell.Controls.Add(new LiteralControl("&#160;"));
									htmlTableRow.Cells.Add(htmlTableCell);
									htmlTableCell = new HtmlTableCell();
									htmlTableCell.VAlign = "top";
									htmlTableCell.Width = "100%";
									htmlTableCell.Attributes.Add("class", "ms-descriptiontext");
									htmlTableCell.Controls.Add(hyperLink);
									htmlTableRow.Cells.Add(htmlTableCell);
									htmlTable.Rows.Add(htmlTableRow);
									this.Controls.Add(htmlTable);
								}
								else
								{
									hyperLink.Attributes["title"] = string.Empty;
									string text3 = spcustomActionElement.ImageUrl;
									if (string.IsNullOrEmpty(text3))
									{
										text3 = AdminPageNames.BlankImage;
									}
									string text4 = "<li class=\"ms-create-listitem\">\r\n    <a class=\"ms-create-listitem-a\" onmouseover=\"this.rel='';ShowListInformation('{0}','{1}','{2}')\" onmouseout=\"HideListInformation()\" href=\"{3}\" id=\"{4}\" tabindex=\"{5}\">\r\n        <img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" class=\"ms-create-listitem-a-img\" alt=\"{6}\" />\r\n        <span class=\"ms-create-listitem-a-text\">{7}</span>\r\n    </a>\r\n</li>";
									string text5 = string.Format(CultureInfo.InvariantCulture, text4, new object[]
									{
										SPHttpUtility.EcmaScriptStringLiteralEncode(spcustomActionElement.Title),
										SPHttpUtility.EcmaScriptStringLiteralEncode(spcustomActionElement.Description),
										SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
										SPHttpUtility.HtmlEncode(hyperLink.NavigateUrl),
										SPHttpUtility.HtmlEncode(spcustomActionElement.Id),
										SPHttpUtility.HtmlEncode((int)this.TabIndex),
										SPHttpUtility.HtmlEncode(spcustomActionElement.Description),
										SPHttpUtility.HtmlEncode(spcustomActionElement.Title)
									});
									Literal literal = new Literal();
									literal.Text = text5;
									literal.Mode = LiteralMode.PassThrough;
									this.Controls.Add(literal);
								}
							}
							else
							{
								linksTable.Links.Controls.Add(hyperLink);
							}
						}
					}
				}
			}
		}

		// Token: 0x0400DFE9 RID: 57321
		private FeatureLinks.Mode m_displayMode;

		// Token: 0x02002290 RID: 8848
		public enum Mode
		{
			// Token: 0x0400DFEC RID: 57324
			LinksPage,
			// Token: 0x0400DFED RID: 57325
			CreatePage
		}
	}
}
