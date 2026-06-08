using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class AttributeAndStyleFixupVisitor : XslDepthFirstWalkingVisitor
{
	private ConverterLog _converterLog;

	private XslStyleSheet _styleSheet;

	internal AttributeAndStyleFixupVisitor(ConverterLog converterLog)
	{
		_converterLog = converterLog;
	}

	internal override void VisitStyleSheet(XslStyleSheet styleSheet)
	{
		_styleSheet = styleSheet;
		base.VisitStyleSheet(styleSheet);
	}

	internal override void VisitInstruction(XslInstruction instruction)
	{
		List<XslAttribute> list = new List<XslAttribute>();
		foreach (XslInstruction childInstruction in instruction.ChildInstructions)
		{
			if (childInstruction.InstructionType == XslInstructionType.Attribute)
			{
				XslAttribute item = (XslAttribute)childInstruction;
				list.Add(item);
				instruction.Attributes.Add(item);
			}
		}
		foreach (XslAttribute item2 in list)
		{
			instruction.ChildInstructions.Remove(item2);
		}
		base.VisitInstruction(instruction);
		foreach (XslInstruction childInstruction2 in instruction.ChildInstructions)
		{
			if (childInstruction2.InstructionType != XslInstructionType.If)
			{
				continue;
			}
			XslIf xslIf = (XslIf)childInstruction2;
			if (!xslIf.Test.StartsWith("function-available(", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			foreach (XslAttribute attribute in xslIf.Attributes)
			{
				instruction.Attributes.Add(attribute);
			}
		}
	}

	internal override void VisitElement(XslElement element)
	{
		if (element.IsHtmlControl("style"))
		{
			CssScanner scanner = new CssScanner(_converterLog, element.LogLocation, element.GetValue());
			_styleSheet.CssStyleSheet.Parse(scanner);
		}
		base.VisitElement(element);
	}
}
