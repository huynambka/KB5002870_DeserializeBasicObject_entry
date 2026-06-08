using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Operators;

[Operator("OpenSearchReader", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 2, MaxOutputCount = 2)]
[Serializable]
public class OpenSearchReaderOperator : BasicReaderOperator<OpenSearchReaderOperator>
{
	[Property(Name = "searchApplicationIdFieldName", DefaultValue = "SearchApplicationId")]
	public string SearchApplicationIdFieldName { get; set; }

	[Property(Name = "parentCorrelationIdFieldName", DefaultValue = "ParentCorrelationId")]
	public string ParentCorrelationIdFieldName { get; set; }

	[Property(Name = "correlationIdFieldName", DefaultValue = "CorrelationId")]
	public string CorrelationIdFieldName { get; set; }

	[Property(Name = "sourceIdFieldName", DefaultValue = "SourceId")]
	public string SourceIdFieldName { get; set; }

	[Property(Name = "rowLimitFieldName", DefaultValue = "RowLimit")]
	public string RowLimitFieldName { get; set; }

	[Property(Name = "startRowFieldName", DefaultValue = "StartRow")]
	public string StartRowFieldName { get; set; }

	[Property(Name = "localeFieldName", DefaultValue = "Locale")]
	public string LocaleFieldName { get; set; }

	[Property(Name = "propertyBagFieldName", DefaultValue = "PropertyBag")]
	public string PropertyBagFieldName { get; set; }

	[Property(Name = "resultOutputLabel", DefaultValue = "ResultOutput")]
	public string ResultOutputLabel { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			base.ValidateAndTypeQueryOutput(status, inputEdges);
			ValidateAndTypeResultOutput(status, inputEdges);
		}
	}

	private void ValidateAndTypeResultOutput(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidatePropertySet(status, ResultOutputLabel, "resultOutputLabel"))
		{
			int outputPositionForDownstream = ((OperatorBase)(object)this).GetOutputPositionForDownstream(ResultOutputLabel);
			if (outputPositionForDownstream < 0)
			{
				status.AddError("Unable to locate result output.", "resultOutputLabel");
				return;
			}
			ValidationUtils.ValidateTypedInputFieldExistence(status, SearchApplicationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, ParentCorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, CorrelationIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, SourceIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			ValidateAllOptionalInputFields(status, inputEdges);
			status.SetOutput(outputPositionForDownstream, ConstructResultOutputType());
		}
	}

	private void ValidateAllOptionalInputFields(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (RowLimitFieldName != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, RowLimitFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		}
		if (StartRowFieldName != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, StartRowFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		}
		if (LocaleFieldName != null)
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, LocaleFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		}
	}

	private static IRecordSetTypeDescriptor ConstructResultOutputType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		list.Add(new FieldOccurrence("Title", (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, true));
		list.Add(new FieldOccurrence("Path", (ITypeDescriptor)(object)BuiltInTypes.StringType, 1, true));
		list.Add(new FieldOccurrence("HitHighlightedSummary", (ITypeDescriptor)(object)BuiltInTypes.StringType, 2, true));
		list.Add(new FieldOccurrence("LastModifiedTime", (ITypeDescriptor)(object)BuiltInTypes.DateTimeType, 3, true));
		list.Add(new FieldOccurrence("OpenSearchSingleResultXML", (ITypeDescriptor)(object)BuiltInTypes.StringType, 4, false));
		list.Add(new FieldOccurrence("ResultTypeId", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, 5, true));
		List<FieldOccurrence> list2 = list;
		return RecordSetTypeDescriptors.Create(RecordTypeDescriptors.Create((IEnumerable<FieldOccurrence>)list2));
	}
}
