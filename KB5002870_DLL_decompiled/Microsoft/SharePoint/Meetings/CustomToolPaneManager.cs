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

namespace Microsoft.SharePoint.Meetings;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CustomToolPaneManager : Microsoft.SharePoint.WebPartPages.WebPart, ICustomizeToolPane, IAddtoGallery, IDesignTimeHtmlProvider
{
	private MtgToolPaneState m_state;

	private bool m_stateInited;

	internal MtgToolPaneState State
	{
		get
		{
			if (!m_stateInited)
			{
				m_state = MtgUtility.GetToolPaneState(Page, MtgToolPaneState.MtgAddList);
				m_stateInited = true;
			}
			return m_state;
		}
	}

	public string ToolPaneTemplate
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string text = null;
			switch (State)
			{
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

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public CustomToolPaneManager()
	{
		ID = "MtgTlPart_NavBar";
		base.PreRender += MtgCustomizerPreRender;
		ChromeType = (SPMeeting.IsMeetingWorkspaceWeb(base.Web) ? PartChromeType.None : PartChromeType.Default);
		base.IsVisible = !SPMeeting.IsMeetingWorkspaceWeb(base.Web);
		Title = WebPartPageResource.GetString("MeetingToolPaneManager");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool ShowZoneIdentification()
	{
		switch (State)
		{
		case MtgToolPaneState.MtgAddList:
		case MtgToolPaneState.MtgAddPage:
		case MtgToolPaneState.MtgReorderPage:
		case MtgToolPaneState.MtgDeletePage:
		case MtgToolPaneState.MtgPageSettings:
			return true;
		default:
			return false;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CreateToolPaneControls(ToolPane toolpane)
	{
		LiteralControl literalControl = null;
		switch (State)
		{
		case MtgToolPaneState.MtgPageSettings:
			CreatePageToolBar(toolpane);
			if (MtgUtility.IsDefaultHomepage(base.Web, Page.Request))
			{
				toolpane.Cancel.Visible = false;
			}
			else
			{
				toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Apply"), "MSOTlPn_ApplyBtn", OnApplyButtonClick, null, WebPartPageResource.GetString("ApplyToolTip"), WebPartPageResource.GetString("ToolPaneApplyAccelerator"), addToCommandUI: true);
			}
			break;
		case MtgToolPaneState.MtgAddPage:
			CreatePageToolBar(toolpane);
			toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Add"), "MSOTlPn_AddBtn", toolpane.OnApplyButtonClick, null, WebPartPageResource.GetString("AddPageToolTip"), WebPartPageResource.GetString("ToolPaneAddAccelerator"), addToCommandUI: true);
			toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_CnclBtn", OnCancelButtonClick, null, WebPartPageResource.GetString("CancelToolTip"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), addToCommandUI: true);
			break;
		case MtgToolPaneState.MtgDeletePage:
		{
			CreatePageToolBar(toolpane);
			literalControl = new LiteralControl("<div class='ms-ToolPaneBorder UserSectionHead' style='padding:9px;'><p class='ms-TPBody'>" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("MtgDeletePageInstruction", WebPartPageResource.GetString("Delete"))) + "</p></div>");
			if (toolpane.FixedAreas != null && toolpane.FixedAreas[0] != null && ((Control)toolpane.FixedAreas[0]).Controls != null)
			{
				((Control)toolpane.FixedAreas[0]).Controls.Add(literalControl);
			}
			Button button = toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Delete"), "MSOTlPn_DeleteBtn", OnDeleteButtonClick, "javascript:return MtgDeletePageConfirm();", WebPartPageResource.GetString("DeletePageToolTip"), WebPartPageResource.GetString("ToolPaneDeleteAccelerator"), addToCommandUI: true);
			button.Enabled = false;
			toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_CnclBtn", OnCancelButtonClick, null, WebPartPageResource.GetString("CancelToolTip"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), addToCommandUI: true);
			break;
		}
		case MtgToolPaneState.MtgReorderPage:
			CreatePageToolBar(toolpane);
			literalControl = new LiteralControl("<div class='ms-ToolPaneBorder UserSectionHead' style='padding:9px;'><p class='ms-TPBody'>" + WebPartPageResource.GetString("MtgReorderInstruction") + "</p></div>");
			((Control)toolpane.FixedAreas[0]).Controls.Add(literalControl);
			break;
		case MtgToolPaneState.MtgAddList:
		{
			CreateListToolBar(toolpane);
			literalControl = new LiteralControl("<div class='ms-ToolPaneBorder UserSectionHead' style='padding:9px;'><p class='ms-TPBody'>" + WebPartPageResource.GetString("MtgAddListInstruction") + "</p></div>");
			((Control)toolpane.FixedAreas[0]).Controls.Add(literalControl);
			Button button = toolpane.CreateToolPaneButton(WebPartPageResource.GetString("Add"), "MSOTlPn_AddBtn", toolpane.OnApplyButtonClick, null, WebPartPageResource.GetString("AddToolTip"), WebPartPageResource.GetString("ToolPaneAddAccelerator"), addToCommandUI: true);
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
		case MtgToolPaneState.MtgChangePageLayout:
			break;
		}
	}

	private void CreatePageToolBar(ToolPane toolpane)
	{
		toolpane._toolBar = new Microsoft.SharePoint.WebPartPages.ToolBar(new Microsoft.SharePoint.WebPartPages.ToolBarButton[4]
		{
			new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Create", WebPartPageResource.GetString("MtgCreate"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgAddPage), State == MtgToolPaneState.MtgAddPage),
			new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Order", WebPartPageResource.GetString("MtgOrder"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgReorderPage), State == MtgToolPaneState.MtgReorderPage),
			new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Delete", WebPartPageResource.GetString("Delete"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgDeletePage), State == MtgToolPaneState.MtgDeletePage),
			new Microsoft.SharePoint.WebPartPages.ToolBarButton("MtgTlPart_Settings", WebPartPageResource.GetString("MtgSettings"), MtgUtility.GetMtgShowToolPaneEvent(MtgToolPaneState.MtgPageSettings), State == MtgToolPaneState.MtgPageSettings)
		});
		toolpane.Controls.Add(toolpane._toolBar);
	}

	private void CreateListToolBar(ToolPane toolpane)
	{
		WebPartManager currentWebPartManager = System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(toolpane.Page);
		ArrayList arrayList = ToolPane.CreateToolbarButtons(base.WebPartManager, currentWebPartManager.DisplayMode, downLevel: false, customOnly: false);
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

	private void MtgCustomizerPreRender(object sender, EventArgs eventArgs)
	{
		if (MtgUtility.ShowCustomizeLink(Context))
		{
			SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_State", SPHttpUtility.NoEncode(((int)State).ToString()));
			SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_CustomizerID", SPHttpUtility.NoEncode(ID));
			ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
			ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MtgTlPart_ShowToolPane");
			scriptFunction.AddParameter("state");
			if (Page != null)
			{
				HtmlForm form = Page.Form;
				scriptFunction.AddStatement("var mtgForm = document.forms['" + form.ClientID + "']");
				scriptFunction.AddStatement("mtgForm.MtgTlPart_State.value = state;");
				string uniqueID = "mtgForm.MtgTlPart_CustomizerID.value";
				scriptFunction.AddStatement("if (state == " + MtgToolPaneState.MtgChangePageLayout.ToString("D") + ")");
				scriptFunction.AddStatement("MSOLayout_ToggleLayoutMode();");
				scriptFunction.AddStatement("else");
				scriptFunction.AddStatement(ToolPane.GetShowExtensibleToolPaneEvent(uniqueID));
			}
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PropertyBag), "MtgTlPart_ShowToolPane", scriptBuilder.ScriptText);
		}
	}

	private void OnDeleteButtonClick(object sender, EventArgs e)
	{
		ToolPane toolPane = ((System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page) is SPWebPartManager sPWebPartManager) ? sPWebPartManager.toolPane : null);
		if (toolPane == null)
		{
			return;
		}
		ArrayList toolParts = toolPane.ToolParts;
		foreach (ToolPart item in toolParts)
		{
			if (item is MtgDeletePageToolPart)
			{
				MtgDeletePageToolPart mtgDeletePageToolPart = (MtgDeletePageToolPart)item;
				mtgDeletePageToolPart.OnDeleteButtonClick();
			}
		}
	}

	private void OnApplyButtonClick(object sender, EventArgs e)
	{
		ToolPane toolPane = ((System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page) is SPWebPartManager sPWebPartManager) ? sPWebPartManager.toolPane : null);
		if (toolPane == null)
		{
			return;
		}
		ArrayList toolParts = toolPane.ToolParts;
		foreach (ToolPart item in toolParts)
		{
			if (item is MtgPageSettingsToolPart)
			{
				MtgPageSettingsToolPart mtgPageSettingsToolPart = (MtgPageSettingsToolPart)item;
				mtgPageSettingsToolPart.OnApplyButtonClick();
			}
		}
	}

	private void OnCancelButtonClick(object sender, EventArgs e)
	{
		((System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page) is SPWebPartManager sPWebPartManager) ? sPWebPartManager.toolPane : null)?.CloseToolPane();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (!SPMeeting.IsMeetingWorkspaceWeb(base.Web))
		{
			output.Write(SPHttpUtility.NoEncode(MtgUtility.NonMWSWPHtml));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<span class=\"ms-alerttext\">");
		stringBuilder.Append(WebPartPageResource.GetString("MtgFPDesignMessage"));
		stringBuilder.Append("</span>");
		return stringBuilder.ToString();
	}
}
