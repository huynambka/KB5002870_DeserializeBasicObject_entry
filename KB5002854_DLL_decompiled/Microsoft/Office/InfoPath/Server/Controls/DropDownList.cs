using System.Collections.Generic;
using System.Web.UI.MobileControls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class DropDownList : BaseList
{
	private const string TemplateName = "DropDownList_Template";

	private const string PrintTemplateName = "DropDownList_PrintTemplate";

	internal static ControlManifest DropDownListControlManifest = ControlManifest.GetControlManifest("DropDownList");

	internal override ControlManifest ControlManifest => DropDownListControlManifest;

	internal override ListSelectType MobileListType => ListSelectType.DropDown;

	internal override bool RequiresSPCssOverride => true;

	internal DropDownList(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "dropdown"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseList InstantiateListControl(Solution solution, XslElement element)
	{
		return new DropDownList(solution, element);
	}

	internal override string GetTemplateName(TemplateType templateType)
	{
		return templateType switch
		{
			TemplateType.Editing => "DropDownList_Template", 
			TemplateType.Print => "DropDownList_PrintTemplate", 
			_ => "DropDownList_Template", 
		};
	}

	internal override SQMDP GetListSQMId()
	{
		return SQMDP.DATAID_IPFSCONTROLDROPDOWNLISTTEMPLATE;
	}

	protected override void FixAsteriskOffsetsQuirks(IRenderContext renderContext, ref int asteriskOffsetNormal, ref int asteriskOffsetTop)
	{
		bool flag = IsRtl(renderContext);
		if (renderContext.Browser.RootBrowserType == BrowserType.Safari)
		{
			if (flag)
			{
				asteriskOffsetNormal += 2;
			}
			else
			{
				asteriskOffsetNormal -= 2;
			}
		}
		else
		{
			base.FixAsteriskOffsetsQuirks(renderContext, ref asteriskOffsetNormal, ref asteriskOffsetTop);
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
			LeafControl.AddImportantStyle(list, item, "color", "#000000", overwrite: false);
		}
	}

	public override string FormatStylesToOverrideSPDefaultCss(string style)
	{
		if (style == null)
		{
			return null;
		}
		style = BaseControl.AddImportant(style, new string[2] { "background-color", "color" });
		return style;
	}
}
