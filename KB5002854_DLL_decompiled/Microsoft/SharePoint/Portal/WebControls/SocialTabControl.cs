using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.SocialData;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialTabControl : WebControl, INamingContainer
{
	private SocialItemKind? m_currentKind = null;

	private bool? m_isMetadataServiceAvailable = null;

	public static string TagTabId => "SocialTab.Tag";

	public static string CommentTabId => "SocialTab.Comment";

	private SocialItemKind CurrentKind
	{
		get
		{
			if (!m_currentKind.HasValue)
			{
				m_currentKind = SocialItemKind.Tag;
				try
				{
					m_currentKind = (SocialItemKind)Enum.Parse(typeof(SocialItemKind), SPRequestParameterUtility.GetValue<string>(Page.Request, "mode"));
				}
				catch (ArgumentNullException)
				{
				}
				catch (ArgumentException)
				{
				}
				if (!IsMetadataServiceAvailable)
				{
					m_currentKind = SocialItemKind.Note;
				}
			}
			return m_currentKind.Value;
		}
	}

	private bool IsMetadataServiceAvailable
	{
		get
		{
			if (!m_isMetadataServiceAvailable.HasValue)
			{
				MetadataServiceHandler handler = MetadataServiceHandler.GetHandler(HttpContext.Current);
				m_isMetadataServiceAvailable = handler.IsAvailable;
			}
			return m_isMetadataServiceAvailable.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		string tabEnableFunctionName = "EnableTab_" + ClientID;
		RegisterControl(CurrentKind, tabEnableFunctionName);
		RegisterScript(tabEnableFunctionName);
		RegisterStyleSheet();
	}

	private void RegisterControl(SocialItemKind kind, string tabEnableFunctionName)
	{
		string text = "ms-cui-tt ms-cui-tt-s";
		string text2 = "ms-cui-tt";
		if (kind == SocialItemKind.Note)
		{
			text = "ms-cui-tt";
			text2 = "ms-cui-tt ms-cui-tt-s";
		}
		string text3 = StringResourceManager.GetString((LocStringId)7762);
		string text4 = string.Empty;
		if (IsMetadataServiceAvailable)
		{
			text4 = "<li id='" + TagTabId + "' \r\n                              class='" + text + "' \r\n                              style='height: 22px;'\r\n                              title='Tags' \r\n                              onclick='" + tabEnableFunctionName + "(this);'>\r\n                            <a class='ms-cui-tt-a' \r\n                               style='height: 22px; margin-top: 2px;'\r\n                               title='" + text3 + "'\r\n                               href='javascript:;' \r\n                               onclick='return false;'>\r\n                              <span class='ms-cui-tt-span'>" + text3 + "</span>\r\n                            </a>\r\n                          </li>";
		}
		string text5 = StringResourceManager.GetString((LocStringId)7763);
		string text6 = "<li id='" + CommentTabId + "'\r\n                              class='" + text2 + "' \r\n                              style='height: 22px;'\r\n                              title='Note Board' \r\n                              onclick='" + tabEnableFunctionName + "(this);'>\r\n                            <a class='ms-cui-tt-a' \r\n                               style='height: 22px; margin-top: 2px;'\r\n                               title='" + text5 + "'\r\n                               href='javascript:;' \r\n                               onclick='return false;'>\r\n                              <span class='ms-cui-tt-span'>" + text5 + "</span>\r\n                            </a>\r\n                          </li>";
		Controls.Add(new LiteralControl("\r\n                <div class='s4-pr s4-ribbonrowhidetitle, ms-socialDialogTab' \r\n                     id='s4-ribbonrow'>\r\n                  <div class='ms-cui-ribbon'>\r\n                    <div class='ms-cui-ribbonTopBars'>\r\n                      <div class='ms-cui-topBar2 ms-socialDialogTabTopBar'>\r\n                        <ul class='ms-cui-tts'>\r\n                          " + text4 + "\r\n                          " + text6 + "\r\n                        </ul>\r\n                      </div>\r\n                    </div>\r\n                  </div>\r\n                </div>\r\n                <div id='notificationArea' class='s4-noti'></div>\r\n                <div id='pageStatusBar'></div>\r\n                "));
	}

	private void RegisterScript(string tabEnableFunctionName)
	{
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		string text = "__" + tabEnableFunctionName;
		string function = text;
		string scriptFile = "SocialData.js";
		string type = "SocialTabSwitcher";
		string text2 = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(function, scriptFile, type);
		string text3 = "TabEnableFunction";
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		debugStringBuilder.AppendLine("var __enabledTabElement = null;");
		debugStringBuilder.AppendLine("function " + tabEnableFunctionName + "(element)");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    __enabledTabElement = element;");
		debugStringBuilder.AppendLine("    " + text2);
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("function " + text + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    if (!__enabledTabElement)");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        return;");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    SocialTabSwitcher.EnableTab(__enabledTabElement);");
		debugStringBuilder.AppendLine("}");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SocialTabControl), text3, debugStringBuilder.ToString());
	}

	private static void RegisterStyleSheet()
	{
		CssRegistration.Register("cui.css");
	}
}
