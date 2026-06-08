using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.BuiltIn.Basic;
using Microsoft.Ceres.Evaluation.Operators.Compound;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("CompileTransformation", MinInputCount = 1, MaxInputCount = 20, MinOutputCount = 0, MaxOutputCount = 1, Description = "Creates transformer dictionaries based on the input.", Example = "", InputOutputRelation = InputOutputRelation.Build)]
[Serializable]
public class TransformationCompilerOperator : DictionaryCompilerOperatorBase<TransformationCompilerOperator>, ICompoundOperator
{
	public ReplacementSpecification Replacement
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Expected O, but got Unknown
			OperatorFlow operatorFlow = new OperatorFlow();
			ReplacementSpecification replacementSpecification = new ReplacementSpecification(operatorFlow);
			SortOperator val = new SortOperator();
			((OperatorBase)(object)val).Label = ((OperatorBase)(object)this).Label + ".SortOperator";
			((OperatorBase)(object)val).LabelNamespace = ((OperatorBase)(object)this).LabelNamespace;
			val.MaxMemoryInBytes = base.MaxMemoryInBytes / 2;
			SortOperator val2 = val;
			val2.AddSortField(base.KeyField, true);
			operatorFlow.AddOperator((OperatorBase)(object)val2);
			replacementSpecification.AddEdge(((OperatorBase)(object)this).SinglePredecessor, (OperatorBase)(object)val2);
			TransformationCompilerOperator transformationCompilerOperator = (TransformationCompilerOperator)(object)((OperatorBase)(object)this).Duplicate();
			transformationCompilerOperator.IsReplaced = true;
			operatorFlow.AddOperator((OperatorBase)(object)transformationCompilerOperator);
			operatorFlow.AddEdge((OperatorBase)(object)val2, (OperatorBase)(object)transformationCompilerOperator);
			if (((OperatorBase)(object)this).OutputCount == 0)
			{
				NullWriterOperator val3 = new NullWriterOperator();
				((OperatorBase)(object)val3).Label = ((OperatorBase)(object)this).Label + ".NullWriter";
				((OperatorBase)(object)val3).LabelNamespace = ((OperatorBase)(object)this).LabelNamespace;
				NullWriterOperator val4 = val3;
				operatorFlow.AddOperator((OperatorBase)(object)val4);
				operatorFlow.AddEdge((OperatorBase)(object)transformationCompilerOperator, (OperatorBase)(object)val4);
			}
			else
			{
				replacementSpecification.AddEdge((OperatorBase)(object)transformationCompilerOperator, ((OperatorBase)(object)this).SingleSuccessor);
			}
			return replacementSpecification;
		}
	}

	public bool IsReplaced { get; private set; }

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		return EvaluationMode.Pull;
	}

	public override EvaluationMode GetOutputMode(int outputPosition)
	{
		return EvaluationMode.Pull;
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		TransformationCompilerOperator transformationCompilerOperator = (TransformationCompilerOperator)(object)copy;
		transformationCompilerOperator.IsReplaced = IsReplaced;
		((NamedPlugIn)(object)this).OnDuplicate(copy);
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (!IsReplaced)
		{
			base.ValidateAndType(status, inputEdges);
		}
		CreateOutputSchema(status);
	}

	private void CreateOutputSchema(OperatorStatus status)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		list.Add(new FieldOccurrence("TransformationDictionaryProperties", (ITypeDescriptor)(object)BuiltInTypes.BucketType, 0, false));
		list.Add(new FieldOccurrence("TransformationDictionary", (ITypeDescriptor)(object)BuiltInTypes.BlobType, 0, false));
		List<FieldOccurrence> list2 = list;
		IRecordSetTypeDescriptor allOutputs = RecordSetTypeDescriptors.Create(RecordTypeDescriptors.Create((IEnumerable<FieldOccurrence>)list2), 1);
		status.SetAllOutputs(allOutputs);
	}
}
