using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class FindRootAstNodeAndBuildStepsVisitor : XPathVisitor
{
	private AstNode _rootAstNode;

	private AstNode _rootsFollowingContextAstNode;

	private List<AstNode> _expandedSteps;

	private bool _includeFiltersInSteps;

	private bool _hasFilters;

	internal AstNode RootAstNode => _rootAstNode;

	internal AstNode RootsFollowingContextAstNode => _rootsFollowingContextAstNode;

	internal List<AstNode> ExpandedSteps => _expandedSteps;

	internal bool HasFilters => _hasFilters;

	internal FindRootAstNodeAndBuildStepsVisitor()
		: this(includeFiltersInSteps: false)
	{
	}

	internal FindRootAstNodeAndBuildStepsVisitor(bool includeFiltersInSteps)
	{
		_expandedSteps = new List<AstNode>();
		_includeFiltersInSteps = includeFiltersInSteps;
	}

	internal override void VisitAxis(Axis axis, AstNode followingContext)
	{
		_expandedSteps.Add(axis);
		if (axis.Input == null)
		{
			_rootAstNode = axis;
		}
		else
		{
			base.VisitAxis(axis, followingContext);
		}
	}

	internal override void VisitFilter(Filter filter, AstNode followingContext)
	{
		_hasFilters = true;
		if (_includeFiltersInSteps)
		{
			_expandedSteps.Add(filter);
		}
		VisitAstNode(filter.Input, followingContext);
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		_expandedSteps.Add(function);
		_rootAstNode = function;
		_rootsFollowingContextAstNode = followingContext;
	}

	internal override void VisitOperator(Operator oper)
	{
		_expandedSteps.Add(oper);
		_rootAstNode = oper;
	}

	internal override void VisitOperand(Operand operand)
	{
		_expandedSteps.Add(operand);
		_rootAstNode = operand;
	}

	internal override void VisitRoot(Root root, AstNode followingContext)
	{
		_expandedSteps.Add(root);
		_rootAstNode = root;
		_rootsFollowingContextAstNode = followingContext;
	}
}
