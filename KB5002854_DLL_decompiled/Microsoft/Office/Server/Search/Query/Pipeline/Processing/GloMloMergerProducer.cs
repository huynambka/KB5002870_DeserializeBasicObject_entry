using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal sealed class GloMloMergerProducer : SingleOutputProducer<GloMloMergerOperator>
{
	private int inputFieldCount;

	private readonly IUpdateableRecord holder;

	private int outputFieldPos;

	private IUpdateableResultTableCollectionField outputField;

	private readonly LogContext log = GloMloMergerOperator.LogContext;

	public GloMloMergerProducer(IRecordSetTypeDescriptor outputType)
	{
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(outputType.RecordType);
		holder = val.CreateUpdatableRecord();
	}

	protected override void Initialize()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		((RecordProducerBase<GloMloMergerOperator>)(object)this).Initialize();
		IRecordTypeDescriptor recordType = ((RecordProducerBase<GloMloMergerOperator>)(object)this).InputProperties.RecordSetType.RecordType;
		inputFieldCount = recordType.Count;
		((RecordProducerBase<GloMloMergerOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<GloMloMergerOperator>)(object)this).OutputType, (IRecord)(object)holder);
		outputFieldPos = ((RecordProducerBase<GloMloMergerOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.MarsResultsFieldName);
		outputField = (IUpdateableResultTableCollectionField)holder[outputFieldPos];
	}

	public override void ProcessRecord(IRecord record)
	{
		byte[] regularEdges = GetRegularEdges(record);
		byte[] selfContainedEdges = GetSelfContainedEdges(record);
		IList<double> selfContainedEdgesRanks = GetSelfContainedEdgesRanks(record);
		ResultTableCollection marsResults = GetMarsResults(record);
		int rowLimit = GetRowLimit(record);
		GetTenantId(record);
		IList<string> selectProperties = GetSelectProperties(record);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		ResultTableCollection resultTableCollectionValue = GloMloMerger.Merge(regularEdges, selfContainedEdges, selfContainedEdgesRanks, marsResults, selectProperties, rowLimit);
		holder.UpdateFrom(record, inputFieldCount);
		outputField.ResultTableCollectionValue = resultTableCollectionValue;
		base.SetNextRecord((IRecord)(object)holder);
		stopwatch.Stop();
		ULS.SendTraceTag(3678364u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
	}

	private Guid GetTenantId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.TenantIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.TenantIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private byte[] GetRegularEdges(IRecord record)
	{
		return GetBlobValue(record, ((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.RegularEdgesFieldName);
	}

	private byte[] GetSelfContainedEdges(IRecord record)
	{
		return GetBlobValue(record, ((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.SelfContainedEdgesFieldName);
	}

	private byte[] GetBlobValue(IRecord record, string propertyName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		byte[] result = null;
		if (Fields.IsFieldNameSet(propertyName))
		{
			result = ((IUpdateableBlobField)record[propertyName]).BlobValue;
		}
		return result;
	}

	private int GetRowLimit(IRecord record)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.RowLimitFieldName))
		{
			result = ((IInt32Field)record[((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.RowLimitFieldName]).Int32Value;
		}
		return result;
	}

	private IList<string> GetSelectProperties(IRecord record)
	{
		IList<string> result = null;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.SelectPropertiesFieldName))
		{
			result = ((IListField<string>)(object)record[((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.SelectPropertiesFieldName]).List;
		}
		return result;
	}

	private IList<double> GetSelfContainedEdgesRanks(IRecord record)
	{
		IList<double> result = null;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.SelfContainedEdgesRanksFieldName))
		{
			IList<double?> list = ((IListField<double?>)(object)record[((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.SelfContainedEdgesRanksFieldName]).List;
			if (list == null)
			{
				return null;
			}
			result = list.Select((double? r) => r.Value).ToList();
		}
		return result;
	}

	private ResultTableCollection GetMarsResults(IRecord record)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ResultTableCollection result = null;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.MarsResultsFieldName))
		{
			IUpdateableResultTableCollectionField updateableResultTableCollectionField = (IUpdateableResultTableCollectionField)record[((RecordProducerBase<GloMloMergerOperator>)(object)this).Operator.MarsResultsFieldName];
			result = (ResultTableCollection)((IUpdateableField)updateableResultTableCollectionField).Value;
		}
		return result;
	}
}
