using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class TemplateMatchupVisitor : XslDepthFirstWalkingVisitor
{
	private XslStyleSheet _styleSheet;

	private ConverterLog _converterLog;

	internal TemplateMatchupVisitor(ConverterLog converterLog)
	{
		_converterLog = converterLog;
	}

	internal override void VisitStyleSheet(XslStyleSheet styleSheet)
	{
		_styleSheet = styleSheet;
		List<XslTemplate> list = FilterOnMode(_styleSheet.Templates, XmlQualifiedName.Empty);
		if (list.Count == 0)
		{
			_converterLog.Add(ConverterLogId.ConverterTemplatesNoTemplateWithoutMode, styleSheet.LogLocation);
		}
		else if (list.Count > 1)
		{
			_converterLog.Add(ConverterLogId.ConverterTemplatesMultipleWithoutMode, styleSheet.LogLocation);
		}
		styleSheet.RootTemplate = list[0];
		base.VisitStyleSheet(styleSheet);
	}

	internal override void VisitImport(XslImport import)
	{
		_converterLog.Add(ConverterLogId.ConverterTemplatesXslImport, import.LogLocation);
	}

	internal override void VisitInclude(XslInclude include)
	{
		_converterLog.Add(ConverterLogId.ConverterTemplatesXslInclude, include.LogLocation);
	}

	internal override void VisitApplyTemplates(XslApplyTemplates applyTemplates)
	{
		List<XslTemplate> list = FilterOnMode(_styleSheet.Templates, applyTemplates.Mode);
		if (list.Count == 0)
		{
			_converterLog.Add(ConverterLogId.ConverterTemplatesNoMatchForApplyTemplates, applyTemplates.LogLocation);
		}
		else if (list.Count > 1)
		{
			_converterLog.Add(ConverterLogId.ConverterTemplatesMultipleForApplyTemplates, applyTemplates.LogLocation);
		}
		if (list.Count > 0)
		{
			applyTemplates.MatchingTemplate = list[0];
		}
		else
		{
			applyTemplates.MatchingTemplate = null;
		}
	}

	internal override void VisitApplyImports(XslApplyImports applyImports)
	{
		_converterLog.Add(ConverterLogId.ConverterTemplatesXslApplyImport, applyImports.LogLocation);
	}

	internal override void VisitCallTemplate(XslCallTemplate callTemplate)
	{
		XslTemplate xslTemplate = null;
		foreach (XslTemplate template in _styleSheet.Templates)
		{
			if (callTemplate.Name == template.Name)
			{
				if (xslTemplate != null)
				{
					_converterLog.Add(ConverterLogId.ConverterTemplatesCallMultipleMatch, callTemplate.LogLocation);
					break;
				}
				xslTemplate = template;
			}
		}
		if (xslTemplate == null)
		{
			_converterLog.Add(ConverterLogId.ConverterTemplatesCallNoMatch, callTemplate.LogLocation);
		}
		callTemplate.MatchingTemplate = xslTemplate;
	}

	internal List<XslTemplate> FilterOnMode(List<XslTemplate> templates, XmlQualifiedName mode)
	{
		bool flag = false;
		if (mode.Name == "preserve" && mode.Namespace == "http://schemas.microsoft.com/office/infopath/2003")
		{
			flag = true;
		}
		List<XslTemplate> list = new List<XslTemplate>();
		for (int i = 0; i < templates.Count; i++)
		{
			XslTemplate xslTemplate = templates[i];
			if (mode == xslTemplate.Mode)
			{
				if (flag)
				{
					_converterLog.Add(ConverterLogId.ConverterTemplatesFoundXDPreserve, xslTemplate.LogLocation);
				}
				list.Add(xslTemplate);
			}
		}
		return list;
	}
}
