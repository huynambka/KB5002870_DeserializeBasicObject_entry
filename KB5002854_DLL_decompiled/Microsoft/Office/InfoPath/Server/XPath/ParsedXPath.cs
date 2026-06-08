using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal sealed class ParsedXPath : IBinarySerializable
{
	internal class SerializationHelper
	{
		private XPathManager _xPathManager;

		internal SerializationHelper(XPathManager xPathManager)
		{
			_xPathManager = xPathManager;
		}

		internal static void Serialize(EnhancedBinaryWriter writer, ParsedXPath parsedXPath)
		{
			writer.WriteCompressedInt(parsedXPath?.Token ?? 0);
		}

		internal static ParsedXPath Deserialize(EnhancedBinaryReader reader, XPathManager xPathManager)
		{
			int num = reader.ReadCompressedInt();
			if (num == 0)
			{
				return null;
			}
			ParsedXPath parsedXPath = xPathManager.DeserializeParsedXPathFromToken(num);
			if (parsedXPath != null)
			{
				parsedXPath._wasDeserialized = true;
			}
			return parsedXPath;
		}

		internal void Deserialize(EnhancedBinaryReader innerReader, out ParsedXPath parsedXPath)
		{
			parsedXPath = Deserialize(innerReader, _xPathManager);
		}

		internal ParsedXPath Deserialize(EnhancedBinaryReader innerReader)
		{
			return Deserialize(innerReader, _xPathManager);
		}
	}

	private enum MatchAction
	{
		Match,
		MisMatch,
		Branch
	}

	private enum XPathComparissonResult
	{
		MisMatch,
		ExactMatch,
		LeftRemainingMatch,
		RightRemainingMatch
	}

	private int _token;

	private XPathExpression _expression;

	private XmlNamespaceManager _namespaceManager;

	private AstNode _parseTree;

	private bool? _isXmlEventListenable;

	private bool? _isAbsolutePathExpr;

	private bool? _hasFilters;

	private bool? _isValidSignatureXPath;

	private bool _domNameCalculated;

	private string _domName;

	private bool? _isImmutable;

	private bool _wasDeserialized;

	private static XmlDocument _xmlDocumentForExpressionCompilation = CreateXmlDocumentForExpressionCompilation();

	internal XPathExpression ExpressionClone
	{
		get
		{
			XPathExpression xPathExpression = _expression.Clone();
			xPathExpression.SetContext(_namespaceManager);
			return xPathExpression;
		}
	}

	internal string ExpressionString => _expression.Expression;

	internal XmlNamespaceManager NamespaceManager
	{
		get
		{
			return _namespaceManager;
		}
		set
		{
			_namespaceManager = value;
		}
	}

	internal AstNode ParseTree
	{
		get
		{
			return _parseTree;
		}
		set
		{
			_parseTree = value;
		}
	}

	internal int Token
	{
		get
		{
			return _token;
		}
		set
		{
			_token = value;
		}
	}

	internal bool IsXmlEventListenable
	{
		get
		{
			if (Nullable.Equals(_isXmlEventListenable, null))
			{
				XmlEventListenableXPathVisitor xmlEventListenableXPathVisitor = new XmlEventListenableXPathVisitor(_namespaceManager, allowUnionOperator: false);
				xmlEventListenableXPathVisitor.VisitAstNode(ParseTree);
				_isXmlEventListenable = xmlEventListenableXPathVisitor.IsXmlEventListenable;
			}
			return _isXmlEventListenable.Value;
		}
	}

	internal bool IsValidSignatureXPath
	{
		get
		{
			if (Nullable.Equals(_isValidSignatureXPath, null))
			{
				XmlEventListenableXPathVisitor xmlEventListenableXPathVisitor = new XmlEventListenableXPathVisitor(_namespaceManager, allowUnionOperator: true);
				xmlEventListenableXPathVisitor.VisitAstNode(ParseTree);
				_isValidSignatureXPath = xmlEventListenableXPathVisitor.IsXmlEventListenable;
			}
			return _isValidSignatureXPath.Value;
		}
	}

	internal bool IsAbsolutePathExpr
	{
		get
		{
			if (Nullable.Equals(_isAbsolutePathExpr, null))
			{
				AstNode rootNode = GetRootNode();
				_isAbsolutePathExpr = rootNode.Type == AstNode.AstType.Root || rootNode.Type == AstNode.AstType.Function;
			}
			return _isAbsolutePathExpr.Value;
		}
	}

	internal bool IsAbsolutePathExprRespectsCurrent
	{
		get
		{
			AstNode rootNode = GetRootNode();
			if (rootNode.Type == AstNode.AstType.Function)
			{
				Function function = (Function)rootNode;
				string value = _namespaceManager.LookupNamespace(function.Prefix);
				if (string.IsNullOrEmpty(value))
				{
					return !(function.Name == "current");
				}
				return true;
			}
			return rootNode.Type == AstNode.AstType.Root;
		}
	}

	internal bool HasFilters
	{
		get
		{
			if (Nullable.Equals(_hasFilters, null))
			{
				FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
				findRootAstNodeAndBuildStepsVisitor.VisitAstNode(_parseTree);
				_hasFilters = findRootAstNodeAndBuildStepsVisitor.HasFilters;
			}
			return _hasFilters.Value;
		}
	}

	internal string DomName
	{
		get
		{
			if (!_domNameCalculated)
			{
				FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
				findRootAstNodeAndBuildStepsVisitor.VisitAstNode(_parseTree);
				AstNode rootAstNode = findRootAstNodeAndBuildStepsVisitor.RootAstNode;
				_domName = null;
				if (rootAstNode.Type == AstNode.AstType.Root)
				{
					_domName = string.Empty;
				}
				else if (rootAstNode.Type == AstNode.AstType.Function)
				{
					_domName = GetDomName((Function)rootAstNode);
				}
				_domNameCalculated = true;
			}
			return _domName;
		}
	}

	internal bool IsImmutable
	{
		get
		{
			if (Nullable.Equals(_isImmutable, null))
			{
				ImmutableDetectionVisitor immutableDetectionVisitor = new ImmutableDetectionVisitor(_namespaceManager);
				immutableDetectionVisitor.VisitAstNode(_parseTree);
				_isImmutable = immutableDetectionVisitor.IsImmutable;
			}
			return _isImmutable.Value;
		}
	}

	internal bool WasDeserialized => _wasDeserialized;

	private static XmlDocument CreateXmlDocumentForExpressionCompilation()
	{
		return new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
	}

	internal ParsedXPath()
	{
	}

	internal ParsedXPath(XPathExpression expression, XmlNamespaceManager namespaceManager, AstNode parseTree)
	{
		_parseTree = parseTree;
		_namespaceManager = namespaceManager;
		_expression = expression;
	}

	internal XPathExpression GetExpression(XPathNavigator current, ProcessorObject.ExecutionMode mode)
	{
		XPathExpression xPathExpression = _expression.Clone();
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item != null)
		{
			item.MainDocument.ProcessorObject.Current = current;
			item.MainDocument.ProcessorObject.Mode = mode;
			xPathExpression.SetContext(item.MainDocument.ProcessorObject);
		}
		else
		{
			ProcessorObject processorObject = ((ProcessorObject)_namespaceManager).Clone();
			processorObject.Current = current;
			processorObject.Mode = mode;
			xPathExpression.SetContext(processorObject);
		}
		return xPathExpression;
	}

	internal static ParsedXPath ReconstructParsedXPath(AstNode expression, XmlNamespaceManager namespaceManager)
	{
		string xpath = XPathPrintVisitor.Print(expression);
		XPathExpression xPathExpression = _xmlDocumentForExpressionCompilation.CreateNavigator().Compile(xpath);
		xPathExpression.SetContext(namespaceManager);
		return new ParsedXPath(xPathExpression, namespaceManager, expression);
	}

	private static ParsedXPath CreatePathRoot(AstNode pathRoot, XPathNavigator expressionGenerator, XmlNamespaceManager xmlNamespaceManager)
	{
		XPathExpression xPathExpression = expressionGenerator.Compile(XPathPrintVisitor.Print(pathRoot));
		xPathExpression.SetContext(xmlNamespaceManager);
		ParsedXPath parsedXPath = new ParsedXPath();
		parsedXPath._expression = xPathExpression;
		parsedXPath._namespaceManager = xmlNamespaceManager;
		parsedXPath._parseTree = pathRoot;
		return parsedXPath;
	}

	internal static ParsedXPath CreateNewFromString(string xPath, ParsedXPath sharedContext)
	{
		AstNode astNode = null;
		astNode = XPathParser.ParseXPathExpresion(xPath);
		XPathExpression xPathExpression = _xmlDocumentForExpressionCompilation.CreateNavigator().Compile(xPath);
		xPathExpression.SetContext(sharedContext.NamespaceManager);
		return new ParsedXPath(xPathExpression, sharedContext.NamespaceManager, astNode);
	}

	internal static ParsedXPath Combine(ParsedXPath context, ParsedXPath xPath)
	{
		if (xPath.IsAbsolutePathExpr)
		{
			return xPath;
		}
		AstNode expression = Combine(context.ParseTree, xPath.ParseTree);
		return ReconstructParsedXPath(expression, context.NamespaceManager);
	}

	private static AstNode Combine(AstNode context, AstNode xPath)
	{
		AstNode input = context.Clone();
		AstNode astNode = xPath.Clone();
		FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
		findRootAstNodeAndBuildStepsVisitor.VisitAstNode(astNode);
		if (findRootAstNodeAndBuildStepsVisitor.RootAstNode.Type == AstNode.AstType.Root || findRootAstNodeAndBuildStepsVisitor.RootAstNode.Type == AstNode.AstType.Function)
		{
			return astNode;
		}
		Axis axis = (Axis)findRootAstNodeAndBuildStepsVisitor.RootAstNode;
		axis.Input = input;
		return astNode;
	}

	internal static ParsedXPath Compact(ParsedXPath xPath)
	{
		AstNode expression = Compact(xPath.ParseTree);
		return ReconstructParsedXPath(expression, xPath.NamespaceManager);
	}

	internal static AstNode Compact(AstNode xPath)
	{
		AstNode astNode = xPath.Clone();
		List<AstNode> xPathSteps = GetXPathSteps(astNode, includeFilters: true);
		int num = xPathSteps.Count - 1;
		while (num >= 0 && xPathSteps.Count > 0)
		{
			num = CompactStep(xPathSteps, num);
		}
		if (xPathSteps.Count == 0)
		{
			return new Axis(Axis.AxisType.Self, null, "", "", XPathNodeType.All);
		}
		for (int num2 = xPathSteps.Count - 1; num2 >= 0; num2--)
		{
			AstNode astNode2 = xPathSteps[num2];
			AstNode input = ((num2 >= xPathSteps.Count - 1) ? null : xPathSteps[num2 + 1]);
			switch (astNode2.Type)
			{
			case AstNode.AstType.Axis:
				((Axis)astNode2).Input = input;
				break;
			case AstNode.AstType.Filter:
				((Filter)astNode2).Input = input;
				break;
			}
		}
		return xPathSteps[0];
	}

	private static int CompactStep(List<AstNode> steps, int currentIndex)
	{
		AstNode astNode = steps[currentIndex];
		switch (astNode.Type)
		{
		case AstNode.AstType.Axis:
		{
			Axis axis = (Axis)astNode;
			if (axis.TypeOfAxis == Axis.AxisType.Self)
			{
				if (axis.NodeType == XPathNodeType.All)
				{
					return DeleteSelfAxis(steps, currentIndex);
				}
				throw new InfoPathException("Unsupported non-designer generated XPath.");
			}
			if (axis.TypeOfAxis == Axis.AxisType.Parent)
			{
				if (axis.NodeType == XPathNodeType.All)
				{
					return DeleteParentAxis(steps, currentIndex);
				}
				throw new InfoPathException("Unsupported non-designer generated XPath.");
			}
			return currentIndex - 1;
		}
		case AstNode.AstType.Filter:
			return currentIndex - 1;
		case AstNode.AstType.Function:
		case AstNode.AstType.Root:
			return currentIndex - 1;
		default:
			throw new InfoPathException("Unsupported non-designer generated XPath.");
		}
	}

	private static int DeleteParentAxis(List<AstNode> steps, int currentIndex)
	{
		bool flag = true;
		for (int i = currentIndex; i < steps.Count; i++)
		{
			flag &= steps[i].Type == AstNode.AstType.Axis && ((Axis)steps[i]).TypeOfAxis == Axis.AxisType.Parent;
		}
		if (flag)
		{
			return currentIndex - 1;
		}
		steps.RemoveAt(currentIndex);
		AstNode astNode;
		do
		{
			astNode = steps[currentIndex];
			switch (astNode.Type)
			{
			case AstNode.AstType.Axis:
				switch (((Axis)astNode).TypeOfAxis)
				{
				case Axis.AxisType.Attribute:
				case Axis.AxisType.Child:
				case Axis.AxisType.FollowingSibling:
				case Axis.AxisType.PrecedingSibling:
					steps.RemoveAt(currentIndex);
					break;
				}
				break;
			case AstNode.AstType.Filter:
				steps.RemoveAt(currentIndex);
				break;
			}
		}
		while (currentIndex < steps.Count && astNode.Type == AstNode.AstType.Filter);
		return currentIndex - 1;
	}

	private static int DeleteSelfAxis(List<AstNode> steps, int currentIndex)
	{
		steps.RemoveAt(currentIndex);
		return currentIndex;
	}

	internal bool CouldFireXmlEventForBindableXPath(ParsedXPath listenerXPath)
	{
		return CompareParsedXPath(listenerXPath) != XPathComparissonResult.MisMatch;
	}

	internal bool IsExactMatch(ParsedXPath bindXPath)
	{
		return CompareParsedXPath(bindXPath) == XPathComparissonResult.ExactMatch;
	}

	internal bool IsOutOfScope(ParsedXPath bindXPath)
	{
		XPathComparissonResult xPathComparissonResult = CompareParsedXPath(bindXPath);
		if (xPathComparissonResult != XPathComparissonResult.LeftRemainingMatch)
		{
			return xPathComparissonResult == XPathComparissonResult.MisMatch;
		}
		return true;
	}

	internal bool IsUnderOrMatch(ParsedXPath targetXPath)
	{
		XPathComparissonResult xPathComparissonResult = CompareParsedXPath(targetXPath);
		if (xPathComparissonResult != XPathComparissonResult.LeftRemainingMatch)
		{
			return xPathComparissonResult == XPathComparissonResult.ExactMatch;
		}
		return true;
	}

	private XPathComparissonResult CompareParsedXPath(ParsedXPath listenerXPath)
	{
		if (listenerXPath == null)
		{
			return XPathComparissonResult.MisMatch;
		}
		List<AstNode> xPathSteps = GetXPathSteps();
		if (!listenerXPath.IsAbsolutePathExpr)
		{
			ParsedXPath context = CreateNewFromString("/descendant-or-self::node()", listenerXPath);
			listenerXPath = Combine(context, listenerXPath);
		}
		FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
		findRootAstNodeAndBuildStepsVisitor.VisitAstNode(listenerXPath.ParseTree);
		List<AstNode> expandedSteps = findRootAstNodeAndBuildStepsVisitor.ExpandedSteps;
		return CompareSteps(xPathSteps, expandedSteps);
	}

	private XPathComparissonResult CompareSteps(List<AstNode> bindSteps, List<AstNode> listenerSteps)
	{
		int num = bindSteps.Count + listenerSteps.Count;
		while (bindSteps.Count != 0 && listenerSteps.Count != 0)
		{
			int index = bindSteps.Count - 1;
			int index2 = listenerSteps.Count - 1;
			switch (CompareStep(bindSteps[index], listenerSteps[index2]))
			{
			case MatchAction.Match:
				bindSteps.RemoveAt(index);
				listenerSteps.RemoveAt(index2);
				break;
			case MatchAction.MisMatch:
				return XPathComparissonResult.MisMatch;
			case MatchAction.Branch:
			{
				List<AstNode> list = CloneAstList(listenerSteps);
				List<AstNode> bindSteps2 = CloneAstList(bindSteps);
				((Axis)list[index2]).TypeOfAxis = Axis.AxisType.Child;
				XPathComparissonResult xPathComparissonResult = CompareSteps(bindSteps2, list);
				if (xPathComparissonResult == XPathComparissonResult.MisMatch)
				{
					bindSteps.RemoveAt(index);
					break;
				}
				return xPathComparissonResult;
			}
			}
			int num2 = bindSteps.Count + listenerSteps.Count;
			if (num2 >= num)
			{
				ULS.ShipAssertTag(1831956077u, ULSCat.msoulscat_formservices_deployment, false, "Loop detected in Xpath analysis code gone crazy or nuts.");
				return XPathComparissonResult.MisMatch;
			}
		}
		if (bindSteps.Count == 0 && listenerSteps.Count == 0)
		{
			return XPathComparissonResult.ExactMatch;
		}
		if (bindSteps.Count == 0)
		{
			return XPathComparissonResult.RightRemainingMatch;
		}
		return XPathComparissonResult.LeftRemainingMatch;
	}

	private MatchAction CompareStep(AstNode step, AstNode listenerStep)
	{
		switch (listenerStep.Type)
		{
		case AstNode.AstType.Root:
			if (step.Type == AstNode.AstType.Root)
			{
				return MatchAction.Match;
			}
			if (step.Type == AstNode.AstType.Function)
			{
				string domName4 = GetDomName((Function)step);
				if (domName4 == null || domName4.Length > 0)
				{
					return MatchAction.MisMatch;
				}
				return MatchAction.Match;
			}
			return MatchAction.MisMatch;
		case AstNode.AstType.Axis:
			if (step.Type == AstNode.AstType.Axis)
			{
				return CompareStep((Axis)step, (Axis)listenerStep);
			}
			return MatchAction.MisMatch;
		case AstNode.AstType.Function:
			if (step.Type == AstNode.AstType.Root)
			{
				string domName = GetDomName((Function)listenerStep);
				if (domName == null || domName.Length > 0)
				{
					return MatchAction.MisMatch;
				}
				return MatchAction.Match;
			}
			if (step.Type == AstNode.AstType.Function)
			{
				string domName2 = GetDomName((Function)step);
				string domName3 = GetDomName((Function)listenerStep);
				if (domName2 != null && domName2 == domName3)
				{
					return MatchAction.Match;
				}
				return MatchAction.MisMatch;
			}
			return MatchAction.MisMatch;
		default:
			return MatchAction.MisMatch;
		}
	}

	private static MatchAction CompareStep(Axis stepAxis, Axis listenerAxis)
	{
		switch (listenerAxis.TypeOfAxis)
		{
		case Axis.AxisType.Attribute:
		case Axis.AxisType.Child:
			if (stepAxis.TypeOfAxis == listenerAxis.TypeOfAxis)
			{
				switch (listenerAxis.NodeType)
				{
				case XPathNodeType.Element:
				case XPathNodeType.Attribute:
					if (stepAxis.NodeType == XPathNodeType.All)
					{
						return MatchAction.Match;
					}
					if (stepAxis.NodeType == listenerAxis.NodeType)
					{
						if (listenerAxis.Name.Length == 0)
						{
							if (listenerAxis.Prefix.Length != 0 && !(stepAxis.Prefix == listenerAxis.Prefix))
							{
								return MatchAction.MisMatch;
							}
							return MatchAction.Match;
						}
						if (stepAxis.Name.Length == 0)
						{
							if (stepAxis.Prefix.Length != 0 && !(listenerAxis.Prefix == stepAxis.Prefix))
							{
								return MatchAction.MisMatch;
							}
							return MatchAction.Match;
						}
						if (!(stepAxis.Prefix == listenerAxis.Prefix) || !(stepAxis.Name == listenerAxis.Name))
						{
							return MatchAction.MisMatch;
						}
						return MatchAction.Match;
					}
					return MatchAction.MisMatch;
				case XPathNodeType.Comment:
					if (stepAxis.NodeType != XPathNodeType.Comment)
					{
						return MatchAction.MisMatch;
					}
					return MatchAction.Match;
				case XPathNodeType.Text:
					if (stepAxis.NodeType != XPathNodeType.Text)
					{
						return MatchAction.MisMatch;
					}
					return MatchAction.Match;
				case XPathNodeType.ProcessingInstruction:
					if (listenerAxis.Name.Length == 0)
					{
						if (stepAxis.NodeType != XPathNodeType.ProcessingInstruction)
						{
							return MatchAction.MisMatch;
						}
						return MatchAction.Match;
					}
					if ((stepAxis.NodeType != XPathNodeType.ProcessingInstruction || !(stepAxis.Name == listenerAxis.Name)) && stepAxis.Name.Length != 0)
					{
						return MatchAction.MisMatch;
					}
					return MatchAction.Match;
				case XPathNodeType.All:
					return MatchAction.Match;
				default:
					return MatchAction.MisMatch;
				}
			}
			return MatchAction.MisMatch;
		case Axis.AxisType.Descendant:
		case Axis.AxisType.DescendantOrSelf:
			return MatchAction.Branch;
		default:
			return MatchAction.MisMatch;
		}
	}

	private static List<AstNode> CloneAstList(List<AstNode> nodeList)
	{
		List<AstNode> list = new List<AstNode>();
		foreach (AstNode node in nodeList)
		{
			list.Add(node.Clone());
		}
		return list;
	}

	internal List<AstNode> GetXPathSteps()
	{
		return GetXPathSteps(ParseTree, includeFilters: false);
	}

	internal static List<AstNode> GetXPathSteps(AstNode astNode, bool includeFilters)
	{
		FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor(includeFilters);
		findRootAstNodeAndBuildStepsVisitor.VisitAstNode(astNode);
		return findRootAstNodeAndBuildStepsVisitor.ExpandedSteps;
	}

	internal static ParsedXPath ReplaceRootWithGetDomFunctionCall(ParsedXPath parsedXPath, string domName)
	{
		AstNode astNode = ReplaceRootWithGetDomFunctionCall(parsedXPath.ParseTree, parsedXPath.NamespaceManager, domName);
		if (astNode != parsedXPath.ParseTree)
		{
			return ReconstructParsedXPath(astNode, parsedXPath.NamespaceManager);
		}
		return parsedXPath;
	}

	private static AstNode ReplaceRootWithGetDomFunctionCall(AstNode astNode, XmlNamespaceManager namespaceManager, string domName)
	{
		bool flag = !string.IsNullOrEmpty(domName);
		string name = (flag ? "GetDOM" : "get-DOM");
		ArrayList arrayList = new ArrayList();
		if (flag)
		{
			arrayList.Add(new Operand(domName));
		}
		AstNode astNode2 = astNode.Clone();
		FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
		findRootAstNodeAndBuildStepsVisitor.VisitAstNode(astNode2);
		if (findRootAstNodeAndBuildStepsVisitor.RootAstNode.Type == AstNode.AstType.Root)
		{
			if (findRootAstNodeAndBuildStepsVisitor.RootsFollowingContextAstNode == null)
			{
				astNode2 = new Function(GetDocumentPrefix(namespaceManager), name, arrayList);
			}
			else if (findRootAstNodeAndBuildStepsVisitor.RootsFollowingContextAstNode.Type == AstNode.AstType.Axis)
			{
				Axis axis = (Axis)findRootAstNodeAndBuildStepsVisitor.RootsFollowingContextAstNode;
				axis.Input = new Function(GetDocumentPrefix(namespaceManager), name, arrayList);
			}
			return astNode2;
		}
		return astNode;
	}

	private static string GetDocumentPrefix(XmlNamespaceManager namespaceManager)
	{
		string text = namespaceManager.LookupPrefix("http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument");
		if (string.IsNullOrEmpty(text))
		{
			int num = 1000;
			StringBuilder stringBuilder = new StringBuilder("xdDocument");
			while (namespaceManager.LookupNamespace(stringBuilder.ToString()) != null)
			{
				num--;
				if (num == 0)
				{
					throw new InfoPathException("Could not find prefix for XDocument Namespace.");
				}
				stringBuilder.Append("0");
			}
			text = stringBuilder.ToString();
			namespaceManager.AddNamespace(text, "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument");
		}
		return text;
	}

	internal static string GetDom(ParsedXPath parsedXPath, bool shouldNotBeRelative)
	{
		string domName = parsedXPath.DomName;
		if (domName == null)
		{
			return string.Empty;
		}
		return domName;
	}

	private string GetDomName(Function function)
	{
		if (function.TypeOfFunction != Function.FunctionType.FuncUserDefined)
		{
			return null;
		}
		string text = _namespaceManager.LookupNamespace(function.Prefix);
		if (text == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument")
		{
			if (function.Name == "GetDOM" && function.ArgumentList.Count == 1)
			{
				string stringLiteral = GetStringLiteral(function.ArgumentList[0] as AstNode);
				if (stringLiteral == null)
				{
					throw new InfoPathException("Unsupported non-designer generated XPath.");
				}
				return stringLiteral;
			}
			if (function.Name == "get-DOM")
			{
				return "";
			}
		}
		return null;
	}

	internal static string GetStringLiteral(AstNode node)
	{
		if (node == null)
		{
			return null;
		}
		if (node is Operand { ReturnType: XPathResultType.String } operand)
		{
			return (string)operand.OperandValue;
		}
		if (node is Function { TypeOfFunction: Function.FunctionType.FuncConcat } function)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (AstNode argument in function.ArgumentList)
			{
				if (argument is Operand { ReturnType: XPathResultType.String } operand2)
				{
					stringBuilder.Append((string)operand2.OperandValue);
					continue;
				}
				return null;
			}
			return stringBuilder.ToString();
		}
		return null;
	}

	internal static List<ParsedXPath> GetExpressionDependencies(ParsedXPath context, ParsedXPath expression, Solution solution)
	{
		Tuple2<List<ParsedXPath>, Dictionary<AstNode, List<ParsedXPath>>> pathRoots = GetPathRoots(expression, solution, findExtraSources: false);
		List<Stack<ParsedXPath>> relativePathStack = ViewPathUtils.GetRelativePathStack(pathRoots.First, pathRoots.Second);
		List<ParsedXPath> list = new List<ParsedXPath>();
		foreach (Stack<ParsedXPath> item in relativePathStack)
		{
			ParsedXPath parsedXPath = context;
			foreach (ParsedXPath item2 in item)
			{
				if (item2.StartsWithCurrent())
				{
					FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
					AstNode astNode = item2.ParseTree.Clone();
					findRootAstNodeAndBuildStepsVisitor.VisitAstNode(astNode);
					if (findRootAstNodeAndBuildStepsVisitor.RootsFollowingContextAstNode == null)
					{
						parsedXPath = context;
						continue;
					}
					((Axis)findRootAstNodeAndBuildStepsVisitor.RootsFollowingContextAstNode).Input = null;
					AstNode expression2 = Combine(context.ParseTree, astNode);
					parsedXPath = ReconstructParsedXPath(expression2, expression.NamespaceManager);
				}
				else
				{
					parsedXPath = Combine(parsedXPath, item2);
				}
			}
			parsedXPath = Compact(parsedXPath);
			ViewPathUtils.SimplifyXPath(parsedXPath, out parsedXPath, solution);
			bool flag = false;
			foreach (ParsedXPath item3 in list)
			{
				if (item3.ExpressionString == parsedXPath.ExpressionString)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(parsedXPath);
			}
		}
		return list;
	}

	internal static Tuple2<List<ParsedXPath>, Dictionary<AstNode, List<ParsedXPath>>> GetPathRoots(ParsedXPath expression, Solution solution, bool findExtraSources)
	{
		XPathNavigator expressionGenerator = _xmlDocumentForExpressionCompilation.CreateNavigator();
		FindPathRootsVisitor findPathRootsVisitor = new FindPathRootsVisitor(expression.NamespaceManager, solution, findExtraSources);
		findPathRootsVisitor.VisitAstNode(expression.ParseTree);
		List<AstNode> pathRoots = findPathRootsVisitor.PathRoots;
		Dictionary<AstNode, List<AstNode>> filterContexts = findPathRootsVisitor.FilterContexts;
		List<ParsedXPath> list = new List<ParsedXPath>(pathRoots.Count);
		Dictionary<AstNode, List<ParsedXPath>> dictionary = new Dictionary<AstNode, List<ParsedXPath>>(filterContexts.Count);
		foreach (AstNode item in pathRoots)
		{
			ParsedXPath parsedXPath = CreatePathRoot(item, expressionGenerator, expression.NamespaceManager);
			if (filterContexts.TryGetValue(item, out var value))
			{
				List<ParsedXPath> list2 = new List<ParsedXPath>(value.Count);
				foreach (AstNode item2 in value)
				{
					list2.Add(CreatePathRoot(item2, expressionGenerator, expression.NamespaceManager));
				}
				dictionary[parsedXPath.ParseTree] = list2;
			}
			list.Add(parsedXPath);
		}
		return new Tuple2<List<ParsedXPath>, Dictionary<AstNode, List<ParsedXPath>>>(list, dictionary);
	}

	internal static bool ValidateBindingXPath(ParsedXPath bindingXPath)
	{
		if (bindingXPath == null)
		{
			return false;
		}
		BindingXPathVerificationVisitor bindingXPathVerificationVisitor = new BindingXPathVerificationVisitor(bindingXPath.NamespaceManager);
		bindingXPathVerificationVisitor.VisitAstNode(bindingXPath.ParseTree);
		return bindingXPathVerificationVisitor.BindingXPathType == BindingXPathVerificationVisitor.XPathType.Supported;
	}

	private AstNode GetRootNode()
	{
		FindRootAstNodeAndBuildStepsVisitor findRootAstNodeAndBuildStepsVisitor = new FindRootAstNodeAndBuildStepsVisitor();
		findRootAstNodeAndBuildStepsVisitor.VisitAstNode(_parseTree);
		return findRootAstNodeAndBuildStepsVisitor.RootAstNode;
	}

	internal bool StartsWithCurrent()
	{
		AstNode rootNode = GetRootNode();
		if (rootNode.Type == AstNode.AstType.Function)
		{
			Function function = (Function)rootNode;
			string value = _namespaceManager.LookupNamespace(function.Prefix);
			if (string.IsNullOrEmpty(value) && function.Name == "current")
			{
				return true;
			}
		}
		return false;
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_token);
		writer.Write(_expression.Expression);
		writer.WriteStringOrNull(DomName);
	}

	public void Deserialize(EnhancedBinaryReader reader, XPathNavigator xPathNavigator)
	{
		_token = reader.ReadInt32();
		string xpath = reader.ReadString();
		_expression = xPathNavigator.Compile(xpath);
		_domName = reader.ReadStringOrNull();
		_domNameCalculated = true;
	}
}
