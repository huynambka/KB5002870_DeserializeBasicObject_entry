using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class BindingVisitor : AspxDepthFirstWalkingVisitor
{
	private Solution _solution;

	private Stack<ParsedXPath> _contextStack;

	internal BindingVisitor(Solution solution)
	{
		_solution = solution;
		_contextStack = new Stack<ParsedXPath>();
	}

	internal override void VisitDocument(AspxDocument document)
	{
		ParsedXPath item = _solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Root);
		_contextStack.Push(item);
		base.VisitDocument(document);
		_contextStack.Pop();
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		ParsedXPath context = (control.Context = _contextStack.Peek());
		if (control.ComputeBinding(context))
		{
			_contextStack.Push(control.AbsoluteBinding);
			base.VisitInfoPathControl(control);
			_contextStack.Pop();
		}
		else
		{
			base.VisitInfoPathControl(control);
		}
	}
}
