using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Iterators;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Compound;
using Microsoft.Ceres.Evaluation.Operators.Core;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Obsolete("This operator is replaced by ScopeIteratorOperatorBase. It should NOT be used anymore, and will be removed before RTM.")]
[Operator("QueryScopeIterator", Description = "Iterates over every query subgraph under a (set of) specific scope(s).", MinInputCount = 1, MaxInputCount = 2, MinOutputCount = 1, MaxOutputCount = 2)]
[Serializable]
public sealed class QueryScopeIteratorOperator : AbstractIteratorOperator<QueryScopeIteratorOperator>, ICompoundOperator
{
	[Property(Name = "queryTreeFieldName", Description = "The name of the field containing the query tree in the main input")]
	[Validate(Mandatory = true)]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "fieldName", Description = "The name of the field in the iteration fragment", Role = "InputField")]
	[Validate(Mandatory = true)]
	public string FieldName { get; set; }

	[Property(Name = "scopes", Description = "The scopes to iterate over")]
	public IList<string> Scopes { get; set; }

	[Property(Name = "inputScopeListFieldName", Description = "The name of the field to read the list of scopes to process from", Role = "InputField")]
	[Validate(Mandatory = false)]
	public string InputScopeListFieldName { get; set; }

	[Property(Name = "scopesInputLabel", Description = "The input edge to read the scopes to include from", Role = "InputOperatorLabel")]
	[Validate(Mandatory = false)]
	public string ScopesInputLabel { get; set; }

	public RootedOperatorGraph InputFlow { get; private set; }

	public string InputFlowOutputName { get; private set; }

	[Property(Name = "includeScopeNode", Description = "Send scope node to graph fragment")]
	public bool IncludeScopeNode { get; set; }

	protected override Edge MainInputEdge
	{
		get
		{
			if (((OperatorBase)(object)this).InputCount == 1)
			{
				return ((OperatorBase)(object)this).Inputs[0];
			}
			if (((OperatorBase)(object)this).InputCount == 2)
			{
				if (((OperatorBase)(object)this).GetInputPositionForUpstream(ScopesInputLabel) != 0)
				{
					return ((OperatorBase)(object)this).Inputs[0];
				}
				return ((OperatorBase)(object)this).Inputs[1];
			}
			return null;
		}
	}

	public bool IsReplaced { get; private set; }

	public ReplacementSpecification Replacement
	{
		get
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			if (string.IsNullOrEmpty(ScopesInputLabel))
			{
				IsReplaced = true;
				return null;
			}
			OperatorBase operatorBase = ((OperatorBase)(object)this).GetPredecessors().SingleOrDefault((OperatorBase op) => op.Label.Equals(ScopesInputLabel));
			if (operatorBase == null)
			{
				return null;
			}
			RootedOperatorGraph rootedOperatorGraph = ((OperatorBase)(object)this).Owner.DuplicateUpstreamGraph(operatorBase);
			string text = Guid.NewGuid().ToString("D");
			OutputOperator val = new OutputOperator();
			((OperatorBase)(object)val).Label = text;
			val.OutputName = text;
			OutputOperator successor = val;
			InputFlowOutputName = text;
			rootedOperatorGraph.Append((OperatorBase)(object)successor);
			InputFlow = rootedOperatorGraph;
			OperatorBase operatorBase2 = ((OperatorBase)(object)this).Duplicate();
			OperatorFlow replacement = new OperatorFlow(operatorBase2);
			ReplacementSpecification replacementSpecification = new ReplacementSpecification(replacement);
			foreach (OperatorBase item in ((OperatorBase)(object)this).Owner.SubgraphOperators(operatorBase).ToList())
			{
				replacementSpecification.AddOperatorToRemove(item);
			}
			foreach (Edge output in ((OperatorBase)(object)this).Outputs)
			{
				replacementSpecification.AddEdge(operatorBase2, output.Target);
			}
			replacementSpecification.AddEdge(((AbstractIteratorOperator<QueryScopeIteratorOperator>)this).MainInputEdge.Source, operatorBase2);
			return replacementSpecification;
		}
	}

	protected override void TypeIteratorEdge(OperatorStatus status, Edge iteratorEdge, Edge inputEdge)
	{
		IRecordTypeDescriptor iteratorEdgeType = GetIteratorEdgeType();
		IRecordSetTypeDescriptor type = RecordSetTypeDescriptors.Create(iteratorEdgeType);
		status.SetOutput(iteratorEdge, type);
	}

	private IRecordTypeDescriptor GetIteratorEdgeType()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		list.Add(new FieldOccurrence(FieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, 0));
		List<FieldOccurrence> list2 = list;
		Edge mainInputEdge = ((AbstractIteratorOperator<QueryScopeIteratorOperator>)this).MainInputEdge;
		if (mainInputEdge != null)
		{
			IList<string> list3 = ((IEnumerable<FieldOccurrence>)((AbstractIteratorOperator<QueryScopeIteratorOperator>)this).MainInputEdge.RecordSetType.RecordType).Select((FieldOccurrence occ) => occ.Name).ToList();
			if (list3.Count > 0)
			{
				foreach (string item in list3)
				{
					int num = mainInputEdge.RecordSetType.RecordType.Position(item);
					if (num >= 0)
					{
						list2.Add(mainInputEdge.RecordSetType.RecordType[num].Duplicate(list2.Count));
					}
				}
			}
		}
		return RecordTypeDescriptors.Create((IEnumerable<FieldOccurrence>)list2);
	}

	protected override void TypeOutputEdge(OperatorStatus status, Edge outputEdge, Edge inputEdge)
	{
		if (((AbstractIteratorOperator<QueryScopeIteratorOperator>)this).MainInputEdge != null)
		{
			status.SetOutput(outputEdge, ((AbstractIteratorOperator<QueryScopeIteratorOperator>)this).MainInputEdge.RecordSetType);
		}
	}

	protected override void Validate(OperatorStatus status, IList<Edge> inputEdges)
	{
		CieValidationUtils.PopulateDefaultValues((NamedPlugIn)(object)this, true);
		CieValidationUtils.Validate((OperatorBase)(object)this, status, inputEdges);
		if (ValidationUtils.ValidatePropertySet(status, QueryTreeFieldName, "queryTreeFieldName"))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, inputEdges);
		}
		ValidationUtils.ValidatePropertySet(status, FieldName, "fieldName");
		if (!string.IsNullOrEmpty(InputScopeListFieldName))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, InputScopeListFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
		}
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		base.OnDuplicate(copy);
		QueryScopeIteratorOperator queryScopeIteratorOperator = (QueryScopeIteratorOperator)(object)copy;
		queryScopeIteratorOperator.InputFlow = InputFlow;
		queryScopeIteratorOperator.InputFlowOutputName = InputFlowOutputName;
	}
}
