using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CalendarAggregationPanel : WebControl
{
	private class MenuItemBlock
	{
		internal string Title;

		internal string ToolTip;

		internal string LinkUrl;

		internal string ItemStyle;

		internal string IconImage;

		internal List<MenuItemBlock> Children;

		internal void Render(HtmlTextWriter writer)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Li);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, ItemStyle);
			if (string.IsNullOrEmpty(LinkUrl))
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			else
			{
				if (!string.IsNullOrEmpty(ToolTip))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Title, ToolTip);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Href, LinkUrl);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				if (!string.IsNullOrEmpty(IconImage))
				{
					writer.Write(IconImage);
				}
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(Title));
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (Children != null)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Ul);
				foreach (MenuItemBlock child in Children)
				{
					child.Render(writer);
				}
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}
	}

	private const string cssClassDivOuter = "ms-acal-apanel-outer";

	private const string cssClassDivPanel = "ms-acal-apanel";

	private const string cssClassTitle = "ms-acal-apanel-title";

	private const string cssClassPanelItem = "ms-acal-apanel-item ms-acal-apanel-color";

	private static readonly Guid PreventJavascriptOnCalURLKillSwitch = new Guid("DE0FA42C-D878-432C-A560-5479B6428A48");

	private static readonly string[] allowdUrlSchemes = new string[2]
	{
		Uri.UriSchemeHttps,
		Uri.UriSchemeHttp
	};

	private string eventIconImage = "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/itevent.png\" alt=\"{0}\" title=\"{0}\" border=\"0\">";

	private MenuItemBlock m_itemBlock;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Visible = IsVisible();
		if (!Visible)
		{
			return;
		}
		SPView view = SPContext.Current.ViewContext.View;
		ICalendarAccessorManager accessorManager = CalendarService.GetAccessorManager(view);
		if (!accessorManager.AggregationEnabled)
		{
			Visible = false;
			return;
		}
		SPList list = SPContext.Current.List;
		string linkUrl = SPHttpUtility.UrlPathEncode(list.ParentWeb.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/aggregationsettings.aspx"), allowHashParameter: true, encodeUnicodeCharacters: true) + "?List=" + SPHttpUtility.UrlKeyValueEncode(list.ID) + "&View=" + SPHttpUtility.UrlKeyValueEncode(view.ID) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPContext.Current.ViewContext.RedirectUrl);
		m_itemBlock = new MenuItemBlock();
		m_itemBlock.Title = SPResource.GetString("CalendarAggregationPanelTitle");
		if (SPContext.Current.Site.WebApplication.WebService.AllowAggregationCalendar)
		{
			m_itemBlock.LinkUrl = linkUrl;
		}
		m_itemBlock.ItemStyle = "ms-acal-apanel-title";
		m_itemBlock.IconImage = string.Format(CultureInfo.InvariantCulture, eventIconImage, new object[1] { m_itemBlock.Title });
		m_itemBlock.Children = new List<MenuItemBlock>();
		MenuItemBlock menuItemBlock = new MenuItemBlock();
		menuItemBlock.Title = list.Title;
		menuItemBlock.ItemStyle = "ms-acal-apanel-item ms-acal-apanel-color";
		m_itemBlock.Children.Add(menuItemBlock);
		foreach (Guid availableAccessorID in accessorManager.AvailableAccessorIDs)
		{
			ICalendarAccessor accessorByID = accessorManager.GetAccessorByID(availableAccessorID);
			menuItemBlock = new MenuItemBlock();
			menuItemBlock.Title = accessorByID.Title;
			if (!SPKillSwitch.IsActivated(PreventJavascriptOnCalURLKillSwitch, "9/22/2017", "Prevent Javascript code on calendar URL"))
			{
				if (!string.IsNullOrEmpty(accessorByID.LinkUrl))
				{
					bool flag = false;
					try
					{
						Uri uri = new Uri(accessorByID.LinkUrl, UriKind.RelativeOrAbsolute);
						if (!uri.IsAbsoluteUri || allowdUrlSchemes.Contains(uri.Scheme))
						{
							flag = true;
						}
					}
					catch (Exception)
					{
						flag = false;
					}
					if (flag)
					{
						menuItemBlock.LinkUrl = accessorByID.LinkUrl;
					}
					else
					{
						SPUserEngagement.WriteLog("CalendarAggregationPanel_InvalidOWAUrl", new Dictionary<string, object> { { "InvalidOWAUrl", accessorByID.LinkUrl } });
					}
				}
			}
			else
			{
				menuItemBlock.LinkUrl = accessorByID.LinkUrl;
			}
			menuItemBlock.ItemStyle = "ms-acal-apanel-item ms-acal-apanel-color" + (accessorByID.Color ?? string.Empty);
			menuItemBlock.ToolTip = accessorByID.Description;
			m_itemBlock.Children.Add(menuItemBlock);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-apanel-outer");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-apanel");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		if (m_itemBlock != null)
		{
			m_itemBlock.Render(writer);
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private bool IsVisible()
	{
		if (SPContext.Current.Web.UIVersion < 4)
		{
			return false;
		}
		SPList list = SPContext.Current.List;
		if (list == null || list.BaseTemplate != SPListTemplateType.Events)
		{
			return false;
		}
		SPView view = SPContext.Current.ViewContext.View;
		if (view == null || SPViewCollection.StringToSPViewType(view.Type) != SPViewCollection.SPViewType.Calendar)
		{
			return false;
		}
		object obj = Context.Items["CalendarViewPresentOnPage"];
		if (obj != null && (int)obj == 0)
		{
			return false;
		}
		return true;
	}
}
