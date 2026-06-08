using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils.Types;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Operator("DescribeResults", MinInputCount = 2, MaxInputCount = 2, MinOutputCount = 2, MaxOutputCount = 2)]
[Serializable]
public sealed class DescribeResultsOperator : BasicMarsLookupOperator<DescribeResultsOperator>
{
	internal static readonly LogContext LogContext = new LogContext("[ DescribeResultsOperator ] ");

	internal int DocIdInputIndex;

	private bool haveFoundQueryInput;

	private int queryInputIndex;

	[Property(Name = "docIdFieldName", DefaultValue = "DocId")]
	public string DocIdFieldName { get; set; }

	[Property(Name = "fields")]
	public IList<string> Fields { get; set; }

	internal IList<FieldSpec> FieldsToRetrieve { get; private set; }

	[Property(Name = "extraFieldsFieldName")]
	public string ExtraFieldsFieldName { get; set; }

	[Property(Name = "termStatisticsFieldName")]
	public string TermStatisticsFieldName { get; set; }

	[Property(Name = "resultOutputLabel")]
	public string ResultOutputLabel { get; set; }

	[Property(Name = "batchSize", DefaultValue = "1000")]
	public int BatchSize { get; set; }

	public int QueryInputIndex => queryInputIndex;

	internal static int GetInput(string label, out bool found, IEnumerable<Edge> inputs)
	{
		if (label == null)
		{
			found = false;
			return 0;
		}
		int num = 0;
		found = true;
		foreach (Edge input in inputs)
		{
			if (input.RecordSetType.RecordType.Contains(label))
			{
				return num;
			}
			num++;
		}
		found = false;
		return 0;
	}

	protected override Edge GetQueryInput(IList<Edge> inputEdges)
	{
		if (!haveFoundQueryInput)
		{
			queryInputIndex = GetInput(base.QueryTreeFieldName, out var _, inputEdges);
			haveFoundQueryInput = true;
		}
		return inputEdges[queryInputIndex];
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (inputEdges.Count != 2)
		{
			status.AddError(inputEdges.Count + " input edges found. 2 expected.");
		}
		queryInputIndex = GetInput(base.QueryTreeFieldName, out var found, inputEdges);
		haveFoundQueryInput = true;
		if (!found)
		{
			status.AddError("No query input edge found.");
		}
		DocIdInputIndex = GetInput(DocIdFieldName, out found, inputEdges);
		if (!found)
		{
			status.AddError("No input that lists doc ids found.");
		}
		else
		{
			BasicMarsLookupOperator<DescribeResultsOperator>.ValidateInputField(status, DocIdFieldName, inputEdges[DocIdInputIndex].RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type, "Extra refiners field with name " + DocIdFieldName + " does not exist in input", "Extra refiners field with name " + DocIdFieldName + " has the wrong field type. Expected " + BuiltInTypes.Int64Type);
		}
		found = false;
		int outEdgeIndex = -1;
		if (ResultOutputLabel != null)
		{
			outEdgeIndex = MarsLookupUtils.GetOutput(ResultOutputLabel, out found, base.Outputs);
		}
		if (!found)
		{
			status.AddError("No result output exists.");
		}
		if (status.Status != ValidationStatus.Error)
		{
			SetQueryOutput(status, ValidateAndTypeQueryOutput(status, inputEdges));
			Edge queryInput = inputEdges[queryInputIndex];
			Edge docIdInput = inputEdges[DocIdInputIndex];
			ValidateFieldFields(status, queryInput);
			ValidateOptionalFields(status, queryInput);
			status.SetOutput(outEdgeIndex, ConstructResultOutput(status, docIdInput));
		}
	}

	private void ValidateFieldFields(OperatorStatus status, Edge queryInput)
	{
		if ((Fields == null || Fields.Count == 0) && ExtraFieldsFieldName == null)
		{
			status.AddWarning("No fields specified, operator is no-op.");
		}
		if (ExtraFieldsFieldName != null)
		{
			BasicMarsLookupOperator<DescribeResultsOperator>.ValidateInputField(status, ExtraFieldsFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), "Extra fields field with name " + ExtraFieldsFieldName + " does not exist in input", "Extra fields field with name " + ExtraFieldsFieldName + " has the wrong field type. Expected " + BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType));
		}
	}

	private void ValidateOptionalFields(OperatorStatus status, Edge queryInput)
	{
		if (TermStatisticsFieldName != null)
		{
			BasicMarsLookupOperator<DescribeResultsOperator>.ValidateInputField(status, TermStatisticsFieldName, queryInput.RecordSetType, (ITypeDescriptor x) => (object)x == (AbstractTypeDescriptor)(object)TermStatisticsType.Singleton, "Term statistics field with name " + TermStatisticsFieldName + " does not exist in input", "Term statistics field with name " + TermStatisticsFieldName + " has the wrong field type. Expected " + TermStatisticsType.Singleton);
		}
	}

	private IRecordSetTypeDescriptor ConstructResultOutput(OperatorStatus status, Edge docIdInput)
	{
		IRecordTypeDescriptor val = docIdInput.RecordSetType.RecordType;
		if (ExtraFieldsFieldName != null && !val.Contains(MarsLookupUtils.ResultOtherFieldName))
		{
			RecordTypeDescriptors.AddField(val, MarsLookupUtils.ResultOtherFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, true);
		}
		if (Fields != null && Fields.Count > 0)
		{
			if (string.IsNullOrEmpty(base.IndexSystemName))
			{
				status.AddError("Cannot specify fields to retrieve for all queries without specifying an index system.");
			}
			else
			{
				ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
				int defaultSchemaId = GetDefaultSchemaId(schemaLookup);
				ISet<string> missing = new HashSet<string>();
				HashSet<string> hashSet = new HashSet<string>();
				FieldsToRetrieve = schemaLookup.GetFieldSpecs(defaultSchemaId, Fields, hashSet.Add, delegate(string m)
				{
					missing.Add(m);
				}).ToArray();
				if (missing.Count > 0)
				{
					status.AddWarning(string.Format("Requested fields {0} is not a available to everyone.", string.Join(", ", missing)));
				}
				IRecordTypeDescriptor inputType = docIdInput.RecordSetType.RecordType;
				foreach (FieldSpec item in FieldsToRetrieve.Where((FieldSpec fs) => !inputType.Contains(fs.Name)))
				{
					val = RecordTypeDescriptors.AddField(val, item.Name, item.FindFieldTypeDescriptor(), true);
				}
			}
		}
		return RecordSetTypeDescriptors.Create(val);
	}

	public override EvaluationMode GetInputMode(int inputPosition)
	{
		return EvaluationMode.Pull;
	}

	public override EvaluationMode GetOutputMode(int outputPosition)
	{
		if (outputPosition != QueryOutputIndex)
		{
			return EvaluationMode.Pull;
		}
		return EvaluationMode.Push;
	}
}
