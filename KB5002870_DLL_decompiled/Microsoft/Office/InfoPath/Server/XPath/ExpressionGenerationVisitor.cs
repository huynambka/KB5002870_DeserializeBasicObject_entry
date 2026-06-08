using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class ExpressionGenerationVisitor : XPathResultVisitor<XPathResultType>
{
	internal const string SelectContextVariableName = "objContext";

	internal const string ModeVariableName = "enumMode";

	internal const string FilterVariableName = "filterPredicate";

	private ScriptWriter _scriptWriter;

	private Dictionary<AstNode, List<ViewPath>> _sourceToViewPathMap;

	private XmlNamespaceManager _namespaceManager;

	private bool _supportedOnClient;

	private bool _supportedOnServer;

	private PostbackReason _postbackReason;

	private Stack<bool> _allowInnerNodes;

	private List<string> _innerExpressions;

	private List<SnippetNavigator> _innerSources;

	private View _view;

	private Solution _solution;

	private XPathResultType _expressionType;

	private bool _isFilterExpression;

	private static Dictionary<Operator.Op, Tuple2<string, bool>> BinaryOperatorMapping = CreateBinaryOperatorMapping();

	private static Dictionary<Function.FunctionType, Tuple3<string, bool, XPathResultType>> BuiltInFunctionMapping = CreateBuiltInFunctionMapping();

	internal bool SupportedOnServer => _supportedOnServer;

	internal bool SupportedOnClient => _supportedOnClient;

	internal PostbackReason PostbackReason => _postbackReason;

	internal List<string> InnerExpressions => _innerExpressions;

	internal List<SnippetNavigator> InnerSources => _innerSources;

	internal XPathResultType ExpressionType => _expressionType;

	private static Dictionary<Operator.Op, Tuple2<string, bool>> CreateBinaryOperatorMapping()
	{
		Dictionary<Operator.Op, Tuple2<string, bool>> dictionary = new Dictionary<Operator.Op, Tuple2<string, bool>>(EnumComparer.IntValue(Operator.Op.PLUS));
		dictionary.Add(Operator.Op.PLUS, new Tuple2<string, bool>("Expr.xpath_Plus", second: false));
		dictionary.Add(Operator.Op.MINUS, new Tuple2<string, bool>("Expr.xpath_Minus", second: false));
		dictionary.Add(Operator.Op.MUL, new Tuple2<string, bool>("Expr.xpath_Mul", second: false));
		dictionary.Add(Operator.Op.MOD, new Tuple2<string, bool>("Expr.xpath_Mod", second: false));
		dictionary.Add(Operator.Op.DIV, new Tuple2<string, bool>("Expr.xpath_Div", second: false));
		dictionary.Add(Operator.Op.LT, new Tuple2<string, bool>("Expr.xpath_Lt", second: false));
		dictionary.Add(Operator.Op.GT, new Tuple2<string, bool>("Expr.xpath_Gt", second: false));
		dictionary.Add(Operator.Op.LE, new Tuple2<string, bool>("Expr.xpath_Le", second: false));
		dictionary.Add(Operator.Op.GE, new Tuple2<string, bool>("Expr.xpath_Ge", second: false));
		dictionary.Add(Operator.Op.EQ, new Tuple2<string, bool>("Expr.xpath_Eq", second: false));
		dictionary.Add(Operator.Op.NE, new Tuple2<string, bool>("Expr.xpath_Ne", second: false));
		dictionary.Add(Operator.Op.OR, new Tuple2<string, bool>("Expr.xpath_Or", second: true));
		dictionary.Add(Operator.Op.AND, new Tuple2<string, bool>("Expr.xpath_And", second: true));
		dictionary.Add(Operator.Op.UNION, new Tuple2<string, bool>("Expr.xpath_Union", second: false));
		return dictionary;
	}

	private static Dictionary<Function.FunctionType, Tuple3<string, bool, XPathResultType>> CreateBuiltInFunctionMapping()
	{
		Dictionary<Function.FunctionType, Tuple3<string, bool, XPathResultType>> dictionary = new Dictionary<Function.FunctionType, Tuple3<string, bool, XPathResultType>>(EnumComparer.IntValue(Function.FunctionType.FuncLast));
		dictionary.Add(Function.FunctionType.FuncLast, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncPosition, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncCount, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Count", second: true, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncLocalName, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncNameSpaceUri, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncName, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncString, new Tuple3<string, bool, XPathResultType>("Expr.String", second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncBoolean, new Tuple3<string, bool, XPathResultType>("Expr.Boolean", second: true, XPathResultType.Boolean));
		dictionary.Add(Function.FunctionType.FuncNumber, new Tuple3<string, bool, XPathResultType>("Expr.Number", second: false, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncTrue, new Tuple3<string, bool, XPathResultType>("Expr.xpath_True", second: false, XPathResultType.Boolean));
		dictionary.Add(Function.FunctionType.FuncFalse, new Tuple3<string, bool, XPathResultType>("Expr.xpath_False", second: false, XPathResultType.Boolean));
		dictionary.Add(Function.FunctionType.FuncNot, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Not", second: true, XPathResultType.Boolean));
		dictionary.Add(Function.FunctionType.FuncID, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.NodeSet));
		dictionary.Add(Function.FunctionType.FuncConcat, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Concat", second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncStartsWith, new Tuple3<string, bool, XPathResultType>("Expr.xpath_StartsWith", second: false, XPathResultType.Boolean));
		dictionary.Add(Function.FunctionType.FuncContains, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Contains", second: false, XPathResultType.Boolean));
		dictionary.Add(Function.FunctionType.FuncSubstringBefore, new Tuple3<string, bool, XPathResultType>("Expr.xpath_SubstringBefore", second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncSubstringAfter, new Tuple3<string, bool, XPathResultType>("Expr.xpath_SubstringAfter", second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncSubstring, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Substring", second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncStringLength, new Tuple3<string, bool, XPathResultType>("Expr.xpath_StringLength", second: false, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncNormalize, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncTranslate, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncLang, new Tuple3<string, bool, XPathResultType>(null, second: false, XPathResultType.String));
		dictionary.Add(Function.FunctionType.FuncSum, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Sum", second: false, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncFloor, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Floor", second: false, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncCeiling, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Ceiling", second: false, XPathResultType.Number));
		dictionary.Add(Function.FunctionType.FuncRound, new Tuple3<string, bool, XPathResultType>("Expr.xpath_Round", second: false, XPathResultType.Number));
		return dictionary;
	}

	internal ExpressionGenerationVisitor(ScriptWriter scriptWriter, bool allowInnerNodes, Dictionary<AstNode, List<ViewPath>> sourceToViewPathMap, XmlNamespaceManager namespaceManager, View view, Solution solution, bool isFilterExpression)
	{
		_scriptWriter = scriptWriter;
		_sourceToViewPathMap = sourceToViewPathMap;
		_namespaceManager = namespaceManager;
		_supportedOnClient = true;
		_supportedOnServer = true;
		_postbackReason = PostbackReason.Default;
		_innerExpressions = new List<string>();
		_innerSources = new List<SnippetNavigator>();
		_allowInnerNodes = new Stack<bool>();
		_allowInnerNodes.Push(allowInnerNodes);
		_view = view;
		_solution = solution;
		_isFilterExpression = isFilterExpression;
	}

	internal static bool IsInnerNode(ViewPath viewPath, Dictionary<XmlSchemaObject, Tuple2<EffectiveXmlSchemaDatatype, View.ConversionData.InnerNodeType>> innerNodeMap, Solution solution)
	{
		ULS.SendTraceTag(5825569u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ExpressionGenerationVisitor.IsInnerNode viewPath {0} ", viewPath.TargetSnippetElement.BindingXPath.ExpressionString);
		SchemaNavigator schemaType = viewPath.TargetSnippetElement.SchemaType;
		ParsedXPath parsedXPath = schemaType.ComputeSimpleXPathToRoot(solution.XPathManager, allowGetDom: false);
		if (!innerNodeMap.TryGetValue(schemaType.SchemaObject, out var value))
		{
			value = new Tuple2<EffectiveXmlSchemaDatatype, View.ConversionData.InnerNodeType>(schemaType.ParseEffectiveDatatype(expectStructuralTypes: true), View.ConversionData.InnerNodeType.None);
			innerNodeMap.Add(schemaType.SchemaObject, value);
		}
		else if (value.Second == View.ConversionData.InnerNodeType.Descendant && value.First == null)
		{
			value.First = schemaType.ParseEffectiveDatatype(expectStructuralTypes: true);
		}
		if (value.First == null)
		{
			if (value.Second == View.ConversionData.InnerNodeType.None)
			{
				ULS.SendTraceTag(5825570u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Creating XPathNodeIterator for schemaNavigator {0} ", parsedXPath.ExpressionString);
				XPathNodeIterator xPathNodeIterator = schemaType.SelectDescendants(System.Xml.XPath.XPathNodeType.All, matchSelf: false);
				foreach (SchemaNavigator item in xPathNodeIterator)
				{
					ParsedXPath parsedXPath2 = item.ComputeSimpleXPathToRoot(solution.XPathManager, allowGetDom: false);
					ULS.SendTraceTag(5825571u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "current decendent Navigator {0} ", parsedXPath2.ExpressionString);
					if (!innerNodeMap.TryGetValue(item.SchemaObject, out var value2))
					{
						innerNodeMap[item.SchemaObject] = new Tuple2<EffectiveXmlSchemaDatatype, View.ConversionData.InnerNodeType>(schemaType.ParseEffectiveDatatype(expectStructuralTypes: true), View.ConversionData.InnerNodeType.Descendant);
					}
					else if (value2.Second == View.ConversionData.InnerNodeType.None)
					{
						value2.Second = View.ConversionData.InnerNodeType.Descendant;
					}
				}
			}
			value.Second = View.ConversionData.InnerNodeType.Inner;
		}
		if (value.Second == View.ConversionData.InnerNodeType.Inner)
		{
			ULS.SendTraceTag(5825600u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ExpressionGenerationVisitor.IsInnerNode with return value TRUE viewPath {0} ", viewPath.TargetSnippetElement.BindingXPath.ExpressionString);
			return true;
		}
		ULS.SendTraceTag(5825601u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ExpressionGenerationVisitor.IsInnerNode with return value FALSE viewPath {0} ", viewPath.TargetSnippetElement.BindingXPath.ExpressionString);
		return false;
	}

	private List<ViewPath> GetViewPathsForAstNode(AstNode astNode)
	{
		ULS.SendTraceTag(5825602u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ExpressionGenerator.GetViewPathsForAstNode for Node Asttype {0} with ReturnType ", astNode.Type, astNode.ReturnType);
		if (!_sourceToViewPathMap.TryGetValue(astNode, out var value))
		{
			return null;
		}
		if (!_allowInnerNodes.Peek())
		{
			ULS.SendTraceTag(5825603u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ViewPaths Count:{0} ", value.Count);
			foreach (ViewPath item in value)
			{
				if (IsInnerNode(item, _view.ConverterData.InnerNodeMap, _solution))
				{
					ULS.SendTraceTag(5825604u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "IsInnerNode returns true for viewPath {0} ", item.TargetSnippetElement.BindingXPath.ExpressionString);
					_supportedOnClient = false;
					_postbackReason = PostbackReason.ExpressionContainingInnerNodes;
					ULS.SendTraceTag(5825605u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ExpressionGenerator.GetViewPathsForAstNode and returning null for Node Asttype {0} with ReturnType ", astNode.Type, astNode.ReturnType);
					return null;
				}
			}
		}
		ULS.SendTraceTag(5825606u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ExpressionGenerator.GetViewPathsForAstNode for Node Asttype {0} with ReturnType ", astNode.Type, astNode.ReturnType);
		return value;
	}

	private void OutputSelect(AstNode astNode)
	{
		ULS.SendTraceTag(5825607u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ExpressionGenerator.OutputSelect called for Node Asttype {0} with ReturnType ", astNode.Type, astNode.ReturnType);
		ULS.SendTraceTag(5825608u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "_isFilterExpression:{0} , nodeType==Axis:{1} . Go to GetViewPathsForAstNode when either is false ", _isFilterExpression, astNode.Type == AstNode.AstType.Axis);
		if (_isFilterExpression && astNode.Type == AstNode.AstType.Axis && astNode is Axis { TypeOfAxis: Axis.AxisType.Self })
		{
			_scriptWriter.WriteVariableReference("filterPredicate");
			return;
		}
		List<ViewPath> viewPathsForAstNode = GetViewPathsForAstNode(astNode);
		if (viewPathsForAstNode == null)
		{
			return;
		}
		_scriptWriter.WriteStartFunctionCall("Expr.vpath_Select");
		_scriptWriter.WriteVariableReference("objContext");
		_scriptWriter.WriteStartArray();
		foreach (ViewPath item in viewPathsForAstNode)
		{
			item.WriteToScript(_scriptWriter);
		}
		_scriptWriter.WriteEndArray();
		_scriptWriter.WriteEndFunctionCall();
		ULS.SendTraceTag(5825609u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ExpressionGenerator.OutputSelect called for Node Asttype {0} with ReturnType ", astNode.Type, astNode.ReturnType);
	}

	internal override XPathResultType VisitAstNode(AstNode astNode)
	{
		ULS.SendTraceTag(5825610u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ViewPathUtils.VisitAstNode(AstNode astNode) with astNode Type:{0} ReturnType:{1}", astNode.Type, astNode.ReturnType);
		ULS.SendTraceTag(5825611u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Starting Recursion for the node");
		_expressionType = VisitAstNode(astNode, null);
		ULS.SendTraceTag(5825612u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Ending Recursion for the node");
		ULS.SendTraceTag(5825613u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "ViewPathUtils.VisitAstNode(AstNode astNode) returns   _expressiontype is {0} ", _expressionType.ToString());
		ULS.SendTraceTag(5825614u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ViewPathUtils.VisitAstNode(AstNode astNode) with astNode Type:{0} ReturnType:{1}", astNode.Type, astNode.ReturnType);
		return _expressionType;
	}

	internal override XPathResultType VisitAxis(Axis axis, AstNode followingContext)
	{
		string text = ((followingContext == null) ? "null" : followingContext.Type.ToString());
		string text2 = ((followingContext == null) ? "null" : followingContext.Type.ToString());
		ULS.SendTraceTag(5825615u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ExpressonGenerationVisitor.VisitAxis called for axis of AxisType {0}, name {1} with followingContext(AstNode) type:{2}, returnType{3} ", axis.TypeOfAxis, axis.Name, text, text2);
		AstNode astNode = axis;
		while (astNode != null)
		{
			if (astNode.Type == AstNode.AstType.Axis)
			{
				astNode = ((Axis)astNode).Input;
				continue;
			}
			if (astNode.Type != AstNode.AstType.Root)
			{
				break;
			}
			astNode = null;
		}
		if (astNode == null)
		{
			ULS.SendTraceTag(5825616u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Calling output select for simple axis");
			OutputSelect(axis);
		}
		else if (astNode.Type == AstNode.AstType.Function)
		{
			Function function = (Function)astNode;
			string text3 = _namespaceManager.LookupNamespace(function.Prefix);
			if (text3 == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument" && (function.Name == "GetDOM" || function.Name == "get-DOM"))
			{
				ULS.SendTraceTag(5825617u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Calling output select for simple axis of type {0} and function name \"GetDOM\" of \"get-DOM\" and namespace {1}", astNode.Type, text3);
				OutputSelect(axis);
			}
			else
			{
				_supportedOnClient = false;
				_postbackReason = PostbackReason.ExpressionWithOtherFunctions;
			}
		}
		else
		{
			Axis axis2 = (Axis)axis.Clone();
			Axis axis3 = axis2;
			while (axis3.Input.Type == AstNode.AstType.Axis)
			{
				axis3 = (Axis)axis3.Input;
			}
			AstNode input = axis3.Input;
			axis3.Input = null;
			ParsedXPath xPath = ParsedXPath.ReconstructParsedXPath(axis2, _namespaceManager);
			if (input.Type == AstNode.AstType.Filter)
			{
				AstNode astNode2 = axis;
				while (astNode2.Type == AstNode.AstType.Axis)
				{
					astNode2 = ((Axis)astNode2).Input;
				}
				Filter filter = (Filter)astNode2;
				AstNode input2 = filter.Input;
				while (input2.Type == AstNode.AstType.Filter)
				{
					input2 = ((Filter)input2).Input;
				}
				if (input2.Type != AstNode.AstType.Axis)
				{
					_supportedOnClient = false;
					_postbackReason = PostbackReason.ExpressionFilterNonAxis;
					return XPathResultType.Any;
				}
				List<ViewPath> list = _sourceToViewPathMap[input2];
				if (list.Count != 1)
				{
					_supportedOnClient = false;
					_postbackReason = PostbackReason.ExpressionMultipleContexts;
					return XPathResultType.Any;
				}
				SnippetNavigator snippetNavigator = _view.Snippet.CreateNavigatorFromSnippetElement(_solution.XPathManager, list[0].TargetSnippetElement);
				SnippetsForXPath snippetsForSource = ViewPathUtils.LocateXPathInSnippet(snippetNavigator, snippetNavigator, xPath, _solution, addNodesNotInSnippet: false);
				if (snippetsForSource.ViewPathType != ViewPathType.FullyInSnippet)
				{
					_supportedOnClient = false;
					_postbackReason = PostbackReason.ExpressionComplexNotInView;
					return XPathResultType.Any;
				}
				_sourceToViewPathMap[axis2] = ViewPathUtils.ComputeTargetToSourcePaths(snippetNavigator, snippetsForSource);
				_scriptWriter.WriteStartFunctionCall("Expr.vpath_RelativeSelect");
				_allowInnerNodes.Push(item: true);
				VisitFilter(filter, null);
				_allowInnerNodes.Pop();
				_scriptWriter.WriteStartArray();
				if (_supportedOnClient)
				{
					list = GetViewPathsForAstNode(axis2);
					if (list != null)
					{
						foreach (ViewPath item in list)
						{
							item.WriteToScript(_scriptWriter);
						}
					}
				}
				_scriptWriter.WriteEndArray();
				_scriptWriter.WriteEndFunctionCall();
			}
			else
			{
				_supportedOnClient = false;
				_postbackReason = PostbackReason.ExpressionComplexNoFilter;
			}
		}
		ULS.SendTraceTag(5825618u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ExpressonGenerationVisitor.VisitAxis called for axis of AxisType {0}, name {1} with followingContext(AstNode) type:{2}, returnType{3} ", axis.TypeOfAxis, axis.Name, axis.Name, text, text2);
		return XPathResultType.NodeSet;
	}

	private static bool IsArgumentEvalFunction(Function function, XmlNamespaceManager namespaceManager)
	{
		if (function.ArgumentList.Count > 0)
		{
			foreach (object argument in function.ArgumentList)
			{
				Function function2 = argument as Function;
				if (function2 == null && argument is Filter filter)
				{
					function2 = filter.Input as Function;
				}
				if (function2 != null && FindPathRootsVisitor.IsEvalFunction(function2, namespaceManager))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal override XPathResultType VisitFunction(Function function, AstNode followingContext)
	{
		XPathResultType result = XPathResultType.Any;
		if (IsArgumentEvalFunction(function, _namespaceManager))
		{
			_supportedOnClient = false;
			_postbackReason = PostbackReason.ExpressionUnsupportedNestedEval;
		}
		if (BuiltInFunctionMapping.TryGetValue(function.TypeOfFunction, out var value))
		{
			result = value.Third;
			if (!string.IsNullOrEmpty(value.First))
			{
				_allowInnerNodes.Push(value.Second);
				_scriptWriter.WriteStartFunctionCall(value.First);
				if (function.TypeOfFunction == Function.FunctionType.FuncConcat)
				{
					_scriptWriter.WriteStartArray();
				}
				foreach (AstNode argument in function.ArgumentList)
				{
					VisitAstNode(argument, null);
				}
				if (function.TypeOfFunction == Function.FunctionType.FuncConcat)
				{
					_scriptWriter.WriteEndArray();
				}
				_scriptWriter.WriteEndFunctionCall();
				_allowInnerNodes.Pop();
			}
			else
			{
				_supportedOnClient = false;
				_postbackReason = PostbackReason.ExpressionUnrecognizedExtensionFunction;
				_scriptWriter.WriteLiteralValue(ScriptWriter.Literal.Null);
			}
		}
		else if (function.TypeOfFunction == Function.FunctionType.FuncUserDefined)
		{
			string namespaceUri = _namespaceManager.LookupNamespace(function.Prefix);
			ExtensionFunction extensionFunction = ExtensionObjects.FindExtentionFunction(namespaceUri, function.Name);
			if (extensionFunction == null)
			{
				_supportedOnClient = false;
				_supportedOnServer = false;
				_postbackReason = PostbackReason.ExpressionFunctionNotSupportedOnClient;
				return result;
			}
			result = ((IXsltContextFunction)extensionFunction).ReturnType;
			bool flag = ((extensionFunction.SupportedOnClientCallback == null) ? extensionFunction.SupportedOnClient : extensionFunction.SupportedOnClientCallback(function.ArgumentList));
			bool flag2 = ((extensionFunction.SupportedOnServerCallback == null) ? extensionFunction.SupportedOnServer : extensionFunction.SupportedOnServerCallback(function.ArgumentList));
			if (!flag)
			{
				_scriptWriter.WriteLiteralValue(ScriptWriter.Literal.Null);
				_supportedOnClient = false;
				_supportedOnServer &= flag2;
				_postbackReason = PostbackReason.ExpressionFunctionNotSupportedOnClient;
			}
			else
			{
				_allowInnerNodes.Push(item: false);
				_scriptWriter.WriteStartFunctionCall(extensionFunction.ClientFunctionName);
				if (extensionFunction.ArgumentsCallback != null)
				{
					Tuple2<List<SnippetNavigator>, List<string>> tuple = extensionFunction.ArgumentsCallback(function.ArgumentList, _sourceToViewPathMap, _namespaceManager, _scriptWriter, _view, _solution);
					List<string> second = tuple.Second;
					List<SnippetNavigator> first = tuple.First;
					if (second == null)
					{
						_supportedOnClient = false;
						_postbackReason = PostbackReason.ExpressionUnsupportedNestedEval;
					}
					else
					{
						foreach (string item in second)
						{
							_innerExpressions.Add(item);
						}
						foreach (SnippetNavigator item2 in first)
						{
							_innerSources.Add((SnippetNavigator)item2.Clone());
						}
					}
				}
				else
				{
					foreach (AstNode argument2 in function.ArgumentList)
					{
						VisitAstNode(argument2, null);
					}
				}
				_scriptWriter.WriteEndFunctionCall();
				_supportedOnClient &= flag;
				_supportedOnServer &= flag2;
				if (!_supportedOnClient)
				{
					_postbackReason = PostbackReason.ExpressionFunctionNotSupportedOnClient;
				}
				_allowInnerNodes.Pop();
			}
		}
		else
		{
			_scriptWriter.WriteLiteralValue(ScriptWriter.Literal.Null);
			_supportedOnClient = false;
			_supportedOnServer = false;
			_postbackReason = PostbackReason.ExpressionFunctionNotSupportedOnClient;
		}
		return result;
	}

	internal override XPathResultType VisitOperator(Operator oper)
	{
		_allowInnerNodes.Push(item: false);
		if (BinaryOperatorMapping.TryGetValue(oper.OperatorType, out var value))
		{
			_allowInnerNodes.Push(value.Second);
			_scriptWriter.WriteStartFunctionCall(value.First);
			VisitAstNode(oper.Operand1, null);
			VisitAstNode(oper.Operand2, null);
			_scriptWriter.WriteEndFunctionCall();
			_allowInnerNodes.Pop();
		}
		else
		{
			_scriptWriter.WriteLiteralValue(ScriptWriter.Literal.Null);
			_supportedOnClient = false;
		}
		_allowInnerNodes.Pop();
		return oper.ReturnType;
	}

	internal override XPathResultType VisitFilter(Filter filter, AstNode followingContext)
	{
		string expressionName = null;
		string expressionStream = null;
		string expressionName2 = null;
		string expressionStream2 = null;
		ExpressionGenerationVisitor expressionGenerationVisitor = ViewPathUtils.GenerateExpression(filter.Input, _sourceToViewPathMap, _namespaceManager, _view, _solution, allowSQM: false, _allowInnerNodes.Peek(), out expressionName, out expressionStream, isFilterExpression: false);
		if (!expressionGenerationVisitor.SupportedOnClient)
		{
			_supportedOnClient = false;
			_postbackReason = expressionGenerationVisitor.PostbackReason;
			return XPathResultType.NodeSet;
		}
		foreach (string innerExpression in expressionGenerationVisitor.InnerExpressions)
		{
			_innerExpressions.Add(innerExpression);
		}
		foreach (SnippetNavigator innerSource in expressionGenerationVisitor.InnerSources)
		{
			_innerSources.Add((SnippetNavigator)innerSource.Clone());
		}
		expressionGenerationVisitor = ViewPathUtils.GenerateExpression(filter.Condition, _sourceToViewPathMap, _namespaceManager, _view, _solution, allowSQM: false, allowInnerNodes: false, out expressionName2, out expressionStream2, isFilterExpression: false);
		if (!expressionGenerationVisitor.SupportedOnClient)
		{
			_supportedOnClient = false;
			_postbackReason = expressionGenerationVisitor.PostbackReason;
			return XPathResultType.NodeSet;
		}
		foreach (string innerExpression2 in expressionGenerationVisitor.InnerExpressions)
		{
			_innerExpressions.Add(innerExpression2);
		}
		foreach (SnippetNavigator innerSource2 in expressionGenerationVisitor.InnerSources)
		{
			_innerSources.Add((SnippetNavigator)innerSource2.Clone());
		}
		if (expressionGenerationVisitor.ExpressionType == XPathResultType.Number)
		{
			_supportedOnClient = false;
			_postbackReason = PostbackReason.ExpressionPositionBasedFilters;
			return XPathResultType.NodeSet;
		}
		_innerExpressions.Add(expressionStream);
		_innerExpressions.Add(expressionStream2);
		_scriptWriter.WriteStartFunctionCall("Expr.Filter");
		_scriptWriter.WriteVariableReference("objContext");
		_scriptWriter.WriteVariableReference("enumMode");
		_scriptWriter.WriteVariableReference(expressionName);
		_scriptWriter.WriteVariableReference(expressionName2);
		_scriptWriter.WriteEndFunctionCall();
		return XPathResultType.NodeSet;
	}

	internal override XPathResultType VisitGroup(Group group, AstNode followingContext)
	{
		_scriptWriter.WriteStartGroup();
		XPathResultType result = VisitAstNode(group.GroupNode, followingContext);
		_scriptWriter.WriteEndGroup();
		return result;
	}

	internal override XPathResultType VisitOperand(Operand operand)
	{
		switch (operand.ReturnType)
		{
		case XPathResultType.Number:
			_scriptWriter.WriteValue((double)operand.OperandValue);
			break;
		case XPathResultType.String:
			_scriptWriter.WriteValue((string)operand.OperandValue);
			break;
		default:
			_scriptWriter.WriteLiteralValue(ScriptWriter.Literal.Null);
			_supportedOnClient = false;
			_supportedOnServer = false;
			break;
		}
		return operand.ReturnType;
	}

	internal override XPathResultType VisitVariable(Variable variable)
	{
		_supportedOnClient = false;
		_supportedOnServer = false;
		_scriptWriter.WriteLiteralValue(ScriptWriter.Literal.Null);
		return XPathResultType.Any;
	}

	internal override XPathResultType VisitRoot(Root root, AstNode followingContext)
	{
		OutputSelect(root);
		return XPathResultType.NodeSet;
	}
}
