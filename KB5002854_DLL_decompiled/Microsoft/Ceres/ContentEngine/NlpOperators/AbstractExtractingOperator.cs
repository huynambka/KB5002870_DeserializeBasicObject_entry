using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.ContentEngine.Operators.Iterators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Serializable]
public abstract class AbstractExtractingOperator<TOperator> : TypedOperatorBase<TOperator>, IOperatorWithPrimaryInput, IExtractingOperator where TOperator : OperatorBase
{
	private MatchOperatingMode operatingMode = MatchOperatingMode.Immediate;

	[Property(Name = "outputMode", DefaultValue = "\"Annotate\"", Description = "If the input field type is a textual field and the mode is \"Annotate\", extracts of this operator are written back to the field in the form of annotations. \"Extract\" outputs extracts as a record set, which can be used by ReconcileExtracts. \"Keep\" keeps only input records if there is at least one match. \"Reject\" filters the input record if there is at least one match. \"Rewrite\" takes the output Text fields of the extracts and rewrites the input.", DisplayName = "Output _mode", Example = "OutputMode=\"Extract\"")]
	[PropertySuggestedValue(Value = "Annotate")]
	public virtual MatchOutputMode OutputMode { get; set; }

	public virtual QueryModificationMode QueryModificationMode { get; set; }

	public virtual string AttributeName { get; set; }

	public UpdateMode? UpdateMode
	{
		get
		{
			QueryModificationMode queryModificationMode = QueryModificationMode;
			if (queryModificationMode == QueryModificationMode.Expand)
			{
				return (UpdateMode)0;
			}
			return null;
		}
	}

	public string InternalProcessingScope { get; internal set; }

	[Property(Name = "inputField", Description = "The input field to use.", DisplayName = "Input _field", Example = "InputField=\"body\"", Role = "InputField")]
	[Validate(Mandatory = true)]
	public string InputField { get; set; }

	public MatchOperatingMode OperatingMode
	{
		get
		{
			return operatingMode;
		}
		set
		{
			operatingMode = value;
		}
	}

	public bool InputIsTextual { get; private set; }

	public int MainEdgePosition { get; set; }

	protected abstract string ProducedName { get; }

	public TextualType OutputTextualType { get; private set; }

	public AnnotationDetail AnnotationDetail { get; set; }

	public virtual Edge PrimaryInput => base.Inputs[MainEdgePosition];

	protected void ValidateAndTypeWithoutDefaults(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidateAndTypeAndPopulateDefaults(status, inputEdges, populateDefaults: false);
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidateAndTypeAndPopulateDefaults(status, inputEdges, populateDefaults: true);
	}

	private void ValidateAndTypeAndPopulateDefaults(OperatorStatus status, IList<Edge> inputEdges, bool populateDefaults)
	{
		IIterableOperator val = (IIterableOperator)(object)((this is IIterableOperator) ? this : null);
		if (!ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			if (populateDefaults)
			{
				CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
			}
			return;
		}
		if (val != null)
		{
			IterableOperatorValidationHelper.ValidateIterableProperties(val, status, inputEdges);
		}
		List<Edge> list = new List<Edge>();
		list.Add(inputEdges[MainEdgePosition]);
		List<Edge> list2 = list;
		if (populateDefaults)
		{
			CieValidationUtils.PopulateDefaultValues((NamedPlugIn)this, true);
		}
		if (OutputMode != MatchOutputMode.Annotate)
		{
			status.AddError("Output mode must be Annotate");
		}
		if (inputEdges[MainEdgePosition].RecordSetType.RecordType[InputField] != null)
		{
			ITypeDescriptor type = inputEdges[MainEdgePosition].RecordSetType.RecordType[InputField].Type;
			SetInputTypeSpecificProperties(type);
			if (OutputMode == MatchOutputMode.Annotate)
			{
				if (ValidationUtils.ValidateInputFieldExists(status, InputField, list2) && !(type is TextualType) && !(type is TreeNodeType))
				{
					status.AddError(string.Concat("Input field ", InputField, " must be of type Textual or TreeNode when output mode is set to \"Annotate\", but is of type ", type, "."));
				}
			}
			else if (OutputMode == MatchOutputMode.Rewrite)
			{
				ValidationUtils.ValidateInputFieldExists(status, InputField, list2);
				if (!(type is StringType))
				{
					status.AddError("OutputMode \"Rewrite\" not available for input of type Textual, only for type String.");
				}
			}
			else
			{
				ValidationUtils.ValidateInputFieldExists(status, InputField, list2);
			}
		}
		else if (val == null || !IterableOperatorValidationHelper.IsIterationConfigured(val))
		{
			status.AddError($"Cannot locate field {InputField} in input.");
		}
		if (status.Status == ValidationStatus.Ok)
		{
			if (val == null || !IterableOperatorValidationHelper.IsIterationConfigured(val))
			{
				InputIsTextual = inputEdges[MainEdgePosition].RecordSetType.RecordType[InputField].Type is TextualType || inputEdges[MainEdgePosition].RecordSetType.RecordType[InputField].Type is TreeNodeType;
			}
			else
			{
				InputIsTextual = val.IterationFieldType == "Textual" || val.IterationFieldType == "TreeNode";
			}
			AnnotationDetail = (AnnotationDetail)3;
		}
	}

	protected virtual void SetInputTypeSpecificProperties(ITypeDescriptor type)
	{
		InternalProcessingScope = string.Empty;
	}

	protected virtual void SetOutputType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (OutputMode == MatchOutputMode.Annotate || OutputMode == MatchOutputMode.Reject || OutputMode == MatchOutputMode.Keep || OutputMode == MatchOutputMode.Rewrite)
		{
			if (inputEdges.Count <= 0)
			{
				return;
			}
			IRecordSetTypeDescriptor recordSetType = inputEdges[MainEdgePosition].RecordSetType;
			IRecordSetTypeDescriptor val;
			if (!string.IsNullOrEmpty(ProducedName))
			{
				TextualTypeExtendingRecordSetBuilder textualTypeExtendingRecordSetBuilder = new TextualTypeExtendingRecordSetBuilder(recordSetType, InputField);
				textualTypeExtendingRecordSetBuilder.Build();
				OutputTextualType = textualTypeExtendingRecordSetBuilder.OutputTextualType;
				val = textualTypeExtendingRecordSetBuilder.OutputRecordSetType;
			}
			else
			{
				val = inputEdges[MainEdgePosition].RecordSetType;
			}
			if (OutputMode == MatchOutputMode.Rewrite)
			{
				int num = recordSetType.RecordType.Position(InputField);
				if (inputEdges[MainEdgePosition].RecordSetType.SortedPrefix > num)
				{
					val = RecordSetTypeDescriptors.ChangeSortedPrefix(val, num);
				}
			}
			status.SetSingleOutput(val);
		}
		else
		{
			status.SetSingleOutput(Extracts.GetRecordSetTypeDescriptor(AnnotationDetail));
		}
	}

	public override InputOutputRelation GetInputOutputRelation(int inputPosition, int outputPosition)
	{
		if (OutputMode == MatchOutputMode.Annotate)
		{
			return InputOutputRelation.Identity;
		}
		if (OutputMode == MatchOutputMode.Extract)
		{
			return InputOutputRelation.Build;
		}
		if (OutputMode == MatchOutputMode.Keep)
		{
			return InputOutputRelation.Filter;
		}
		if (OutputMode == MatchOutputMode.Reject)
		{
			return InputOutputRelation.Filter;
		}
		if (OutputMode == MatchOutputMode.Rewrite)
		{
			return InputOutputRelation.Identity;
		}
		return InputOutputRelation.Identity;
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		if (base.InputCount < 2)
		{
			return base.GetInputMode(inputPosition);
		}
		if (inputPosition != MainEdgePosition)
		{
			return EvaluationMode.Pull;
		}
		return base.Outputs[0].Mode;
	}
}
