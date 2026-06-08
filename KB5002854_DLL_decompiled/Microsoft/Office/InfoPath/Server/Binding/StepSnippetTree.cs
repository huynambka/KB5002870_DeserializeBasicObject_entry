using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class StepSnippetTree
{
	private class InsertionState
	{
		internal List<AstNode> AstNodes;

		internal SnippetElement SnippetElement;

		internal StepSnippetElement StepSnippetElement;

		internal SchemaNavigator SchemaNavigator;

		internal InsertionState(List<AstNode> astNodes, SnippetElement snippetElement, StepSnippetElement stepSnippetElement, SchemaNavigator schemaNavigator)
		{
			AstNodes = astNodes;
			SnippetElement = snippetElement;
			StepSnippetElement = stepSnippetElement;
			SchemaNavigator = schemaNavigator;
		}
	}

	private RootStepSnippetElement _rootStepSnippetElement;

	private Solution _solution;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	private InsertionState _currentState;

	private Stack<InsertionState> _stateStack;

	private StepSnippetElement _lastAddedStepSnippetElement;

	private StepSnippetElement _currentDomRoot;

	private bool _isReadOnly;

	internal RootStepSnippetElement Root
	{
		get
		{
			return _rootStepSnippetElement;
		}
		set
		{
			_rootStepSnippetElement = value;
		}
	}

	internal StepSnippetElement LastAddedStepSnippetElement => _lastAddedStepSnippetElement;

	internal StepSnippetTree(Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, SchemaNavigator mainDomSchemaNavigator)
	{
		_solution = solution;
		_view = view;
		_rootStepSnippetElement = new RootStepSnippetElement(solution, mainDomSchemaNavigator);
		_stateStack = new Stack<InsertionState>();
	}

	internal void SetReadOnly()
	{
		_isReadOnly = true;
	}

	internal void ClearLastAddedStepSnippetElement()
	{
		_lastAddedStepSnippetElement = null;
	}

	private int RecursivelyAnnotateForMultipleBinding(SnippetElement snippetElement, bool skipRoot)
	{
		int num = 0;
		if (snippetElement.Type == SnippetEntryType.CollectionItem && !skipRoot)
		{
			num += snippetElement.SetRoundtripModelToRequired(PostbackReason.MultipleBinding, true, true, MarkForPostbackMode.SelfOnly, true, num);
		}
		foreach (SnippetElement childSnippetElement in snippetElement.ChildSnippetElements)
		{
			num += RecursivelyAnnotateForMultipleBinding(childSnippetElement, skipRoot: false);
		}
		return num;
	}

	private void AnnotateForMultipleBinding(SnippetElement snippetElement, bool isBoundToRoot)
	{
		int num = 0;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819959602u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering annotating snippet subtree (multiple binding). FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			num += RecursivelyAnnotateForMultipleBinding(snippetElement, skipRoot: true);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1819959603u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving annotating snippet subtree (multiple binding). FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
		if (isBoundToRoot)
		{
			snippetElement.SetRoundtripModelToRequired(PostbackReason.MultipleBindingSectionRoot, num);
		}
		else if (snippetElement.Type == SnippetEntryType.Single)
		{
			if (snippetElement.Parent.BaseControl.CanBeMarkedForPostback)
			{
				snippetElement.Parent.SetRoundtripModelToRequired(PostbackReason.MultipleBindingParent, num, snippetElement.GetAbsoluteXPath().ExpressionString);
			}
			else
			{
				snippetElement.Parent.SetRoundtripModelToRequired(PostbackReason.MultipleBindingSectionChildren, num);
			}
		}
		else if (snippetElement.BaseControl.CanBeMarkedForPostback)
		{
			snippetElement.SetRoundtripModelToRequired(PostbackReason.MultipleBinding, num, snippetElement.GetAbsoluteXPath().ExpressionString);
		}
		else
		{
			snippetElement.SetRoundtripModelToRequired(PostbackReason.MultipleBindingSection, num);
		}
	}

	private void RecursivelyAnnotateSnippetSubtreeForRoundtrip(SnippetElement snippetElement, bool isRoot, PostbackReason postbackReason, params string[] resourceParameters)
	{
		snippetElement.SetRoundtripModelToRequired(postbackReason, isRoot, isRoot, isRoot ? MarkForPostbackMode.AncestorsAndSelf : MarkForPostbackMode.SelfOnly, useGenericWarning: false, 0, resourceParameters);
		foreach (SnippetElement childSnippetElement in snippetElement.ChildSnippetElements)
		{
			RecursivelyAnnotateSnippetSubtreeForRoundtrip(childSnippetElement, isRoot: false, postbackReason, resourceParameters);
		}
	}

	private void AnnotateSnippetSubtreeForRoundtrip(SnippetElement snippetElement, PostbackReason postbackReason, params string[] resourceParameters)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819959604u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering annotating snippet subtree. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			RecursivelyAnnotateSnippetSubtreeForRoundtrip(snippetElement, isRoot: true, postbackReason, resourceParameters);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1819959605u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving annotating snippet subtree. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
		ParsedXPath absoluteXPath = snippetElement.GetAbsoluteXPath();
		_view.ConverterData.UnprocessedSnippets.Add(snippetElement, value: true);
		if (absoluteXPath == null)
		{
			return;
		}
		SnippetNavigator snippetNavigator = _view.Snippet.CreateNavigator(_solution.XPathManager);
		SchemaNavigator outSchemaNavigator;
		XPathNodeIterator schemaTypesForXPath = ViewPathUtils.GetSchemaTypesForXPath(snippetNavigator, snippetNavigator, absoluteXPath, _solution, out outSchemaNavigator);
		foreach (SchemaNavigator item2 in schemaTypesForXPath)
		{
			ParsedXPath item = item2.ComputeSimpleXPathToRoot(_solution.XPathManager);
			_view.ConverterData.UnprocessedRoots.Add(item);
		}
	}

	private static SchemaNavigator SelectStep(SchemaNavigator currentNavigator, Axis step, IXmlNamespaceResolver resolver)
	{
		string xpath = XPathPrintVisitor.PrintSingleAxis(step);
		return (SchemaNavigator)currentNavigator.SelectSingleNode(xpath, resolver);
	}

	internal void AddSnippetElement(SnippetElement snippetElement, StepSnippetElement stepSnippetElement, SchemaNavigator schemaNavigator)
	{
		if (!_isReadOnly && snippetElement.Type != SnippetEntryType.Unbindable && (snippetElement.BindingXPath != null || snippetElement.ItemBindingXPath != null))
		{
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.ViewXPath, 0);
			ParsedXPath parsedXPath;
			if (snippetElement.Type == SnippetEntryType.VirtualCollection)
			{
				parsedXPath = schemaNavigator.ComputeSimpleXPathToRoot(_solution.XPathManager);
			}
			else
			{
				ParsedXPath xPath = ((snippetElement.ItemBindingXPath == null) ? snippetElement.BindingXPath : snippetElement.ItemBindingXPath);
				parsedXPath = ParsedXPath.Combine(schemaNavigator.ComputeSimpleXPathToRoot(_solution.XPathManager), xPath);
			}
			_stateStack.Push(_currentState);
			_currentState = new InsertionState(parsedXPath.GetXPathSteps(), snippetElement, stepSnippetElement, schemaNavigator);
			IterativelyAddSnippetElement();
			_stateStack.Pop();
		}
	}

	private bool ValidateAxis(Axis axis)
	{
		PostbackReason postbackReason = PostbackReason.Default;
		switch (axis.TypeOfAxis)
		{
		case Axis.AxisType.Attribute:
		case Axis.AxisType.Child:
			if ((axis.NodeType != Microsoft.Office.InfoPath.Server.XPath.XPathNodeType.Element && axis.NodeType != Microsoft.Office.InfoPath.Server.XPath.XPathNodeType.Attribute) || axis.Name.Length <= 0)
			{
				if (axis.NodeType != Microsoft.Office.InfoPath.Server.XPath.XPathNodeType.Element && axis.NodeType != Microsoft.Office.InfoPath.Server.XPath.XPathNodeType.Attribute)
				{
					AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.ChildAxisIsNotElement, axis.Type.ToString());
				}
				else
				{
					AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.ChildOrAttributeAxisHasEmptyName, axis.Type.ToString());
				}
				return false;
			}
			break;
		case Axis.AxisType.Self:
			if (axis.NodeType != Microsoft.Office.InfoPath.Server.XPath.XPathNodeType.All)
			{
				AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.SelfIsNotAll);
				return false;
			}
			break;
		case Axis.AxisType.Parent:
			if (axis.NodeType != Microsoft.Office.InfoPath.Server.XPath.XPathNodeType.All)
			{
				AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.ParentIsNotAll);
				return false;
			}
			break;
		case Axis.AxisType.Ancestor:
			postbackReason = PostbackReason.UnsupportedAxisAncestor;
			goto default;
		case Axis.AxisType.AncestorOrSelf:
			postbackReason = PostbackReason.UnsupportedAxisAncestorOrSelf;
			goto default;
		case Axis.AxisType.Descendant:
			postbackReason = PostbackReason.UnsupportedAxisDescendant;
			goto default;
		case Axis.AxisType.DescendantOrSelf:
			postbackReason = PostbackReason.UnsupportedAxisDescendantOrSelf;
			goto default;
		case Axis.AxisType.Following:
			postbackReason = PostbackReason.UnsupportedAxisFollowing;
			goto default;
		case Axis.AxisType.FollowingSibling:
			postbackReason = PostbackReason.UnsupportedAxisFollowingSibling;
			goto default;
		case Axis.AxisType.Namespace:
			postbackReason = PostbackReason.UnsupportedAxisNamespace;
			goto default;
		case Axis.AxisType.Preceding:
			postbackReason = PostbackReason.UnsupportedAxisPreceding;
			goto default;
		case Axis.AxisType.PrecedingSibling:
			postbackReason = PostbackReason.UnsupportedAxisPrecedingSibling;
			goto default;
		default:
			postbackReason = PostbackReason.UnsupportedAxisNone;
			AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, postbackReason, axis.Type.ToString());
			return false;
		}
		return true;
	}

	private bool ValidateAstNode(AstNode astNode, out SchemaNavigator childSchemaType)
	{
		childSchemaType = null;
		switch (astNode.Type)
		{
		case AstNode.AstType.Axis:
		{
			Axis axis = (Axis)astNode;
			if (!ValidateAxis(axis))
			{
				return false;
			}
			childSchemaType = SelectStep(_currentState.SchemaNavigator, axis, _currentState.SnippetElement.BindingXPath.NamespaceManager);
			if (childSchemaType == null)
			{
				AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.NoSchemaType);
				return false;
			}
			break;
		}
		case AstNode.AstType.ConstantOperand:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.ViewXPath, 20);
			goto default;
		case AstNode.AstType.Filter:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.ViewXPath, 21);
			goto default;
		case AstNode.AstType.Group:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.ViewXPath, 23);
			goto default;
		case AstNode.AstType.Operator:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.ViewXPath, 24);
			goto default;
		case AstNode.AstType.Variable:
			_solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(XPathAnalysisSQMData.AnalysisType.ViewXPath, 25);
			goto default;
		default:
			AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.UnsupportedAstNode);
			return false;
		case AstNode.AstType.Function:
		case AstNode.AstType.Root:
			break;
		}
		return true;
	}

	private void HandleChildOrAttributeAxis(Axis axis, bool isLastStep, SchemaNavigator childSchemaType)
	{
		if (!isLastStep)
		{
			StepSnippetElement stepSnippetElement = null;
			foreach (StepSnippetElement childStepSnippetElement in _currentState.StepSnippetElement.ChildStepSnippetElements)
			{
				Axis axis2 = (Axis)childStepSnippetElement.XPathStep;
				if (axis.Prefix == axis2.Prefix && axis.Name == axis2.Name)
				{
					stepSnippetElement = childStepSnippetElement;
					break;
				}
			}
			if (stepSnippetElement == null)
			{
				stepSnippetElement = (_lastAddedStepSnippetElement = new StepSnippetElement(_currentState.StepSnippetElement, _currentState.StepSnippetElement.ChildStepSnippetElements.Count, axis, null, childSchemaType));
				_currentState.StepSnippetElement.ChildStepSnippetElements.Add(stepSnippetElement);
			}
			_currentState.StepSnippetElement = stepSnippetElement;
			_currentState.SchemaNavigator = stepSnippetElement.SchemaType;
			return;
		}
		StepSnippetElement stepSnippetElement2 = null;
		StepSnippetElement stepSnippetElement3 = null;
		StepSnippetElement stepSnippetElement4 = null;
		foreach (StepSnippetElement childStepSnippetElement2 in _currentState.StepSnippetElement.ChildStepSnippetElements)
		{
			Axis axis3 = (Axis)childStepSnippetElement2.XPathStep;
			if (axis.Prefix == axis3.Prefix && axis.Name == axis3.Name)
			{
				if (childStepSnippetElement2.SnippetElement != null)
				{
					if (stepSnippetElement3 == null && MultiplyBoundNonVirtual(childStepSnippetElement2.SnippetElement, _currentState.SnippetElement))
					{
						stepSnippetElement3 = childStepSnippetElement2;
					}
				}
				else if (stepSnippetElement2 == null)
				{
					stepSnippetElement2 = childStepSnippetElement2;
				}
			}
			if (stepSnippetElement2 != null && stepSnippetElement3 != null)
			{
				break;
			}
		}
		bool flag = _currentState.SnippetElement.Type != SnippetEntryType.Repeating && _currentState.SnippetElement.Type != SnippetEntryType.VirtualCollection && _currentState.SnippetElement.Type != SnippetEntryType.SingleCollection;
		if (flag)
		{
			flag = _currentState.SnippetElement.BaseControl.MapControl;
		}
		if (stepSnippetElement2 == null)
		{
			stepSnippetElement4 = new StepSnippetElement(_currentState.StepSnippetElement, _currentState.StepSnippetElement.ChildStepSnippetElements.Count, axis, flag ? _currentState.SnippetElement : null, childSchemaType);
			_currentState.StepSnippetElement.ChildStepSnippetElements.Add(stepSnippetElement4);
		}
		else
		{
			stepSnippetElement4 = stepSnippetElement2;
			_currentState.SnippetElement.SchemaType = childSchemaType;
			if (flag)
			{
				stepSnippetElement4.SnippetElement = _currentState.SnippetElement;
			}
		}
		if (flag && stepSnippetElement3 != null && !(stepSnippetElement3.SnippetElement.BaseControl is ViewContainer))
		{
			if (stepSnippetElement3.SnippetElement.MultipleBindingClass == -1)
			{
				stepSnippetElement3.SnippetElement.MultipleBindingClass = _view.ConverterData.CurrentMultipleBindingClassId++;
			}
			stepSnippetElement4.SnippetElement.MultipleBindingClass = stepSnippetElement3.SnippetElement.MultipleBindingClass;
		}
		_lastAddedStepSnippetElement = stepSnippetElement4;
		foreach (SnippetElement childSnippetElement in _currentState.SnippetElement.ChildSnippetElements)
		{
			AddSnippetElement(childSnippetElement, stepSnippetElement4, stepSnippetElement4.SchemaType);
		}
	}

	private bool HandleRoot(bool isLastStep)
	{
		if (_currentDomRoot == null)
		{
			_currentDomRoot = Root.MainDom;
		}
		if (isLastStep)
		{
			if (_currentDomRoot.SnippetElement != null)
			{
				AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.Default);
				return false;
			}
			if (_currentState.SnippetElement.Type != SnippetEntryType.Repeating && _currentState.SnippetElement.Type != SnippetEntryType.VirtualCollection && _currentState.SnippetElement.Type != SnippetEntryType.SingleCollection)
			{
				_currentDomRoot.SnippetElement = _currentState.SnippetElement;
			}
			_currentState.SnippetElement.SchemaType = _currentDomRoot.SchemaType;
			foreach (SnippetElement childSnippetElement in _currentState.SnippetElement.ChildSnippetElements)
			{
				AddSnippetElement(childSnippetElement, _currentDomRoot, _currentDomRoot.SchemaType);
			}
		}
		else
		{
			_currentState.StepSnippetElement = _currentDomRoot;
			_currentState.SchemaNavigator = _currentDomRoot.SchemaType;
		}
		return true;
	}

	private bool HandleFunction(Function function, bool isLastStep)
	{
		string domName;
		SchemaNavigator schemaNavigatorFromFunction = GetSchemaNavigatorFromFunction(_solution, function, _currentState.SnippetElement.BindingXPath.NamespaceManager, out domName);
		if (schemaNavigatorFromFunction == null)
		{
			AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.UnsupportedFunction);
			return false;
		}
		_currentDomRoot = Root.AddDom(domName, schemaNavigatorFromFunction);
		if (isLastStep)
		{
			if (_currentDomRoot.SnippetElement != null)
			{
				AnnotateSnippetSubtreeForRoundtrip(_currentState.SnippetElement, PostbackReason.RootAppearsMoreThanOnce);
				return false;
			}
			_currentDomRoot.SnippetElement = _currentState.SnippetElement;
			_currentState.SnippetElement.SchemaType = schemaNavigatorFromFunction;
			foreach (SnippetElement childSnippetElement in _currentState.SnippetElement.ChildSnippetElements)
			{
				AddSnippetElement(childSnippetElement, _currentDomRoot, schemaNavigatorFromFunction);
			}
		}
		else
		{
			_currentState.StepSnippetElement = _currentDomRoot;
			_currentState.SchemaNavigator = schemaNavigatorFromFunction;
		}
		return true;
	}

	private void IterativelyAddSnippetElement()
	{
		SchemaNavigator childSchemaType = null;
		for (int num = _currentState.AstNodes.Count - 1; num >= 0; num--)
		{
			bool flag = num == 0;
			AstNode astNode = _currentState.AstNodes[num];
			if (!ValidateAstNode(astNode, out childSchemaType))
			{
				break;
			}
			switch (astNode.Type)
			{
			case AstNode.AstType.Axis:
			{
				Axis axis = (Axis)astNode;
				switch (axis.TypeOfAxis)
				{
				case Axis.AxisType.Attribute:
				case Axis.AxisType.Child:
					HandleChildOrAttributeAxis(axis, flag, childSchemaType);
					break;
				case Axis.AxisType.Self:
					if (flag)
					{
						if (_currentState.StepSnippetElement.Parent == null)
						{
							throw new InfoPathException();
						}
						_currentState.AstNodes[num] = _currentState.StepSnippetElement.XPathStep;
						num++;
						_currentState.StepSnippetElement = _currentState.StepSnippetElement.Parent;
						_currentState.SchemaNavigator = _currentState.StepSnippetElement.SchemaType;
					}
					break;
				case Axis.AxisType.Parent:
					if (flag)
					{
						if (_currentState.StepSnippetElement.Parent == null || _currentState.StepSnippetElement.Parent.Parent == null)
						{
							throw new InfoPathException();
						}
						_currentState.AstNodes[num] = _currentState.StepSnippetElement.Parent.XPathStep;
						num++;
						_currentState.StepSnippetElement = _currentState.StepSnippetElement.Parent.Parent;
						_currentState.SchemaNavigator = _currentState.StepSnippetElement.SchemaType;
					}
					else
					{
						_currentState.StepSnippetElement = _currentState.StepSnippetElement.Parent;
						_currentState.SchemaNavigator = _currentState.StepSnippetElement.SchemaType;
					}
					break;
				default:
					throw new InfoPathException();
				}
				break;
			}
			case AstNode.AstType.Root:
				if (!HandleRoot(flag))
				{
					return;
				}
				break;
			case AstNode.AstType.Function:
				if (!HandleFunction((Function)astNode, flag))
				{
					return;
				}
				break;
			default:
				throw new InfoPathException();
			}
		}
	}

	internal static SchemaNavigator GetSchemaNavigatorFromFunction(Solution solution, Function function, XmlNamespaceManager namespaceManager, out string domName)
	{
		domName = null;
		string text = namespaceManager.LookupNamespace(function.Prefix);
		if (text == "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument")
		{
			DataObject dataObject = null;
			if (function.Name == "GetDOM")
			{
				if (function.ArgumentList.Count != 1)
				{
					return null;
				}
				if (!(function.ArgumentList[0] is Operand { ReturnType: XPathResultType.String } operand))
				{
					return null;
				}
				domName = (string)operand.OperandValue;
				dataObject = solution.DataObjects[domName];
			}
			else if (function.Name == "get-DOM")
			{
				domName = string.Empty;
				dataObject = solution.DataObjects[string.Empty];
			}
			if (dataObject != null)
			{
				return (SchemaNavigator)dataObject.CreateNavigator();
			}
		}
		return null;
	}

	internal void AnnotateSnippetForMultipleBinding(StepSnippetElement stepSnippetElement, SnippetElement snippetContext, Stack<SnippetElement> additionalAncestors, bool processMultiplyBoundClasses, Dictionary<int, List<SnippetElement>> multiplyBoundSnippetList)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819959857u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering annotate snippet for multiple binding. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			AnnotateSnippetForMultipleBindingInternal(stepSnippetElement, snippetContext, additionalAncestors, processMultiplyBoundClasses, multiplyBoundSnippetList);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1819959858u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving annotate snippet for multiple binding. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
	}

	private void AnnotateSnippetForMultipleBindingInternal(StepSnippetElement stepSnippetElement, SnippetElement snippetContext, Stack<SnippetElement> additionalAncestors, bool processMultiplyBoundClasses, Dictionary<int, List<SnippetElement>> multiplyBoundSnippetList)
	{
		if (stepSnippetElement.SnippetElement != null)
		{
			snippetContext = stepSnippetElement.SnippetElement;
		}
		Dictionary<int, List<SnippetElement>> dictionary = new Dictionary<int, List<SnippetElement>>();
		foreach (StepSnippetElement childStepSnippetElement in stepSnippetElement.ChildStepSnippetElements)
		{
			if (childStepSnippetElement.SnippetElement == null)
			{
				AnnotateSnippetForMultipleBindingInternal(childStepSnippetElement, snippetContext, additionalAncestors, processMultiplyBoundClasses, multiplyBoundSnippetList);
				continue;
			}
			if (childStepSnippetElement.SnippetElement.MultipleBindingClass != -1)
			{
				if (childStepSnippetElement.Parent.Parent == _rootStepSnippetElement)
				{
					AnnotateForMultipleBinding(childStepSnippetElement.SnippetElement, isBoundToRoot: true);
				}
				else
				{
					List<SnippetElement> value = null;
					if (!dictionary.TryGetValue(childStepSnippetElement.SnippetElement.MultipleBindingClass, out value))
					{
						value = new List<SnippetElement>();
						dictionary[childStepSnippetElement.SnippetElement.MultipleBindingClass] = value;
					}
					value.Add(childStepSnippetElement.SnippetElement);
				}
			}
			SnippetElement snippetElement = null;
			if (snippetContext != null && snippetContext.Type == SnippetEntryType.CollectionItem)
			{
				if (!childStepSnippetElement.SnippetElement.IsDescendantOf(snippetContext))
				{
					snippetContext.SetRoundtripModelToRequired(PostbackReason.ComplexMultipleBindingAncestor, childStepSnippetElement.SnippetElement.GetAbsoluteXPath().ExpressionString, snippetContext.GetAbsoluteXPath().ExpressionString);
					snippetElement = snippetContext;
					if (childStepSnippetElement.SnippetElement.Type == SnippetEntryType.CollectionItem)
					{
						childStepSnippetElement.SnippetElement.SetRoundtripModelToRequired(PostbackReason.ComplexMultipleBinding, snippetContext.GetAbsoluteXPath().ExpressionString, childStepSnippetElement.SnippetElement.GetAbsoluteXPath().ExpressionString);
					}
				}
				else if (additionalAncestors != null && childStepSnippetElement.SnippetElement.Type == SnippetEntryType.CollectionItem)
				{
					foreach (SnippetElement additionalAncestor in additionalAncestors)
					{
						if (!childStepSnippetElement.SnippetElement.IsDescendantOf(additionalAncestor))
						{
							childStepSnippetElement.SnippetElement.SetRoundtripModelToRequired(PostbackReason.ComplexMultipleBinding, additionalAncestor.GetAbsoluteXPath().ExpressionString, childStepSnippetElement.SnippetElement.GetAbsoluteXPath().ExpressionString);
							break;
						}
					}
				}
			}
			if (snippetElement != null)
			{
				if (additionalAncestors == null)
				{
					additionalAncestors = new Stack<SnippetElement>();
				}
				additionalAncestors.Push(snippetContext);
			}
			AnnotateSnippetForMultipleBindingInternal(childStepSnippetElement, snippetContext, additionalAncestors, processMultiplyBoundClasses, multiplyBoundSnippetList);
		}
		if (multiplyBoundSnippetList != null)
		{
			foreach (int key in dictionary.Keys)
			{
				if (!multiplyBoundSnippetList.ContainsKey(key))
				{
					multiplyBoundSnippetList.Add(key, dictionary[key]);
				}
			}
		}
		if (processMultiplyBoundClasses)
		{
			HandleMultiplyBoundSnippets(dictionary);
		}
	}

	private void HandleMultiplyBoundSnippets(Dictionary<int, List<SnippetElement>> multiplyBoundSnippets)
	{
		foreach (KeyValuePair<int, List<SnippetElement>> multiplyBoundSnippet2 in multiplyBoundSnippets)
		{
			SnippetElement snippetElement = null;
			SnippetElement snippetElement2 = null;
			bool flag = false;
			foreach (SnippetElement item in multiplyBoundSnippet2.Value)
			{
				if (item.Type == SnippetEntryType.Single)
				{
					if (item.MultipleBindingClass < 0 || item.RoundTripModel != RoundTripModel.Required || item.BaseControl is HiddenLeaf)
					{
						continue;
					}
					List<SnippetElement> multiplyBoundSnippet = item.View.Snippet.GetMultiplyBoundSnippet(item.MultipleBindingClass);
					foreach (SnippetElement item2 in multiplyBoundSnippet)
					{
						if (item2.RoundTripModel != RoundTripModel.Forbidden && item2.RoundTripModel != RoundTripModel.Required)
						{
							item2.SetRoundtripModelToRequired(PostbackReason.MultipleBinding, false, false, MarkForPostbackMode.SelfOnly, true, 0);
						}
					}
				}
				else
				{
					if (snippetElement2 != null)
					{
						flag = true;
						break;
					}
					snippetElement2 = item;
				}
			}
			if (!flag)
			{
				foreach (SnippetElement item3 in multiplyBoundSnippet2.Value)
				{
					if (item3.Type == SnippetEntryType.Single)
					{
						if (snippetElement == null)
						{
							snippetElement = item3.Parent;
						}
						else if (snippetElement != item3.Parent)
						{
							flag = true;
							break;
						}
						if (snippetElement2 != null && item3.Parent != snippetElement2)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			foreach (SnippetElement item4 in multiplyBoundSnippet2.Value)
			{
				AnnotateForMultipleBinding(item4, isBoundToRoot: false);
			}
		}
	}

	internal static bool MultiplyBoundNonVirtual(SnippetElement elem1, SnippetElement elem2)
	{
		SnippetEntryType type = elem1.Type;
		SnippetEntryType type2 = elem2.Type;
		if (type == SnippetEntryType.VirtualCollection)
		{
			if (type2 != SnippetEntryType.VirtualCollection)
			{
				return false;
			}
			return ChoiceGroup.AreVirtualCollectionsMultiplyBound(elem1, elem2);
		}
		if (type2 == SnippetEntryType.VirtualCollection)
		{
			return false;
		}
		if (type == SnippetEntryType.CollectionItem && type2 == SnippetEntryType.CollectionItem)
		{
			return MultiplyBoundNonVirtual(elem1.Parent, elem2.Parent);
		}
		return true;
	}
}
