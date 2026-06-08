using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.BuiltInFields;
using Microsoft.Ceres.Evaluation.DataModel.Metadata;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.RecordSets;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class ResultTypeCalculatorEvaluator : AbstractPullEvaluator
{
	private sealed class BucketFieldInfo
	{
		public int Position;

		public string NormalizedName;

		public BucketFieldInfo(int position, string name)
		{
			Position = position;
			NormalizedName = name;
		}
	}

	internal sealed class ResultTypeCalculatorRecordSet : RecordSet
	{
		internal const string _docIdFieldName = "DocId";

		private const int BUCKET_OFFSET = 10000;

		private static string componentName = typeof(ResultTypeCalculatorRecordSet).Name;

		private IQueryPipelineService _queryPipelineService;

		private IList<IRecordSet> _inputs;

		private IRecordSet _metadataInput;

		private IRecordSet _hitsInput;

		private TransformationHandler _transformationHandler;

		private int _CorrelationIdFieldNr;

		private int _ParentCorrelationIdFieldNr;

		private int _SourceIdFieldNr;

		private int _TenantIdFieldNr;

		private int _SearchApplicationIdFieldNr;

		private int _disableResultTypesFieldNr;

		private int _SiteCollectionIdFieldNr;

		private int _IndexSystemFieldNr;

		private int _GenerationIdFieldNr;

		private int _TimeoutFieldNr;

		private int _hitHighlightedPropertiesFieldNr;

		private IUpdateableInt32Field _resultTypeOutputField;

		private IList<ResultTypeCalculator> _calculators;

		private List<IUpdateableRecord> _recordsAll;

		private List<IUpdateableRecord> _recordsDispl;

		private int _nextRecIdx;

		private HashSet<string> _retrieveFields;

		private bool _newQuery;

		private int _bucketFieldPos;

		private Dictionary<int, int> _propertyIdToPosition;

		private Dictionary<string, int> _copyFields;

		private HashSet<string> _bucketFields;

		private Guid _searchApplicationId;

		private Guid _correlationId;

		private Guid _tenantId;

		private Guid _siteCollectionId;

		private string _indexSystem;

		private long _generationId;

		private long _timeout;

		private bool _disableResultTypes;

		private QueryConfiguration _queryConfiguration;

		private IMarsLookupService _lookup;

		private IList<string> _hitHighlightProperties;

		private HashSet<string> _discardAlwaysSelectFields;

		private ISchemaCatalogLookup _schemaLookup;

		public ResultTypeCalculatorRecordSet(IList<IRecordSet> inputs, ResultTypeCalculatorOperator op, IQueryPipelineService queryPipelineService, IEvaluationService evaluationService)
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected O, but got Unknown
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Expected O, but got Unknown
			_queryPipelineService = queryPipelineService;
			_inputs = inputs;
			_metadataInput = _inputs[op.MetadataInputPosition];
			_hitsInput = _inputs[op.HitsInputPosition];
			_transformationHandler = new TransformationHandler(op.Specification, (RecordSetProperties[])(object)new RecordSetProperties[1] { _hitsInput.Properties });
			((RecordSet)this).Properties = _transformationHandler.OutputProperties;
			_CorrelationIdFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.CorrelationIdFieldName].Position;
			_ParentCorrelationIdFieldNr = _metadataInput.Properties.RecordSetType.RecordType["ParentCorrelationId"].Position;
			_SourceIdFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.SourceIdFieldName].Position;
			_TenantIdFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.TenantIdFieldName].Position;
			_SiteCollectionIdFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.SiteCollectionIdFieldName].Position;
			_IndexSystemFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.IndexSystemFieldName].Position;
			_GenerationIdFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.GenerationIdFieldName].Position;
			_TimeoutFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.TimeoutFieldName].Position;
			_SearchApplicationIdFieldNr = _metadataInput.Properties.RecordSetType.RecordType[op.SearchApplicationIdFieldName].Position;
			_disableResultTypesFieldNr = _metadataInput.Properties.RecordSetType.RecordType.Position(op.BypassResultTypesFieldName);
			_hitHighlightedPropertiesFieldNr = _metadataInput.Properties.RecordSetType.RecordType.Position(op.HitHighlightedPropertiesFieldName);
			_resultTypeOutputField = (IUpdateableInt32Field)_transformationHandler.GetHolderFor("ResultTypeId");
			Cleanup();
		}

		private void Cleanup()
		{
			_calculators = null;
			_recordsAll = null;
			_recordsDispl = null;
			_nextRecIdx = -1;
			_retrieveFields = null;
			_newQuery = true;
			_bucketFieldPos = -1;
			_propertyIdToPosition = null;
			_copyFields = null;
			_bucketFields = null;
			_searchApplicationId = Guid.Empty;
			_correlationId = Guid.Empty;
			_disableResultTypes = false;
			_queryConfiguration = null;
			_lookup = null;
			_discardAlwaysSelectFields = null;
			_schemaLookup = null;
			_resultTypeOutputField.Int32Value = -1;
		}

		protected override bool DoFirstMoveNext()
		{
			Cleanup();
			return ((RecordSet)this).DoMoveNext();
		}

		protected override bool DoMoveNext()
		{
			if (_newQuery)
			{
				if (!PrepareToRead())
				{
					return false;
				}
				_newQuery = false;
				if (_disableResultTypes)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2200131u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : ResultTypes are disabled.");
					}
				}
				else
				{
					ReadDataRecords(_searchApplicationId);
					RetrieveDisplayFields(_correlationId, _searchApplicationId);
					RemoveUnusedAlwaysSelectFields();
				}
			}
			if (_disableResultTypes)
			{
				if (_hitsInput.MoveNext())
				{
					IUpdateableRecord val = _transformationHandler.OutputProperties.Holder.Descriptor.CreateUpdatableRecord();
					val.UpdateFrom(_hitsInput.Current, ((IFieldTuple)_hitsInput.Current).Count);
					((RecordSet)this).Current = (IRecord)(object)val;
					return true;
				}
				return false;
			}
			if (_nextRecIdx < _recordsAll.Count)
			{
				((RecordSet)this).Current = (IRecord)(object)_recordsAll[_nextRecIdx];
				_nextRecIdx++;
				return true;
			}
			return false;
		}

		protected override void DoClose()
		{
			_metadataInput.Close();
			_hitsInput.Close();
		}

		private void ReadDataRecords(Guid searchApplicationId)
		{
			bool flag = true;
			_bucketFieldPos = -1;
			_recordsAll = new List<IUpdateableRecord>();
			_recordsDispl = new List<IUpdateableRecord>();
			_nextRecIdx = 0;
			_retrieveFields = new HashSet<string>();
			_copyFields = new Dictionary<string, int>();
			if (_queryConfiguration != null && _queryConfiguration.AlwaysSelectFieldsFromResultTypes != null)
			{
				_discardAlwaysSelectFields = new HashSet<string>(_queryConfiguration.AlwaysSelectFieldsFromResultTypes, StringComparer.OrdinalIgnoreCase);
			}
			int num2 = default(int);
			while (_hitsInput.MoveNext())
			{
				bool flag2 = false;
				List<int> list = new List<int>();
				if (_hitsInput.Current.Metadata.FlushRecord)
				{
					_transformationHandler.OutputProperties.Holder.Metadata.FlushRecord = true;
				}
				else
				{
					_transformationHandler.Update(0, _hitsInput.Current);
					_transformationHandler.OutputProperties.Holder.Metadata.FlushRecord = false;
					if (flag)
					{
						flag = false;
						GetFieldInfo(_hitsInput.Current, searchApplicationId);
					}
					List<string> list2 = null;
					_resultTypeOutputField.Int32Value = -1;
					bool flag3 = true;
					list.Clear();
					if (_calculators != null)
					{
						for (int num = _calculators.Count - 1; num >= 0; num--)
						{
							ResultTypeCalculator resultTypeCalculator = _calculators[num];
							if (((ExpressionList<int>)resultTypeCalculator).ExecuteAll(_hitsInput.Current, ref num2, (IList<int>)list) && flag3)
							{
								flag3 = false;
								list2 = resultTypeCalculator.GetDisplayFields(num2);
								_resultTypeOutputField.Int32Value = num2;
							}
						}
					}
					if (list2 != null)
					{
						foreach (string item in list2)
						{
							if (_discardAlwaysSelectFields != null)
							{
								_discardAlwaysSelectFields.Remove(item);
							}
							if (_hitsInput.Current.Descriptor.Type.Contains(item) || (_bucketFieldPos >= 0 && _bucketFields.Contains(item.ToLowerInvariant())))
							{
								continue;
							}
							int schemaId;
							IndexSystemField indexSystemField = QueryPipelineComponent.GetIndexSystemField(_schemaLookup, item, _tenantId, _siteCollectionId, _indexSystem, out schemaId);
							if (indexSystemField == null)
							{
								ULS.SendTraceTag(2200133u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Failed to retrieve Property Information for Field ");
							}
							else if (_propertyIdToPosition.ContainsKey(indexSystemField.Pid))
							{
								_copyFields[item] = _propertyIdToPosition[indexSystemField.Pid];
								if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
								{
									ULS.SendTraceTag(2200134u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Field is alias for existing field, its value will be copied.");
								}
							}
							else
							{
								_retrieveFields.Add(item);
								flag2 = true;
							}
						}
					}
				}
				IUpdateableRecord val = _transformationHandler.OutputProperties.Holder.Descriptor.CreateUpdatableRecord();
				val.UpdateFrom(_transformationHandler.OutputProperties.Holder);
				_recordsAll.Add(val);
				if (flag2)
				{
					_recordsDispl.Add(val);
				}
				if (_hitsInput.Current.Metadata.FlushRecord)
				{
					break;
				}
				IUpdateableField obj = val[_bucketFieldPos];
				IUpdateableBucketField val2 = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
				ListDescriptor<int?> val3 = StandardFields.ListDescriptor<int?>((ITypeDescriptor)(object)BuiltInTypes.Int32Type);
				IUpdateableListField<int?> val4 = ((FieldImplDescriptorBase<ListType>)(object)val3).CreateField() as IUpdateableListField<int?>;
				foreach (int item2 in list)
				{
					val4.Add((int?)item2);
				}
				val2.RemoveField("ResultTypeIdList");
				val2.RemoveField("ResultTypeId");
				val2.AddField("ResultTypeIdList", (IField)(object)val4, ((FieldImplDescriptorBase<ListType>)(object)val3).Type);
			}
		}

		private bool GetFieldInfo(IRecord record, Guid searchApplicationId)
		{
			int num = -1;
			_bucketFieldPos = -1;
			_propertyIdToPosition = new Dictionary<int, int>();
			_bucketFields = new HashSet<string>();
			_schemaLookup = ((QueryPipelineComponent)_queryPipelineService).GetSchemaLookup();
			for (int i = 0; i < record.Descriptor.Type.Count; i++)
			{
				FieldOccurrence val = record.Descriptor.Type[i];
				if (val.Type.FieldType == ((AbstractTypeDescriptor)BuiltInTypes.BucketType).FieldType)
				{
					if (val.Name == "Other")
					{
						_bucketFieldPos = val.Position;
					}
					else if (num < 0)
					{
						num = val.Position;
					}
				}
				int schemaId;
				IndexSystemField indexSystemField = QueryPipelineComponent.GetIndexSystemField(_schemaLookup, val.Name, _tenantId, _siteCollectionId, _indexSystem, out schemaId);
				if (indexSystemField != null)
				{
					_propertyIdToPosition[indexSystemField.Pid] = i;
				}
				else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200135u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Field is not a managed property");
				}
			}
			if (_bucketFieldPos < 0)
			{
				_bucketFieldPos = num;
			}
			if (_bucketFieldPos < 0)
			{
				ULS.SendTraceTag(2230036u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "Cannot find bucket field");
				return false;
			}
			IField obj = ((IFieldTuple)record)[_bucketFieldPos];
			IBucketField val2 = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			for (int j = 0; j < val2.FieldCount; j++)
			{
				string text = val2.Name(j);
				int schemaId2;
				IndexSystemField indexSystemField2 = QueryPipelineComponent.GetIndexSystemField(_schemaLookup, text, _tenantId, _siteCollectionId, _indexSystem, out schemaId2);
				if (indexSystemField2 != null)
				{
					_propertyIdToPosition[indexSystemField2.Pid] = j + 10000;
				}
				else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200136u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Field is not a managed property");
				}
				_bucketFields.Add(text.ToLowerInvariant());
			}
			return true;
		}

		private void CopyAliasFields()
		{
			if (_copyFields.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < _recordsAll.Count; i++)
			{
				IUpdateableRecord val = _recordsAll[i];
				IUpdateableField obj = val[_bucketFieldPos];
				IUpdateableBucketField val2 = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
				foreach (KeyValuePair<string, int> copyField in _copyFields)
				{
					int value = copyField.Value;
					IUpdateableField val3;
					ITypeDescriptor type;
					if (value >= 10000)
					{
						value -= 10000;
						val3 = ((IBucketField)val2)[value].Duplicate();
						type = ((IBucketField)val2).GetType(value);
					}
					else
					{
						val3 = ((IField)val[value]).Duplicate();
						type = ((IRecord)val).Descriptor[value].Type;
					}
					val2.AddField(copyField.Key, (IField)(object)val3, type);
				}
			}
		}

		private void RetrieveDisplayFields(Guid correlationId, Guid searchApplicationId)
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected O, but got Unknown
			//IL_0485: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Expected O, but got Unknown
			if (_bucketFieldPos < 0)
			{
				return;
			}
			CopyAliasFields();
			if (_recordsDispl.Count == 0)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200138u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : There are no data records to retrieve display fields for.");
				}
				return;
			}
			List<long> list = new List<long>();
			List<string> list2 = new List<string>();
			foreach (IUpdateableRecord item in _recordsDispl)
			{
				if (!((IRecordMetadata)item.Metadata).FlushRecord)
				{
					IInt64Field val = (IInt64Field)item["DocId"];
					list.Add(val.Int64Value);
				}
			}
			int num = 0;
			foreach (string retrieveField in _retrieveFields)
			{
				list2.Add(retrieveField);
				num++;
			}
			if (list2.Contains("HitHighlightedSummary"))
			{
				list2.Add("DocumentSummarySize");
				list2.Add("DocumentSummary");
			}
			Guid guid = Guid.NewGuid();
			ULS.SendTraceTag(2200139u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Retrieving display {0} fields for CorrelationId={1}, FeedbackQueryCorrelationId={2}", new object[3]
			{
				num,
				correlationId.ToString(),
				guid.ToString()
			});
			Dictionary<long, IRecord> dictionary = null;
			ULS.CorrelationStart(guid);
			try
			{
				dictionary = DisplayResults.RetrieveRecords(list, list2, _queryPipelineService, _lookup, _generationId, _timeout, guid, _tenantId, _siteCollectionId, _indexSystem, "DocId");
			}
			finally
			{
				ULS.CorrelationEnd();
			}
			if (dictionary.Count == 0 || dictionary == null)
			{
				ULS.SendTraceTag(2200140u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : We did not receive back any records from GetDisplayRecsFromMarsLookup");
				return;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				foreach (KeyValuePair<long, IRecord> item2 in dictionary)
				{
					ULS.SendTraceTag(2200141u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Display rec: " + item2.Value);
				}
			}
			int num2 = -1;
			IRecord val2 = null;
			using (Dictionary<long, IRecord>.Enumerator enumerator4 = dictionary.GetEnumerator())
			{
				if (enumerator4.MoveNext())
				{
					val2 = enumerator4.Current.Value;
				}
			}
			for (int i = 0; i < val2.Descriptor.Type.Count; i++)
			{
				FieldOccurrence val3 = val2.Descriptor.Type[i];
				if (string.Compare(val3.Name, "DocId", ignoreCase: true) == 0)
				{
					num2 = i;
					break;
				}
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<string> list3 = new List<string>();
			if (_hitHighlightProperties != null)
			{
				foreach (string hitHighlightProperty in _hitHighlightProperties)
				{
					hashSet.Add(hitHighlightProperty);
					list3.Add(hitHighlightProperty);
				}
			}
			List<string> list4 = new List<string>();
			IRecord val4 = dictionary.Values.FirstOrDefault();
			for (int j = 0; j < ((IFieldTuple)val4).Count; j++)
			{
				FieldOccurrence val5 = val4.Descriptor.Type[j];
				if (val5.Type.FieldType == ((AbstractTypeDescriptor)BuiltInTypes.StringType).FieldType && !hashSet.Contains(val5.Name))
				{
					hashSet.Add(val5.Name);
					list4.Add(val5.Name);
				}
			}
			foreach (string item3 in list4)
			{
				list3.Add(item3);
			}
			_queryConfiguration.HitHighlightedProperties = list3;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				if (list4.Count > 0)
				{
					ULS.SendTraceTag(2230037u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "Adding the following properties to HitHighlightedProperties");
				}
				else
				{
					ULS.SendTraceTag(2230038u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "Adding no properties to HitHighlightedProperties");
				}
			}
			for (int k = 0; k < _recordsAll.Count; k++)
			{
				IUpdateableRecord val6 = _recordsAll[k];
				IUpdateableField obj = val6[_bucketFieldPos];
				IUpdateableBucketField val7 = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
				IInt64Field val8 = (IInt64Field)val6["DocId"];
				IRecord val9 = null;
				bool flag = false;
				if (dictionary.ContainsKey(val8.Int64Value))
				{
					val9 = dictionary[val8.Int64Value];
				}
				else
				{
					val9 = val2;
					flag = true;
				}
				for (int l = 0; l < ((IFieldTuple)val9).Count; l++)
				{
					if (l == num2)
					{
						continue;
					}
					FieldOccurrence val10 = val9.Descriptor.Type[l];
					if (!_bucketFields.Contains(val10.Name.ToLowerInvariant()))
					{
						IUpdateableField val11 = val9.Descriptor[l].CreateField();
						if (!flag)
						{
							val11.UpdateFrom(((IFieldTuple)val9)[l]);
						}
						val7.AddField(val10.Name, (IField)(object)val11, val10.Type);
					}
					else
					{
						ULS.SendTraceTag(2200142u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : " + $"Field already exists in the bucket, it should not have been retrieved from Mars");
					}
				}
			}
		}

		private void RemoveUnusedAlwaysSelectFields()
		{
			if (_bucketFieldPos < 0 || _discardAlwaysSelectFields == null || _discardAlwaysSelectFields.Count == 0)
			{
				return;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				StringBuilder stringBuilder = new StringBuilder(": The following unused properties for result types with OptimizeForFrequentUse option enabled will be removed: ");
				foreach (string discardAlwaysSelectField in _discardAlwaysSelectFields)
				{
					stringBuilder.Append(discardAlwaysSelectField);
					stringBuilder.Append(", ");
				}
				ULS.SendTraceTag(2433803u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + stringBuilder.ToString());
			}
			for (int i = 0; i < _recordsAll.Count; i++)
			{
				IUpdateableRecord val = _recordsAll[i];
				IUpdateableField obj = val[_bucketFieldPos];
				IUpdateableBucketField val2 = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
				foreach (string discardAlwaysSelectField2 in _discardAlwaysSelectFields)
				{
					val2.RemoveField(discardAlwaysSelectField2);
				}
			}
		}

		private bool PrepareToRead()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected O, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected O, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Expected O, but got Unknown
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Expected O, but got Unknown
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected O, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Expected O, but got Unknown
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Expected O, but got Unknown
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Expected O, but got Unknown
			IGuidField val = null;
			IGuidField val2 = null;
			IGuidField val3 = null;
			IGuidField val4 = null;
			IGuidField val5 = null;
			IBooleanField val6 = null;
			IGuidField val7 = null;
			IStringField val8 = null;
			IInt64Field val9 = null;
			IInt64Field val10 = null;
			IListField<string> val11 = null;
			if (!_metadataInput.MoveNext())
			{
				ULS.SendTraceTag(2200143u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : There are no metadata input records to read correllation id");
				return false;
			}
			val = (IGuidField)((IFieldTuple)_metadataInput.Current)[_CorrelationIdFieldNr];
			val2 = (IGuidField)((IFieldTuple)_metadataInput.Current)[_ParentCorrelationIdFieldNr];
			val3 = (IGuidField)((IFieldTuple)_metadataInput.Current)[_SourceIdFieldNr];
			val5 = (IGuidField)((IFieldTuple)_metadataInput.Current)[_SearchApplicationIdFieldNr];
			val4 = (IGuidField)((IFieldTuple)_metadataInput.Current)[_TenantIdFieldNr];
			val7 = (IGuidField)((IFieldTuple)_metadataInput.Current)[_SiteCollectionIdFieldNr];
			val8 = (IStringField)((IFieldTuple)_metadataInput.Current)[_IndexSystemFieldNr];
			val9 = (IInt64Field)((IFieldTuple)_metadataInput.Current)[_GenerationIdFieldNr];
			val10 = (IInt64Field)((IFieldTuple)_metadataInput.Current)[_TimeoutFieldNr];
			val11 = (IListField<string>)(object)((IFieldTuple)_metadataInput.Current)[_hitHighlightedPropertiesFieldNr];
			if (_disableResultTypesFieldNr >= 0)
			{
				IField obj = ((IFieldTuple)_metadataInput.Current)[_disableResultTypesFieldNr];
				val6 = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
			}
			while (_metadataInput.MoveNext())
			{
			}
			if ((val == null && val2 == null) || val3 == null || val5 == null)
			{
				ULS.SendTraceTag(2200144u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Metadata input does not contain non-flush record");
				return false;
			}
			if (val6 != null && !((IField)val6).IsNull())
			{
				_disableResultTypes = val6.BooleanValue;
			}
			if (_disableResultTypes)
			{
				return true;
			}
			Guid guid = Guid.Empty;
			Guid correlationId = Guid.Empty;
			Guid sourceId = val3.GuidValue ?? Guid.Empty;
			_searchApplicationId = val5.GuidValue ?? Guid.Empty;
			if (val2 != null)
			{
				guid = val2.GuidValue ?? Guid.Empty;
			}
			if (val != null && !((IField)val).IsNull())
			{
				correlationId = val.GuidValue ?? Guid.Empty;
			}
			if (Guid.Empty != guid)
			{
				_correlationId = guid;
			}
			else
			{
				_correlationId = correlationId;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200145u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Parent Correlation Id = " + guid.ToString() + ", Correlation Id = " + correlationId.ToString() + ", Using this one: " + _correlationId.ToString());
			}
			_tenantId = Guid.Empty;
			_siteCollectionId = Guid.Empty;
			_indexSystem = null;
			_generationId = -1L;
			_timeout = 60000L;
			if (val4 != null && !((IField)val4).IsNull())
			{
				_tenantId = val4.GuidValue ?? Guid.Empty;
			}
			if (val7 != null && !((IField)val7).IsNull())
			{
				_siteCollectionId = val7.GuidValue ?? Guid.Empty;
			}
			if (val8 != null && !((IField)val8).IsNull())
			{
				_indexSystem = val8.StringValue;
			}
			if (val9 != null && !((IField)val9).IsNull())
			{
				_generationId = val9.Int64Value;
			}
			if (val10 != null && !((IField)val10).IsNull())
			{
				_timeout = val10.Int64Value;
			}
			if (_timeout <= 0)
			{
				_timeout = 60000L;
			}
			_queryConfiguration = _queryPipelineService.GetQueryConfiguration(_correlationId);
			if (_queryConfiguration == null)
			{
				ULS.SendTraceTag(2200146u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Failed to retrieve Query Configuration using Correlation Id = " + _correlationId.ToString() + " (Parent CorrelationId = " + guid.ToString() + ", Correlation Id = " + correlationId.ToString() + ")");
				_calculators = null;
			}
			else
			{
				_calculators = _queryConfiguration.GetResultTypeCalculators(sourceId);
				if (_calculators == null)
				{
					ULS.SendTraceTag(2200147u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : QueryConfiguration.calculators is null");
				}
			}
			if (_queryConfiguration != null)
			{
				_lookup = _queryConfiguration.GetMarsLookupService();
			}
			if (_lookup == null)
			{
				ULS.SendTraceTag(2200148u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Reference to MarsLookupService is null, unable to obtain display fields");
			}
			_hitHighlightProperties = val11.List;
			return true;
		}
	}

	private readonly IQueryPipelineService _queryPipelineService;

	private readonly IEvaluationService _evaluationService;

	public ResultTypeCalculatorEvaluator(IQueryPipelineService queryPipelineService, IEvaluationService evaluationService)
	{
		_queryPipelineService = queryPipelineService;
		_evaluationService = evaluationService;
	}

	protected override IRecordSet SetupOutput(Edge outputEdge, IList<IRecordSet> inputs)
	{
		return (IRecordSet)(object)new ResultTypeCalculatorRecordSet(inputs, (ResultTypeCalculatorOperator)((Evaluator)this).Op, _queryPipelineService, _evaluationService);
	}
}
