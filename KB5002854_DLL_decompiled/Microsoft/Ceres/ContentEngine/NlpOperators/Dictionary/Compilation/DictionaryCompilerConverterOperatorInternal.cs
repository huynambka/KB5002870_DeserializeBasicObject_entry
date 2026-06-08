using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;

namespace Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Compilation;

[Operator("DictionaryCompilerConverterOperatorInternal", MinOutputCount = 2, MaxOutputCount = 2, InputOutputRelation = InputOutputRelation.Identity, MinInputCount = 1, MaxInputCount = 1)]
[Serializable]
public class DictionaryCompilerConverterOperatorInternal : AbstractCcrOperator<DictionaryCompilerConverterOperatorInternal>
{
	private IEnumerable<string> secondaryKeyFields;

	[Property(Name = "keyField", DisplayName = "_Key field", DefaultValue = "\"key\"", Description = "Field to generate the dictionary key from", Example = "keyField=\"firstName\"", Role = "InputField")]
	public string KeyField { get; set; }

	[Property(Name = "secondaryKeyFields", DisplayName = "Secondary Key fields", Role = "InputFields", Description = "The fields that should be used as secondary keys.")]
	public IEnumerable<string> SecondaryKeyFields
	{
		get
		{
			return secondaryKeyFields;
		}
		set
		{
			secondaryKeyFields = value;
		}
	}

	[Property(Name = "converter", DisplayName = "Converter")]
	public PipelineStages Converter { get; set; }

	[Property(Name = "correlationId", DisplayName = "Correlation ID")]
	public string CorrelationId { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ValidateAndType(status, inputEdges);
		SetOutputForMainEdge(status, inputEdges);
		SetOutputForPropertiesEdge(status);
	}

	private void SetOutputForMainEdge(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		RecordTypeDescriptorBuilder val = RecordTypeDescriptors.Builder();
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)inputEdges[0].RecordSetType.RecordType)
		{
			if (secondaryKeyFields.Contains(item.Name))
			{
				val.AddField(new FieldOccurrence(item.Name, item.Type, item.Position, true));
			}
			else
			{
				val.AddField(item);
			}
		}
		IRecordSetTypeDescriptor type = RecordSetTypeDescriptors.Create(val.Build(), 0);
		status.SetOutput(0, type);
	}

	private void SetOutputForPropertiesEdge(OperatorStatus status)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		IRecordTypeDescriptor val = RecordTypeDescriptors.Create((FieldOccurrence[])(object)new FieldOccurrence[2]
		{
			new FieldOccurrence("CompilationProperties", (ITypeDescriptor)(object)BuiltInTypes.BucketType, 0, false),
			new FieldOccurrence("CompilationResource", (ITypeDescriptor)(object)BuiltInTypes.BlobType, 1, false)
		});
		IRecordSetTypeDescriptor type = RecordSetTypeDescriptors.Create(val, 1);
		status.SetOutput(1, type);
	}
}
