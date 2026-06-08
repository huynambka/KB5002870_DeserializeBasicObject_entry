using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[DefaultProperty("Text")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class RadioButtonWithChild : RadioButton
{
	public enum ChildOption
	{
		None,
		DisableChildWhenNotSelected,
		HideChildWhenNotSelected,
		HideAndDisableChildWhenNotSelected
	}

	private static string[] javascriptOptions = new string[4] { "RadioButtonInfo_Options_none", "RadioButtonInfo_Options_disable_when_not_selected", "RadioButtonInfo_Options_hide_when_not_selected", "RadioButtonInfo_Options_disable_when_not_selected | RadioButtonInfo_Options_hide_when_not_selected" };

	private ITemplate templateChildControl;

	private Panel templateChildControlContainer;

	public ChildOption Options
	{
		get
		{
			object obj = ViewState["Options"];
			if (obj == null)
			{
				return ChildOption.None;
			}
			return (ChildOption)obj;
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
			if (!Checked && (Options == ChildOption.HideChildWhenNotSelected || Options == ChildOption.HideAndDisableChildWhenNotSelected))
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
		Type typeFromHandle = typeof(RadioButtonWithChild);
		ScriptLink.Register(Page, "SelectorControls.js", SPUtility.ContextCompatibilityLevel < 15);
		string text = "RadioButtonWithChildGroupState_" + GroupName;
		string text2 = string.Format(CultureInfo.InvariantCulture, "var {0} = new RadioGroupWithAssociatedPanels(new Array());", new object[1] { text });
		SPPageContentManager.RegisterClientScriptBlock(Page, typeFromHandle, text, text2);
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}.AddButtonInfo(new RadioButtonInfo('{1}','{2}', {3}));", text, ClientID, (templateChildControlContainer == null) ? "null" : templateChildControlContainer.ClientID, ConvertOptionToJavascript(Options));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeFromHandle, ClientID, text3);
		string text4 = string.Format(CultureInfo.InvariantCulture, "{0}.OnInit();", new object[1] { text });
		SPPageContentManager.RegisterStartupScript(Page, typeFromHandle, text + "_init", text4);
		base.Attributes.Add("onclick", text + ".OnClicked()");
	}

	private static string ConvertOptionToJavascript(ChildOption option)
	{
		return javascriptOptions[(int)option];
	}
}
