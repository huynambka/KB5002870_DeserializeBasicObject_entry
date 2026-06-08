using System;
using System.Data;
using System.Globalization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Tokenizer;

internal class QueryWordBreakerProducer : CieSingleOutputProducer<WordBreakerOperator>
{
	private static readonly Guid RemoveNormalizedDatesInPhrasesKillswitch = new Guid("D860C75D-8EA2-40E4-B785-305A88458B07");

	private static string ComponentName = typeof(QueryWordBreakerProducer).FullName;

	private int languageFieldPos;

	private int inputFieldPos;

	private int isEDiscoveryFieldPos;

	private int indexSystemFieldPos;

	private int tenantIdFieldPos;

	private int siteCollectionIdFieldPos;

	private IUpdateableRecord holder;

	private QueryTreeWordBreaker queryTreeWordBreaker;

	internal QueryWordBreakerProducer(WordBreakerOperator op, IEvaluationContext context)
		: base(context)
	{
		queryTreeWordBreaker = new QueryTreeWordBreaker(Convert.ToSingle(op.QueryTokenWeight));
	}

	protected override void Initialize()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		((RecordProducerBase<WordBreakerOperator>)(object)this).Initialize();
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<WordBreakerOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<WordBreakerOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<WordBreakerOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		languageFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.LanguageField);
		inputFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.InputField);
		indexSystemFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.IndexSystem);
		tenantIdFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.TenantIdFieldName);
		siteCollectionIdFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SiteCollectionIdFieldName);
		if (inputFieldPos < 0)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in input record.", new object[1] { ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.InputField }));
		}
		isEDiscoveryFieldPos = ((((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.IsEDiscoveryFieldName == null) ? (-1) : ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.IsEDiscoveryFieldName));
	}

	public bool IsExpandSegmentsEnabled(string fieldName, string indexSystem, Guid tenantId, Guid siteCollectionId)
	{
		ISchemaCatalogLookup schemaCatalogLookup = NlpEvaluatorBinderSource.GetSchemaCatalogLookup();
		if (!string.IsNullOrEmpty(indexSystem) && !Guid.Empty.Equals(tenantId))
		{
			int num = (Guid.Empty.Equals(siteCollectionId) ? schemaCatalogLookup.GetSchemaId(tenantId, indexSystem) : schemaCatalogLookup.GetSchemaId(tenantId, siteCollectionId, indexSystem));
			string text = default(string);
			IndexSystemField indexField = schemaCatalogLookup.GetIndexField(num, fieldName, ref text);
			if (indexField != null)
			{
				return indexField.ExpandSegments;
			}
		}
		return false;
	}

	public bool IsLanguageNeutralWordBreakerEnabled(string fieldName, string indexSystem, Guid tenantId, Guid siteCollectionId)
	{
		ISchemaCatalogLookup schemaCatalogLookup = NlpEvaluatorBinderSource.GetSchemaCatalogLookup();
		if (!string.IsNullOrEmpty(indexSystem) && !Guid.Empty.Equals(tenantId))
		{
			int num = (Guid.Empty.Equals(siteCollectionId) ? schemaCatalogLookup.GetSchemaId(tenantId, indexSystem) : schemaCatalogLookup.GetSchemaId(tenantId, siteCollectionId, indexSystem));
			string text = default(string);
			IndexSystemField indexField = schemaCatalogLookup.GetIndexField(num, fieldName, ref text);
			if (indexField != null)
			{
				return indexField.LanguageNeutralWordBreaker;
			}
		}
		return false;
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		holder.UpdateFrom(record);
		string text = ((IFieldTuple)record)[languageFieldPos].Value as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "en";
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220038u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": No query language specified. Using the fallback: \"en\".");
			}
		}
		if (!(((IFieldTuple)record)[inputFieldPos] is TreeNodeField treeNodeField))
		{
			throw new EvaluateException(string.Format(CultureInfo.InvariantCulture, "Failed to get TreeNode field for input field {0}", new object[1] { ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.InputField }));
		}
		if (treeNodeField.TreeNode != null)
		{
			string indexSystem = string.Empty;
			Guid tenantId = Guid.Empty;
			Guid siteCollectionId = Guid.Empty;
			if (indexSystemFieldPos >= 0)
			{
				indexSystem = ((IFieldTuple)record)[indexSystemFieldPos].Value as string;
			}
			if (tenantIdFieldPos >= 0)
			{
				object value = ((IFieldTuple)record)[tenantIdFieldPos].Value;
				if (value != null)
				{
					tenantId = (Guid)value;
				}
			}
			if (siteCollectionIdFieldPos >= 0)
			{
				object value2 = ((IFieldTuple)record)[siteCollectionIdFieldPos].Value;
				if (value2 != null)
				{
					siteCollectionId = (Guid)value2;
				}
			}
			bool normalizeDateTokensInPhrases = KillSwitch.IsActivated(RemoveNormalizedDatesInPhrasesKillswitch, "2017-12-12", "RemoveNormalizedDatesInPhrasesKillswitch");
			queryTreeWordBreaker.ProcessQueryTree(IsExpandSegmentsEnabled, IsLanguageNeutralWordBreakerEnabled, indexSystem, tenantId, siteCollectionId, text, treeNodeField.TreeNode, isEDiscoveryFieldPos > -1 && ((IBooleanField)((IFieldTuple)record)[isEDiscoveryFieldPos]).BooleanValue, ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.PrefixAllQueryTerms, normalizeDateTokensInPhrases);
		}
		((SingleOutputProducer<WordBreakerOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
	}

	protected override void ReleaseManagedResources()
	{
		((RecordProducerBase<WordBreakerOperator>)(object)this).ReleaseManagedResources();
		if (queryTreeWordBreaker != null)
		{
			queryTreeWordBreaker.Dispose();
			queryTreeWordBreaker = null;
		}
	}
}
