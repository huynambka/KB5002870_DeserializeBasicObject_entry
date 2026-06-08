using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class FindPathRootsVisitor : XPathParametrizedVisitor<List<AstNode>, AstNode>
{
	private List<AstNode> _pathRoots;

	private XmlNamespaceManager _namespaceManager;

	private Solution _solution;

	private bool _findExtraSources;

	private Dictionary<AstNode, List<AstNode>> _filterContexts;

	internal List<AstNode> PathRoots => _pathRoots;

	internal Dictionary<AstNode, List<AstNode>> FilterContexts => _filterContexts;

	internal FindPathRootsVisitor(XmlNamespaceManager namespaceManager, Solution solution, bool findExtraSources)
	{
		_pathRoots = new List<AstNode>();
		_filterContexts = new Dictionary<AstNode, List<AstNode>>();
		_namespaceManager = namespaceManager;
		_solution = solution;
		_findExtraSources = findExtraSources;
	}

	private static List<AstNode> AddNodeToList(List<AstNode> filterContext, AstNode astNode)
	{
		List<AstNode> list = ((filterContext != null) ? new List<AstNode>(filterContext) : new List<AstNode>(1));
		list.Add(astNode);
		return list;
	}

	private void AddPathRoots(AstNode filterContext, AstNode astNode)
	{
		if (filterContext != null)
		{
			if (!_filterContexts.TryGetValue(astNode, out var value))
			{
				value = new List<AstNode>(1);
				_filterContexts[astNode] = value;
				_pathRoots.Add(astNode);
			}
			value.Add(filterContext);
		}
		else
		{
			_pathRoots.Add(astNode);
		}
	}

	internal override List<AstNode> VisitAxis(Axis axis, bool allowAsFilterContext, AstNode followingContext, AstNode filterContext)
	{
		List<AstNode> list = null;
		base.VisitAxis(axis, allowAsFilterContext: false, followingContext, filterContext);
		if (IsRootOfPath(followingContext))
		{
			AddPathRoots(filterContext, axis);
			list = AddNodeToList(list, axis);
		}
		else if (allowAsFilterContext)
		{
			list = AddNodeToList(list, axis);
		}
		return list;
	}

	internal override List<AstNode> VisitFilter(Filter filter, bool allowAsFilterContext, AstNode followingContext, AstNode filterContext)
	{
		List<AstNode> list = VisitAstNode(filter.Input, allowAsFilterContext: true, _findExtraSources ? null : followingContext, filterContext);
		if (list != null)
		{
			foreach (AstNode item in list)
			{
				VisitAstNode(filter.Condition, allowAsFilterContext: false, null, item);
			}
		}
		else
		{
			VisitAstNode(filter.Condition, allowAsFilterContext: false, null, null);
		}
		return list;
	}

	private void ChainSubPaths(AstNode currentAstNode, Dictionary<AstNode, List<AstNode>> contextMap, AstNode defaultContext)
	{
		List<AstNode> value = null;
		if (contextMap.TryGetValue(currentAstNode, out value))
		{
			foreach (AstNode item in value)
			{
				AddPathRoots(item, currentAstNode);
				ChainSubPaths(item, contextMap, defaultContext);
			}
			return;
		}
		if (!_filterContexts.ContainsKey(currentAstNode))
		{
			AddPathRoots(defaultContext, currentAstNode);
		}
	}

	private void HandleEvalFunction(Function evalFunction, AstNode filterContext)
	{
		Tuple2<AstNode, Operand> tuple = ExtensionMathObject.ValidateEvalArguments(evalFunction.ArgumentList, _solution);
		AstNode first = tuple.First;
		Operand second = tuple.Second;
		List<AstNode> list = VisitAstNode(first, allowAsFilterContext: false, null, filterContext);
		string xPath = (string)second.OperandValue;
		ParsedXPath parsedXPath = _solution.XPathManager.CreateXPath(xPath, _namespaceManager, ConverterLogId.ConverterXPathParsingFailedCalculations, ConverterLogLocation.NoInformation());
		FindPathRootsVisitor findPathRootsVisitor = new FindPathRootsVisitor(parsedXPath.NamespaceManager, _solution, _findExtraSources);
		findPathRootsVisitor.VisitAstNode(parsedXPath.ParseTree);
		List<AstNode> pathRoots = findPathRootsVisitor.PathRoots;
		Dictionary<AstNode, List<AstNode>> filterContexts = findPathRootsVisitor.FilterContexts;
		foreach (AstNode item in pathRoots)
		{
			if (list != null)
			{
				foreach (AstNode item2 in list)
				{
					ChainSubPaths(item, filterContexts, item2);
				}
				continue;
			}
			FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
			findRootAstNodeAndBuildStepsVisitor.VisitAstNode(item);
			if (findRootAstNodeAndBuildStepsVisitor.RootAstNode.Type == AstNode.AstType.Function)
			{
				Function function = (Function)findRootAstNodeAndBuildStepsVisitor.RootAstNode;
				string text = _namespaceManager.LookupNamespace(function.Prefix);
				if (text == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument" && (function.Name == "GetDOM" || function.Name == "get-DOM"))
				{
					ChainSubPaths(item, filterContexts, null);
				}
			}
		}
	}

	internal static bool IsEvalFunction(Function function, XmlNamespaceManager namespaceManager)
	{
		if (function.TypeOfFunction == Function.FunctionType.FuncUserDefined)
		{
			string text = namespaceManager.LookupNamespace(function.Prefix);
			if (text.Equals("http://schemas.microsoft.com/office/infopath/2003/xslt/Math", StringComparison.Ordinal) && function.Name.Equals("Eval", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	internal override List<AstNode> VisitFunction(Function function, bool allowAsFilterContext, AstNode followingContext, AstNode filterContext)
	{
		List<AstNode> list = null;
		if (IsEvalFunction(function, _namespaceManager))
		{
			HandleEvalFunction(function, filterContext);
			return null;
		}
		foreach (AstNode argument in function.ArgumentList)
		{
			List<AstNode> list2 = VisitAstNode(argument, allowAsFilterContext: false, null, filterContext);
			if (list2 == null)
			{
				continue;
			}
			if (list == null)
			{
				list = new List<AstNode>();
			}
			foreach (AstNode item in list2)
			{
				list.Add(item);
			}
		}
		if (IsRootOfPath(followingContext) && function.ReturnType == XPathResultType.NodeSet)
		{
			AddPathRoots(filterContext, function);
			if (list == null)
			{
				list = new List<AstNode>(1);
			}
			list.Add(function);
		}
		return list;
	}

	internal override List<AstNode> VisitOperator(Operator oper, AstNode filterContext)
	{
		List<AstNode> list = VisitAstNode(oper.Operand1, allowAsFilterContext: false, null, filterContext);
		List<AstNode> list2 = null;
		if (oper.Operand2 != null)
		{
			list2 = VisitAstNode(oper.Operand2, allowAsFilterContext: false, null, filterContext);
		}
		if (list == null)
		{
			return list2;
		}
		if (list2 == null)
		{
			return list;
		}
		List<AstNode> list3 = new List<AstNode>(list);
		foreach (AstNode item in list2)
		{
			list3.Add(item);
		}
		return list3;
	}

	internal override List<AstNode> VisitRoot(Root root, bool allowAsFilterContext, AstNode followingContext, AstNode filterContext)
	{
		List<AstNode> list = base.VisitRoot(root, allowAsFilterContext: false, followingContext, filterContext);
		if (IsRootOfPath(followingContext))
		{
			AddPathRoots(filterContext, root);
			list = AddNodeToList(list, root);
		}
		return list;
	}

	private static bool IsRootOfPath(AstNode followingContext)
	{
		if (followingContext != null)
		{
			return followingContext.Type != AstNode.AstType.Axis;
		}
		return true;
	}
}
