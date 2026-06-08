using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class ViewPathUtils
{
	internal static ViewPath CreateViewPath(SnippetElement source, SnippetElement target, Dictionary<SnippetElement, bool> visitedRepeatingSnippets)
	{
		ViewPath viewPath = new ViewPath(target);
		List<SnippetElement> list = new List<SnippetElement>();
		List<SnippetElement> list2 = new List<SnippetElement>();
		for (SnippetElement snippetElement = source; snippetElement != null; snippetElement = snippetElement.Parent)
		{
			list.Add(snippetElement);
		}
		int num = list.Count - 1;
		for (SnippetElement snippetElement = target; snippetElement != null; snippetElement = snippetElement.Parent)
		{
			list2.Add(snippetElement);
		}
		int num2 = list2.Count - 1;
		while (num > 0 && num2 > 0 && list[num] == list2[num2])
		{
			num--;
			num2--;
		}
		if (list[num] != list2[num2])
		{
			num++;
			num2++;
		}
		for (int num3 = list.Count - 1; num3 >= num; num3--)
		{
			if (visitedRepeatingSnippets.ContainsKey(list[num3]))
			{
				num = num3 + 1;
				num2 = list2.Count - (list.Count - num);
				break;
			}
		}
		if (num == list.Count)
		{
			num = list.Count - 1;
			num2 = list2.Count - 1;
		}
		for (int i = 0; i < num; i++)
		{
			viewPath.AddStep(new ViewPathStep(ViewPathAxis.Parent, -1));
		}
		for (int num4 = num2 - 1; num4 >= 0; num4--)
		{
			viewPath.AddStep(new ViewPathStep(ViewPathAxis.Child, list2[num4].SerializedId));
		}
		return viewPath;
	}

	internal static XPathType CheckXPathType(ParsedXPath xPath, Solution solution)
	{
		SimpleXPathVerificationVisitor simpleXPathVerificationVisitor = new SimpleXPathVerificationVisitor(solution, xPath.NamespaceManager);
		try
		{
			simpleXPathVerificationVisitor.VisitAstNode(xPath.ParseTree);
		}
		catch (XPathRecursiveDepthException)
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterXPathStackOverflow, ConverterLogLocation.NoInformation());
		}
		return simpleXPathVerificationVisitor.XPathType;
	}

	internal static XPathType SimplifyXPath(ParsedXPath xPath, out ParsedXPath newXPath, Solution solution)
	{
		XPathType xPathType = CheckXPathType(xPath, solution);
		if (xPathType == XPathType.Filtered || xPathType == XPathType.RequiresRoundtrip)
		{
			SimpleXPathGenerationVisitor simpleXPathGenerationVisitor = new SimpleXPathGenerationVisitor(xPath.NamespaceManager);
			AstNode expression = ParsedXPath.Compact(simpleXPathGenerationVisitor.VisitAstNode(xPath.ParseTree));
			newXPath = ParsedXPath.ReconstructParsedXPath(expression, xPath.NamespaceManager);
		}
		else
		{
			solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 0);
			newXPath = xPath;
		}
		return xPathType;
	}

	internal static SnippetElement CreateHiddenLeafSnippetElement(ParsedXPath xPath, Solution solution)
	{
		HiddenLeaf hiddenLeaf = new HiddenLeaf(solution, null);
		SnippetElement snippetElement = hiddenLeaf.SnippetElement;
		foreach (Browser value in Browser.Browsers.Values)
		{
			AspxInfoPathControl aspxInfoPathControl = new AspxInfoPathControl(null, "Hidden", null);
			aspxInfoPathControl.RegisterControl(value, hiddenLeaf);
		}
		snippetElement.SetUnsafeBindingXPath(xPath);
		snippetElement.Type = SnippetEntryType.Single;
		return snippetElement;
	}

	internal static SnippetElement CreateHiddenInnerSnippetElement(Solution solution)
	{
		HiddenCollection hiddenCollection = new HiddenCollection(solution, null);
		SnippetElement snippetElement = hiddenCollection.SnippetElement;
		foreach (Browser value in Browser.Browsers.Values)
		{
			AspxInfoPathControl aspxInfoPathControl = new AspxInfoPathControl(null, "Hidden", null);
			aspxInfoPathControl.RegisterControl(value, hiddenCollection);
		}
		snippetElement.Type = SnippetEntryType.Repeating;
		snippetElement.SetUnsafeBindingXPath(solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self));
		HiddenContainer hiddenContainer = new HiddenContainer(solution, null);
		SnippetElement snippetElement2 = hiddenContainer.SnippetElement;
		foreach (Browser value2 in Browser.Browsers.Values)
		{
			AspxInfoPathControl aspxInfoPathControl2 = new AspxInfoPathControl(null, "Hidden", null);
			aspxInfoPathControl2.RegisterControl(value2, hiddenContainer);
		}
		snippetElement2.Type = SnippetEntryType.CollectionItem;
		snippetElement2.SetUnsafeBindingXPath(solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self));
		snippetElement2.Parent = snippetElement;
		snippetElement2.SiblingIndex = snippetElement.ChildSnippetElements.Count;
		snippetElement2.Id = snippetElement2.BaseControl.ControlManifest.ControlIdPrefix + (snippetElement2.SiblingIndex + 1);
		snippetElement.ChildSnippetElements.Add(snippetElement2);
		hiddenCollection.ContainerControl = hiddenContainer;
		return snippetElement2;
	}

	internal static void ParentSnippetElements(SnippetElement parentElement, SnippetElement newChildElement, XPathManager xPathManager)
	{
		parentElement.SchemaType.VisitedRepeatingTypes.Clear();
		if (parentElement.SchemaType.DomName == newChildElement.SchemaType.DomName)
		{
			if (newChildElement.ItemBindingXPath != null)
			{
				newChildElement.SetUnsafeItemBindingXPath(parentElement.SchemaType.ComputeRelativeXPathToTarget(newChildElement.SchemaType, xPathManager));
			}
			else
			{
				newChildElement.SetUnsafeBindingXPath(parentElement.SchemaType.ComputeRelativeXPathToTarget(newChildElement.SchemaType, xPathManager));
			}
		}
		newChildElement.Parent = parentElement;
		newChildElement.SiblingIndex = parentElement.ChildSnippetElements.Count;
		newChildElement.Id = newChildElement.BaseControl.ControlManifest.ControlIdPrefix + (newChildElement.SiblingIndex + 1);
		parentElement.ChildSnippetElements.Add(newChildElement);
	}

	internal static XPathNodeIterator GetSchemaTypesForXPath(SnippetNavigator currentContext, SnippetNavigator snippetContext, ParsedXPath xPath, Solution solution, out SchemaNavigator outSchemaNavigator)
	{
		SchemaNavigator schemaType = snippetContext.SchemaType;
		schemaType.SetNavigationState(navigationAbortedBecauseOfRecursion: false);
		SchemaProcessorObject schemaProcessorObject = new SchemaProcessorObject(solution, xPath.NamespaceManager, (NameTable)xPath.NamespaceManager.NameTable);
		XPathExpression xPathExpression = schemaType.Compile(xPath.ExpressionString);
		schemaProcessorObject.Current = currentContext.SchemaType;
		xPathExpression.SetContext(schemaProcessorObject);
		outSchemaNavigator = schemaType;
		return schemaType.Select(xPathExpression);
	}

	internal static SnippetsForXPath LocateXPathInSnippet(SnippetNavigator currentContext, SnippetNavigator snippetContext, ParsedXPath xPath, Solution solution, bool addNodesNotInSnippet)
	{
		SnippetsForXPath result = LocateXPathInSnippet(currentContext, snippetContext, xPath, solution);
		if (addNodesNotInSnippet && (result.ViewPathType == ViewPathType.NotInSnippet || result.ViewPathType == ViewPathType.PartiallyInSnippet))
		{
			SchemaNavigator outSchemaNavigator;
			XPathNodeIterator schemaTypesForXPath = GetSchemaTypesForXPath(currentContext, snippetContext, xPath, solution, out outSchemaNavigator);
			foreach (SchemaNavigator item in schemaTypesForXPath)
			{
				ParsedXPath parsedXPath = item.ComputeSimpleXPathToRoot(solution.XPathManager);
				Stack<SnippetElement> stack = new Stack<SnippetElement>();
				SnippetElement snippetElement = null;
				if (item.ParseEffectiveDatatype(expectStructuralTypes: true) != null && item.MaxOccurs == 1m)
				{
					snippetElement = CreateHiddenLeafSnippetElement(parsedXPath, solution);
					stack.Push(snippetElement);
				}
				else
				{
					SnippetElement snippetElement2 = CreateHiddenInnerSnippetElement(solution);
					SnippetElement parent = snippetElement2.Parent;
					snippetElement2.SchemaType = (SchemaNavigator)item.Clone();
					parent.SchemaType = (SchemaNavigator)item.Clone();
					parent.SetUnsafeItemBindingXPath(parsedXPath);
					stack.Push(snippetElement2);
					stack.Push(parent);
					snippetElement = parent;
				}
				StepSnippetElement stepSnippetElement = snippetContext.AddNewSnippetElement(snippetElement);
				if (stepSnippetElement == null)
				{
					return result;
				}
				SnippetElement newChildElement = snippetElement;
				StepSnippetElement parent2 = stepSnippetElement.Parent;
				while (parent2.SnippetElement == null || parent2.SnippetElement.Type != SnippetEntryType.CollectionItem)
				{
					if (parent2.SchemaType.MaxOccurs > 1m || parent2.SchemaType.MaxOccurs == -1m)
					{
						SnippetElement snippetElement3 = CreateHiddenInnerSnippetElement(solution);
						SnippetElement parent3 = snippetElement3.Parent;
						snippetElement3.SchemaType = (SchemaNavigator)parent2.SchemaType.Clone();
						parent3.SchemaType = (SchemaNavigator)parent2.SchemaType.Clone();
						parent3.SetUnsafeItemBindingXPath(snippetElement3.SchemaType.ComputeSimpleXPathToRoot(solution.XPathManager));
						stack.Push(snippetElement3);
						stack.Push(parent3);
						ParentSnippetElements(snippetElement3, newChildElement, solution.XPathManager);
						parent2.SnippetElement = snippetElement3;
						newChildElement = parent3;
					}
					parent2 = parent2.Parent;
					if (parent2 == null)
					{
						break;
					}
				}
				if (parent2 != null)
				{
					ParentSnippetElements(parent2.SnippetElement, newChildElement, solution.XPathManager);
				}
				else
				{
					SnippetElement snippetElement4 = snippetContext.SnippetTree.ChildSnippetElements[0];
					SnippetElement parentElement = snippetElement4.ChildSnippetElements[0];
					ParentSnippetElements(parentElement, newChildElement, solution.XPathManager);
				}
				foreach (SnippetElement item2 in stack)
				{
					snippetContext.SnippetTree.AssignSerializedId(item2);
				}
			}
			result = LocateXPathInSnippet(currentContext, snippetContext, xPath, solution);
		}
		return result;
	}

	private static SnippetsForXPath LocateXPathInSnippet(SnippetNavigator currentContext, SnippetNavigator snippetContext, ParsedXPath xPath, Solution solution)
	{
		try
		{
			SnippetsForXPath result = new SnippetsForXPath
			{
				ViewPathType = ViewPathType.NotInSnippet,
				SnippetNavigators = new List<SnippetNavigator>()
			};
			SnippetProcessorObject snippetProcessorObject = new SnippetProcessorObject(snippetContext.SnippetTree, solution.XPathManager, xPath.NamespaceManager, (NameTable)xPath.NamespaceManager.NameTable);
			SchemaNavigator outSchemaNavigator;
			XPathNodeIterator schemaTypesForXPath = GetSchemaTypesForXPath(currentContext, snippetContext, xPath, solution, out outSchemaNavigator);
			bool flag = false;
			XPathNodeIterator xPathNodeIterator;
			foreach (SchemaNavigator item in schemaTypesForXPath)
			{
				ParsedXPath parsedXPath = item.ComputeSimpleXPathToRoot(solution.XPathManager);
				bool flag2 = false;
				XPathExpression xPathExpression = snippetContext.Compile(parsedXPath.ExpressionString);
				SnippetProcessorObject snippetProcessorObject2 = new SnippetProcessorObject(snippetContext.SnippetTree, solution.XPathManager, parsedXPath.NamespaceManager, (NameTable)parsedXPath.NamespaceManager.NameTable);
				xPathExpression.SetContext(snippetProcessorObject2);
				snippetProcessorObject2.Current = currentContext;
				xPathNodeIterator = snippetContext.Select(xPathExpression);
				foreach (SnippetNavigator item2 in xPathNodeIterator)
				{
					if (item2.SnippetElement != null)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2 && result.ViewPathType == ViewPathType.NotInSnippet)
				{
					result.ViewPathType = ViewPathType.FullyInSnippet;
				}
				else if (!flag2 && result.ViewPathType == ViewPathType.FullyInSnippet)
				{
					result.ViewPathType = ViewPathType.PartiallyInSnippet;
				}
				if (item.IsNavigationAbortedBecauseOfRecursion)
				{
					flag = true;
				}
			}
			if (flag)
			{
				solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 7);
				result.ViewPathType = ViewPathType.Recursive;
			}
			else if (result.ViewPathType != ViewPathType.FullyInSnippet)
			{
				solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.DataXPath, 8);
			}
			XPathExpression xPathExpression2 = snippetContext.Compile(xPath.ExpressionString);
			snippetProcessorObject.Current = currentContext;
			xPathExpression2.SetContext(snippetProcessorObject);
			snippetContext.VisitedRepeatingSnippets.Clear();
			xPathNodeIterator = snippetContext.Select(xPathExpression2);
			foreach (SnippetNavigator item3 in xPathNodeIterator)
			{
				if (item3.SnippetElement != null)
				{
					result.SnippetNavigators.Add(item3);
				}
			}
			return result;
		}
		catch (System.Xml.XPath.XPathException e)
		{
			ConverterException converterException = ConverterException.GetConverterException(e);
			if (converterException != null)
			{
				throw converterException;
			}
			throw;
		}
	}

	internal static List<SnippetNavigator> FindTargetInSnippet(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, ParsedXPath targetXPath, ParsedXPath expression, AutoAnnotate autoAnnotate, Solution solution)
	{
		SnippetNavigator snippetNavigator = view.Snippet.CreateNavigator(solution.XPathManager);
		ParsedXPath newXPath;
		XPathType xPathType = SimplifyXPath(targetXPath, out newXPath, solution);
		if (xPathType == XPathType.Unsupported)
		{
			solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedXPathUnsupportedXPathTypeWhenFindingTargetsInSnippet, ConverterLogLocation.NoInformation(), expression.ExpressionString);
		}
		SnippetsForXPath snippetsForXPath = LocateXPathInSnippet(snippetNavigator, snippetNavigator, newXPath, solution, addNodesNotInSnippet: true);
		if (snippetsForXPath.ViewPathType != ViewPathType.FullyInSnippet || xPathType != XPathType.Simple)
		{
			foreach (SnippetNavigator snippetNavigator2 in snippetsForXPath.SnippetNavigators)
			{
				if ((autoAnnotate & AutoAnnotate.Target) > AutoAnnotate.None)
				{
					if (expression == null)
					{
						snippetNavigator2.SnippetElement.SetRoundtripModelToRequired(PostbackReason.PartialTargetNoExpression);
						continue;
					}
					snippetNavigator2.SnippetElement.SetRoundtripModelToRequired(PostbackReason.PartialTarget, expression.ExpressionString);
				}
				else if ((autoAnnotate & AutoAnnotate.TargetParent) > AutoAnnotate.None)
				{
					snippetNavigator2.SnippetElement.Parent.SetRoundtripModelToRequired(PostbackReason.PartialTargetParent, expression.ExpressionString);
				}
			}
			if (expression != null && (autoAnnotate & AutoAnnotate.Sources) > AutoAnnotate.None)
			{
				List<ParsedXPath> expressionDependencies = ParsedXPath.GetExpressionDependencies(targetXPath, expression, solution);
				foreach (ParsedXPath item in expressionDependencies)
				{
					if (SimplifyXPath(item, out var newXPath2, solution) != XPathType.Simple)
					{
						solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedXPathXpathIsNotSimpleWhenFindingTargetsInSnippet, ConverterLogLocation.NoInformation(), expression.ExpressionString);
					}
					snippetNavigator.MoveToRoot();
					foreach (SnippetNavigator snippetNavigator3 in LocateXPathInSnippet(snippetNavigator, snippetNavigator, newXPath2, solution, addNodesNotInSnippet: false).SnippetNavigators)
					{
						SnippetElement snippetElement = snippetNavigator3.SnippetElement;
						snippetElement.SetRoundtripModelToRequired(PostbackReason.UnsupportedTarget, snippetElement.GetAbsoluteXPath().ExpressionString, expression.ExpressionString);
					}
				}
			}
			return null;
		}
		return snippetsForXPath.SnippetNavigators;
	}

	internal static List<SnippetNavigator> FindSourcesInSnippet(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator target, ParsedXPath expression, out string expressionName, AutoAnnotate autoAnnotate, Solution solution, out PostbackReason postbackReason, bool isFilterExpression)
	{
		ULS.SendTraceTag(5825627u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ViewPathUtils.FindSourcesInSnippet");
		if (solution.StopWatch.ElapsedMilliseconds > solution.CalculationTimeoutMs)
		{
			ULS.SendTraceTag(5825628u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Expression evaluation timeout ({0}ms) exceeded, closing form {1}.", solution.CalculationTimeoutMs, solution.Information.Name);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.DesignCheckerShortErrorUnsupportedXPath);
		}
		Tuple2<List<string>, List<SnippetNavigator>> tuple = FindSourcesInSnippetInternal(view, target, expression, out expressionName, autoAnnotate, solution, out postbackReason, isFilterExpression);
		if (tuple.Second != null)
		{
			using ScriptWriter scriptWriter = view.ConverterData.ScriptRepository.GetScriptWriter();
			foreach (string item in tuple.First)
			{
				scriptWriter.WriteUnsafeFunctionBody(item);
			}
		}
		ULS.SendTraceTag(5825629u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ViewPathUtils.FindSourcesInSnippet");
		return tuple.Second;
	}

	internal static List<Stack<ParsedXPath>> GetRelativePathStack(List<ParsedXPath> sources, Dictionary<AstNode, List<ParsedXPath>> filterContexts)
	{
		List<Stack<ParsedXPath>> list = new List<Stack<ParsedXPath>>(sources.Count);
		foreach (ParsedXPath source in sources)
		{
			Stack<ParsedXPath> stack = new Stack<ParsedXPath>(1);
			stack.Push(source);
			list.Add(stack);
		}
		GetRelativePathStack(list, filterContexts);
		return list;
	}

	internal static void GetRelativePathStack(List<Stack<ParsedXPath>> listOfSources, Dictionary<AstNode, List<ParsedXPath>> filterContexts)
	{
		bool flag = true;
		while (flag)
		{
			int count = listOfSources.Count;
			flag = false;
			for (int i = 0; i < count; i++)
			{
				Stack<ParsedXPath> stack = listOfSources[i];
				ParsedXPath parsedXPath = stack.Peek();
				if (!filterContexts.TryGetValue(parsedXPath.ParseTree, out var value))
				{
					continue;
				}
				flag = true;
				for (int j = 1; j < value.Count; j++)
				{
					Stack<ParsedXPath> stack2 = new Stack<ParsedXPath>();
					ParsedXPath[] array = stack.ToArray();
					for (int num = array.Length - 1; num >= 0; num--)
					{
						stack2.Push(array[num]);
					}
					stack2.Push(value[j]);
					listOfSources.Add(stack2);
				}
				stack.Push(value[0]);
			}
		}
	}

	internal static SnippetsForXPath FindSourceInSnippet(ParsedXPath source, SnippetNavigator initialTarget, SnippetNavigator currentContext, Dictionary<AstNode, List<ParsedXPath>> filterContexts, Solution solution, out bool notAllSourcesAreSimplePaths)
	{
		SnippetsForXPath result = default(SnippetsForXPath);
		notAllSourcesAreSimplePaths = false;
		result.ViewPathType = ViewPathType.FullyInSnippet;
		List<Stack<ParsedXPath>> list = new List<Stack<ParsedXPath>>();
		Stack<ParsedXPath> stack = new Stack<ParsedXPath>();
		stack.Push(source);
		list.Add(stack);
		GetRelativePathStack(list, filterContexts);
		result.SnippetNavigators = new List<SnippetNavigator>();
		foreach (Stack<ParsedXPath> item in list)
		{
			List<SnippetNavigator> list2 = new List<SnippetNavigator>(1);
			list2.Add(initialTarget);
			foreach (ParsedXPath item2 in item)
			{
				ParsedXPath newXPath;
				XPathType xPathType = SimplifyXPath(item2, out newXPath, solution);
				if (xPathType == XPathType.Unsupported)
				{
					solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedXPathUnsupportedXPathTypeWhenFindingSourcesInSnippet, ConverterLogLocation.NoInformation(), item2.ExpressionString);
				}
				if (xPathType != XPathType.Simple && xPathType != XPathType.Filtered)
				{
					notAllSourcesAreSimplePaths = true;
				}
				List<SnippetNavigator> list3 = new List<SnippetNavigator>();
				foreach (SnippetNavigator item3 in list2)
				{
					SnippetsForXPath snippetsForXPath = LocateXPathInSnippet(currentContext, item3, newXPath, solution, addNodesNotInSnippet: true);
					if (snippetsForXPath.ViewPathType != ViewPathType.FullyInSnippet)
					{
						result.ViewPathType = snippetsForXPath.ViewPathType;
					}
					foreach (SnippetNavigator snippetNavigator in snippetsForXPath.SnippetNavigators)
					{
						list3.Add(snippetNavigator);
					}
				}
				list2 = list3;
			}
			foreach (SnippetNavigator item4 in list2)
			{
				result.SnippetNavigators.Add(item4);
			}
		}
		return result;
	}

	internal static List<ViewPath> ComputeTargetToSourcePaths(SnippetNavigator target, SnippetsForXPath snippetsForSource)
	{
		List<ViewPath> list = new List<ViewPath>();
		foreach (SnippetNavigator snippetNavigator in snippetsForSource.SnippetNavigators)
		{
			list.Add(CreateViewPath(target.SnippetElement, snippetNavigator.SnippetElement, snippetNavigator.VisitedRepeatingSnippets));
		}
		return list;
	}

	internal static ExpressionGenerationVisitor GenerateExpression(AstNode expressionParseTree, Dictionary<AstNode, List<ViewPath>> sourceToViewPathMap, XmlNamespaceManager namespaceManager, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, Solution solution, bool allowSQM, bool allowInnerNodes, out string expressionName, out string expressionStream, bool isFilterExpression)
	{
		ULS.SendTraceTag(5825630u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ViewPathUtils.GenerateExpression for view {0},isFilterExpression {1},expressionParseTree {2},allowSQM {3}, allowInnerNodes: {4}", view.Name, isFilterExpression.ToString(), expressionParseTree.GetHashCode(), allowSQM.ToString(), allowInnerNodes.ToString());
		ExpressionGenerationVisitor expressionGenerationVisitor = null;
		expressionStream = null;
		expressionName = null;
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			string[] argumentNames = (isFilterExpression ? new string[3] { "filterPredicate", "objContext", "enumMode" } : new string[2] { "objContext", "enumMode" });
			using (ScriptWriter scriptWriter = view.ConverterData.ScriptRepository.RegisterFunction(argumentNames, stringWriter, out expressionName))
			{
				scriptWriter.WriteLiteralStatement(ScriptWriter.Literal.Return);
				expressionGenerationVisitor = new ExpressionGenerationVisitor(scriptWriter, allowInnerNodes, sourceToViewPathMap, namespaceManager, view, solution, isFilterExpression);
				expressionGenerationVisitor.VisitAstNode(expressionParseTree);
			}
			stringWriter.Flush();
			stringWriter.Close();
			expressionStream = stringWriter.GetStringBuilder().ToString();
		}
		if (allowSQM)
		{
			solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.Expression, 0);
			if (!expressionGenerationVisitor.SupportedOnClient)
			{
				solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.Expression, 1);
			}
		}
		if (!expressionGenerationVisitor.SupportedOnServer)
		{
			solution.ConverterLog.Add(ConverterLogId.XPathAnalysisUnsupportedExpression, ConverterLogLocation.NoInformation(), ParsedXPath.ReconstructParsedXPath(expressionParseTree, namespaceManager).ExpressionString);
		}
		ULS.SendTraceTag(5825631u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ViewPathUtils.GenerateExpression");
		return expressionGenerationVisitor;
	}

	internal static Tuple2<SnippetsForXPath, SnippetNavigator> ComputeAdjustedSources(SnippetNavigator target, ParsedXPath source, Dictionary<AstNode, List<ParsedXPath>> filterContexts, Solution solution, out bool notAllSourcesAreInSnippet, out bool notAllSourcesAreSimplePaths)
	{
		Dictionary<AstNode, List<ParsedXPath>> filterContexts2 = new Dictionary<AstNode, List<ParsedXPath>>();
		bool notAllSourcesAreSimplePaths2 = false;
		notAllSourcesAreInSnippet = false;
		notAllSourcesAreSimplePaths = false;
		SnippetsForXPath first = default(SnippetsForXPath);
		SnippetNavigator snippetNavigator = target;
		List<ParsedXPath> list = filterContexts[source.ParseTree];
		if (list.Count > 1)
		{
			notAllSourcesAreSimplePaths = true;
		}
		else
		{
			SnippetsForXPath snippetsForXPath = FindSourceInSnippet(list[0], target, target, filterContexts, solution, out notAllSourcesAreSimplePaths2);
			if (notAllSourcesAreSimplePaths2)
			{
				notAllSourcesAreSimplePaths = true;
			}
			else if (snippetsForXPath.ViewPathType != ViewPathType.FullyInSnippet)
			{
				notAllSourcesAreInSnippet = true;
			}
			else if (snippetsForXPath.SnippetNavigators.Count != 1)
			{
				notAllSourcesAreSimplePaths = true;
			}
			else
			{
				snippetNavigator = snippetsForXPath.SnippetNavigators[0];
				first = FindSourceInSnippet(source, snippetNavigator, target, filterContexts2, solution, out notAllSourcesAreSimplePaths2);
				if (notAllSourcesAreSimplePaths2)
				{
					notAllSourcesAreSimplePaths = true;
				}
				if (first.ViewPathType != ViewPathType.FullyInSnippet)
				{
					notAllSourcesAreInSnippet = true;
				}
			}
		}
		return new Tuple2<SnippetsForXPath, SnippetNavigator>(first, snippetNavigator);
	}

	internal static Tuple2<List<string>, List<SnippetNavigator>> FindSourcesInSnippetInternal(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SnippetNavigator target, ParsedXPath expression, out string expressionName, AutoAnnotate autoAnnotate, Solution solution, out PostbackReason postbackReason, bool isFilterExpression)
	{
		ULS.SendTraceTag(5825632u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering ViewPathUtils.FindSourcesInSnippetInternal for view {0},target {1},expression {2},autoAnnotateSetting {3}, isFilterExpression: {4}", view.Name, target.LocalName, expression.ExpressionString, autoAnnotate.ToString(), isFilterExpression.ToString());
		SnippetNavigator target2 = target;
		List<SnippetNavigator> list = new List<SnippetNavigator>();
		Tuple2<List<string>, List<SnippetNavigator>> tuple = new Tuple2<List<string>, List<SnippetNavigator>>(new List<string>(), list);
		Dictionary<AstNode, List<ViewPath>> dictionary = new Dictionary<AstNode, List<ViewPath>>();
		postbackReason = PostbackReason.Default;
		PostbackReason postbackReason2 = PostbackReason.Default;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		Tuple2<List<ParsedXPath>, Dictionary<AstNode, List<ParsedXPath>>> pathRoots = ParsedXPath.GetPathRoots(expression, solution, findExtraSources: true);
		List<ParsedXPath> first = pathRoots.First;
		Dictionary<AstNode, List<ParsedXPath>> second = pathRoots.Second;
		foreach (ParsedXPath item in first)
		{
			bool notAllSourcesAreSimplePaths;
			SnippetsForXPath snippetsForSource = FindSourceInSnippet(item, target, target, second, solution, out notAllSourcesAreSimplePaths);
			if (notAllSourcesAreSimplePaths)
			{
				flag2 = true;
			}
			if (snippetsForSource.ViewPathType != ViewPathType.FullyInSnippet)
			{
				flag = true;
			}
			foreach (SnippetNavigator snippetNavigator in snippetsForSource.SnippetNavigators)
			{
				list.Add(snippetNavigator);
			}
			if (second.ContainsKey(item.ParseTree))
			{
				bool notAllSourcesAreInSnippet;
				bool notAllSourcesAreSimplePaths2;
				Tuple2<SnippetsForXPath, SnippetNavigator> tuple2 = ComputeAdjustedSources(target, item, second, solution, out notAllSourcesAreInSnippet, out notAllSourcesAreSimplePaths2);
				if (notAllSourcesAreInSnippet)
				{
					flag = true;
				}
				if (notAllSourcesAreSimplePaths2)
				{
					flag2 = true;
				}
				snippetsForSource = tuple2.First;
				target2 = tuple2.Second;
			}
			if (!flag && !flag2)
			{
				dictionary[item.ParseTree] = ComputeTargetToSourcePaths(target2, snippetsForSource);
				ULS.SendTraceTag(5825633u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Adding value to sourceToViewPathMap {0} with count {1} ", dictionary[item.ParseTree], dictionary[item.ParseTree].Count);
			}
		}
		ULS.SendTraceTag(5825634u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "After looking into all sources of view {0}  notAllSourcesAreInSnippet: {1} || notAllSourcesAreSimplePaths: {2}", view.Name, flag, flag2);
		if (flag || flag2)
		{
			expressionName = null;
		}
		else
		{
			string expressionStream = null;
			ExpressionGenerationVisitor expressionGenerationVisitor = GenerateExpression(expression.ParseTree, dictionary, expression.NamespaceManager, view, solution, allowSQM: true, allowInnerNodes: false, out expressionName, out expressionStream, isFilterExpression);
			postbackReason2 = expressionGenerationVisitor.PostbackReason;
			if (!expressionGenerationVisitor.SupportedOnClient)
			{
				flag3 = true;
			}
			if (expressionGenerationVisitor.SupportedOnClient)
			{
				foreach (string innerExpression in expressionGenerationVisitor.InnerExpressions)
				{
					tuple.First.Add(innerExpression);
				}
				foreach (SnippetNavigator innerSource in expressionGenerationVisitor.InnerSources)
				{
					list.Add((SnippetNavigator)innerSource.Clone());
				}
				tuple.First.Add(expressionStream);
			}
		}
		if (flag || flag2 || flag3)
		{
			if (flag)
			{
				postbackReason = PostbackReason.NotAllSourcesAreInSnippet;
			}
			else if (flag2)
			{
				postbackReason = PostbackReason.NotAllSourcesAreSimplePaths;
			}
			else
			{
				if (!flag3)
				{
					throw new InvalidOperationException();
				}
				postbackReason = postbackReason2;
			}
			if ((autoAnnotate & AutoAnnotate.Sources) > AutoAnnotate.None)
			{
				foreach (SnippetNavigator item2 in list)
				{
					SnippetElement snippetElement = item2.SnippetElement;
					snippetElement.SetRoundtripModelToRequired(postbackReason, snippetElement.GetAbsoluteXPath().ExpressionString, expression.ExpressionString);
				}
			}
			if ((autoAnnotate & AutoAnnotate.Target) > AutoAnnotate.None)
			{
				target.SnippetElement?.SetRoundtripModelToRequired(PostbackReason.TargetOfUnsupportedExpression, expression.ExpressionString);
			}
			else if ((autoAnnotate & AutoAnnotate.TargetParent) > AutoAnnotate.None)
			{
				SnippetElement parent = target.SnippetElement.Parent;
				parent.SetRoundtripModelToRequired(PostbackReason.TargetParentOfUnsupportedExpression, expression.ExpressionString);
			}
		}
		if (flag || flag2 || flag3)
		{
			tuple.Second = null;
		}
		ULS.SendTraceTag(5825635u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting ViewPathUtils.FindSourcesInSnippetInternal ");
		return tuple;
	}
}
