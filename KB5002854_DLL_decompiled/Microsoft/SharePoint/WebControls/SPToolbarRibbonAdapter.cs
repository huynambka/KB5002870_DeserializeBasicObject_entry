using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPToolbarRibbonAdapter : SPPageComponent
{
	private ArrayList m_menuItems;

	private ArrayList m_newMenuItems;

	private List<SPLinkButton> m_newMenuButtons;

	private List<SPLinkButton> m_formButtons;

	private ArrayList m_formSubmitButtons;

	private string m_viewMenuOptions;

	private bool m_bShouldHaveHeroButton;

	private string m_strDefaultNewClickScript;

	protected internal ArrayList NewMenuItems
	{
		get
		{
			if (m_newMenuItems == null)
			{
				m_newMenuItems = new ArrayList();
			}
			return m_newMenuItems;
		}
	}

	internal string FunctionName => "_initTRA" + SanitizeScriptIdentifier(Id);

	private bool IsWikiLibrary
	{
		get
		{
			if (base.RenderContext != null && base.RenderContext.ViewContext != null && base.RenderContext.ViewContext.View != null && base.RenderContext.ViewContext.View.ParentList != null && base.RenderContext.ViewContext.View.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				return true;
			}
			return false;
		}
	}

	private bool IsFormsLibrary
	{
		get
		{
			if (base.RenderContext != null && base.RenderContext.ViewContext != null && base.RenderContext.ViewContext.View != null && base.RenderContext.ViewContext.View.ParentList != null && base.RenderContext.ViewContext.View.ParentList.BaseType == SPBaseType.DocumentLibrary && base.RenderContext.ViewContext.View.ParentList.BaseTemplate == SPListTemplateType.XMLForm)
			{
				return true;
			}
			return false;
		}
	}

	public SPToolbarRibbonAdapter(string id)
		: base(id)
	{
		m_menuItems = new ArrayList();
		m_newMenuItems = new ArrayList();
		m_newMenuButtons = new List<SPLinkButton>();
		m_formButtons = new List<SPLinkButton>();
		m_formSubmitButtons = new ArrayList();
	}

	public void AddMenuItem(MenuItemTemplate mit)
	{
		if (mit.RibbonCommand == "NewDocument" || mit.RibbonCommand == "NewListItem")
		{
			AddNewMenuItem(mit);
		}
		else
		{
			m_menuItems.Add(mit);
		}
	}

	public void AddFormButton(SPLinkButton fb)
	{
		if (fb.RibbonCommand == "NewDocument" || fb.RibbonCommand == "NewListItem")
		{
			m_newMenuButtons.Add(fb);
		}
		else
		{
			m_formButtons.Add(fb);
		}
	}

	public void AddFormSubmitButton(FormComponent fc)
	{
		if (fc is SaveButton || fc is GoBackButton)
		{
			m_formSubmitButtons.Add(fc);
		}
	}

	public void AddNewMenuItem(MenuItemTemplate mit)
	{
		m_newMenuItems.Add(mit);
	}

	public void SetViewMenuOptions(string options)
	{
		m_viewMenuOptions = options;
	}

	private string SanitizeScriptIdentifier(string id)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in id)
		{
			if (char.IsLetterOrDigit(c) || c == '_')
			{
				stringBuilder.Append(c);
				continue;
			}
			stringBuilder.Append('x');
			int num = c;
			stringBuilder.Append(num.ToString("X", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	internal void RenderToolbarData(HtmlTextWriter output, string functionName, bool bHasRibbon, XsltListViewWebPart xlv = null)
	{
		output.Write("function ");
		output.Write(functionName);
		output.Write("()\n{");
		output.Write("var toolbarData = new Object();");
		output.Write("toolbarData['ToolbarData'] = \"");
		RenderMenuItems(m_menuItems, includeFormButtons: true, includeNewMenuButtons: false, output);
		output.Write("\";\n");
		if (m_newMenuItems.Count > 0 || m_newMenuButtons.Count > 0)
		{
			output.Write("toolbarData['NewMenuData'] = \"");
			RenderMenuItems(m_newMenuItems, includeFormButtons: false, includeNewMenuButtons: true, output);
			output.Write("\";\n");
		}
		if (m_viewMenuOptions != null && bHasRibbon)
		{
			output.Write("toolbarData['ViewDropDownOptions']=");
			output.Write("\"");
			output.Write(m_viewMenuOptions);
			output.Write("\"");
			output.Write(";");
		}
		if (bHasRibbon)
		{
			RenderPageComponentScript(output, "toolbarData");
			output.Write("ExecuteOrDelayUntilScriptLoaded(");
			output.Write(functionName);
			output.Write(", \"sp.ribbon.js\");");
			return;
		}
		if (xlv != null)
		{
			output.Write("window['toolbarData");
			output.Write(xlv._wpq);
			output.Write("'] = toolbarData");
			output.Write(";\n");
		}
		output.Write("}\n");
		output.Write(functionName + "();");
	}

	protected override void Render(HtmlTextWriter outputControl)
	{
		base.Render(outputControl);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		string functionName = FunctionName;
		RenderToolbarData(htmlTextWriter, functionName, bHasRibbon: true);
		if (m_bShouldHaveHeroButton)
		{
			htmlTextWriter.Write("window['heroButton' + '");
			htmlTextWriter.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(Id));
			htmlTextWriter.Write("'] = true;");
		}
		if (m_strDefaultNewClickScript != null)
		{
			htmlTextWriter.Write("function DefaultNewButton");
			htmlTextWriter.Write(SanitizeScriptIdentifier(Id));
			htmlTextWriter.Write("(ele) {");
			htmlTextWriter.Write("if (ele != null) { ele.href = \"javascript:;\";");
			htmlTextWriter.Write("ele.onclick = function(evt) {");
			htmlTextWriter.Write("if (typeof(evt) != \"undefined\") {event = evt;}");
			htmlTextWriter.Write(m_strDefaultNewClickScript);
			htmlTextWriter.Write("; return false;}}}");
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			outputControl.Write("<script type=\"text/javascript\">");
			outputControl.Write(stringWriter.ToString());
			outputControl.Write("</script>");
		}
		else if (Page != null)
		{
			ScriptManager.RegisterStartupScript(Page, typeof(SPToolbarRibbonAdapter), functionName, stringWriter.ToString(), addScriptTags: true);
		}
		else if (Context.Handler is Page)
		{
			ScriptManager.RegisterStartupScript(Context.Handler as Page, typeof(SPToolbarRibbonAdapter), functionName, stringWriter.ToString(), addScriptTags: true);
		}
		htmlTextWriter.Close();
		stringWriter.Close();
	}

	protected void RenderMenuItems(ArrayList mits, bool includeFormButtons, bool includeNewMenuButtons, HtmlTextWriter output)
	{
		output.Write("[");
		bool firstOne = true;
		foreach (MenuItemTemplate mit in mits)
		{
			if (string.Compare(mit.RibbonCommand, "UploadDocument", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(mit.RibbonCommand, "NewListItem", StringComparison.OrdinalIgnoreCase) == 0 || (string.Compare(mit.RibbonCommand, "NewDocument", StringComparison.OrdinalIgnoreCase) == 0 && IsWikiLibrary))
			{
				m_bShouldHaveHeroButton = true;
			}
			if (firstOne && includeNewMenuButtons && m_strDefaultNewClickScript == null && IsFormsLibrary)
			{
				m_strDefaultNewClickScript = mit.ClientOnClickScript;
			}
			bool commaBefore = false;
			if (!firstOne)
			{
				output.Write(",");
			}
			output.Write("{");
			if (WriteFieldJSON("ContextualGroupCommand", commaBefore: false, mit.RibbonContextualGroupCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("TabCommand", commaBefore, mit.RibbonTabCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("GroupCommand", commaBefore, mit.RibbonGroupCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Command", commaBefore, mit.RibbonCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("CommandValueId", commaBefore, mit.RibbonCommandValueId, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Image16by16", commaBefore, mit.RibbonImage16by16, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Image32by32", commaBefore, mit.RibbonImage32by32, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("ClickScript", commaBefore, mit.ClientOnClickScript, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("HiddenScript", commaBefore, mit.HiddenScript, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("LabelText", commaBefore, mit.Text, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Description", commaBefore, mit.Description, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			output.Write("}");
			firstOne = false;
		}
		if (includeNewMenuButtons)
		{
			RenderLinkButtons(m_newMenuButtons, output, ref firstOne);
		}
		if (includeFormButtons)
		{
			RenderLinkButtons(m_formButtons, output, ref firstOne);
			foreach (FormComponent formSubmitButton in m_formSubmitButtons)
			{
				string value = string.Empty;
				string value2 = string.Empty;
				if (formSubmitButton is SaveButton saveButton)
				{
					value = saveButton.ButtonControl.ClientID;
					value2 = saveButton.ButtonControl.OnClientClick;
				}
				else if (formSubmitButton is GoBackButton goBackButton)
				{
					value = goBackButton.ButtonControl.ClientID;
					value2 = goBackButton.ButtonControl.OnClientClick;
				}
				bool commaBefore2 = false;
				if (!firstOne)
				{
					output.Write(",");
				}
				output.Write("{");
				if (WriteFieldJSON("ContextualGroupCommand", commaBefore: false, formSubmitButton.RibbonContextualGroupCommand, output, writeIfNull: false))
				{
					commaBefore2 = true;
				}
				if (WriteFieldJSON("TabCommand", commaBefore2, formSubmitButton.RibbonTabCommand, output, writeIfNull: false))
				{
					commaBefore2 = true;
				}
				if (WriteFieldJSON("GroupCommand", commaBefore2, formSubmitButton.RibbonGroupCommand, output, writeIfNull: false))
				{
					commaBefore2 = true;
				}
				if (WriteFieldJSON("Command", commaBefore2, formSubmitButton.RibbonCommand, output, writeIfNull: false))
				{
					commaBefore2 = true;
				}
				if (WriteFieldJSON("ClickScript", commaBefore2, value2, output, writeIfNull: false))
				{
					commaBefore2 = true;
				}
				if (WriteFieldJSON("ElementClientId", commaBefore2, value, output, writeIfNull: false))
				{
					commaBefore2 = true;
				}
				output.Write("}");
				firstOne = false;
			}
		}
		output.Write("]");
	}

	private void RenderLinkButtons(List<SPLinkButton> buttons, HtmlTextWriter output, ref bool firstOne)
	{
		foreach (SPLinkButton button in buttons)
		{
			bool commaBefore = false;
			if (!firstOne)
			{
				output.Write(",");
			}
			output.Write("{");
			if (WriteFieldJSON("ContextualGroupCommand", commaBefore: false, button.RibbonContextualGroupCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("TabCommand", commaBefore, button.RibbonTabCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("GroupCommand", commaBefore, button.RibbonGroupCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Command", commaBefore, button.RibbonCommand, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Image16by16", commaBefore, button.RibbonImage16by16, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Image32by32", commaBefore, button.RibbonImage32by32, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			string value = button.OnClientClick;
			if (string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(button.NavigateUrl))
			{
				string text = SPUtility.GetServerRelativeUrlFromPrefixedUrl(button.NavigateUrl);
				if (!string.IsNullOrEmpty(button.QueryStringParametersToInclude))
				{
					text = RightsSensitiveVisibilityHelper.AppendQueryStringParametersToInclude(text, Page.Request.QueryString, button.QueryStringParametersToInclude);
				}
				text = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
				value = "javascript:STSNavigate('" + text + "');return false;";
			}
			if (WriteFieldJSON("ClickScript", commaBefore, value, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("LabelText", commaBefore, button.Text, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("ElementClientId", commaBefore, button.ClientID, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Enabled", commaBefore, button.Enabled.ToString(), output, writeIfNull: false))
			{
				commaBefore = true;
			}
			output.Write("}");
			firstOne = false;
		}
	}

	protected virtual void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
	{
		output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(new SP.Ribbon.ToolbarRibbonAdapter(");
		output.Write("'");
		output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(Id));
		output.Write("',");
		output.Write(toolbarDataName);
		output.Write("));");
		output.Write("\n}\n");
	}

	protected bool WriteFieldJSON(string name, bool commaBefore, string value, HtmlTextWriter output, bool writeIfNull)
	{
		if (!writeIfNull && string.IsNullOrEmpty(value))
		{
			return false;
		}
		if (commaBefore)
		{
			output.Write(",");
		}
		output.Write("'");
		output.Write(name);
		output.Write("':");
		if (!string.IsNullOrEmpty(value))
		{
			output.Write("'");
			SPHttpUtility.EcmaScriptStringLiteralDoubleEncode(value, output);
			output.Write("'");
		}
		else
		{
			output.Write("null");
		}
		return true;
	}
}
