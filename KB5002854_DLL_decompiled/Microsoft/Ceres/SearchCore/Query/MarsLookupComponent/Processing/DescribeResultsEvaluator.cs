using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Buffering;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;
using Microsoft.Ceres.SearchCore.Utils.Fields;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class DescribeResultsEvaluator : Evaluator
{
	private sealed class QueryInputHandler
	{
		private readonly IRecordSetSink follower;

		private readonly QueryOutputProducer producer;

		private readonly Edge outputEdge;

		private readonly string metadataOutputFieldName;

		private readonly IEnumerable<string> retainFields;

		private DocSumResultSet resultOutput;

		private readonly DescribeResultsOperator op;

		public QueryInputHandler(IRecordSetSink follower, Edge outputEdge, string metadataOutputFieldName, DescribeResultsOperator op, IEnumerable<string> retFields)
		{
			this.follower = follower;
			this.outputEdge = outputEdge;
			this.metadataOutputFieldName = metadataOutputFieldName;
			this.op = op;
			retainFields = retFields;
			producer = new QueryOutputProducer();
		}

		internal void SetResultOutput(DocSumResultSet resOutput)
		{
			resultOutput = resOutput;
		}

		public void Put(IRecord record)
		{
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			if (!record.Metadata.FlushRecord)
			{
				ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
				string indexSystemName;
				Guid tenantId;
				int schemaId = op.GetSchemaId(schemaLookup, record, out indexSystemName, out tenantId);
				producer.TransferQueryRecord(record);
				producer.QueryOutputHolder.Metadata.FlushRecord = false;
				follower.Put((IRecord)(object)producer.QueryOutputHolder);
				IList<FieldSpec> list = ((op.Fields == null) ? new List<FieldSpec>() : new List<FieldSpec>(op.FieldsToRetrieve));
				int count = list.Count;
				HashSet<string> hashSet = new HashSet<string>();
				foreach (FieldSpec item in list)
				{
					hashSet.Add(item.ResultName.ToLowerInvariant());
				}
				if (op.ExtraFieldsFieldName != null)
				{
					IList<string> list2 = ((IListField<string>)(object)record[op.ExtraFieldsFieldName]).List;
					if (list2 != null)
					{
						IEnumerable<FieldSpec> fieldSpecs = schemaLookup.GetFieldSpecs(schemaId, list2, hashSet.Add, null, normalizeNames: false);
						CollectionUtils.AddAll<FieldSpec, FieldSpec>((ICollection<FieldSpec>)list, fieldSpecs);
					}
				}
				long? newGenerationId = ((op.GenerationIdFieldName == null) ? ((long?)null) : ((IInt64Field)record[op.GenerationIdFieldName]).NullableInt64Value);
				long num = 0L;
				if (Fields.IsFieldNameSet(op.TimeoutFieldName))
				{
					num = ((IInt64Field)record[op.TimeoutFieldName]).Int64Value;
				}
				TimeSpan timeout = ((num < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num));
				Guid guid = ((!Fields.IsFieldNameSet(op.CorrelationIdFieldName)) ? Guid.Empty : ((record[op.CorrelationIdFieldName] == null) ? Guid.Empty : (((IGuidField)record[op.CorrelationIdFieldName]).GuidValue.HasValue ? ((IGuidField)record[op.CorrelationIdFieldName]).GuidValue.Value : Guid.Empty)));
				string text = (record.Descriptor.Type.Contains("SearchTerms") ? ((IStringField)record["SearchTerms"]).StringValue : null);
				text = text ?? string.Empty;
				IField obj = record[op.QueryTreeFieldName];
				ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
				IQuery val2 = ((val.TreeNode == null) ? null : MarsLookupProducer.CreateCheetahQuery(val.TreeNode, null, guid, tenantId));
				resultOutput.Configure(Packer.Pack((ICheetahMessage)(object)val2), tenantId, guid, text, (ITermStatistics)((op.TermStatisticsFieldName == null) ? ((ITermStatisticsField)null) : ((ITermStatisticsField)record[op.TermStatisticsFieldName])), list, count, newGenerationId, indexSystemName, timeout);
			}
			else
			{
				producer.QueryOutputHolder.Metadata.FlushRecord = true;
				follower.Put((IRecord)(object)producer.QueryOutputHolder);
			}
		}

		public void SetProperties(RecordSetProperties properties)
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected O, but got Unknown
			producer.Initialize(properties, outputEdge.RecordSetType.RecordType, metadataOutputFieldName, retainFields);
			follower.SetProperties(new RecordSetProperties(outputEdge.RecordSetType, (IRecord)(object)producer.QueryOutputHolder));
		}

		public void Close()
		{
			follower.Close();
		}
	}

	private sealed class DocSumResultSet : IRecordSet, IEnumerable<IRecord>, IEnumerable, IEnumerator<IRecord>, IDisposable, IEnumerator
	{
		private readonly LogContext log = DescribeResultsOperator.LogContext;

		private IRecordSet docIdInput;

		private IFifoRecordBuffer inputRecords;

		private IEnumerator<IRecord> recordsRead;

		private QueryResult results;

		private int resultIndex;

		private int currentNumResults;

		private readonly IMarsLookupService lookup;

		private readonly int maxBuffer;

		private bool flushAfterCurrentBuffer;

		private IField[] resultHolderFields;

		private ISettableRecord resultOutputHolder;

		private IUpdateableInt64Field rankField;

		private IUpdateableInt64Field docIdField;

		private IUpdateableBucketField otherField;

		private IList<IUpdateableField> fieldsToUpdate;

		private IList<Pair<int, IUpdateableField>> fieldsToCopy;

		private readonly RecordSetProperties props;

		private byte[] query;

		private Guid tenantId;

		private Guid correlationId;

		private string routingId;

		private ITermStatistics termStatistics;

		private IList<FieldSpec> fields;

		private int indexFromWhichExtraFieldsBegin;

		private long? generationId;

		private string indexSystemName;

		private TimeSpan timeout;

		private readonly string docIdInputFieldName;

		private Pair<IUpdateableField, AbstractTypeDescriptor>[] extraFields;

		private long seqId;

		private IRecordSet queryInput;

		private QueryInputHandler queryInputHandler;

		object IEnumerator.Current => Current;

		public IRecord Current => (IRecord)(object)resultOutputHolder;

		private bool IsDone { get; set; }

		public bool IsAfterLast => IsDone;

		public RecordSetProperties Properties => props;

		public DocSumResultSet(IMarsLookupService lookup, IRecordSet docIdInput, DescribeResultsOperator op, IEvaluationContext ctx, IRecordSet queryInput, QueryInputHandler queryInputHandler)
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected O, but got Unknown
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Expected O, but got Unknown
			this.lookup = lookup;
			this.docIdInput = docIdInput;
			this.queryInput = queryInput;
			this.queryInputHandler = queryInputHandler;
			seqId = 0L;
			maxBuffer = op.BatchSize;
			docIdInputFieldName = op.DocIdFieldName;
			QueryResult val = new QueryResult();
			val.TotalResults = 0L;
			results = val;
			resultIndex = 0;
			bool found;
			int output = MarsLookupUtils.GetOutput(op.ResultOutputLabel, out found, op.Outputs);
			IRecordTypeDescriptor recordType = op.Outputs[output].RecordSetType.RecordType;
			inputRecords = ctx.GetRecordBufferFactory((OperatorBase)op).CreateFifo(docIdInput.Properties, 16384L);
			Initialize(recordType);
			props = new RecordSetProperties(op.Outputs[output].RecordSetType, (IRecord)(object)resultOutputHolder);
		}

		private void Initialize(IRecordTypeDescriptor resultOutputType)
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected O, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Expected O, but got Unknown
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Expected O, but got Unknown
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			resultHolderFields = (IField[])(object)new IField[resultOutputType.Count];
			fieldsToUpdate = new List<IUpdateableField>();
			fieldsToCopy = new List<Pair<int, IUpdateableField>>();
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(resultOutputType);
			for (int i = 0; i < resultOutputType.Count; i++)
			{
				if (resultOutputType[i].Name.Equals(MarsLookupUtils.ResultRankFieldName))
				{
					rankField = (IUpdateableInt64Field)val[i].CreateField();
					resultHolderFields[i] = (IField)(object)rankField;
					continue;
				}
				if (resultOutputType[i].Name.Equals(MarsLookupUtils.ResultDocIdFieldName))
				{
					docIdField = (IUpdateableInt64Field)val[i].CreateField();
					resultHolderFields[i] = (IField)(object)docIdField;
					continue;
				}
				if (resultOutputType[i].Name.Equals(MarsLookupUtils.ResultOtherFieldName))
				{
					otherField = (IUpdateableBucketField)val[i].CreateField();
					resultHolderFields[i] = (IField)(object)otherField;
					continue;
				}
				if (!((IRecordBuffer)inputRecords).OutputProperties.RecordSetType.RecordType.Contains(resultOutputType[i].Name))
				{
					IUpdateableField val2 = val[i].CreateField();
					fieldsToUpdate.Add(val2);
					resultHolderFields[i] = (IField)(object)val2;
					continue;
				}
				int num = ((IRecordBuffer)inputRecords).OutputProperties.RecordSetType.RecordType.Position(resultOutputType[i].Name);
				if (((IRecordBuffer)inputRecords).OutputProperties.ReusesField(num))
				{
					resultHolderFields[i] = ((IFieldTuple)((IRecordBuffer)inputRecords).OutputProperties.Holder)[num];
					continue;
				}
				resultHolderFields[i] = (IField)(object)val[i].CreateField();
				fieldsToCopy.Add(new Pair<int, IUpdateableField>(num, (IUpdateableField)resultHolderFields[i]));
			}
			resultOutputHolder = val.CreateSettableRecord();
			resultOutputHolder.SetFields(resultHolderFields);
		}

		public IEnumerator<IRecord> GetEnumerator()
		{
			return this;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Configure(byte[] newQuery, Guid newTenantId, Guid correlationId, string routingId, ITermStatistics newTermStatistics, IList<FieldSpec> newFields, int newIndexFromWhichExtraFieldsBegin, long? newGenerationId, string newIndexSystemName, TimeSpan timeout)
		{
			if (!IsDone)
			{
				query = newQuery;
				tenantId = newTenantId;
				this.correlationId = correlationId;
				this.routingId = routingId;
				termStatistics = newTermStatistics;
				fields = newFields;
				indexFromWhichExtraFieldsBegin = newIndexFromWhichExtraFieldsBegin;
				generationId = newGenerationId;
				indexSystemName = newIndexSystemName;
				flushAfterCurrentBuffer = false;
				this.timeout = timeout;
			}
		}

		private void FetchConfiguration()
		{
			while (queryInput.MoveNext())
			{
				IRecord current = queryInput.Current;
				queryInputHandler.Put(current);
				if (current.Metadata.FlushRecord)
				{
					return;
				}
			}
			queryInputHandler.Close();
		}

		public bool MoveNext()
		{
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fe: Expected O, but got Unknown
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			if (IsDone)
			{
				return false;
			}
			if (resultIndex < currentNumResults)
			{
				resultIndex++;
			}
			while (resultIndex == currentNumResults)
			{
				if (flushAfterCurrentBuffer)
				{
					flushAfterCurrentBuffer = false;
					FetchConfiguration();
					if (!docIdInput.Current.Metadata.FlushRecord)
					{
						return false;
					}
					resultOutputHolder.Metadata.SequenceId = ++seqId;
					resultOutputHolder.Metadata.FlushRecord = true;
					return true;
				}
				if (fields == null)
				{
					FetchConfiguration();
				}
				resultOutputHolder.Metadata.FlushRecord = false;
				List<long> list = new List<long>();
				bool flag;
				for (flag = ((IRecordBuffer)inputRecords).ReadCount < maxBuffer; flag && docIdInput.MoveNext() && !docIdInput.Current.Metadata.FlushRecord; flag = ((IRecordBuffer)inputRecords).ReadCount < maxBuffer)
				{
					list.Add(((IInt64Field)docIdInput.Current[docIdInputFieldName]).Int64Value);
					((IRecordBuffer)inputRecords).AddRecord(docIdInput.Current);
				}
				currentNumResults = list.Count;
				resultIndex = 0;
				flushAfterCurrentBuffer = flag;
				if (currentNumResults > resultIndex)
				{
					DateTime utcNow = DateTime.UtcNow;
					IDictionary<string, object> dictionary = new Dictionary<string, object>();
					ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary, tenantId);
					results = lookup.DescribeResultsWithPropertyBag(query, tenantId, Guid.Empty, correlationId, routingId, (IList<long>)list, fields, generationId, indexSystemName, timeout, dictionary);
					generationId = results.GenerationIdUsed;
					TimeSpan timeSpan = DateTime.UtcNow - utcNow;
					timeout -= ((timeSpan > timeout) ? timeout : timeSpan);
					extraFields = new Pair<IUpdateableField, AbstractTypeDescriptor>[fields.Count - indexFromWhichExtraFieldsBegin];
					for (int i = indexFromWhichExtraFieldsBegin; i < fields.Count; i++)
					{
						ref Pair<IUpdateableField, AbstractTypeDescriptor> reference = ref extraFields[i - indexFromWhichExtraFieldsBegin];
						reference = new Pair<IUpdateableField, AbstractTypeDescriptor>(FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.StringType).CreateField(), (AbstractTypeDescriptor)(object)BuiltInTypes.StringType);
					}
				}
				if (recordsRead != null)
				{
					recordsRead.Dispose();
				}
				recordsRead = ((IRecordBuffer)inputRecords).Read();
			}
			recordsRead.MoveNext();
			if (rankField != null)
			{
				rankField.Int64Value = ((IInt64Field)recordsRead.Current[MarsLookupUtils.ResultRankFieldName]).Int64Value;
			}
			docIdField.Int64Value = ((IInt64Field)recordsRead.Current[docIdInputFieldName]).Int64Value;
			foreach (Pair<int, IUpdateableField> item in fieldsToCopy)
			{
				item.Second.UpdateFrom(((IFieldTuple)recordsRead.Current)[item.First]);
			}
			for (int j = 0; j < fieldsToUpdate.Count; j++)
			{
				results.FieldResults[j].TransferValueToField(resultIndex, fieldsToUpdate[j]);
			}
			if (fields.Count > indexFromWhichExtraFieldsBegin)
			{
				IUpdateableBucketField val = (IUpdateableBucketField)recordsRead.Current[MarsLookupUtils.ResultOtherFieldName];
				otherField.Clear();
				for (int k = indexFromWhichExtraFieldsBegin; k < fields.Count; k++)
				{
					results.FieldResults[k].TransferValueToField(resultIndex, extraFields[k - indexFromWhichExtraFieldsBegin].First);
					otherField.AddField(fields[k].Name, (IField)(object)extraFields[k - indexFromWhichExtraFieldsBegin].First, (ITypeDescriptor)(object)extraFields[k - indexFromWhichExtraFieldsBegin].Second);
				}
				if (val.BucketValue != null)
				{
					foreach (KeyValuePair<FieldOccurrence, IField> item2 in val.BucketValue)
					{
						string name = item2.Key.Name;
						ITypeDescriptor type = ((IBucketField)otherField).GetType(name);
						if (type != null)
						{
							if (type == item2.Key.Type)
							{
							}
						}
						else
						{
							otherField.AddField(name, item2.Value, item2.Key.Type);
						}
					}
				}
			}
			resultOutputHolder.Metadata.SequenceId = ++seqId;
			return true;
		}

		public void Reset()
		{
			throw new NotSupportedException("Reset is not supported.");
		}

		public bool MoveTo(int prefix, IRecord record)
		{
			throw new ArgumentException("Prefix is invalid or larger than the sorted prefix");
		}

		public bool MovePast(int prefix, IRecord record)
		{
			throw new ArgumentException("Prefix is invalid or larger than the sorted prefix");
		}

		public void Close()
		{
			IsDone = true;
			if (inputRecords != null)
			{
				((IDisposable)inputRecords).Dispose();
			}
			inputRecords = null;
			if (docIdInput != null)
			{
				docIdInput.Close();
			}
			docIdInput = null;
			if (queryInput != null)
			{
				queryInput.Close();
			}
			queryInput = null;
		}

		public void Dispose()
		{
			Close();
		}
	}

	private readonly IMarsLookupService lookup;

	private DocSumResultSet resultOutput;

	private IRecordSet docIdInput;

	private Edge queryInputEdge;

	private IRecordSet queryInput;

	private Edge outputEdge;

	private IRecordSetSink outputSink;

	public DescribeResultsEvaluator(IMarsLookupService lookup)
	{
		this.lookup = lookup;
	}

	public override void AddOutputSink(Edge outEdge, IRecordSetSink sink)
	{
		((Evaluator)this).AddOutputSink(outEdge, sink);
		outputEdge = outEdge;
		outputSink = sink;
	}

	public override void AddInput(Edge inputEdge, IRecordSet recordSet)
	{
		DescribeResultsOperator describeResultsOperator = (DescribeResultsOperator)((Evaluator)this).Op;
		int targetPosition = inputEdge.GetTargetPosition();
		if (targetPosition == describeResultsOperator.QueryInputIndex)
		{
			queryInput = recordSet;
			queryInputEdge = inputEdge;
		}
		else
		{
			docIdInput = recordSet;
		}
	}

	public override void DoAfterUpstreamInitialization()
	{
		DescribeResultsOperator describeResultsOperator = (DescribeResultsOperator)((Evaluator)this).Op;
		QueryInputHandler queryInputHandler = new QueryInputHandler(outputSink, outputEdge, describeResultsOperator.MetadataOutputFieldName, describeResultsOperator, GetRetainedFields(queryInputEdge, describeResultsOperator));
		resultOutput = new DocSumResultSet(lookup, docIdInput, describeResultsOperator, ((Evaluator)this).Context, queryInput, queryInputHandler);
		queryInputHandler.SetResultOutput(resultOutput);
		queryInputHandler.SetProperties(queryInput.Properties);
	}

	public override IRecordSet GetOutput(Edge output)
	{
		return (IRecordSet)(object)resultOutput;
	}

	private static IEnumerable<string> GetRetainedFields(Edge queryInput, DescribeResultsOperator op)
	{
		if (op.RetainAllFields)
		{
			return ((IEnumerable<FieldOccurrence>)queryInput.RecordSetType.RecordType).Select((FieldOccurrence f) => f.Name);
		}
		return op.RetainFields;
	}
}
