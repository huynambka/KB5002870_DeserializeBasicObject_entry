using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class XPathAnalysisSQMData
{
	internal enum AnalysisType
	{
		ViewXPath,
		DataXPath,
		Expression,
		Sources
	}

	internal enum ViewXPathType
	{
		Total,
		NoSchemaType,
		ChildAxisIsNotElement,
		ChildOrAttributeAxisHasEmptyName,
		SelfIsNotAll,
		SelfHasNoParent,
		ParentIsNotAll,
		ParentHasNoParent,
		ParentHasNoGrandParent,
		Ancestor,
		AncestorOrSelf,
		Descendant,
		DescendantOrSelf,
		Following,
		FollowingSibling,
		Namespace,
		None,
		Preceding,
		PrecedingSibling,
		RootAppearsMoreThanOnce,
		ConstantOperand,
		Filter,
		Function,
		Group,
		Operator,
		Variable,
		InnerNodeExpression,
		UnsupportedFunction,
		UnsupportedAstNode,
		InnerNodeDescendant,
		NonGregorianDate
	}

	internal enum DataXPathType
	{
		Simple = 0,
		Following = 1,
		Preceding = 2,
		FollowingSibling = 3,
		PrecedingSibling = 4,
		Namespace = 5,
		Filter = 6,
		RecursiveType = 7,
		TypeNotInView = 8,
		MultipleBinding = 9,
		HasEventHandler = 10,
		OutOfContextBinding = 11,
		UnprocessedPath = 12,
		KeyOrKeyRef = 14,
		ComplexMultipleBinding = 15,
		ListBinding = 16,
		RulesAssignment = 17,
		RulesExpression = 18,
		BigFragment = 19,
		MultipleBindingRelated = 20,
		OutOfContextRelated = 21,
		RulesButton = 22,
		BusinessLogic = 23,
		ButtonFormCode = 24,
		ButtonNewRecord = 25,
		ButtonQuery = 26,
		ButtonRefresh = 27,
		ButtonSubmit = 28,
		ButtonUpdateForm = 29
	}

	internal enum ExpressionType
	{
		Total,
		CannotRunOnClient,
		WithOtherFunctions,
		FilterNonAxis,
		MultipleContexts,
		ComplexNotInView,
		ComplexNoFilter,
		UnrecognizedExtensionFunction,
		FunctionNotSupportedOnClient,
		UnsupportedNestedEval,
		PositionBasedFilters
	}

	internal enum SourcesType
	{
		UnsupportedTarget,
		NotAllSourcesAreInSnippet,
		NotAllSourcesAreSimplePaths,
		ExpressionCannotRunOnClient
	}

	private uint _solutionHash;

	private Dictionary<uint, uint> _streamEntries;

	internal XPathAnalysisSQMData(Solution solution)
	{
		_solutionHash = solution.Information.SolutionHash;
		_streamEntries = new Dictionary<uint, uint>();
	}

	internal void IncrementCounter(AnalysisType analysisType, int reason)
	{
		uint num = (uint)(((int)analysisType << 28) + (reason << 20));
		if (_streamEntries.ContainsKey(num))
		{
			_streamEntries[num]++;
		}
		else
		{
			_streamEntries[num] = num + 1;
		}
	}

	internal void AddToSQM()
	{
		InfoPathSqm.SetStreamParameters(SQMDP.DATAID_IPFSXPATHANALYSIS, 2048u, preAllocMax: false, 2, SQM.StreamType.Static);
		foreach (uint value in _streamEntries.Values)
		{
			InfoPathSqm.AddToStream(SQMDP.DATAID_IPFSXPATHANALYSIS, _solutionHash, value);
		}
	}
}
