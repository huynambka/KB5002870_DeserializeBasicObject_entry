using System.Collections.Generic;
using System.Web.UI.MobileControls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ListBox : BaseList
{
	private const string TemplateName = "ListBox_Template";

	private const string PrintTemplateName = "ListBox_PrintTemplate";

	internal static ControlManifest ListBoxControlManifest = ControlManifest.GetControlManifest("ListBox");

	internal override ControlManifest ControlManifest => ListBoxControlManifest;

	internal override ListSelectType MobileListType => ListSelectType.ListBox;

	internal override bool RequiresSPCssOverride => true;

	internal ListBox(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "listbox"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseList InstantiateListControl(Solution solution, XslElement element)
	{
		return new ListBox(solution, element);
	}

	internal override string GetTemplateName(TemplateType templateType)
	{
		return templateType switch
		{
			TemplateType.Editing => "ListBox_Template", 
			TemplateType.Print => "ListBox_PrintTemplate", 
			_ => "ListBox_Template", 
		};
	}

	internal override SQMDP GetListSQMId()
	{
		return SQMDP.DATAID_IPFSCONTROLLISTBOXTEMPLATE;
	}

	internal override void AddExtraAttributesToInitialElement(TemplateType templateType, HtmlTemplateWriter templateWriter)
	{
		if (templateType != TemplateType.Print)
		{
			templateWriter.WriteAttribute(HtmlAttribute.Size, "3");
		}
	}

	internal override void FixupStylesStandards(Browser browser, AspxControlCssClasses controlClasses)
	{
		List<RuleSet> list = controlClasses.ClassReferences[CssClassType.Normal];
		FixupStylesBrokenBySPCss(browser, list);
		Thickness padding = list[1].Style.Padding;
		LeafControl.EnsureExplicitThickness(padding, new Length(0.0, Length.LengthType.Pixel));
		foreach (RuleSet item in list)
		{
			LeafControl.AddImportantStyle(list, item, "background-color", "#ffffff", overwrite: false);
		}
	}

	public override string FormatStylesToOverrideSPDefaultCss(string style)
	{
		if (style == null)
		{
			return null;
		}
		style = BaseControl.AddImportant(style, new string[1] { "background-color" });
		return style;
	}
}
