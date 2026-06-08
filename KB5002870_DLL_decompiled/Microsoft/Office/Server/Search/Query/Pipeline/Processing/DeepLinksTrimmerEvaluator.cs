using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Ceres.ContentEngine.Util.IndexLookup;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class DeepLinksTrimmerEvaluator : QueryPipelineEvaluatorBase<DeepLinksTrimmerOperator>
{
	private sealed class DeepLinksTrimmerProducer : QueryPipelineProducerBase<DeepLinksTrimmerOperator>
	{
		internal const string DEEP_LINKS_KEY = "deeplinks";

		private int _resultCollectionInputFieldPosition;

		private int _securityInputFieldPosition;

		private int _correlationIdInputFieldPosition;

		private int _sourceIdInputFieldPosition;

		private int _tenantIdInputFieldPosition;

		private int _propertyBagInputFieldPosition;

		public static readonly Guid PeopleSourceGuid = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");

		private Dictionary<string, string> dDeepLinks;

		public IEvaluationService EvaluationService { get; private set; }

		public IOperatorDecorator Decorator { get; private set; }

		internal DeepLinksTrimmerProducer(IQueryPipelineService service, IEvaluationService evaluationService, IOperatorDecorator decorator)
			: base(service)
		{
			EvaluationService = evaluationService;
			Decorator = decorator;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_resultCollectionInputFieldPosition = ((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.ResultCollectionFieldName);
			_securityInputFieldPosition = ((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SecurityFieldName);
			_correlationIdInputFieldPosition = ((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.CorrelationIdFieldName);
			_sourceIdInputFieldPosition = ((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SourceIdFieldName);
			_tenantIdInputFieldPosition = ((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.TenantIdFieldName);
			_propertyBagInputFieldPosition = ((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<DeepLinksTrimmerOperator>)(object)this).Operator.PropertyBagFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected O, but got Unknown
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			Guid guid = ((IGuidField)((IFieldTuple)record)[_sourceIdInputFieldPosition]).GuidValue ?? Guid.Empty;
			Guid tenantId = ((IGuidField)((IFieldTuple)record)[_tenantIdInputFieldPosition]).GuidValue ?? Guid.Empty;
			if (!object.Equals(guid, PeopleSourceGuid))
			{
				dDeepLinks = new Dictionary<string, string>();
				ResultTableCollection val = null;
				IUpdateableResultTableCollectionField updateableResultTableCollectionField = (IUpdateableResultTableCollectionField)((IFieldTuple)record)[_resultCollectionInputFieldPosition];
				if (updateableResultTableCollectionField != null)
				{
					val = updateableResultTableCollectionField.ResultTableCollectionValue;
				}
				string stringValue = ((IUpdateableStringField)((IFieldTuple)record)[_securityInputFieldPosition]).StringValue;
				Guid guid2 = Guid.Empty;
				if (_correlationIdInputFieldPosition > 0)
				{
					guid2 = ((IUpdateableGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition]).GuidValue ?? Guid.Empty;
				}
				foreach (ResultTable item in val)
				{
					if (item.RowCount <= 0 || !item.Table.Columns.Contains("deeplinks"))
					{
						continue;
					}
					int ordinal = item.GetOrdinal("deeplinks");
					if (ordinal < 0)
					{
						continue;
					}
					DataRowCollection resultRows = item.ResultRows;
					foreach (DataRow item2 in resultRows)
					{
						string text = item2[ordinal].ToString();
						if (text == null)
						{
							continue;
						}
						if (text.Length > 0)
						{
							string[] array = text.Split(' ');
							string[] array2 = array;
							foreach (string key in array2)
							{
								if (!dDeepLinks.ContainsKey(key))
								{
									dDeepLinks[key] = null;
								}
							}
						}
						else
						{
							item2[ordinal] = null;
						}
					}
				}
				if (dDeepLinks.Count > 0)
				{
					string routingId = null;
					IField obj = ((IFieldTuple)record)[_propertyBagInputFieldPosition];
					IBucketField val2 = (IBucketField)(object)((obj is IBucketField) ? obj : null);
					if (val2 != null)
					{
						int num = val2.Position("RoutingId");
						if (num > -1)
						{
							routingId = val2[num].Value as string;
						}
					}
					Guid correlationId = Guid.NewGuid();
					ULS.SendTraceTag(2389858u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "DeepLinksTrimmer: Issuing feedback query with correlation id {0} parent correlation id {1}", new object[2]
					{
						correlationId.ToString(),
						guid2.ToString()
					});
					DeepLinksQueryHelper deepLinksQueryHelper = new DeepLinksQueryHelper(EvaluationService, Decorator, dDeepLinks, stringValue, tenantId, correlationId, routingId);
					if (!((CTSIndexQueryHelper)deepLinksQueryHelper).Execute())
					{
						dDeepLinks = new Dictionary<string, string>();
					}
				}
				if (dDeepLinks.Count > 0)
				{
					foreach (ResultTable item3 in val)
					{
						if (item3.RowCount <= 0 || !item3.Table.Columns.Contains("deeplinks"))
						{
							continue;
						}
						int ordinal2 = item3.GetOrdinal("deeplinks");
						DataRowCollection resultRows2 = item3.ResultRows;
						HashSet<string> hashSet = new HashSet<string>();
						int num2 = 0;
						foreach (DataRow item4 in resultRows2)
						{
							if (num2 == 3)
							{
								item4[ordinal2] = null;
								continue;
							}
							string text2 = item4[ordinal2].ToString();
							if (text2 == null || text2.Length <= 0)
							{
								continue;
							}
							StringBuilder stringBuilder = new StringBuilder();
							string[] array3 = text2.Split(' ');
							string[] array4 = array3;
							foreach (string text3 in array4)
							{
								if (!hashSet.Contains(text3) && dDeepLinks.ContainsKey(text3) && dDeepLinks[text3] != null)
								{
									if (stringBuilder.Length > 0)
									{
										stringBuilder.Append(' ');
									}
									stringBuilder.Append(dDeepLinks[text3]);
									hashSet.Add(text3);
								}
							}
							if (stringBuilder.Length > 0)
							{
								item4[ordinal2] = stringBuilder.ToString();
								num2++;
							}
							else
							{
								item4[ordinal2] = null;
							}
						}
					}
				}
			}
			((TransformationBasedProducer<DeepLinksTrimmerOperator>)this).SetNextRecord();
			dDeepLinks = null;
		}
	}

	internal const int MaxResultsWithDeepLinks = 3;

	public IEvaluationService EvaluationService { get; private set; }

	public IOperatorDecorator Decorator { get; private set; }

	internal DeepLinksTrimmerEvaluator(IQueryPipelineService service, IEvaluationService evalService, IOperatorDecorator decorator)
		: base(service)
	{
		EvaluationService = evalService;
		Decorator = decorator;
	}

	protected override IRecordProducer GetProducer(DeepLinksTrimmerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DeepLinksTrimmerProducer(base.QueryPipelineService, EvaluationService, Decorator);
	}
}
