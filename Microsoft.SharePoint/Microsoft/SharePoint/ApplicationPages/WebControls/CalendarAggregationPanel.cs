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

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D56 RID: 3414
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CalendarAggregationPanel : WebControl
	{
		// Token: 0x0600929C RID: 37532 RVA: 0x003F0C9C File Offset: 0x003EEE9C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Visible = this.IsVisible();
			if (!this.Visible)
			{
				return;
			}
			SPView view = SPContext.Current.ViewContext.View;
			ICalendarAccessorManager accessorManager = CalendarService.GetAccessorManager(view);
			if (!accessorManager.AggregationEnabled)
			{
				this.Visible = false;
				return;
			}
			SPList list = SPContext.Current.List;
			string text = string.Concat(new string[]
			{
				SPHttpUtility.UrlPathEncode(list.ParentWeb.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/aggregationsettings.aspx"), true, true),
				"?List=",
				SPHttpUtility.UrlKeyValueEncode(list.ID),
				"&View=",
				SPHttpUtility.UrlKeyValueEncode(view.ID),
				"&Source=",
				SPHttpUtility.UrlKeyValueEncode(SPContext.Current.ViewContext.RedirectUrl)
			});
			this.m_itemBlock = new CalendarAggregationPanel.MenuItemBlock();
			this.m_itemBlock.Title = SPResource.GetString("CalendarAggregationPanelTitle", new object[0]);
			if (SPContext.Current.Site.WebApplication.WebService.AllowAggregationCalendar)
			{
				this.m_itemBlock.LinkUrl = text;
			}
			this.m_itemBlock.ItemStyle = "ms-acal-apanel-title";
			this.m_itemBlock.IconImage = string.Format(CultureInfo.InvariantCulture, this.eventIconImage, new object[] { this.m_itemBlock.Title });
			this.m_itemBlock.Children = new List<CalendarAggregationPanel.MenuItemBlock>();
			CalendarAggregationPanel.MenuItemBlock menuItemBlock = new CalendarAggregationPanel.MenuItemBlock();
			menuItemBlock.Title = list.Title;
			menuItemBlock.ItemStyle = "ms-acal-apanel-item ms-acal-apanel-color";
			this.m_itemBlock.Children.Add(menuItemBlock);
			foreach (Guid guid in accessorManager.AvailableAccessorIDs)
			{
				ICalendarAccessor accessorByID = accessorManager.GetAccessorByID(guid);
				menuItemBlock = new CalendarAggregationPanel.MenuItemBlock();
				menuItemBlock.Title = accessorByID.Title;
				if (!SPKillSwitch.IsActivated(CalendarAggregationPanel.PreventJavascriptOnCalURLKillSwitch, "9/22/2017", "Prevent Javascript code on calendar URL"))
				{
					if (!string.IsNullOrEmpty(accessorByID.LinkUrl))
					{
						bool flag = false;
						try
						{
							Uri uri = new Uri(accessorByID.LinkUrl, UriKind.RelativeOrAbsolute);
							if (!uri.IsAbsoluteUri || CalendarAggregationPanel.allowdUrlSchemes.Contains(uri.Scheme))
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
				this.m_itemBlock.Children.Add(menuItemBlock);
			}
		}

		// Token: 0x0600929D RID: 37533 RVA: 0x003F0FC0 File Offset: 0x003EF1C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-apanel-outer");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-acal-apanel");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderBeginTag(HtmlTextWriterTag.Ul);
			if (this.m_itemBlock != null)
			{
				this.m_itemBlock.Render(writer);
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0600929E RID: 37534 RVA: 0x003F1028 File Offset: 0x003EF228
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
			object obj = this.Context.Items["CalendarViewPresentOnPage"];
			return obj == null || (int)obj != 0;
		}

		// Token: 0x0400518A RID: 20874
		private const string cssClassDivOuter = "ms-acal-apanel-outer";

		// Token: 0x0400518B RID: 20875
		private const string cssClassDivPanel = "ms-acal-apanel";

		// Token: 0x0400518C RID: 20876
		private const string cssClassTitle = "ms-acal-apanel-title";

		// Token: 0x0400518D RID: 20877
		private const string cssClassPanelItem = "ms-acal-apanel-item ms-acal-apanel-color";

		// Token: 0x0400518E RID: 20878
		private static readonly Guid PreventJavascriptOnCalURLKillSwitch = new Guid("DE0FA42C-D878-432C-A560-5479B6428A48");

		// Token: 0x0400518F RID: 20879
		private static readonly string[] allowdUrlSchemes = new string[]
		{
			Uri.UriSchemeHttps,
			Uri.UriSchemeHttp
		};

		// Token: 0x04005190 RID: 20880
		private string eventIconImage = "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/itevent.png\" alt=\"{0}\" title=\"{0}\" border=\"0\">";

		// Token: 0x04005191 RID: 20881
		private CalendarAggregationPanel.MenuItemBlock m_itemBlock;

		// Token: 0x02000D57 RID: 3415
		private class MenuItemBlock
		{
			// Token: 0x060092A1 RID: 37537 RVA: 0x003F110C File Offset: 0x003EF30C
			internal void Render(HtmlTextWriter writer)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Li);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, this.ItemStyle);
				if (string.IsNullOrEmpty(this.LinkUrl))
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				else
				{
					if (!string.IsNullOrEmpty(this.ToolTip))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Title, this.ToolTip);
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Href, this.LinkUrl);
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					if (!string.IsNullOrEmpty(this.IconImage))
					{
						writer.Write(this.IconImage);
					}
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(SPHttpUtility.HtmlEncode(this.Title));
				writer.RenderEndTag();
				writer.RenderEndTag();
				if (this.Children != null)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Ul);
					foreach (CalendarAggregationPanel.MenuItemBlock menuItemBlock in this.Children)
					{
						menuItemBlock.Render(writer);
					}
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
			}

			// Token: 0x04005192 RID: 20882
			internal string Title;

			// Token: 0x04005193 RID: 20883
			internal string ToolTip;

			// Token: 0x04005194 RID: 20884
			internal string LinkUrl;

			// Token: 0x04005195 RID: 20885
			internal string ItemStyle;

			// Token: 0x04005196 RID: 20886
			internal string IconImage;

			// Token: 0x04005197 RID: 20887
			internal List<CalendarAggregationPanel.MenuItemBlock> Children;
		}
	}
}
