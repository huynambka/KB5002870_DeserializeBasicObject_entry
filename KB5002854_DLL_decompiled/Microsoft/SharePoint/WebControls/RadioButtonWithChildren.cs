using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Text")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RadioButtonWithChildren : RadioButton
{
	private static string[] javascriptOptions = new string[4] { "RadioButtonWithChildrenInfo_Options_none", "RadioButtonWithChildrenInfo_Options_disable_when_not_selected", "RadioButtonWithChildrenInfo_Options_hide_when_not_selected", "RadioButtonWithChildrenInfo_Options_disable_when_not_selected | RadioButtonWithChildrenInfo_Options_hide_when_not_selected" };

	private ITemplate templateChildControl;

	private Panel templateChildControlContainer;

	public string JavaScriptSelectorControls => "radiobuttonwithchildren.js";

	internal string BlankImage => "/_layouts/images/blank.gif";

	public RadioButtonChildOption Options
	{
		get
		{
			object obj = ViewState["Options"];
			if (obj == null)
			{
				return RadioButtonChildOption.None;
			}
			return (RadioButtonChildOption)obj;
		}
		set
		{
			ViewState["Options"] = value;
		}
	}

	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_ChildControl
	{
		get
		{
			return templateChildControl;
		}
		set
		{
			templateChildControl = value;
		}
	}

	[Bindable(false)]
	protected Panel TemplateChildControlContainer
	{
		get
		{
			EnsureChildControls();
			return templateChildControlContainer;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		RegisterClientScript();
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ITemplate template_ChildControl = Template_ChildControl;
		if (template_ChildControl != null)
		{
			templateChildControlContainer = new Panel();
			template_ChildControl.InstantiateIn(templateChildControlContainer);
			Controls.Add(templateChildControlContainer);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<div>");
		base.Render(writer);
		if (templateChildControlContainer != null)
		{
			writer.Write("<div style=\"margin-left:20px\">");
			if (!Checked && (Options == RadioButtonChildOption.HideChildWhenNotSelected || Options == RadioButtonChildOption.HideAndDisableChildWhenNotSelected))
			{
				TemplateChildControlContainer.Attributes.Add("style", "display:none");
			}
			TemplateChildControlContainer.RenderControl(writer);
			writer.Write("</div>");
		}
		writer.Write("</div>");
	}

	private void RegisterClientScript()
	{
		Type typeFromHandle = typeof(RadioButtonWithChildren);
		ScriptLink.Register(Page, JavaScriptSelectorControls, SPUtility.ContextCompatibilityLevel < 15);
		string text = "RadioButtonWithChildrenGroupState_" + Parent.ClientID + "_" + GroupName;
		string script = string.Format(CultureInfo.InvariantCulture, "var {0} = new RadioGroupPanels(new Array());", new object[1] { text });
		SPPageContentManager.RegisterClientScriptBlock(Page, typeFromHandle, text, script);
		string script2 = string.Format(CultureInfo.InvariantCulture, "{0}.AddButtonInfo(new RadioButtonWithChildren('{1}','{2}', {3}));", text, ClientID, (templateChildControlContainer == null) ? "null" : templateChildControlContainer.ClientID, ConvertOptionToJavascript(Options));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeFromHandle, ClientID, script2);
		if (Enabled)
		{
			string script3 = string.Format(CultureInfo.InvariantCulture, "{0}.OnInit();", new object[1] { text });
			SPPageContentManager.RegisterStartupScript(Page, typeFromHandle, text + "_init", script3);
		}
		if (string.IsNullOrEmpty(base.Attributes["onclick"]))
		{
			base.Attributes.Add("onclick", text + ".OnClicked()");
			return;
		}
		string text2 = base.Attributes["onclick"];
		base.Attributes.Add("onclick", text + ".OnClicked();" + text2);
	}

	private static string ConvertOptionToJavascript(RadioButtonChildOption option)
	{
		return javascriptOptions[(int)option];
	}
}
