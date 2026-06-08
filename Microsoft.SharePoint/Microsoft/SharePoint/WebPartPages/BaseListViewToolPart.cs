using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E71 RID: 11889
	internal abstract class BaseListViewToolPart : FrameworkClassesToolPart
	{
		// Token: 0x17009545 RID: 38213
		// (get) Token: 0x0601CC68 RID: 117864
		public abstract Guid WebId { get; }

		// Token: 0x17009546 RID: 38214
		// (get) Token: 0x0601CC69 RID: 117865
		public abstract string ListName { get; }

		// Token: 0x17009547 RID: 38215
		// (get) Token: 0x0601CC6A RID: 117866
		// (set) Token: 0x0601CC6B RID: 117867
		public abstract string ViewGuid { get; set; }

		// Token: 0x17009548 RID: 38216
		// (get) Token: 0x0601CC6C RID: 117868
		public abstract string ToolbarType { get; }

		// Token: 0x17009549 RID: 38217
		// (get) Token: 0x0601CC6D RID: 117869
		public abstract SPList List { get; }

		// Token: 0x1700954A RID: 38218
		// (set) Token: 0x0601CC6E RID: 117870
		public abstract uint Flags { set; }

		// Token: 0x0601CC6F RID: 117871
		public abstract void ReloadWebPartView();

		// Token: 0x0601CC70 RID: 117872 RVA: 0x009D2924 File Offset: 0x009D0B24
		protected override void CreateChildControls()
		{
			this.Title = WebPartPageResource.GetString("ListViewToolPartTitle");
			this.ChromeType = PartChromeType.TitleAndBorder;
			WebPart webPart = (WebPart)base.ParentToolPane.SelectedAspWebPart;
			if (webPart.EffectiveStorage == Storage.Personal && SPWebPartManager.GetSPWebPartType(webPart) != WebPartType.OnlyForMe)
			{
				return;
			}
			SPList splist = base.Web.Lists.ItemByInternalName(this.WebId, this.ListName);
			bool flag = false;
			this.modifyLink = new HtmlAnchor();
			this.modifyLink.HRef = SPHttpUtility.HtmlUrlAttributeEncode(string.Concat(new string[]
			{
				SPHttpUtility.UrlPathEncodeEx(splist.ParentWeb.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(splist.ParentWeb) + "/viewedit.aspx"), true, true),
				"?List=",
				SPHttpUtility.UrlKeyValueEncode(this.ListName),
				"&View=",
				SPHttpUtility.UrlKeyValueEncode(this.ViewGuid),
				"&Source=",
				SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.AbsoluteUri)
			}));
			this.modifyLink.InnerText = WebPartPageResource.GetString("EditView");
			Guid empty = Guid.Empty;
			if (SPUtility.TryParseGuid(this.ViewGuid, out empty) && empty != Guid.Empty)
			{
				SPView spview = this.List.TryGetView(empty);
				bool flag2 = this.List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists) || (spview != null && spview.PersonalView && this.List.DoesUserHavePermissionsForUI(SPBasePermissions.ManagePersonalViews));
				if (spview == null || spview.ReadOnlyView || !flag2)
				{
					this.modifyLink.Visible = false;
				}
			}
			if (base.WebPartManager != null && base.WebPartManager is SPWebPartManager && (base.WebPartManager as SPWebPartManager).ForWebPartRender)
			{
				try
				{
					this.List.GetView(this.ViewGuid);
					this.modifyLink.Target = "_blank";
				}
				catch
				{
					this.modifyLink.Visible = false;
				}
			}
			this.Controls.Add(this.modifyLink);
			ListItem listItem;
			if (splist.Views != null && splist.Views.Count > 0)
			{
				this.viewChooser = new DropDownList();
				this.viewChooser.CssClass = "UserSelect";
				this.viewChooser.Attributes["title"] = WebPartPageResource.GetString("ViewSelectorTooltip");
				foreach (object obj in splist.Views)
				{
					SPView spview2 = (SPView)obj;
					if ((!splist.ContentTypesEnabled || spview2.AllowedInRootOfList) && (!spview2.Hidden || this.ViewGuid == spview2.InternalName))
					{
						listItem = new ListItem();
						listItem.Value = spview2.InternalName;
						if (this.ViewGuid == spview2.InternalName)
						{
							listItem.Selected = true;
							listItem.Text = "<" + WebPartPageResource.GetString("CurrentView") + ">";
							flag = true;
						}
						else
						{
							listItem.Text = Utility.FakeHTMLEllipsis(spview2.Title, 25);
						}
						this.viewChooser.Items.Add(listItem);
						if (this.viewChooser.Items.Count > 49)
						{
							break;
						}
					}
				}
				if (!flag)
				{
					listItem = new ListItem();
					listItem.Value = this.ViewGuid;
					listItem.Text = "<" + WebPartPageResource.GetString("CurrentView") + ">";
					listItem.Selected = true;
					this.viewChooser.Items.Add(listItem);
				}
				if (splist.BaseTemplate != SPListTemplateType.Survey)
				{
					ListItem listItem2 = new ListItem();
					listItem2.Text = "<" + WebPartPageResource.GetString("SummaryView") + ">";
					listItem2.Value = string.Empty;
					this.viewChooser.Items.Add(listItem2);
				}
				this.viewChooser.Attributes["onchange"] = "MSOTlPn_ListViewChange('" + WebPartPageResource.GetString("ListViewChanged") + "')";
				this.viewChooser.Attributes["title"] = WebPartPageResource.GetString("ViewSelectorLabel");
				this.Controls.Add(this.viewChooser);
			}
			this.toolbarChooser = new DropDownList();
			this.toolbarChooser.CssClass = "UserSelect";
			this.toolbarChooser.Attributes["title"] = WebPartPageResource.GetString("ToolbarSelectorLabel");
			listItem = new ListItem();
			listItem.Value = "0";
			if (this.ToolbarType == "Standard")
			{
				listItem.Selected = true;
			}
			listItem.Text = WebPartPageResource.GetString("FullToolbar");
			this.toolbarChooser.Items.Add(listItem);
			listItem = new ListItem();
			listItem.Value = "1";
			if (this.ToolbarType == "Freeform")
			{
				listItem.Selected = true;
			}
			listItem.Text = WebPartPageResource.GetString("SummaryToolbar");
			this.toolbarChooser.Items.Add(listItem);
			listItem = new ListItem();
			listItem.Value = "2";
			if (this.ToolbarType == "None")
			{
				listItem.Selected = true;
			}
			listItem.Text = WebPartPageResource.GetString("NoToolbar");
			this.toolbarChooser.Items.Add(listItem);
			if (base.Web.UIVersion > 3)
			{
				listItem = new ListItem();
				listItem.Value = "4";
				if (this.ToolbarType == "ShowToolbar")
				{
					listItem.Selected = true;
				}
				listItem.Text = WebPartPageResource.GetString("ShowToolbar");
				this.toolbarChooser.Items.Add(listItem);
			}
			this.Controls.Add(this.toolbarChooser);
			this.Controls.Add(new LiteralControl("</div>"));
			base.ChildControlsCreated = true;
		}

		// Token: 0x0601CC71 RID: 117873 RVA: 0x009D2F44 File Offset: 0x009D1144
		public override void ApplyChanges()
		{
			if (this.viewChooser == null || this.toolbarChooser == null)
			{
				return;
			}
			if (base.WebPartManager is SPWebPartManager)
			{
				SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
				string text = (string.IsNullOrEmpty(this.viewChooser.SelectedItem.Value) ? null : this.viewChooser.SelectedItem.Value);
				uint num = (string.IsNullOrEmpty(this.toolbarChooser.SelectedItem.Value) ? 0U : Convert.ToUInt32(this.toolbarChooser.SelectedItem.Value, CultureInfo.InvariantCulture));
				ListViewWebPart listViewWebPart = ((base.ParentToolPane.SelectedAspWebPart is ListViewWebPart) ? ((ListViewWebPart)base.ParentToolPane.SelectedAspWebPart) : null);
				XsltListViewWebPart xsltListViewWebPart = ((base.ParentToolPane.SelectedAspWebPart is XsltListViewWebPart) ? ((XsltListViewWebPart)base.ParentToolPane.SelectedAspWebPart) : null);
				WebPart webPart = (WebPart)base.ParentToolPane.SelectedAspWebPart;
				IListWebPart listWebPart = base.ParentToolPane.SelectedAspWebPart as IListWebPart;
				uint num2 = 0U;
				SPView spview = null;
				uint num3 = 0U;
				uint num4 = ((num == 4U) ? 3U : num);
				if (text != null)
				{
					try
					{
						spview = this.List.Views[new Guid(text)];
					}
					catch
					{
						if (!spwebPartManager.ForWebPartRender)
						{
							throw;
						}
						if (listViewWebPart != null)
						{
							spview = listViewWebPart.View;
						}
						else if (xsltListViewWebPart != null)
						{
							spview = xsltListViewWebPart.view;
						}
					}
					if (spview != null && spview.Type == "GRID" && this.WebId != Guid.Empty && this.WebId != base.Web.ID)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("CrossWebPart"));
					}
				}
				if (!spwebPartManager.ForWebPartRender)
				{
					Guid guid;
					if (spview != null && spview.Type != "HTML")
					{
						if (spview.Type == "GRID" && SPUtility.ContextCompatibilityLevel >= 15)
						{
							guid = SPWebPartReflectionHelper.GetWebPartTypeID(typeof(XsltListViewWebPart));
						}
						else
						{
							guid = SPWebPartReflectionHelper.GetWebPartTypeID(typeof(ListViewWebPart));
						}
					}
					else if (spview == null)
					{
						guid = SPWebPartReflectionHelper.GetWebPartTypeID(typeof(XsltListViewWebPart));
					}
					else
					{
						guid = SPWebPartReflectionHelper.GetWebPartTypeID(SPWebPartManager.UseDataView(this.List, spview) ? typeof(XsltListViewWebPart) : typeof(ListViewWebPart));
					}
					spwebPartManager.SPWebParts.ApplyViewToListWebPart(webPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture), this.ListName, text, num4, out num2, out num3);
					if (listWebPart != null)
					{
						listWebPart.ViewFlags = (SPViewFlags)((ulong)num2);
						listWebPart.ViewId = (int)num3;
					}
					webPart.NewWebPartTypeId = guid;
					this.ViewGuid = webPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					this.Flags = num2;
					if (spview != null && num == 4U)
					{
						spview.SetToolbarType(num);
						spview.Update();
					}
					this.RefreshCrossWebList();
					this.List.Views.SetViewsStateAsDirty();
					this.RefreshCrossWebList();
					this.ReloadWebPartView();
					return;
				}
				if (spview == null)
				{
					spview = this.List.GetUncustomizedViewByBaseViewId(0);
					spview.InternalName = Guid.NewGuid().ToString("B").ToUpperInvariant();
					if (spview.Title == null)
					{
						spview.Title = string.Empty;
					}
				}
				spview.SetToolbarType(num);
				spview.Update();
				if (listViewWebPart != null)
				{
					listViewWebPart.SchemaXml = spview.HtmlSchemaXml;
					listViewWebPart.InvalidateView();
					return;
				}
				if (xsltListViewWebPart != null)
				{
					xsltListViewWebPart.view = spview;
					xsltListViewWebPart.XmlDefinition = spview.HtmlSchemaXml;
					xsltListViewWebPart.InvalidateView();
				}
			}
		}

		// Token: 0x0601CC72 RID: 117874 RVA: 0x009D3300 File Offset: 0x009D1500
		private void RefreshCrossWebList()
		{
			if (this.WebId != base.Web.ID)
			{
				base.Web.Lists.ItemByInternalName(this.WebId, this.ListName);
			}
		}

		// Token: 0x0601CC73 RID: 117875 RVA: 0x009D3338 File Offset: 0x009D1538
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ListViewToolPartDescription")));
			output.WriteLine("<br/><br/>");
			if (!base.ShouldHideProperty(typeof(WebPart), "Views"))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ViewSelectorTooltip")), false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ViewSelectorLabel")));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				this.viewChooser.RenderControl(output);
				output.WriteLine("<br/>");
				output.AddStyleAttribute("padding-top", "3px");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				this.modifyLink.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ToolbarSelectorLabel")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.toolbarChooser.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x04017FDA RID: 98266
		private DropDownList viewChooser;

		// Token: 0x04017FDB RID: 98267
		private DropDownList toolbarChooser;

		// Token: 0x04017FDC RID: 98268
		private HtmlAnchor modifyLink;
	}
}
