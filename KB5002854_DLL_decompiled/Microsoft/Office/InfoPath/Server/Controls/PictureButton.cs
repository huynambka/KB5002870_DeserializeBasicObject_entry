using System;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class PictureButton : Button
{
	private const string TemplateName = "PictureButton_Template";

	private const string PrintTemplateName = "PictureButton_PrintTemplate";

	internal static ControlManifest PictureButtonControlManifest = ControlManifest.GetControlManifest("PictureButton");

	private ControlField<string> _imageName;

	private ControlField<string> _hoverImageName;

	private ControlField<string> _style;

	private ControlField<string> _title;

	private ControlField<bool> _hideInPrintView;

	private ControlField<bool> _clickableInDisplayView;

	private ControlField<bool> _isDefaultImage;

	internal override ControlManifest ControlManifest => PictureButtonControlManifest;

	private string ImageName
	{
		get
		{
			return _imageName.Get();
		}
		set
		{
			_imageName.Set(value);
		}
	}

	private string HoverImageName
	{
		get
		{
			return _hoverImageName.Get();
		}
		set
		{
			_hoverImageName.Set(value);
		}
	}

	private string Style
	{
		get
		{
			return _style.Get();
		}
		set
		{
			_style.Set(value);
		}
	}

	private new string Title
	{
		get
		{
			return _title.Get();
		}
		set
		{
			_title.Set(value);
		}
	}

	private bool HideInPrintView
	{
		get
		{
			return _hideInPrintView.Get();
		}
		set
		{
			_hideInPrintView.Set(value);
		}
	}

	private bool ClickableInDisplayView
	{
		get
		{
			return _clickableInDisplayView.Get();
		}
		set
		{
			_clickableInDisplayView.Set(value);
		}
	}

	private bool IsDefaultImage
	{
		get
		{
			return _isDefaultImage.Get();
		}
		set
		{
			_isDefaultImage.Set(value);
		}
	}

	internal PictureButton(Solution solution, XslElement element)
		: base(solution, element)
	{
		_imageName = new ControlField<string>();
		_hoverImageName = new ControlField<string>();
		_style = new ControlField<string>();
		_title = new ControlField<string>();
		_hideInPrintView = new ControlField<bool>();
		_clickableInDisplayView = new ControlField<bool>();
		_isDefaultImage = new ControlField<bool>();
		IsDefaultImage = false;
	}

	protected override void RenderClientSnippetLeafContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(base.ButtonId);
		writer.WriteValue((int)base.ButtonType);
		writer.WriteValue(ImageName);
		writer.WriteValue(HoverImageName);
		writer.WriteValue(Style);
		writer.WriteValue(Title);
		writer.WriteValue(HideInPrintView ? 1 : 0);
		writer.WriteValue(ClickableInDisplayView ? 1 : 0);
		writer.WriteValue(IsDefaultImage ? 1 : 0);
		writer.WriteEndArray();
	}

	internal override ControlMatchType DetectControl(XslElement element)
	{
		if (ConverterUtils.CompareXctName(element, "picturebutton"))
		{
			return ControlMatchType.Matched;
		}
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		PictureButton pictureButton = new PictureButton(solution, element);
		Button.SetButtonControlProperties(pictureButton, element, currentView, solution);
		XslAttribute attribute = element.GetAttribute("HideInPrintView", "http://schemas.microsoft.com/office/infopath/2003");
		bool result = false;
		if (attribute != null)
		{
			bool.TryParse(attribute.GetValue(), out result);
		}
		pictureButton.HideInPrintView = result;
		XslAttribute attribute2 = element.GetAttribute(HtmlAttribute.Title);
		if (attribute2 != null)
		{
			pictureButton.Title = attribute2.GetValue();
		}
		else
		{
			pictureButton.Title = string.Empty;
		}
		foreach (XslInstruction childInstruction in element.ChildInstructions)
		{
			if (childInstruction is XslLiteralElement xslLiteralElement && xslLiteralElement.Name.Name == "img")
			{
				xslLiteralElement.Attributes.Add("xctname", "http://schemas.microsoft.com/office/infopath/2003", "picturebuttonimage", xslLiteralElement.LogLocation);
				XslAttribute attribute3 = xslLiteralElement.GetAttribute(HtmlAttribute.Src);
				if (attribute3 == null)
				{
					solution.ConverterLog.Add(ConverterLogId.ConverterImageNoSource, ConverterLogLocation.Create(element));
				}
				string value = attribute3.GetValue();
				if (!string.IsNullOrEmpty(value) && value.Equals("res://infopath.exe/picbuttonplaceholder.png"))
				{
					pictureButton.ImageName = UrlManager.GetFilePath(ServerFile.PictureButtonPlaceHolder, includeLayouts: false);
					pictureButton.IsDefaultImage = true;
				}
				else if (InlineImage.CheckImageSafety(value, solution, currentView, ConverterLogLocation.Create(element)))
				{
					pictureButton.ImageName = value;
				}
				else
				{
					pictureButton.ImageName = string.Empty;
				}
				XslAttribute attribute4 = xslLiteralElement.GetAttribute("HoverSRC", "http://schemas.microsoft.com/office/infopath/2003");
				string text = string.Empty;
				if (attribute4 != null)
				{
					text = attribute4.GetValue();
				}
				if (InlineImage.CheckImageSafety(text, solution, currentView, ConverterLogLocation.Create(element)))
				{
					pictureButton.HoverImageName = text;
				}
				else
				{
					pictureButton.HoverImageName = string.Empty;
				}
				XslAttribute attribute5 = xslLiteralElement.GetAttribute(HtmlAttribute.Style);
				if (attribute5 != null)
				{
					pictureButton.Style = attribute5.GetValue();
				}
				else
				{
					pictureButton.Style = string.Empty;
				}
				break;
			}
		}
		ComputeClickableInDisplay(pictureButton, currentView, solution);
		return pictureButton;
	}

	private static void ComputeClickableInDisplay(PictureButton pictureButton, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, Solution solution)
	{
		bool flag = false;
		int num = 0;
		if (pictureButton.HideInPrintView)
		{
			return;
		}
		if (view.Buttons.TryGetValue(pictureButton.SnippetElement.CtrlId, out var value))
		{
			if (!(value is ButtonFormCode))
			{
				return;
			}
			foreach (RulesRuleSet ruleSet in solution.Rules.RuleSets)
			{
				if (ruleSet.UnBoundViewName != null && ruleSet.UnBoundViewName.Equals(view.Name, StringComparison.Ordinal) && ruleSet.UnBoundTargetName != null && ruleSet.UnBoundTargetName.Equals(pictureButton.SnippetElement.CtrlId))
				{
					num++;
					if (ruleSet.Rules.Count == 1 && ruleSet.Rules[0].Type == RulesType.RulesSwitchViewAction)
					{
						flag = true;
					}
				}
			}
		}
		if (num == 1 && flag)
		{
			pictureButton.ClickableInDisplayView = true;
			solution.RequireStateForDisplayForm = true;
		}
	}

	internal override void RenderHtmlTemplatesQuirks(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "PictureButton_Template";
			break;
		case TemplateType.Print:
			variableName = "PictureButton_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Button);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "button");
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
		htmlTemplateWriter.WriteSpecialAttributeValue(10);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Alt);
		htmlTemplateWriter.WriteSpecialAttributeValue(13);
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.HoverSrc);
			htmlTemplateWriter.WriteSpecialAttributeValue(11);
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.OriginalSrc);
			htmlTemplateWriter.WriteSpecialAttributeValue(10);
			htmlTemplateWriter.WriteEndAttribute();
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}

	internal override void RenderHtmlTemplatesStandards(ScriptRepository scriptRepository, Browser browser, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, TemplateType templateType)
	{
		string variableName = null;
		switch (templateType)
		{
		case TemplateType.Editing:
			variableName = "PictureButton_Template";
			break;
		case TemplateType.Print:
			variableName = "PictureButton_PrintTemplate";
			break;
		}
		if (scriptRepository.ContainsKnownVariable(variableName))
		{
			return;
		}
		using ScriptWriter scriptWriter = scriptRepository.RegisterKnownVariable(variableName);
		HtmlTemplateWriter htmlTemplateWriter = new HtmlTemplateWriter(scriptWriter);
		htmlTemplateWriter.WriteStartTemplate();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Button);
		htmlTemplateWriter.WriteAttribute(HtmlAttribute.Type, "button");
		if (templateType != TemplateType.Print)
		{
			HtmlTemplateWriterUtilities.WriteEventHandlers(htmlTemplateWriter, ControlManifest);
		}
		htmlTemplateWriter.WriteBreak();
		htmlTemplateWriter.WriteStartElement(HtmlElement.Img);
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Src);
		htmlTemplateWriter.WriteSpecialAttributeValue(10);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Style);
		htmlTemplateWriter.WriteSpecialAttributeValue(12);
		htmlTemplateWriter.WriteEndAttribute();
		htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.Alt);
		htmlTemplateWriter.WriteSpecialAttributeValue(13);
		htmlTemplateWriter.WriteEndAttribute();
		if (templateType != TemplateType.Print)
		{
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.HoverSrc);
			htmlTemplateWriter.WriteSpecialAttributeValue(11);
			htmlTemplateWriter.WriteEndAttribute();
			htmlTemplateWriter.WriteStartAttribute(HtmlAttribute.OriginalSrc);
			htmlTemplateWriter.WriteSpecialAttributeValue(10);
			htmlTemplateWriter.WriteEndAttribute();
		}
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndElement();
		htmlTemplateWriter.WriteEndTemplate();
	}
}
