using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Calculations : ISolutionComponent, IBinarySerializable
{
	internal enum RefreshType
	{
		OnInit,
		OnChange
	}

	internal sealed class CalculatedField : IBinarySerializable
	{
		private int _index;

		private int _calculationCount;

		private ParsedXPath _target;

		private ParsedXPath _expression;

		private RefreshType _refresh;

		private List<ParsedXPath> _sources;

		private Dictionary<string, ParsedXPath> _sourcesToTargetsMap;

		private bool _runtimeEvaluationNeeded;

		internal ParsedXPath Target => _target;

		internal ParsedXPath Expression => _expression;

		internal RefreshType Refresh => _refresh;

		internal bool RequiresRuntimEvaluation
		{
			get
			{
				return _runtimeEvaluationNeeded;
			}
			set
			{
				_runtimeEvaluationNeeded = value;
			}
		}

		internal CalculatedField(ParsedXPath target, ParsedXPath expression, RefreshType refresh, List<ParsedXPath> sources, Dictionary<string, ParsedXPath> sourcesToTargetsMap)
		{
			_target = target;
			_expression = expression;
			_refresh = refresh;
			_sources = sources;
			_sourcesToTargetsMap = sourcesToTargetsMap;
		}

		internal CalculatedField(Solution solution, EnhancedBinaryReader reader)
		{
			Deserialize(reader, solution);
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _target);
			ParsedXPath.SerializationHelper.Serialize(writer, _expression);
			writer.Write((int)_refresh);
			writer.WriteObjectList(_sources, ParsedXPath.SerializationHelper.Serialize);
			writer.WriteObjectMap(_sourcesToTargetsMap, delegate(EnhancedBinaryWriter innerWriter, string item)
			{
				innerWriter.WriteStringOrNull(item);
			}, ParsedXPath.SerializationHelper.Serialize);
		}

		private void Deserialize(EnhancedBinaryReader reader, Solution solution)
		{
			ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
			_target = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
			_expression = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
			_refresh = (RefreshType)reader.ReadInt32();
			_sources = new List<ParsedXPath>();
			reader.ReadObjectList(_sources, serializationHelper.Deserialize);
			_sourcesToTargetsMap = new Dictionary<string, ParsedXPath>(StringComparer.Ordinal);
			reader.ReadObjectMap(_sourcesToTargetsMap, delegate(EnhancedBinaryReader innerReader, out string item)
			{
				item = innerReader.ReadStringOrNull();
			}, serializationHelper.Deserialize);
		}

		internal void SetCalculationIndex(int calculationCount, int index)
		{
			_calculationCount = calculationCount;
			_index = index;
		}

		internal static string ConvertExecutionResultToString(object result)
		{
			string result2 = string.Empty;
			if (result is XPathNodeIterator xPathNodeIterator)
			{
				if (xPathNodeIterator.MoveNext())
				{
					XPathNavigator current = xPathNodeIterator.Current;
					result2 = current.Value;
					if (current.MoveToFirstChild() && current.NamespaceURI == "http://www.w3.org/1999/xhtml" && current is InfoPathXPathNavigator infoPathXPathNavigator)
					{
						StringBuilder stringBuilder = new StringBuilder();
						using (new InfoPathXmlDocument.InternalBehaviorPermitted(infoPathXPathNavigator.OwningDocument, permitInternalBehavior: true))
						{
							RichTextBox.GenerateUnformattedString(((IHasXmlNode)infoPathXPathNavigator).GetNode(), stringBuilder);
						}
						result2 = stringBuilder.ToString();
					}
				}
			}
			else
			{
				result2 = ((result is bool) ? (((bool)result) ? "true" : "false") : ((!(result is double num)) ? result.ToString() : num.ToString(CultureInfo.InvariantCulture)));
			}
			return result2;
		}

		internal void EvaluateExpression(Document document, XPathNavigator currentTarget)
		{
			if (document.CalculationsState.ExceededMaximumStackDepth)
			{
				if (!document.CalculationsState.AddedWarning)
				{
					Monitoring.LogEventTag(1831941754u, MonitoringEvent.IpfsCalculationsExceededStackDepth, document.Solution);
					document.UserMessages.AddWarningMessage(UserMessages.GenericWarningMessage, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataActionsMaxDepthExceeded));
					document.CalculationsState.AddedWarning = true;
				}
				return;
			}
			XPathExpression expression = _expression.GetExpression(currentTarget, ProcessorObject.ExecutionMode.Calculations);
			object result = currentTarget.Evaluate(expression);
			string text = ConvertExecutionResultToString(result);
			if (currentTarget.Value != text)
			{
				document.CalculationsState.CurrentStackDepth++;
				EventChange.SetValue(currentTarget, text);
				document.CalculationsState.CurrentStackDepth--;
			}
		}

		internal void FindTargets(object sender, XmlEventArgs xmlEventArgs)
		{
			XPathNavigator xPathNavigator = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
			Document document = ((IXmlEventArgsInternal)xmlEventArgs).Document;
			if (document.CalculationsState.ExceededMaximumStackDepth)
			{
				Monitoring.LogEventTag(1831941936u, MonitoringEvent.IpfsCalculationsExceededStackDepth, document.Solution);
			}
			else
			{
				if (xmlEventArgs.UndoRedo || _refresh == RefreshType.OnInit)
				{
					return;
				}
				if (!_sourcesToTargetsMap.TryGetValue(xmlEventArgs.Match.Expression, out var value))
				{
					value = _target;
				}
				List<XPathNavigator> liveTargets = document.CalculationsState.GetLiveTargets(_calculationCount, _index);
				XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(value.ExpressionClone);
				foreach (XPathNavigator item in xPathNodeIterator)
				{
					liveTargets.Add(item.Clone());
				}
			}
		}

		internal void Calculate(object sender, XmlEventArgs xmlEventArgs)
		{
			Document document = ((IXmlEventArgsInternal)xmlEventArgs).Document;
			List<XPathNavigator> liveTargets = document.CalculationsState.GetLiveTargets(_calculationCount, _index);
			List<XPathNavigator> list = new List<XPathNavigator>(liveTargets);
			int num = 0;
			document.StopWatch.Resume();
			using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("CalculatedField", "Calculate");
			try
			{
				while (num < list.Count)
				{
					if (document.StopWatch.ElapsedMilliseconds > document.CalculationTimeoutMs)
					{
						Exception ex = new InfoPathLocalizedException(InfoPathResourceManager.Ids.DataActionsTimeoutExceeded);
						Monitoring.LogEventTag(4019607u, MonitoringEvent.IpfsCalculationsExceededStackDepth, document.Solution, document.CalculationTimeoutMs.ToString(CultureInfo.InvariantCulture), document.Solution.Information.Name.ToString());
						ULS.SendTraceTag(3981635u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Expression evaluation timeout ({0}ms) exceeded, closing form {1}.", document.CalculationTimeoutMs, document.Solution.Information.Name);
						requestMonitoredScope.SetErrorDetails(ex);
						throw ex;
					}
					EvaluateExpression(document, list[num++]);
				}
				liveTargets.Clear();
			}
			finally
			{
				document.StopWatch.Pause();
			}
		}

		internal void CalculateTarget(object sender, XmlEventArgs xmlEventArgs)
		{
			XPathNavigator currentTarget = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
			Document document = ((IXmlEventArgsInternal)xmlEventArgs).Document;
			if (document.CalculationsState.ExceededMaximumStackDepth)
			{
				Monitoring.LogEventTag(1831941938u, MonitoringEvent.IpfsCalculationsExceededStackDepth, document.Solution);
			}
			else if (!xmlEventArgs.UndoRedo && ShouldRunCalculation(xmlEventArgs, document))
			{
				XPathNavigator nav = (XPathNavigator)sender;
				if (!XPathNavigatorHost.UnWrap(xmlEventArgs.Site).IsDescendant(nav))
				{
					EvaluateExpression(document, currentTarget);
				}
			}
		}

		private bool ShouldRunCalculation(XmlEventArgs xmlEventArgs, Document document)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected I4, but got Unknown
			XmlOperation operation = xmlEventArgs.Operation;
			switch ((int)operation)
			{
			case 0:
				if (_refresh == RefreshType.OnInit && !document.OnInitCalculationsAllowed)
				{
					return false;
				}
				foreach (ParsedXPath source in _sources)
				{
					string domName = source.DomName;
					if (!string.IsNullOrEmpty(domName) && document.Solution.DataObjects.ContainsKey(domName))
					{
						DataObject dataObject = document.Solution.DataObjects[domName];
						if (dataObject != null && !dataObject.InitOnLoad)
						{
							return false;
						}
					}
				}
				if (!document.New)
				{
					if (_refresh == RefreshType.OnChange)
					{
						return _sources.Count > 0;
					}
					return false;
				}
				return true;
			case 1:
				if (_refresh != RefreshType.OnChange)
				{
					return document.OnInitCalculationsAllowed;
				}
				return true;
			default:
				return false;
			}
		}

		internal void Register(Solution solution)
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected O, but got Unknown
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Expected O, but got Unknown
			string dom = ParsedXPath.GetDom(_target, shouldNotBeRelative: true);
			((XmlEvent)solution.DataObjects[dom].InternalXmlEventsManagerAfter[_target.Token]).Changed += new XmlChangedEventHandler(CalculateTarget);
			foreach (ParsedXPath source in _sources)
			{
				string dom2 = ParsedXPath.GetDom(source, shouldNotBeRelative: true);
				solution.DataObjects[dom2].InternalXmlEventsManagerBefore[source.Token].ChangingInternal += new XmlChangedEventHandler(FindTargets);
				((XmlEvent)solution.DataObjects[dom2].InternalXmlEventsManagerAfter[source.Token]).Changed += new XmlChangedEventHandler(Calculate);
			}
		}

		internal static Dictionary<string, ParsedXPath> MapSourcesToRelativeTargets(Solution solution, ParsedXPath targetXPath, List<ParsedXPath> relativeSources, Dictionary<AstNode, List<ParsedXPath>> filterContexts)
		{
			Dictionary<string, ParsedXPath> dictionary = new Dictionary<string, ParsedXPath>(StringComparer.Ordinal);
			if (ViewPathUtils.CheckXPathType(targetXPath, solution) == XPathType.Simple)
			{
				string domName;
				SchemaNavigator schemaNavigator = GetSchemaNavigator(solution, targetXPath, out domName);
				SchemaProcessorObject schemaProcessorObject = new SchemaProcessorObject(solution, targetXPath.NamespaceManager, (NameTable)targetXPath.NamespaceManager.NameTable);
				XPathExpression xPathExpression = schemaNavigator.Compile(targetXPath.ExpressionString);
				schemaProcessorObject.Current = schemaNavigator;
				xPathExpression.SetContext(schemaProcessorObject);
				XPathNodeIterator xPathNodeIterator = schemaNavigator.Select(xPathExpression);
				if (xPathNodeIterator.Count == 1)
				{
					xPathNodeIterator.MoveNext();
					SchemaNavigator schemaNavigator2 = (schemaProcessorObject.Current = (SchemaNavigator)xPathNodeIterator.Current);
					if (schemaNavigator2.IsNavigationAbortedBecauseOfRecursion)
					{
						return dictionary;
					}
					List<Stack<ParsedXPath>> relativePathStack = ViewPathUtils.GetRelativePathStack(relativeSources, filterContexts);
					foreach (Stack<ParsedXPath> item in relativePathStack)
					{
						ParsedXPath parsedXPath = null;
						SchemaNavigator schemaNavigator4 = schemaNavigator2;
						foreach (ParsedXPath item2 in item)
						{
							parsedXPath = item2;
							if (ViewPathUtils.CheckXPathType(item2, solution) != XPathType.Simple)
							{
								schemaNavigator4 = null;
								break;
							}
							if (!(item2.DomName == domName) && (!string.IsNullOrEmpty(item2.DomName) || !string.IsNullOrEmpty(domName)))
							{
								schemaNavigator4 = null;
								break;
							}
							XPathExpression xPathExpression2 = schemaNavigator4.Compile(item2.ExpressionString);
							xPathExpression2.SetContext(schemaProcessorObject);
							XPathNodeIterator xPathNodeIterator2 = schemaNavigator4.Select(xPathExpression2);
							if (xPathNodeIterator2.Count != 1)
							{
								schemaNavigator4 = null;
								break;
							}
							xPathNodeIterator2.MoveNext();
							schemaNavigator4 = (SchemaNavigator)xPathNodeIterator2.Current;
						}
						if (schemaNavigator4 == null)
						{
							dictionary.Clear();
							return dictionary;
						}
						ParsedXPath parsedXPath2 = ((!parsedXPath.IsAbsolutePathExprRespectsCurrent) ? schemaNavigator4.ComputeRelativeXPathToTarget(schemaNavigator2, solution.XPathManager) : schemaNavigator2.ComputeSimpleXPathToRoot(solution.XPathManager, allowGetDom: false));
						ParsedXPath parsedXPath3 = schemaNavigator4.ComputeSimpleXPathToRoot(solution.XPathManager, allowGetDom: false);
						string expressionString = parsedXPath3.ExpressionString;
						if (!dictionary.TryGetValue(expressionString, out var value))
						{
							dictionary.Add(expressionString, parsedXPath2);
						}
						else if (!value.Equals(parsedXPath2))
						{
							dictionary.Clear();
							return dictionary;
						}
					}
				}
			}
			return dictionary;
		}

		private static SchemaNavigator GetSchemaNavigator(Solution solution, ParsedXPath parsedXPath, out string domName)
		{
			domName = parsedXPath.DomName;
			if (domName == null)
			{
				domName = string.Empty;
				return (SchemaNavigator)((IXPathNavigable)solution.SchemaValidation).CreateNavigator();
			}
			if (domName.Length == 0)
			{
				return (SchemaNavigator)((IXPathNavigable)solution.SchemaValidation).CreateNavigator();
			}
			if (!solution.DataObjects.TryGetValue(domName, out var value))
			{
				solution.ConverterLog.Add(ConverterLogId.XmlEventGetDomNotFound, ConverterLogLocation.NoInformation());
			}
			return (SchemaNavigator)value.CreateNavigator();
		}
	}

	private Solution _solution;

	private bool _treatBlankValueAsZero;

	private CalculatedField[] _calculations;

	internal CalculatedField[] Fields => _calculations;

	internal bool TreatBlankValueAsZero => _treatBlankValueAsZero;

	internal Calculations(Solution solution)
	{
		_solution = solution;
		_treatBlankValueAsZero = true;
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		List<CalculatedField> list = new List<CalculatedField>();
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("xsf:calculations", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			string attribute = xPathNavigator.GetAttribute("treatBlankValueAsZero", string.Empty);
			if (attribute != null && attribute == "no")
			{
				_treatBlankValueAsZero = false;
			}
			foreach (XPathNavigator item in xPathNavigator.Select("xsf:calculatedField", solutionNamespaceManager))
			{
				RefreshType refreshType = RefreshType.OnInit;
				string attribute2 = item.GetAttribute("target", string.Empty);
				string attribute3 = item.GetAttribute("expression", string.Empty);
				refreshType = item.GetAttribute("refresh", string.Empty) switch
				{
					"onInit" => RefreshType.OnInit, 
					"onChange" => RefreshType.OnChange, 
					_ => RefreshType.OnInit, 
				};
				XmlNamespaceManager namespaceManagerFromNavigator = XPathManager.GetNamespaceManagerFromNavigator(item);
				ParsedXPath parsedXPath = _solution.XPathManager.CreateXPath(attribute2, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedCalculations, ConverterLogLocation.Manifest(item));
				if (!parsedXPath.IsAbsolutePathExpr)
				{
					_solution.ConverterLog.Add(ConverterLogId.ConverterXPathParsingFailedCalculations, ConverterLogLocation.Manifest(item), parsedXPath.ExpressionString);
				}
				ParsedXPath expression = _solution.XPathManager.CreateXPath(attribute3, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedCalculations, ConverterLogLocation.Manifest(item));
				List<ParsedXPath> expressionDependencies = ParsedXPath.GetExpressionDependencies(parsedXPath, expression, _solution);
				foreach (ParsedXPath item2 in expressionDependencies)
				{
					_solution.XPathManager.RegisterXPath(item2);
				}
				Tuple2<List<ParsedXPath>, Dictionary<AstNode, List<ParsedXPath>>> pathRoots = ParsedXPath.GetPathRoots(expression, _solution, findExtraSources: false);
				ParsedXPath parsedXPath2 = ReplaceRootWithGetDom(parsedXPath);
				Dictionary<string, ParsedXPath> sourcesToTargetsMap = CalculatedField.MapSourcesToRelativeTargets(_solution, parsedXPath2, pathRoots.First, pathRoots.Second);
				CalculatedField calculatedField = new CalculatedField(parsedXPath2, expression, refreshType, expressionDependencies, sourcesToTargetsMap);
				list.Add(calculatedField);
				calculatedField.Register(_solution);
			}
		}
		_calculations = list.ToArray();
		for (int i = 0; i < _calculations.Length; i++)
		{
			_calculations[i].SetCalculationIndex(_calculations.Length, i);
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_treatBlankValueAsZero);
		writer.WriteObjectArray(_calculations);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_treatBlankValueAsZero = reader.ReadBoolean();
		_calculations = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out CalculatedField newObject)
		{
			newObject = new CalculatedField(_solution, innerReader);
			newObject.Register(_solution);
		});
		for (int num = 0; num < _calculations.Length; num++)
		{
			_calculations[num].SetCalculationIndex(_calculations.Length, num);
		}
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		bool result = true;
		CalculatedField[] calculations = _calculations;
		foreach (CalculatedField calculatedField in calculations)
		{
			if (!calculatedField.Expression.IsImmutable || !calculatedField.Target.IsImmutable || calculatedField.RequiresRuntimEvaluation)
			{
				result = false;
			}
		}
		return result;
	}

	internal void AnnotateView(View view)
	{
		ULS.SendTraceTag(5825562u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering Calculations.AnnotateView called for view {0} ", view.Name);
		SnippetNavigator snippetNavigator = view.Snippet.CreateNavigator(_solution.XPathManager);
		Dictionary<SnippetElement, bool> emptyVisitedSnippetElements = new Dictionary<SnippetElement, bool>();
		foreach (BaseControl calculatedControl in view.ConverterData.CalculatedControls)
		{
			calculatedControl.RegisterForClientSideCalculations(view, snippetNavigator, emptyVisitedSnippetElements);
		}
		ULS.SendTraceTag(5825563u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Processing each expression in _calculations of count {0} ", _calculations.Length);
		CalculatedField[] calculations = _calculations;
		foreach (CalculatedField calculatedField in calculations)
		{
			List<SnippetNavigator> list = ViewPathUtils.FindTargetInSnippet(view, calculatedField.Target, calculatedField.Expression, AutoAnnotate.Sources | AutoAnnotate.TargetParent, _solution);
			if (list != null)
			{
				ULS.SendTraceTag(5825564u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Processing targetSnippets of length {0} ", list.Count);
				foreach (SnippetNavigator item in UniqueSnippets(list))
				{
					SnippetElement snippetElement = item.SnippetElement;
					string expressionName;
					PostbackReason postbackReason;
					List<SnippetNavigator> list2 = ViewPathUtils.FindSourcesInSnippet(view, item, calculatedField.Expression, out expressionName, AutoAnnotate.Sources | AutoAnnotate.TargetParent, _solution, out postbackReason, isFilterExpression: false);
					CustomControls.DetectCustomControlInExpression(calculatedField.Expression, snippetElement, _solution);
					if (list2 == null)
					{
						continue;
					}
					snippetElement.DataActions.Add(DataActionType.Calculations, new CalculationTargetDataAction(expressionName));
					if (calculatedField.Refresh == RefreshType.OnInit)
					{
						continue;
					}
					foreach (SnippetNavigator item2 in UniqueSnippets(list2))
					{
						SnippetElement snippetElement2 = item2.SnippetElement;
						snippetElement2.CalulateAndSetRuntimeRoundTripModel();
						calculatedField.RequiresRuntimEvaluation = snippetElement2.RuntimeRoundTripModel == RuntimeRoundTripModel.MaybeNeeded;
						snippetElement2.DataActions.Add(DataActionType.Calculations, new CalculationSourceDataAction(ViewPathUtils.CreateViewPath(snippetElement2, item.SnippetElement, item2.VisitedRepeatingSnippets), expressionName));
					}
				}
			}
			else
			{
				ULS.SendTraceTag(5825565u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Calculations.AnnotateView TargetSnippets null for calculatedField {0} in _calculations for view {1} ", calculatedField.Expression, view.Name);
			}
		}
		ULS.SendTraceTag(5825566u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting Calculations.AnnotateView");
	}

	private static IEnumerable<SnippetNavigator> UniqueSnippets(List<SnippetNavigator> source)
	{
		Dictionary<int, int> usedSources = new Dictionary<int, int>();
		foreach (SnippetNavigator sourceSnippetNavigator in source)
		{
			SnippetElement sourceSnippetElement = sourceSnippetNavigator.SnippetElement;
			if (!usedSources.ContainsKey(sourceSnippetElement.SerializedId))
			{
				usedSources.Add(sourceSnippetElement.SerializedId, 0);
				yield return sourceSnippetNavigator;
			}
		}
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
}
