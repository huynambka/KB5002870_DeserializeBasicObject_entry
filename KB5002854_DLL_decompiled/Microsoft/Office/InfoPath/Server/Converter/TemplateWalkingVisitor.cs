using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal abstract class TemplateWalkingVisitor : XslDepthFirstWalkingVisitor
{
	private List<XslTemplate> _visitedTemplates;

	internal TemplateWalkingVisitor()
	{
		_visitedTemplates = new List<XslTemplate>();
	}

	internal override void VisitStyleSheet(XslStyleSheet styleSheet)
	{
		_visitedTemplates.Add(styleSheet.RootTemplate);
		VisitTemplate(styleSheet.RootTemplate);
	}

	internal override void VisitApplyTemplates(XslApplyTemplates applyTemplates)
	{
		XslTemplate matchingTemplate = applyTemplates.MatchingTemplate;
		if (matchingTemplate == null)
		{
			return;
		}
		switch (applyTemplates.ResursionState)
		{
		case RecursionState.Unknown:
			if (_visitedTemplates.Contains(matchingTemplate))
			{
				applyTemplates.ResursionState = RecursionState.Recursive;
				break;
			}
			_visitedTemplates.Add(matchingTemplate);
			applyTemplates.ResursionState = RecursionState.NonRecursive;
			VisitTemplate(matchingTemplate);
			break;
		case RecursionState.NonRecursive:
			VisitTemplate(matchingTemplate);
			break;
		case RecursionState.Recursive:
			break;
		}
	}

	internal override void VisitCallTemplate(XslCallTemplate callTemplate)
	{
		XslTemplate matchingTemplate = callTemplate.MatchingTemplate;
		if (matchingTemplate == null)
		{
			return;
		}
		switch (callTemplate.ResursionState)
		{
		case RecursionState.Unknown:
			if (_visitedTemplates.Contains(matchingTemplate))
			{
				callTemplate.ResursionState = RecursionState.Recursive;
				break;
			}
			_visitedTemplates.Add(matchingTemplate);
			callTemplate.ResursionState = RecursionState.NonRecursive;
			VisitTemplate(matchingTemplate);
			break;
		case RecursionState.NonRecursive:
			VisitTemplate(matchingTemplate);
			break;
		case RecursionState.Recursive:
			break;
		}
	}
}
