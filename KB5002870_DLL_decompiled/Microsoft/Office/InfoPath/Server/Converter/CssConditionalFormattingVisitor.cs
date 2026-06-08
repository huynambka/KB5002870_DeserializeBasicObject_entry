using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssConditionalFormattingVisitor : AspxDepthFirstWalkingVisitor
{
	private ConverterLog _converterLog;

	private CssStyleSheet _styleSheet;

	internal CssConditionalFormattingVisitor(ConverterLog converterLog)
	{
		_converterLog = converterLog;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		_styleSheet = document.CssStyleSheet;
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl infoPathControl)
	{
		if (infoPathControl.Control != null && infoPathControl.Control.ConditionalFormattings.Count > 0)
		{
			foreach (ConditionalFormattingCollection conditionalFormatting in infoPathControl.Control.ConditionalFormattings)
			{
				if (conditionalFormatting.Formatting != null)
				{
					RuleSet item = new RuleSet(_converterLog, ".InfoPath_Generated_Css_{" + conditionalFormatting.Formatting + "}");
					infoPathControl.CssClasses.ClassReferences[CssClassType.ConditionalFormatting].Add(item);
					_styleSheet.RuleSets[RuleSetType.ConditionalFormatting].Add(item);
				}
			}
		}
		base.VisitInfoPathControl(infoPathControl);
	}
}
