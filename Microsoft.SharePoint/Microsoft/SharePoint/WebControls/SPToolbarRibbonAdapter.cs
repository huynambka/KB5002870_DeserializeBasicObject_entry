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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002319 RID: 8985
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class SPToolbarRibbonAdapter : SPPageComponent
	{
		// Token: 0x060160EC RID: 90348 RVA: 0x0086DE5F File Offset: 0x0086C05F
		public SPToolbarRibbonAdapter(string id)
			: base(id)
		{
			this.m_menuItems = new ArrayList();
			this.m_newMenuItems = new ArrayList();
			this.m_newMenuButtons = new List<SPLinkButton>();
			this.m_formButtons = new List<SPLinkButton>();
			this.m_formSubmitButtons = new ArrayList();
		}

		// Token: 0x060160ED RID: 90349 RVA: 0x0086DE9F File Offset: 0x0086C09F
		public void AddMenuItem(MenuItemTemplate mit)
		{
			if (mit.RibbonCommand == "NewDocument" || mit.RibbonCommand == "NewListItem")
			{
				this.AddNewMenuItem(mit);
				return;
			}
			this.m_menuItems.Add(mit);
		}

		// Token: 0x060160EE RID: 90350 RVA: 0x0086DEDA File Offset: 0x0086C0DA
		public void AddFormButton(SPLinkButton fb)
		{
			if (fb.RibbonCommand == "NewDocument" || fb.RibbonCommand == "NewListItem")
			{
				this.m_newMenuButtons.Add(fb);
				return;
			}
			this.m_formButtons.Add(fb);
		}

		// Token: 0x060160EF RID: 90351 RVA: 0x0086DF19 File Offset: 0x0086C119
		public void AddFormSubmitButton(FormComponent fc)
		{
			if (fc is SaveButton || fc is GoBackButton)
			{
				this.m_formSubmitButtons.Add(fc);
			}
		}

		// Token: 0x060160F0 RID: 90352 RVA: 0x0086DF38 File Offset: 0x0086C138
		public void AddNewMenuItem(MenuItemTemplate mit)
		{
			this.m_newMenuItems.Add(mit);
		}

		// Token: 0x060160F1 RID: 90353 RVA: 0x0086DF47 File Offset: 0x0086C147
		public void SetViewMenuOptions(string options)
		{
			this.m_viewMenuOptions = options;
		}

		// Token: 0x1700693B RID: 26939
		// (get) Token: 0x060160F2 RID: 90354 RVA: 0x0086DF50 File Offset: 0x0086C150
		protected internal ArrayList NewMenuItems
		{
			get
			{
				if (this.m_newMenuItems == null)
				{
					this.m_newMenuItems = new ArrayList();
				}
				return this.m_newMenuItems;
			}
		}

		// Token: 0x060160F3 RID: 90355 RVA: 0x0086DF6C File Offset: 0x0086C16C
		private string SanitizeScriptIdentifier(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in id)
			{
				if (char.IsLetterOrDigit(c) || c == '_')
				{
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append('x');
					StringBuilder stringBuilder2 = stringBuilder;
					int num = (int)c;
					stringBuilder2.Append(num.ToString("X", CultureInfo.InvariantCulture));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060160F4 RID: 90356 RVA: 0x0086DFD8 File Offset: 0x0086C1D8
		internal void RenderToolbarData(HtmlTextWriter output, string functionName, bool bHasRibbon, XsltListViewWebPart xlv = null)
		{
			output.Write("function ");
			output.Write(functionName);
			output.Write("()\n{");
			output.Write("var toolbarData = new Object();");
			output.Write("toolbarData['ToolbarData'] = \"");
			this.RenderMenuItems(this.m_menuItems, true, false, output);
			output.Write("\";\n");
			if (this.m_newMenuItems.Count > 0 || this.m_newMenuButtons.Count > 0)
			{
				output.Write("toolbarData['NewMenuData'] = \"");
				this.RenderMenuItems(this.m_newMenuItems, false, true, output);
				output.Write("\";\n");
			}
			if (this.m_viewMenuOptions != null && bHasRibbon)
			{
				output.Write("toolbarData['ViewDropDownOptions']=");
				output.Write("\"");
				output.Write(this.m_viewMenuOptions);
				output.Write("\"");
				output.Write(";");
			}
			if (bHasRibbon)
			{
				this.RenderPageComponentScript(output, "toolbarData");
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

		// Token: 0x1700693C RID: 26940
		// (get) Token: 0x060160F5 RID: 90357 RVA: 0x0086E131 File Offset: 0x0086C331
		internal string FunctionName
		{
			get
			{
				return "_initTRA" + this.SanitizeScriptIdentifier(this.Id);
			}
		}

		// Token: 0x060160F6 RID: 90358 RVA: 0x0086E14C File Offset: 0x0086C34C
		protected override void Render(HtmlTextWriter outputControl)
		{
			base.Render(outputControl);
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			string functionName = this.FunctionName;
			this.RenderToolbarData(htmlTextWriter, functionName, true, null);
			if (this.m_bShouldHaveHeroButton)
			{
				htmlTextWriter.Write("window['heroButton' + '");
				htmlTextWriter.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(this.Id));
				htmlTextWriter.Write("'] = true;");
			}
			if (this.m_strDefaultNewClickScript != null)
			{
				htmlTextWriter.Write("function DefaultNewButton");
				htmlTextWriter.Write(this.SanitizeScriptIdentifier(this.Id));
				htmlTextWriter.Write("(ele) {");
				htmlTextWriter.Write("if (ele != null) { ele.href = \"javascript:;\";");
				htmlTextWriter.Write("ele.onclick = function(evt) {");
				htmlTextWriter.Write("if (typeof(evt) != \"undefined\") {event = evt;}");
				htmlTextWriter.Write(this.m_strDefaultNewClickScript);
				htmlTextWriter.Write("; return false;}}}");
			}
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				outputControl.Write("<script type=\"text/javascript\">");
				outputControl.Write(stringWriter.ToString());
				outputControl.Write("</script>");
			}
			else if (this.Page != null)
			{
				ScriptManager.RegisterStartupScript(this.Page, typeof(SPToolbarRibbonAdapter), functionName, stringWriter.ToString(), true);
			}
			else if (this.Context.Handler is Page)
			{
				ScriptManager.RegisterStartupScript(this.Context.Handler as Page, typeof(SPToolbarRibbonAdapter), functionName, stringWriter.ToString(), true);
			}
			htmlTextWriter.Close();
			stringWriter.Close();
		}

		// Token: 0x1700693D RID: 26941
		// (get) Token: 0x060160F7 RID: 90359 RVA: 0x0086E2B4 File Offset: 0x0086C4B4
		private bool IsWikiLibrary
		{
			get
			{
				return base.RenderContext != null && base.RenderContext.ViewContext != null && base.RenderContext.ViewContext.View != null && base.RenderContext.ViewContext.View.ParentList != null && base.RenderContext.ViewContext.View.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary;
			}
		}

		// Token: 0x1700693E RID: 26942
		// (get) Token: 0x060160F8 RID: 90360 RVA: 0x0086E320 File Offset: 0x0086C520
		private bool IsFormsLibrary
		{
			get
			{
				return base.RenderContext != null && base.RenderContext.ViewContext != null && base.RenderContext.ViewContext.View != null && base.RenderContext.ViewContext.View.ParentList != null && base.RenderContext.ViewContext.View.ParentList.BaseType == SPBaseType.DocumentLibrary && base.RenderContext.ViewContext.View.ParentList.BaseTemplate == SPListTemplateType.XMLForm;
			}
		}

		// Token: 0x060160F9 RID: 90361 RVA: 0x0086E3AC File Offset: 0x0086C5AC
		protected void RenderMenuItems(ArrayList mits, bool includeFormButtons, bool includeNewMenuButtons, HtmlTextWriter output)
		{
			output.Write("[");
			bool flag = true;
			foreach (object obj in mits)
			{
				MenuItemTemplate menuItemTemplate = (MenuItemTemplate)obj;
				if (string.Compare(menuItemTemplate.RibbonCommand, "UploadDocument", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(menuItemTemplate.RibbonCommand, "NewListItem", StringComparison.OrdinalIgnoreCase) == 0 || (string.Compare(menuItemTemplate.RibbonCommand, "NewDocument", StringComparison.OrdinalIgnoreCase) == 0 && this.IsWikiLibrary))
				{
					this.m_bShouldHaveHeroButton = true;
				}
				if (flag && includeNewMenuButtons && this.m_strDefaultNewClickScript == null && this.IsFormsLibrary)
				{
					this.m_strDefaultNewClickScript = menuItemTemplate.ClientOnClickScript;
				}
				bool flag2 = false;
				if (!flag)
				{
					output.Write(",");
				}
				output.Write("{");
				if (this.WriteFieldJSON("ContextualGroupCommand", false, menuItemTemplate.RibbonContextualGroupCommand, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("TabCommand", flag2, menuItemTemplate.RibbonTabCommand, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("GroupCommand", flag2, menuItemTemplate.RibbonGroupCommand, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("Command", flag2, menuItemTemplate.RibbonCommand, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("CommandValueId", flag2, menuItemTemplate.RibbonCommandValueId, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("Image16by16", flag2, menuItemTemplate.RibbonImage16by16, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("Image32by32", flag2, menuItemTemplate.RibbonImage32by32, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("ClickScript", flag2, menuItemTemplate.ClientOnClickScript, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("HiddenScript", flag2, menuItemTemplate.HiddenScript, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("LabelText", flag2, menuItemTemplate.Text, output, false))
				{
					flag2 = true;
				}
				if (this.WriteFieldJSON("Description", flag2, menuItemTemplate.Description, output, false))
				{
				}
				output.Write("}");
				flag = false;
			}
			if (includeNewMenuButtons)
			{
				this.RenderLinkButtons(this.m_newMenuButtons, output, ref flag);
			}
			if (includeFormButtons)
			{
				this.RenderLinkButtons(this.m_formButtons, output, ref flag);
				foreach (object obj2 in this.m_formSubmitButtons)
				{
					FormComponent formComponent = (FormComponent)obj2;
					string text = string.Empty;
					string text2 = string.Empty;
					SaveButton saveButton = formComponent as SaveButton;
					if (saveButton != null)
					{
						text = saveButton.ButtonControl.ClientID;
						text2 = saveButton.ButtonControl.OnClientClick;
					}
					else
					{
						GoBackButton goBackButton = formComponent as GoBackButton;
						if (goBackButton != null)
						{
							text = goBackButton.ButtonControl.ClientID;
							text2 = goBackButton.ButtonControl.OnClientClick;
						}
					}
					bool flag3 = false;
					if (!flag)
					{
						output.Write(",");
					}
					output.Write("{");
					if (this.WriteFieldJSON("ContextualGroupCommand", false, formComponent.RibbonContextualGroupCommand, output, false))
					{
						flag3 = true;
					}
					if (this.WriteFieldJSON("TabCommand", flag3, formComponent.RibbonTabCommand, output, false))
					{
						flag3 = true;
					}
					if (this.WriteFieldJSON("GroupCommand", flag3, formComponent.RibbonGroupCommand, output, false))
					{
						flag3 = true;
					}
					if (this.WriteFieldJSON("Command", flag3, formComponent.RibbonCommand, output, false))
					{
						flag3 = true;
					}
					if (this.WriteFieldJSON("ClickScript", flag3, text2, output, false))
					{
						flag3 = true;
					}
					if (this.WriteFieldJSON("ElementClientId", flag3, text, output, false))
					{
					}
					output.Write("}");
					flag = false;
				}
			}
			output.Write("]");
		}

		// Token: 0x060160FA RID: 90362 RVA: 0x0086E77C File Offset: 0x0086C97C
		private void RenderLinkButtons(List<SPLinkButton> buttons, HtmlTextWriter output, ref bool firstOne)
		{
			foreach (SPLinkButton splinkButton in buttons)
			{
				bool flag = false;
				if (!firstOne)
				{
					output.Write(",");
				}
				output.Write("{");
				if (this.WriteFieldJSON("ContextualGroupCommand", false, splinkButton.RibbonContextualGroupCommand, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("TabCommand", flag, splinkButton.RibbonTabCommand, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("GroupCommand", flag, splinkButton.RibbonGroupCommand, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("Command", flag, splinkButton.RibbonCommand, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("Image16by16", flag, splinkButton.RibbonImage16by16, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("Image32by32", flag, splinkButton.RibbonImage32by32, output, false))
				{
					flag = true;
				}
				string text = splinkButton.OnClientClick;
				if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(splinkButton.NavigateUrl))
				{
					string text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(splinkButton.NavigateUrl);
					if (!string.IsNullOrEmpty(splinkButton.QueryStringParametersToInclude))
					{
						text2 = RightsSensitiveVisibilityHelper.AppendQueryStringParametersToInclude(text2, this.Page.Request.QueryString, splinkButton.QueryStringParametersToInclude);
					}
					text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
					text = "javascript:STSNavigate('" + text2 + "');return false;";
				}
				if (this.WriteFieldJSON("ClickScript", flag, text, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("LabelText", flag, splinkButton.Text, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("ElementClientId", flag, splinkButton.ClientID, output, false))
				{
					flag = true;
				}
				if (this.WriteFieldJSON("Enabled", flag, splinkButton.Enabled.ToString(), output, false))
				{
				}
				output.Write("}");
				firstOne = false;
			}
		}

		// Token: 0x060160FB RID: 90363 RVA: 0x0086E960 File Offset: 0x0086CB60
		protected virtual void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
		{
			output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(new SP.Ribbon.ToolbarRibbonAdapter(");
			output.Write("'");
			output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(this.Id));
			output.Write("',");
			output.Write(toolbarDataName);
			output.Write("));");
			output.Write("\n}\n");
		}

		// Token: 0x060160FC RID: 90364 RVA: 0x0086E9BC File Offset: 0x0086CBBC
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

		// Token: 0x0400E21D RID: 57885
		private ArrayList m_menuItems;

		// Token: 0x0400E21E RID: 57886
		private ArrayList m_newMenuItems;

		// Token: 0x0400E21F RID: 57887
		private List<SPLinkButton> m_newMenuButtons;

		// Token: 0x0400E220 RID: 57888
		private List<SPLinkButton> m_formButtons;

		// Token: 0x0400E221 RID: 57889
		private ArrayList m_formSubmitButtons;

		// Token: 0x0400E222 RID: 57890
		private string m_viewMenuOptions;

		// Token: 0x0400E223 RID: 57891
		private bool m_bShouldHaveHeroButton;

		// Token: 0x0400E224 RID: 57892
		private string m_strDefaultNewClickScript;
	}
}
