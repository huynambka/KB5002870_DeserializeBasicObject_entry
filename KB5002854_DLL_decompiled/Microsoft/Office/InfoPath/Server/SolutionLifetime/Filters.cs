using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Filters
{
	private Solution _solution;

	private List<BaseControl> _controlList;

	private View _view;

	private List<SnippetElement> _dependentNodesList;

	private PostbackReason _postbackReason;

	private XmlNamespaceManager _xmlNameSpaceManager;

	private Dictionary<string, ParsedXPath> _sourcesToTargetsMap;

	internal List<BaseControl> ControlList => _controlList;

	internal XmlNamespaceManager XmlNamespaceManager
	{
		get
		{
			return _xmlNameSpaceManager;
		}
		set
		{
			_xmlNameSpaceManager = value;
		}
	}

	internal Filters(Solution solution)
	{
		_solution = solution;
		_controlList = new List<BaseControl>();
		_dependentNodesList = new List<SnippetElement>();
	}

	private ParsedXPath ReplaceRootWithGetDom(ParsedXPath parsedXPath)
	{
		ParsedXPath parsedXPath2 = ParsedXPath.ReplaceRootWithGetDomFunctionCall(parsedXPath, null);
		if (parsedXPath2 != parsedXPath)
		{
			_solution.XPathManager.RegisterXPath(parsedXPath2);
			return parsedXPath2;
		}
		return parsedXPath;
	}

	internal void AnnotateView(Solution solution, View view)
	{
		_solution = solution;
		_view = view;
		foreach (BaseControl control in _controlList)
		{
			string expressionName = string.Empty;
			if (!control.HasFilters)
			{
				continue;
			}
			SnippetNavigator snippetNavigator = null;
			bool isRepeatingTable = false;
			SnippetElement snippetElement = null;
			BaseControl sourceBaseControl = null;
			Tuple2<List<ParsedXPath>, Dictionary<AstNode, List<ParsedXPath>>> pathRoots = ParsedXPath.GetPathRoots(control.FilterExpression, _solution, findExtraSources: true);
			List<ParsedXPath> first = pathRoots.First;
			ParsedXPath parsedXPath = _solution.XPathManager.CreateXPath(control.SnippetElement.GetAbsoluteXPath().ExpressionString, XmlNamespaceManager, ConverterLogId.XPathAnalysisUnsupportedExpression, ConverterLogLocation.Create());
			parsedXPath = ReplaceRootWithGetDom(parsedXPath);
			_sourcesToTargetsMap = Calculations.CalculatedField.MapSourcesToRelativeTargets(_solution, parsedXPath, pathRoots.First, pathRoots.Second);
			if (first != null && first.Count > 0)
			{
				foreach (ParsedXPath item in first)
				{
					string expressionString = null;
					bool useExpressionString = false;
					if (!item.ExpressionString.Equals("."))
					{
						ExtractOutOfContext(control, item, ref expressionString, ref useExpressionString);
						sourceBaseControl = ((!useExpressionString) ? FindElementInExpressionByBindingName(control, item.ExpressionString) : FindElementInExpressionByBindingName(control, expressionString));
						snippetElement = GetParentSnippet(sourceBaseControl);
					}
					else
					{
						ExtractOutOfContext(control, item, ref expressionString, ref useExpressionString);
						sourceBaseControl = ((control.FilterSourceField == null || string.IsNullOrEmpty(control.FilterSourceField.ExpressionString)) ? control : FindElementInExpressionByBindingName(control, control.FilterSourceField.ExpressionString));
						snippetElement = GetParentSnippet(control);
					}
				}
			}
			if (snippetElement == null)
			{
				foreach (BaseControl control2 in _controlList)
				{
					if (control2.SnippetElement.IsBindable && control2.SnippetElement.BindingXPath.ExpressionString == control.FilterSourceField.ExpressionString)
					{
						snippetElement = control2.SnippetElement;
						sourceBaseControl = control2;
					}
				}
			}
			if (snippetElement != null)
			{
				snippetNavigator = _view.Snippet.CreateNavigatorFromSnippetElement(_solution.XPathManager, snippetElement);
			}
			if (snippetNavigator != null)
			{
				ViewPathUtils.FindSourcesInSnippet(view, snippetNavigator, control.FilterExpression, out expressionName, AutoAnnotate.Sources | AutoAnnotate.Target, solution, out _postbackReason, isFilterExpression: true);
			}
			EvaluateForRoundTrip(control, expressionName, isRepeatingTable, sourceBaseControl);
		}
	}

	private void ExtractOutOfContext(BaseControl control, ParsedXPath parsedXpath, ref string expressionString, ref bool useExpressionString)
	{
		GetOutOfContextFieldName(parsedXpath, ref expressionString, ref useExpressionString);
		CreateDependentNodeList(control, useExpressionString ? expressionString : parsedXpath.ExpressionString);
	}

	private static void GetOutOfContextFieldName(ParsedXPath path, ref string expressionString, ref bool useExpressionString)
	{
		if ((path.ExpressionString.Contains(".") || path.ExpressionString.Contains("xdXDocument:get-DOM()")) && path.ExpressionString.Contains("/"))
		{
			int startIndex = path.ExpressionString.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
			expressionString = path.ExpressionString.Substring(startIndex);
			useExpressionString = true;
		}
	}

	private static SnippetElement GetParentSnippet(BaseControl sourceBaseControl)
	{
		if (sourceBaseControl != null && sourceBaseControl.SnippetElement != null && sourceBaseControl.SnippetElement.Parent != null)
		{
			if (sourceBaseControl.SnippetElement.Type == SnippetEntryType.Repeating)
			{
				return sourceBaseControl.SnippetElement.Parent;
			}
			return sourceBaseControl.SnippetElement;
		}
		return null;
	}

	private void CreateDependentNodeList(BaseControl control, string expressionString)
	{
		Dictionary<string, ParsedXPath>.Enumerator sourcesEnumerator = _sourcesToTargetsMap.GetEnumerator();
		if (_sourcesToTargetsMap.Count > 0)
		{
			while (sourcesEnumerator.MoveNext())
			{
				BaseControl baseControl = ControlList.Find((BaseControl match) => match.SnippetElement.BindingXPath.ExpressionString != control.SnippetElement.BindingXPath.ExpressionString && sourcesEnumerator.Current.Key.EndsWith(match.SnippetElement.BindingXPath.ExpressionString));
				if (baseControl != null && !_dependentNodesList.Contains(baseControl.SnippetElement))
				{
					_dependentNodesList.Add(baseControl.SnippetElement);
				}
			}
		}
		else if (!string.IsNullOrEmpty(expressionString) && expressionString != control.SelectSourceField)
		{
			BaseControl baseControl2 = FindElementInExpressionByBindingName(control, expressionString);
			if (baseControl2 != null && baseControl2.SnippetElement != null && !_dependentNodesList.Contains(baseControl2.SnippetElement) && !_dependentNodesList.Contains(baseControl2.SnippetElement))
			{
				_dependentNodesList.Add(baseControl2.SnippetElement);
			}
		}
	}

	private void EvaluateForRoundTrip(BaseControl targetControl, string expressionName, bool isRepeatingTable, BaseControl sourceBaseControl)
	{
		Dictionary<SnippetElement, bool> visitedRepeatingSnippets = new Dictionary<SnippetElement, bool>();
		ViewPath viewPath = null;
		bool flag = false;
		targetControl.SnippetElement.CalulateAndSetRuntimeRoundTripModel();
		sourceBaseControl.SnippetElement.CalulateAndSetRuntimeRoundTripModel();
		viewPath = ViewPathUtils.CreateViewPath(targetControl.SnippetElement, sourceBaseControl.SnippetElement, visitedRepeatingSnippets);
		flag = targetControl.IsFilterAuxDom || targetControl.SnippetElement.RuntimeRoundTripModel == RuntimeRoundTripModel.Required || sourceBaseControl.SnippetElement.RuntimeRoundTripModel == RuntimeRoundTripModel.Required;
		flag = string.IsNullOrEmpty(expressionName) || flag || viewPath.ViewPathSteps.Count == 0;
		FilterDataSourceAction dataAction = new FilterDataSourceAction(viewPath, expressionName, isRepeatingTable, flag, hasFilterRefreshed: false);
		targetControl.SnippetElement.DataActions.Add(DataActionType.Filter, dataAction);
		targetControl.SnippetElement.DataActions.Add(DataActionType.Refresh, new RefreshTargetDataAction());
		List<ParsedXPath> list = new List<ParsedXPath>();
		foreach (SnippetElement dependentNodes in _dependentNodesList)
		{
			if (!IsSnippetInTargetSnippet(targetControl.SnippetElement, dependentNodes))
			{
				dependentNodes.SetRoundtripModelToRequired(PostbackReason.NotAllSourcesAreInSnippet);
				dependentNodes.DataActions.Add(DataActionType.Refresh, new RefreshSourceDataAction(ViewPathUtils.CreateViewPath(dependentNodes, targetControl.SnippetElement, visitedRepeatingSnippets)));
				ParsedXPath item = _solution.XPathManager.CreateXPath(dependentNodes.GetAbsoluteXPath().ExpressionString, XmlNamespaceManager, ConverterLogId.XPathAnalysisUnsupportedExpression, ConverterLogLocation.Create());
				list.Add(item);
			}
		}
		targetControl.HasDependentFields = false;
		if (list != null && list.Count > 0)
		{
			ParsedXPath targetField = _solution.XPathManager.CreateXPath(targetControl.SnippetElement.GetAbsoluteXPath().ExpressionString, XmlNamespaceManager, ConverterLogId.XPathAnalysisUnsupportedExpression, ConverterLogLocation.Create());
			FilterDependentFields filterDependentFields = new FilterDependentFields(_solution, list, targetField, _sourcesToTargetsMap);
			filterDependentFields.Register(targetControl);
			targetControl.HasDependentFields = true;
			targetControl.FilterDependentFields = filterDependentFields;
		}
		_dependentNodesList.Clear();
	}

	internal static bool IsSnippetInTargetSnippet(SnippetElement targetSnippet, SnippetElement dependentSnippet)
	{
		while (dependentSnippet != null)
		{
			if (dependentSnippet != targetSnippet)
			{
				dependentSnippet = dependentSnippet.Parent;
				continue;
			}
			return true;
		}
		return false;
	}

	private BaseControl FindElementInExpressionByBindingName(BaseControl targetControl, string name)
	{
		List<BaseControl>.Enumerator enumerator = _view.Filters.ControlList.GetEnumerator();
		BaseControl baseControl = null;
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.SnippetElement.IsBindable && !string.IsNullOrEmpty(enumerator.Current.SnippetElement.BindingXPath.ExpressionString) && name.EndsWith(enumerator.Current.SnippetElement.BindingXPath.ExpressionString, StringComparison.OrdinalIgnoreCase))
			{
				baseControl = enumerator.Current;
				break;
			}
		}
		if (baseControl == null)
		{
			baseControl = targetControl;
		}
		return baseControl;
	}

	internal static bool EvaluateFilterCondition(XPathNavigator child, SnippetElement currentSnippetElement)
	{
		bool result = false;
		ParsedXPath parsedXPath = null;
		parsedXPath = ((currentSnippetElement.BaseControl.FilterExpression != null || currentSnippetElement.Parent.BaseControl.FilterExpression == null) ? currentSnippetElement.BaseControl.FilterExpression : currentSnippetElement.Parent.BaseControl.FilterExpression);
		XPathExpression expression = parsedXPath.GetExpression(child, ProcessorObject.ExecutionMode.Xsl);
		object obj = null;
		try
		{
			obj = child.Evaluate(expression);
		}
		catch (Microsoft.Office.InfoPath.Server.XPath.XPathException)
		{
			obj = true;
		}
		catch (ArgumentException)
		{
			obj = true;
		}
		try
		{
			if (obj != null && obj.GetType().Name.Equals("Boolean"))
			{
				result = (((bool)obj) ? true : false);
			}
			else if (obj != null)
			{
				string empty = string.Empty;
				if (expression.Expression.StartsWith("(", StringComparison.OrdinalIgnoreCase) && expression.Expression.EndsWith(")", StringComparison.OrdinalIgnoreCase))
				{
					empty = expression.Expression.Substring(1, expression.Expression.Length - 2);
					XmlNamespaceManager namespaceManager = currentSnippetElement.BaseControl.FilterExpression.NamespaceManager;
					XPathNavigator xPathNavigator = child.SelectSingleNode(empty, namespaceManager);
					result = xPathNavigator != null;
				}
			}
			else
			{
				ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1831953270u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, ex3.ToString());
			throw;
		}
		return result;
	}

	internal static string ParseRepeatingControlFilter(string filterExpression)
	{
		filterExpression = filterExpression.Trim();
		int length = filterExpression.Length;
		int num = 0;
		int num2 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		while (num < length)
		{
			char c = filterExpression[num];
			num++;
			switch (c)
			{
			case '"':
				stringBuilder.Append(c);
				flag = !flag;
				continue;
			case '(':
				if (!flag)
				{
					stringBuilder.Append(c);
					num2++;
					continue;
				}
				break;
			}
			if (c == ')' && !flag)
			{
				stringBuilder.Append(c);
				num2--;
				continue;
			}
			stringBuilder.Append(c);
			if (num2 == 0)
			{
				break;
			}
		}
		return stringBuilder.ToString();
	}
}
