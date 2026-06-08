using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionMathObject
{
	private ExtensionMathObject()
	{
	}

	internal static Dictionary<string, ExtensionFunction> CreateExtensionFunctions()
	{
		Dictionary<string, ExtensionFunction> dictionary = new Dictionary<string, ExtensionFunction>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("avg", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: true, 1, 1, XPathResultType.NodeSet, new XPathResultType[1] { XPathResultType.NodeSet }, "Expr.xdMath_Avg", Avg));
		dictionary.Add("max", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: true, 1, 1, XPathResultType.NodeSet, new XPathResultType[1] { XPathResultType.NodeSet }, "Expr.xdMath_Max", Max));
		dictionary.Add("min", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: true, 1, 1, XPathResultType.NodeSet, new XPathResultType[1] { XPathResultType.NodeSet }, "Expr.xdMath_Min", Min));
		dictionary.Add("nz", new ExtensionFunction(isImmutable: true, supportedOnServer: true, supportedOnClient: true, 1, 1, XPathResultType.NodeSet, new XPathResultType[1] { XPathResultType.NodeSet }, "Expr.xdMath_Nz", Nz));
		dictionary.Add("eval", new ExtensionFunction(isImmutable: false, EvalArgumentsCallback, supportedOnServer: true, supportedOnClient: true, 2, 2, XPathResultType.NodeSet, new XPathResultType[2]
		{
			XPathResultType.NodeSet,
			XPathResultType.String
		}, "Expr.xdMath_Eval", Eval));
		return dictionary;
	}

	internal static Tuple2<AstNode, Operand> ValidateEvalArguments(ArrayList arguments, Solution solution)
	{
		if (arguments.Count != 2)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterInvalidEvalExpressionArguments, ConverterLogLocation.NoInformation());
		}
		AstNode astNode = arguments[0] as AstNode;
		Operand operand = arguments[1] as Operand;
		if (astNode == null || operand == null || operand.ReturnType != XPathResultType.String)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterInvalidEvalExpressionArguments, ConverterLogLocation.NoInformation());
		}
		return new Tuple2<AstNode, Operand>(astNode, operand);
	}

	internal static Tuple2<List<SnippetNavigator>, List<string>> EvalArgumentsCallback(ArrayList arguments, Dictionary<AstNode, List<ViewPath>> sourceToViewPathMap, XmlNamespaceManager xmlNamespaceManager, ScriptWriter scriptWriter, View view, Solution solution)
	{
		Tuple2<AstNode, Operand> tuple = ValidateEvalArguments(arguments, solution);
		AstNode first = tuple.First;
		Operand second = tuple.Second;
		List<string> list = new List<string>();
		List<SnippetNavigator> first2 = new List<SnippetNavigator>();
		Tuple2<List<SnippetNavigator>, List<string>> tuple2 = new Tuple2<List<SnippetNavigator>, List<string>>(first2, list);
		List<ViewPath> value = null;
		if (!sourceToViewPathMap.TryGetValue(first, out value))
		{
			tuple2.First = null;
			tuple2.Second = null;
			return tuple2;
		}
		string xPath = (string)second.OperandValue;
		ParsedXPath expression = solution.XPathManager.CreateXPath(xPath, xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedCalculations, ConverterLogLocation.Manifest(null));
		scriptWriter.WriteStartArray();
		foreach (ViewPath item in value)
		{
			SnippetNavigator target = view.Snippet.CreateNavigatorFromSnippetElement(solution.XPathManager, item.TargetSnippetElement);
			string expressionName;
			PostbackReason postbackReason;
			Tuple2<List<string>, List<SnippetNavigator>> tuple3 = ViewPathUtils.FindSourcesInSnippetInternal(view, target, expression, out expressionName, AutoAnnotate.Sources | AutoAnnotate.TargetParent, solution, out postbackReason, isFilterExpression: false);
			if (tuple3.Second == null)
			{
				tuple2.First = null;
				tuple2.Second = null;
				return tuple2;
			}
			scriptWriter.WriteStartFunctionCall("Expr.vpath_SelectViewPath");
			scriptWriter.WriteVariableReference("objContext");
			item.WriteToScript(scriptWriter);
			scriptWriter.WriteEndFunctionCall();
			scriptWriter.WriteVariableReference(expressionName);
			foreach (string item2 in tuple3.First)
			{
				list.Add(item2);
			}
		}
		scriptWriter.WriteEndArray();
		return tuple2;
	}

	internal static XPathNodeIterator Avg(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		XPathNodeIterator nodeIterator = (XPathNodeIterator)args[0];
		return ExtensionMathObjectForXsltCommand.AvgInternal(nodeIterator, docContext);
	}

	internal static XPathNodeIterator Max(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		XPathNodeIterator nodeIterator = (XPathNodeIterator)args[0];
		return ExtensionMathObjectForXsltCommand.MaxInternal(nodeIterator, docContext);
	}

	internal static XPathNodeIterator Min(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		XPathNodeIterator nodeIterator = (XPathNodeIterator)args[0];
		return ExtensionMathObjectForXsltCommand.MinInternal(nodeIterator, docContext);
	}

	internal static XPathNodeIterator Nz(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		XPathNodeIterator nodeIterator = (XPathNodeIterator)args[0];
		return ExtensionMathObjectForXsltCommand.NzInternal(nodeIterator);
	}

	internal static XPathNodeIterator Eval(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		XPathNodeIterator nodeIterator = (XPathNodeIterator)args[0];
		string expression = (string)args[1];
		return ExtensionMathObjectForXsltCommand.EvalInternal(xsltContext, nodeIterator, expression);
	}
}
