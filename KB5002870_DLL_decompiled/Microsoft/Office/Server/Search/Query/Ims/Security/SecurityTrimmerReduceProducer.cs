using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal class SecurityTrimmerReduceProducer : TransformationBasedProducer<SecurityTrimmerReduceOperator>
{
	private Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod;

	private static string componentName = typeof(SecurityTrimmerReduceProducer).FullName;

	private IUpdateableRecord holder;

	private int inputFieldPos;

	private int searchAppIdFieldPos;

	private bool postTrimmersRegistered;

	private int resultTableCollFieldPos;

	private int rowsPerPageFieldPos;

	private int trimOffsetFieldPos;

	public SecurityTrimmerReduceProducer()
	{
		ssaFactoryMethod = SecurityTrimmerSetup.SsaAccessorCreator;
	}

	public SecurityTrimmerReduceProducer(Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod)
	{
		this.ssaFactoryMethod = ssaFactoryMethod;
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		PopulateFields(record, resultTableCollFieldPos);
		Guid arg = Guid.Empty;
		IGuidField val = (IGuidField)((IFieldTuple)record)[searchAppIdFieldPos];
		if (val != null && !((IField)val).IsNull())
		{
			arg = val.GuidValue.GetValueOrDefault(Guid.Empty);
		}
		if (resultTableCollFieldPos >= 0)
		{
			ISearchServiceApplicationAccessor ssaAccessor = ssaFactoryMethod(arg);
			postTrimmersRegistered = SecurityTrimmerSetup.SetupTrimmers(setupPreTrimmers: false, ssaAccessor) != null;
			if (((IFieldTuple)record)[resultTableCollFieldPos] is IResultTableCollectionField resultTableCollectionField && !((IField)resultTableCollectionField).IsNull())
			{
				if (((IField)resultTableCollectionField).Value is ResultTableCollection)
				{
					ResultTableCollection val2 = (ResultTableCollection)((IField)resultTableCollectionField).Value;
					IUpdateableListField<bool?> val3 = null;
					if (inputFieldPos >= 0)
					{
						val3 = ((IFieldTuple)record)[inputFieldPos] as IUpdateableListField<bool?>;
					}
					if (val3 != null && !((IField)val3).IsNull())
					{
						if (((IUpdateableField)val3).Value is bool?[])
						{
							ModifyResultTableColl((bool?[])((IUpdateableField)val3).Value, val2, record);
						}
						else
						{
							ULS.SendTraceTag(2199822u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Input field is not of expected type. Was instead " + ((IUpdateableField)val3).Value.GetType());
						}
					}
					else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2199823u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Input field is empty. Skipping: " + val3);
					}
					((IUpdateableField)(IUpdateableResultTableCollectionField)holder[resultTableCollFieldPos]).Value = val2;
				}
				else
				{
					ULS.SendTraceTag(2199824u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Result table collection is not of expected type: " + ((IField)resultTableCollectionField).Value);
					holder[resultTableCollFieldPos].UpdateForOutput(((IFieldTuple)record)[resultTableCollFieldPos]);
				}
			}
			else
			{
				ULS.SendTraceTag(2199825u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Result table collection is empty");
			}
		}
		SetMetaAndNextRecord(record);
	}

	protected override void Initialize(TransformationHandler handler)
	{
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		inputFieldPos = ((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).Operator.InputFieldName);
		searchAppIdFieldPos = ((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).Operator.SearchApplicationIdFieldName);
		resultTableCollFieldPos = ((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).Operator.ResultTableCollectionFieldName);
		rowsPerPageFieldPos = ((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).Operator.RowsPerPageFieldName);
		trimOffsetFieldPos = ((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).Operator.TrimOffsetFieldName);
	}

	private void SetMetaAndNextRecord(IRecord r)
	{
		holder.Metadata.UpdateFrom(r.Metadata);
		((SingleOutputProducer<SecurityTrimmerReduceOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
	}

	private void PopulateFields(IRecord r, int skipFieldPos)
	{
		for (int i = 0; i < ((RecordProducerBase<SecurityTrimmerReduceOperator>)(object)this).OutputType.RecordType.Count; i++)
		{
			if (i != skipFieldPos && ((IFieldTuple)r)[i] != null)
			{
				holder[i].UpdateForOutput(((IFieldTuple)r)[i]);
			}
		}
	}

	private void ModifyResultTableColl(bool?[] input, ResultTableCollection resultTableCollection, IRecord record)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		if (!resultTableCollection.Exists((ResultType)1) || !postTrimmersRegistered)
		{
			return;
		}
		ResultTable val = resultTableCollection[(ResultType)1];
		DataRowCollection resultRows = val.ResultRows;
		input.Count((bool? flag2) => !(flag2 ?? false));
		int num = 0;
		bool showingMaxHits = false;
		int num2 = 0;
		if (((IFieldTuple)record)[rowsPerPageFieldPos] != null)
		{
			IInt32Field val2 = (IInt32Field)((IFieldTuple)record)[rowsPerPageFieldPos];
			if (!((IField)val2).IsNull())
			{
				num2 = val2.Int32Value;
				showingMaxHits = resultRows.Count >= num2;
				if (num2 > 0)
				{
					num = resultRows.Count - num2;
				}
			}
		}
		int num3 = 0;
		List<DataRow> list = new List<DataRow>();
		List<int> list2 = new List<int>();
		foreach (bool? flag in input)
		{
			if (num3 < resultRows.Count && !(flag ?? false))
			{
				list.Add(resultRows[num3]);
				list2.Add(num3);
			}
			num3++;
		}
		if (num > 0)
		{
			int num5 = resultRows.Count - 1;
			while (num5 >= 0 && num > 0)
			{
				if (!list2.Contains(num5))
				{
					list.Add(resultRows[num5]);
					num--;
				}
				num5--;
			}
		}
		foreach (DataRow item in list)
		{
			resultRows.Remove(item);
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2238497u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Trimmed off " + list.Count + " of total " + val.TotalRows);
		}
		UpdateTotalRows(val, record, showingMaxHits, num2);
	}

	private void UpdateTotalRows(ResultTable result, IRecord record, bool showingMaxHits, int rowsPerPage)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		int num = 0;
		if (((IFieldTuple)record)[trimOffsetFieldPos] != null)
		{
			IInt32Field val = (IInt32Field)((IFieldTuple)record)[trimOffsetFieldPos];
			if (!((IField)val).IsNull() && rowsPerPage > 0)
			{
				int num2 = val.Int32Value / rowsPerPage + 1;
				num = num2 * rowsPerPage;
				if (showingMaxHits)
				{
					num++;
				}
			}
		}
		result.TotalRows = num;
		result.TotalRowsIncludingDuplicates = num;
		result.IsTotalRowsExact = false;
	}
}
