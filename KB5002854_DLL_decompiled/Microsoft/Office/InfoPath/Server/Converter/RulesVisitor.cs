using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class RulesVisitor : AspxDepthFirstWalkingVisitor
{
	private Solution _solution;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	internal RulesVisitor(Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		_solution = solution;
		_view = view;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		base.VisitDocument(document);
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl infoPathControl)
	{
		int num = 0;
		foreach (RulesRuleSet ruleSet in _solution.Rules.RuleSets)
		{
			if (ruleSet.UnBoundTargetName != null && infoPathControl.Control is Microsoft.Office.InfoPath.Server.Controls.Button && (infoPathControl.Control as Microsoft.Office.InfoPath.Server.Controls.Button).ButtonId == ruleSet.UnBoundTargetName)
			{
				AspxControl parent = infoPathControl.Parent;
				while (!(parent is AspxInfoPathControl))
				{
					parent = parent.Parent;
				}
				AspxInfoPathControl aspxInfoPathControl = (AspxInfoPathControl)parent;
				ruleSet.Site = aspxInfoPathControl.AbsoluteBinding;
				if (aspxInfoPathControl.AbsoluteItemBinding != null)
				{
					ruleSet.Site = aspxInfoPathControl.AbsoluteItemBinding;
				}
				if (ruleSet.UnBoundViewName == _view.Name)
				{
					if (_solution.Views[ruleSet.UnBoundViewName] == null)
					{
						_solution.ConverterLog.Add(ConverterLogId.RulesRuleNotReferenced, ConverterLogLocation.Create(infoPathControl.Control), ruleSet.RulesSetName);
					}
					ButtonFormCode buttonFormCode = _solution.Views[ruleSet.UnBoundViewName].Buttons[ruleSet.UnBoundTargetName] as ButtonFormCode;
					if (buttonFormCode == null)
					{
						_solution.ConverterLog.Add(ConverterLogId.ButtonDoesNotExistInView, ConverterLogLocation.Create(infoPathControl.Control));
					}
					buttonFormCode.ButtonRuleSets.Add(num);
				}
			}
			if (infoPathControl.Control.SnippetElement.Type != SnippetEntryType.Unbindable && infoPathControl.AbsoluteBinding != null)
			{
				ParsedXPath parsedXPath = ((infoPathControl.AbsoluteItemBinding == null) ? infoPathControl.AbsoluteBinding : infoPathControl.AbsoluteItemBinding);
				if (parsedXPath.IsExactMatch(ruleSet.Site))
				{
					ruleSet.ControlSnippetType = infoPathControl.Control.SnippetElement.Type;
				}
				if (ruleSet.ControlSnippetType == SnippetEntryType.Repeating)
				{
					ruleSet.RepeatingElement = true;
				}
			}
			num++;
		}
		base.VisitInfoPathControl(infoPathControl);
	}
}
