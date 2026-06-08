using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E86 RID: 11910
	[NonVisualControl]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class CustomToolPaneManager : Microsoft.SharePoint.WebPartPages.WebPart, ICustomizeToolPane, IAddtoGallery, IDesignTimeHtmlProvider
	{
		// Token: 0x0601CCED RID: 117997 RVA: 0x009D5080 File Offset: 0x009D3280
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public CustomToolPaneManager()
		{
			this.ID = "MtgTlPart_NavBar";
			base.PreRender += this.MtgCustomizerPreRender;
			this.ChromeType = (SPMeeting.IsMeetingWorkspaceWeb(base.Web) ? PartChromeType.None : PartChromeType.Default);
			base.IsVisible = !SPMeeting.IsMeetingWorkspaceWeb(base.Web);
			this.Title = WebPartPageResource.GetString("MeetingToolPaneManager");
		}

		// Token: 0x17009569 RID: 38249
		// (get) Token: 0x0601CCEE RID: 117998 RVA: 0x009D50EE File Offset: 0x009D32EE
		internal MtgToolPaneState State
		{
			get
			{
				if (!this.m_stateInited)
				{
					this.m_state = MtgUtility.GetToolPaneState(this.Page, MtgToolPaneState.MtgAddList);
					this.m_stateInited = true;
				}
				return this.m_state;
			}
		}

		// Token: 0x0601CCEF RID: 117999 RVA: 0x009D5118 File Offset: 0x009D3318
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool ShowZoneIdentification()
		{
			switch (this.State)
			{
			case MtgToolPaneState.MtgAddList:
			case MtgToolPaneState.MtgAddPage:
			case MtgToolPaneState.MtgReorderPage:
			case MtgToolPaneState.MtgDeletePage:
			case MtgToolPaneState.MtgPageSettings:
				return true;
			}
			return false;
		}

		// Token: 0x1700956A RID: 38250
		// (get) Token: 0x0601CCF0 RID: 118000 RVA: 0x009D5150 File Offset: 0x009D3350
		public string ToolPaneTemplate
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = null;
				switch (this.State)
				{
				case MtgToolPaneState.MtgAddList:
					text += "<?xml version=\"1.0\"?>";
					text += "<ToolPane>";
					text += "<Caption title=\"";
					text += WebPartPageResource.GetString("AddWebParts");
					text += "\"/><ErrorUI/><FixedArea id=\"Intro\"/>";
					text += "<ToolParts><ToolPart type=\"Microsoft.SharePoint.Meetings.MtgListToolPart\"/></ToolParts>";
					text += "<FixedArea id=\"BrowsePanel\"/>";
					text += "<Commands apply=\"false\" ok=\"false\" cancel=\"false\"/>";
					text += "</ToolPane>";
					break;
				case MtgToolPaneState.MtgAddPage:
					text += "<?xml version=\"1.0\"?>";
					text += "<ToolPane>";
					text += "<Caption title=\"";
					text += WebPartPageResource.GetString("MtgPages");
					text += "\"/><ErrorUI/><FixedArea id=\"Intro\"/>";
					text += "<ToolParts><ToolPart type=\"Microsoft.SharePoint.Meetings.MtgAddPageToolPart\"/></ToolParts>";
					text += "<Commands apply=\"false\" ok=\"false\" cancel=\"false\"/>";
					text += "</ToolPane>";
					break;
				case MtgToolPaneState.MtgReorderPage:
					text += "<?xml version=\"1.0\"?>";
					text += "<ToolPane>";
					text += "<Caption title=\"";
					text += WebPartPageResource.GetString("MtgPages");
					text += "\"/><ErrorUI/><FixedArea id=\"intro\"/>";
					text += "<ToolParts><ToolPart type=\"Microsoft.SharePoint.Meetings.MtgReorderPageToolPart\"/></ToolParts>";
					text += "<Commands apply=\"true\" ok=\"true\" cancel=\"true\"/>";
					text += "</ToolPane>";
					break;
				case MtgToolPaneState.MtgDeletePage:
					text += "<?xml version=\"1.0\"?>";
					text += "<ToolPane>";
					text += "<Caption title=\"";
					text += WebPartPageResource.GetString("MtgPages");
					text += "\"/><ErrorUI/><FixedArea id=\"intro\"/>";
					text += "<ToolParts><ToolPart type=\"Microsoft.SharePoint.Meetings.MtgDeletePageToolPart\"/></ToolParts>";
					text += "<Commands apply=\"false\" ok=\"false\" cancel=\"false\"/>";
					text += "</ToolPane>";
					break;
				case MtgToolPaneState.MtgPageSettings:
					text += "<?xml version=\"1.0\"?>";
					text += "<ToolPane>";
					text += "<Caption title=\"";
					text += WebPartPageResource.GetString("MtgPages");
					text += "\"/><ErrorUI/><FixedArea id=\"Intro\"/>";
					text += "<ToolParts><ToolPart type=\"Microsoft.SharePoint.Meetings.MtgPageSettingsToolPart\"/></ToolParts>";
					text += "<Commands apply=\"false\" ok=\"true\" cancel=\"true\"/>";
					text += "</ToolPane>";
					break;
				}
				return text;
			}
		}

		// Token: 0x0601CCF1 RID: 118001 RVA: 0x009D53A0 File Offset: 0x009D35A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public void CreateToolPaneControls(ToolPane toolpane)
		{
			switch (this.State)
			{
			case MtgToolPaneState.MtgAddList:
			{
				this.CreateListToolBar(toolpane);
				LiteralControl literalControl = new LiteralControl("<div class='ms-ToolPaneBorder UserSectionHead' style='padding:9px;'><p class='ms-TPBody'>" + WebPartPageResource.GetString("MtgAddListInstruction") + "</p></div>");
				((Control)toolpane.FixedAreas[0]).Controls.Add(literalControl);
				Button button = toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Add"), "MSOTlPn_AddBtn", new EventHandler(toolpane.OnApplyButtonClick), null, WebPartPageResource.GetString("AddToolTip"), WebPartPageResource.GetString("ToolPaneAddAccelerator"), true);
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					toolpane.AddButtonID = button.ClientID;
				}
				else
				{
					toolpane.AddButtonID = button.UniqueID;
				}
				toolpane.CreateZoneDropdown();
				break;
			}
			case MtgToolPaneState.MtgAddPage:
				this.CreatePageToolBar(toolpane);
				toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Add"), "MSOTlPn_AddBtn", new EventHandler(toolpane.OnApplyButtonClick), null, WebPartPageResource.GetString("AddPageToolTip"), WebPartPageResource.GetString("ToolPaneAddAccelerator"), true);
				toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_CnclBtn", new EventHandler(this.OnCancelButtonClick), null, WebPartPageResource.GetString("CancelToolTip"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), true);
				return;
			case MtgToolPaneState.MtgReorderPage:
			{
				this.CreatePageToolBar(toolpane);
				LiteralControl literalControl = new LiteralControl("<div class='ms-ToolPaneBorder UserSectionHead' style='padding:9px;'><p class='ms-TPBody'>" + WebPartPageResource.GetString("MtgReorderInstruction") + "</p></div>");
				((Control)toolpane.FixedAreas[0]).Controls.Add(literalControl);
				return;
			}
			case MtgToolPaneState.MtgDeletePage:
			{
				this.CreatePageToolBar(toolpane);
				LiteralControl literalControl = new LiteralControl("<div class='ms-ToolPaneBorder UserSectionHead' style='padding:9px;'><p class='ms-TPBody'>" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("MtgDeletePageInstruction", new object[] { WebPartPageResource.GetString("Delete") })) + "</p></div>");
				if (toolpane.FixedAreas != null && toolpane.FixedAreas[0] != null && ((Control)toolpane.FixedAreas[0]).Controls != null)
				{
					((Control)toolpane.FixedAreas[0]).Controls.Add(literalControl);
				}
				Button button = toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Delete"), "MSOTlPn_DeleteBtn", new EventHandler(this.OnDeleteButtonClick), "javascript:return MtgDeletePageConfirm();", WebPartPageResource.GetString("DeletePageToolTip"), WebPartPageResource.GetString("ToolPaneDeleteAccelerator"), true);
				button.Enabled = false;
				toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_CnclBtn", new EventHandler(this.OnCancelButtonClick), null, WebPartPageResource.GetString("CancelToolTip"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), true);
				return;
			}
			case MtgToolPaneState.MtgChangePageLayout:
				break;
			case MtgToolPaneState.MtgPageSettings:
				this.CreatePageToolBar(toolpane);
				if (MtgUtility.IsDefaultHomepage(base.Web, this.Page.Request))
				{
					toolpane.Cancel.Visible = false;
					return;
				}
				toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Apply"), "MSOTlPn_ApplyBtn", new EventHandler(this.OnApplyButtonClick), null, WebPartPageResource.GetString("ApplyToolTip"), WebPartPageResource.GetString("ToolPaneApplyAccelerator"), true);
				return;
			default:
				return;
			}
		}

		// Token: 0x0601CCF2 RID: 118002 RVA: 0x009D569C File Offset: 0x009D389C
		private void CreatePageToolBar(ToolPane toolpane)
		{
			toolpane._toolBar = new Microsoft.SharePoint.WebPartPages.ToolBar(new Microsoft.SharePoint.WebPartPages.ToolBarButton[]
			{
				new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Create", WebPartPageResource.GetString("MtgCreate"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgAddPage), this.State == MtgToolPaneState.MtgAddPage),
				new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Order", WebPartPageResource.GetString("MtgOrder"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgReorderPage), this.State == MtgToolPaneState.MtgReorderPage),
				new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Delete", WebPartPageResource.GetString("Delete"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgDeletePage), this.State == MtgToolPaneState.MtgDeletePage),
				new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Settings", WebPartPageResource.GetString("MtgSettings"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgPageSettings), this.State == MtgToolPaneState.MtgPageSettings)
			});
			toolpane.Controls.Add(toolpane._toolBar);
		}

		// Token: 0x0601CCF3 RID: 118003 RVA: 0x009D578C File Offset: 0x009D398C
		private void CreateListToolBar(ToolPane toolpane)
		{
			WebPartManager currentWebPartManager = global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(toolpane.Page);
			ArrayList arrayList = ToolPane.CreateToolbarButtons(base.WebPartManager, currentWebPartManager.DisplayMode, false, false);
			if (arrayList != null)
			{
				toolpane._toolBar = new Microsoft.SharePoint.WebPartPages.ToolBar((Microsoft.SharePoint.WebPartPages.ToolBarButton[])arrayList.ToArray(typeof(Microsoft.SharePoint.WebPartPages.ToolBarButton)));
				int num = toolpane._toolBar.Buttons.Length;
				for (int i = 0; i < num; i++)
				{
					if (toolpane._toolBar.Buttons[i].Caption == WebPartPageResource.GetString("MtgCreateLists"))
					{
						toolpane._toolBar.Buttons[i].Selected = true;
						break;
					}
				}
			}
			toolpane.Controls.Add(toolpane._toolBar);
		}

		// Token: 0x0601CCF4 RID: 118004 RVA: 0x009D5848 File Offset: 0x009D3A48
		private void MtgCustomizerPreRender(object sender, EventArgs eventArgs)
		{
			if (MtgUtility.ShowCustomizeLink(this.Context))
			{
				SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_State", SPHttpUtility.NoEncode(((int)this.State).ToString()));
				SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_CustomizerID", SPHttpUtility.NoEncode(this.ID));
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MtgTlPart_ShowToolPane");
				scriptFunction.AddParameter("state");
				if (this.Page != null)
				{
					HtmlForm form = this.Page.Form;
					scriptFunction.AddStatement("var mtgForm = document.forms['" + form.ClientID + "']");
					scriptFunction.AddStatement("mtgForm.MtgTlPart_State.value = state;");
					string text = "mtgForm.MtgTlPart_CustomizerID.value";
					scriptFunction.AddStatement("if (state == " + MtgToolPaneState.MtgChangePageLayout.ToString("D") + ")");
					scriptFunction.AddStatement("MSOLayout_ToggleLayoutMode();");
					scriptFunction.AddStatement("else");
					scriptFunction.AddStatement(ToolPane.GetShowExtensibleToolPaneEvent(text));
				}
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(PropertyBag), "MtgTlPart_ShowToolPane", scriptBuilder.ScriptText);
			}
		}

		// Token: 0x0601CCF5 RID: 118005 RVA: 0x009D596C File Offset: 0x009D3B6C
		private void OnDeleteButtonClick(object sender, EventArgs e)
		{
			SPWebPartManager spwebPartManager = global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			ToolPane toolPane = ((spwebPartManager != null) ? spwebPartManager.toolPane : null);
			if (toolPane != null)
			{
				ArrayList toolParts = toolPane.ToolParts;
				foreach (object obj in toolParts)
				{
					ToolPart toolPart = (ToolPart)obj;
					if (toolPart is MtgDeletePageToolPart)
					{
						MtgDeletePageToolPart mtgDeletePageToolPart = (MtgDeletePageToolPart)toolPart;
						mtgDeletePageToolPart.OnDeleteButtonClick();
					}
				}
			}
		}

		// Token: 0x0601CCF6 RID: 118006 RVA: 0x009D5A00 File Offset: 0x009D3C00
		private void OnApplyButtonClick(object sender, EventArgs e)
		{
			SPWebPartManager spwebPartManager = global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			ToolPane toolPane = ((spwebPartManager != null) ? spwebPartManager.toolPane : null);
			if (toolPane != null)
			{
				ArrayList toolParts = toolPane.ToolParts;
				foreach (object obj in toolParts)
				{
					ToolPart toolPart = (ToolPart)obj;
					if (toolPart is MtgPageSettingsToolPart)
					{
						MtgPageSettingsToolPart mtgPageSettingsToolPart = (MtgPageSettingsToolPart)toolPart;
						mtgPageSettingsToolPart.OnApplyButtonClick();
					}
				}
			}
		}

		// Token: 0x0601CCF7 RID: 118007 RVA: 0x009D5A94 File Offset: 0x009D3C94
		private void OnCancelButtonClick(object sender, EventArgs e)
		{
			SPWebPartManager spwebPartManager = global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			ToolPane toolPane = ((spwebPartManager != null) ? spwebPartManager.toolPane : null);
			if (toolPane != null)
			{
				toolPane.CloseToolPane();
			}
		}

		// Token: 0x1700956B RID: 38251
		// (get) Token: 0x0601CCF8 RID: 118008 RVA: 0x009D5AC8 File Offset: 0x009D3CC8
		public string GalleryOptions
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = "<?xml version=\"1.0\"?>";
				text += "<GalleryOptions>";
				text += "<Option ID=\"D3B9BEB3-B342-4d90-BD87-FD3DE8E22A0D\">";
				text += "<OptionName>";
				text += WebPartPageResource.GetString("MtgCreateLists");
				text += "</OptionName>";
				text += "<LinkValue>";
				text += MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgAddList);
				text += "</LinkValue>";
				return text + "</Option></GalleryOptions>";
			}
		}

		// Token: 0x0601CCF9 RID: 118009 RVA: 0x009D5B4E File Offset: 0x009D3D4E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			if (!SPMeeting.IsMeetingWorkspaceWeb(base.Web))
			{
				output.Write(SPHttpUtility.NoEncode(MtgUtility.NonMWSWPHtml));
			}
		}

		// Token: 0x0601CCFA RID: 118010 RVA: 0x009D5B70 File Offset: 0x009D3D70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<span class=\"ms-alerttext\">");
			stringBuilder.Append(WebPartPageResource.GetString("MtgFPDesignMessage"));
			stringBuilder.Append("</span>");
			return stringBuilder.ToString();
		}

		// Token: 0x04018016 RID: 98326
		private MtgToolPaneState m_state;

		// Token: 0x04018017 RID: 98327
		private bool m_stateInited;
	}
}
