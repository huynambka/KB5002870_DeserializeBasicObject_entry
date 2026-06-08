using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class BaseListViewToolPart : FrameworkClassesToolPart
{
	private DropDownList viewChooser;

	private DropDownList toolbarChooser;

	private HtmlAnchor modifyLink;

	public abstract Guid WebId { get; }

	public abstract string ListName { get; }

	public abstract string ViewGuid { get; set; }

	public abstract string ToolbarType { get; }

	public abstract SPList List { get; }

	public abstract uint Flags { set; }

	public abstract void ReloadWebPartView();

	protected override void CreateChildControls()
	{
		Title = WebPartPageResource.GetString("ListViewToolPartTitle");
		ChromeType = PartChromeType.TitleAndBorder;
		WebPart webPart = (WebPart)base.ParentToolPane.SelectedAspWebPart;
		if (webPart.EffectiveStorage == Storage.Personal && SPWebPartManager.GetSPWebPartType(webPart) != WebPartType.OnlyForMe)
		{
			return;
		}
		SPList sPList = base.Web.Lists.ItemByInternalName(WebId, ListName);
		ListItem listItem = null;
		bool flag = false;
		modifyLink = new HtmlAnchor();
		modifyLink.HRef = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(sPList.ParentWeb.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(sPList.ParentWeb) + "/viewedit.aspx"), allowHashParameter: true, encodeUnicodeCharacters: true) + "?List=" + SPHttpUtility.UrlKeyValueEncode(ListName) + "&View=" + SPHttpUtility.UrlKeyValueEncode(ViewGuid) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.AbsoluteUri));
		modifyLink.InnerText = WebPartPageResource.GetString("EditView");
		Guid guid = Guid.Empty;
		if (SPUtility.TryParseGuid(ViewGuid, out guid) && guid != Guid.Empty)
		{
			SPView sPView = List.TryGetView(guid);
			bool flag2 = List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists) || (sPView != null && sPView.PersonalView && List.DoesUserHavePermissionsForUI(SPBasePermissions.ManagePersonalViews));
			if (sPView == null || sPView.ReadOnlyView || !flag2)
			{
				modifyLink.Visible = false;
			}
		}
		if (base.WebPartManager != null && base.WebPartManager is SPWebPartManager && (base.WebPartManager as SPWebPartManager).ForWebPartRender)
		{
			try
			{
				List.GetView(ViewGuid);
				modifyLink.Target = "_blank";
			}
			catch
			{
				modifyLink.Visible = false;
			}
		}
		Controls.Add(modifyLink);
		if (sPList.Views != null && sPList.Views.Count > 0)
		{
			viewChooser = new DropDownList();
			viewChooser.CssClass = "UserSelect";
			viewChooser.Attributes["title"] = WebPartPageResource.GetString("ViewSelectorTooltip");
			foreach (SPView view in sPList.Views)
			{
				if ((!sPList.ContentTypesEnabled || view.AllowedInRootOfList) && (!view.Hidden || ViewGuid == view.InternalName))
				{
					listItem = new ListItem();
					listItem.Value = view.InternalName;
					if (ViewGuid == view.InternalName)
					{
						listItem.Selected = true;
						listItem.Text = "<" + WebPartPageResource.GetString("CurrentView") + ">";
						flag = true;
					}
					else
					{
						listItem.Text = Utility.FakeHTMLEllipsis(view.Title, 25);
					}
					viewChooser.Items.Add(listItem);
					if (viewChooser.Items.Count > 49)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				listItem = new ListItem();
				listItem.Value = ViewGuid;
				listItem.Text = "<" + WebPartPageResource.GetString("CurrentView") + ">";
				listItem.Selected = true;
				viewChooser.Items.Add(listItem);
			}
			if (sPList.BaseTemplate != SPListTemplateType.Survey)
			{
				ListItem listItem2 = new ListItem();
				listItem2.Text = "<" + WebPartPageResource.GetString("SummaryView") + ">";
				listItem2.Value = string.Empty;
				viewChooser.Items.Add(listItem2);
			}
			viewChooser.Attributes["onchange"] = "MSOTlPn_ListViewChange('" + WebPartPageResource.GetString("ListViewChanged") + "')";
			viewChooser.Attributes["title"] = WebPartPageResource.GetString("ViewSelectorLabel");
			Controls.Add(viewChooser);
		}
		toolbarChooser = new DropDownList();
		toolbarChooser.CssClass = "UserSelect";
		toolbarChooser.Attributes["title"] = WebPartPageResource.GetString("ToolbarSelectorLabel");
		listItem = new ListItem();
		listItem.Value = "0";
		if (ToolbarType == "Standard")
		{
			listItem.Selected = true;
		}
		listItem.Text = WebPartPageResource.GetString("FullToolbar");
		toolbarChooser.Items.Add(listItem);
		listItem = new ListItem();
		listItem.Value = "1";
		if (ToolbarType == "Freeform")
		{
			listItem.Selected = true;
		}
		listItem.Text = WebPartPageResource.GetString("SummaryToolbar");
		toolbarChooser.Items.Add(listItem);
		listItem = new ListItem();
		listItem.Value = "2";
		if (ToolbarType == "None")
		{
			listItem.Selected = true;
		}
		listItem.Text = WebPartPageResource.GetString("NoToolbar");
		toolbarChooser.Items.Add(listItem);
		if (base.Web.UIVersion > 3)
		{
			listItem = new ListItem();
			listItem.Value = "4";
			if (ToolbarType == "ShowToolbar")
			{
				listItem.Selected = true;
			}
			listItem.Text = WebPartPageResource.GetString("ShowToolbar");
			toolbarChooser.Items.Add(listItem);
		}
		Controls.Add(toolbarChooser);
		Controls.Add(new LiteralControl("</div>"));
		base.ChildControlsCreated = true;
	}

	public override void ApplyChanges()
	{
		if (viewChooser == null || toolbarChooser == null || !(base.WebPartManager is SPWebPartManager))
		{
			return;
		}
		SPWebPartManager sPWebPartManager = base.WebPartManager as SPWebPartManager;
		string text = (string.IsNullOrEmpty(viewChooser.SelectedItem.Value) ? null : viewChooser.SelectedItem.Value);
		uint num = ((!string.IsNullOrEmpty(toolbarChooser.SelectedItem.Value)) ? Convert.ToUInt32(toolbarChooser.SelectedItem.Value, CultureInfo.InvariantCulture) : 0u);
		ListViewWebPart listViewWebPart = ((base.ParentToolPane.SelectedAspWebPart is ListViewWebPart) ? ((ListViewWebPart)base.ParentToolPane.SelectedAspWebPart) : null);
		XsltListViewWebPart xsltListViewWebPart = ((base.ParentToolPane.SelectedAspWebPart is XsltListViewWebPart) ? ((XsltListViewWebPart)base.ParentToolPane.SelectedAspWebPart) : null);
		WebPart webPart = (WebPart)base.ParentToolPane.SelectedAspWebPart;
		IListWebPart listWebPart = base.ParentToolPane.SelectedAspWebPart as IListWebPart;
		uint num2 = 0u;
		SPView sPView = null;
		uint baseViewId = 0u;
		uint toolbarType = ((num == 4) ? 3u : num);
		if (text != null)
		{
			try
			{
				sPView = List.Views[new Guid(text)];
			}
			catch
			{
				if (!sPWebPartManager.ForWebPartRender)
				{
					throw;
				}
				if (listViewWebPart != null)
				{
					sPView = listViewWebPart.View;
				}
				else if (xsltListViewWebPart != null)
				{
					sPView = xsltListViewWebPart.view;
				}
			}
			if (sPView != null && sPView.Type == "GRID" && WebId != Guid.Empty && WebId != base.Web.ID)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CrossWebPart"));
			}
		}
		if (!sPWebPartManager.ForWebPartRender)
		{
			Guid newWebPartTypeId = ((sPView != null && sPView.Type != "HTML") ? ((!(sPView.Type == "GRID") || SPUtility.ContextCompatibilityLevel < 15) ? SPWebPartReflectionHelper.GetWebPartTypeID(typeof(ListViewWebPart)) : SPWebPartReflectionHelper.GetWebPartTypeID(typeof(XsltListViewWebPart))) : ((sPView != null) ? SPWebPartReflectionHelper.GetWebPartTypeID(SPWebPartManager.UseDataView(List, sPView) ? typeof(XsltListViewWebPart) : typeof(ListViewWebPart)) : SPWebPartReflectionHelper.GetWebPartTypeID(typeof(XsltListViewWebPart))));
			sPWebPartManager.SPWebParts.ApplyViewToListWebPart(webPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture), ListName, text, toolbarType, out num2, out baseViewId);
			if (listWebPart != null)
			{
				listWebPart.ViewFlags = (SPViewFlags)num2;
				listWebPart.ViewId = (int)baseViewId;
			}
			webPart.NewWebPartTypeId = newWebPartTypeId;
			ViewGuid = webPart.StorageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			Flags = num2;
			if (sPView != null && num == 4)
			{
				sPView.SetToolbarType(num);
				sPView.Update();
			}
			RefreshCrossWebList();
			List.Views.SetViewsStateAsDirty();
			RefreshCrossWebList();
			ReloadWebPartView();
			return;
		}
		if (sPView == null)
		{
			sPView = List.GetUncustomizedViewByBaseViewId(0);
			sPView.InternalName = Guid.NewGuid().ToString("B").ToUpperInvariant();
			if (sPView.Title == null)
			{
				sPView.Title = string.Empty;
			}
		}
		sPView.SetToolbarType(num);
		sPView.Update();
		if (listViewWebPart != null)
		{
			listViewWebPart.SchemaXml = sPView.HtmlSchemaXml;
			listViewWebPart.InvalidateView();
		}
		else if (xsltListViewWebPart != null)
		{
			xsltListViewWebPart.view = sPView;
			xsltListViewWebPart.XmlDefinition = sPView.HtmlSchemaXml;
			xsltListViewWebPart.InvalidateView();
		}
	}

	private void RefreshCrossWebList()
	{
		if (WebId != base.Web.ID)
		{
			base.Web.Lists.ItemByInternalName(WebId, ListName);
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ListViewToolPartDescription")));
		output.WriteLine("<br/><br/>");
		if (!ShouldHideProperty(typeof(WebPart), "Views"))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ViewSelectorTooltip")), fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ViewSelectorLabel")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			viewChooser.RenderControl(output);
			output.WriteLine("<br/>");
			output.AddStyleAttribute("padding-top", "3px");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			modifyLink.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ToolbarSelectorLabel")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		toolbarChooser.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
