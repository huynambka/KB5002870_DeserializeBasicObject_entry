using System;
using System.Data;
using System.Globalization;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class PersonalFavoritesEvaluator : QueryPipelineEvaluatorBase<PersonalFavoritesOperator>
{
	private sealed class PersonalFavoritesProducer : QueryPipelineProducerBase<PersonalFavoritesOperator>
	{
		private int partitionIdInputFieldPosition;

		private int siteIdInputFieldPosition;

		private int webIdInputFieldPosition;

		private int parentCorrelationIdInputFieldPosition;

		private int resultFieldPosition;

		private int resultTypesFieldPosition;

		private int queryTextFieldPosition;

		private int enableStemmingFieldPosition;

		private int cultureFieldPosition;

		private IQueryPipelineService queryPipelineService;

		private IUpdateableResultTableCollectionField resultField;

		private int propertyBagFieldPosition;

		public PersonalFavoritesProducer(IQueryPipelineService service)
			: base(service)
		{
			queryPipelineService = service;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			resultField = (IUpdateableResultTableCollectionField)handler.GetHolderFor(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.ResultCollectionFieldName);
			resultFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.ResultCollectionFieldName);
			queryTextFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.QueryTextFieldName);
			enableStemmingFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.EnableStemmingFieldName);
			cultureFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.CultureFieldName);
			resultTypesFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.ResultTypesFieldName);
			siteIdInputFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SiteIdFieldName);
			webIdInputFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.WebIdFieldName);
			partitionIdInputFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.PartitionIdFieldName);
			parentCorrelationIdInputFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.ParentCorrelationIdFieldName);
			propertyBagFieldPosition = ((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalFavoritesOperator>)(object)this).Operator.PropertyBagFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected O, but got Unknown
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected O, but got Unknown
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Expected O, but got Unknown
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Expected O, but got Unknown
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e1: Expected O, but got Unknown
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Expected O, but got Unknown
			IStringField val = (IStringField)((IFieldTuple)record)[queryTextFieldPosition];
			IBooleanField val2 = (IBooleanField)((IFieldTuple)record)[enableStemmingFieldPosition];
			IStringField val3 = (IStringField)((IFieldTuple)record)[cultureFieldPosition];
			IGuidField val4 = (IGuidField)((IFieldTuple)record)[partitionIdInputFieldPosition];
			IGuidField val5 = (IGuidField)((IFieldTuple)record)[siteIdInputFieldPosition];
			IGuidField val6 = (IGuidField)((IFieldTuple)record)[webIdInputFieldPosition];
			IBucketField propertyBag = (IBucketField)((IFieldTuple)record)[propertyBagFieldPosition];
			int num = 50;
			int num2 = 60;
			num = SummarizerEvaluator.SummarizerProducer.ReadNullable<int>(propertyBag, "HHTitle_WB_Marker1") ?? num;
			num2 = SummarizerEvaluator.SummarizerProducer.ReadNullable<int>(propertyBag, "HHTitle_WB_Marker2") ?? num2;
			IGuidField val7 = (IGuidField)((IFieldTuple)record)[parentCorrelationIdInputFieldPosition];
			if (((IField)val7).IsNull())
			{
				ULS.SendTraceTag(1848716u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "PersonalFavoritesProducer: Cannot retrieve query execution context. ParentCorrelationId is null.");
				((TransformationBasedProducer<PersonalFavoritesOperator>)this).SetNextRecord();
				return;
			}
			Guid guid = val7.GuidValue ?? Guid.Empty;
			QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid);
			if (queryExecutionContext == null)
			{
				ULS.SendTraceTag(1848717u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "PersonalFavoritesProducer: Cannot retrieve query execution context for CorrelationId={0}.", guid);
				((TransformationBasedProducer<PersonalFavoritesOperator>)this).SetNextRecord();
				return;
			}
			Version version = new Version(QueryPipelineProducerBase<PersonalFavoritesOperator>.GetPropertyValue(null, queryExecutionContext.Configuration.QueryProperties, "PropertiesContractVersion", QueryPipelineConstants.PropertiesContractVersionDefault.ToString()));
			if (SPSearchUtility.IsVersionO14(version) || SPSearchUtility.IsVersionO14point5(version) || QueryPipelineProducerBase<PersonalFavoritesOperator>.IsNextPageQuery(queryExecutionContext.Configuration.QueryProperties) || QueryPipelineProducerBase<PersonalFavoritesOperator>.IsRefinementQuery(queryExecutionContext.Configuration.QueryProperties))
			{
				resultField.ResultTableCollectionValue = null;
				((TransformationBasedProducer<PersonalFavoritesOperator>)this).SetNextRecord();
				return;
			}
			IInt32Field val8 = (IInt32Field)((IFieldTuple)record)[resultTypesFieldPosition];
			if (!((IField)val8).IsNull())
			{
				_ = val8.Int32Value;
			}
			ResultTableCollection val9 = new ResultTableCollection();
			DataTable dataTable = new DataTable(KnownTableTypes.PersonalFavoriteResults);
			dataTable.Columns.Add("Title", typeof(string));
			dataTable.Columns.Add("Url", typeof(string));
			dataTable.Columns.Add("HitHighlightedProperties", typeof(string));
			Guid tenantId = Guid.Empty;
			Guid siteId = Guid.Empty;
			Guid webId = Guid.Empty;
			Guid empty = Guid.Empty;
			if (!((IField)val4).IsNull())
			{
				tenantId = val4.GuidValue ?? Guid.Empty;
			}
			if (!((IField)val5).IsNull())
			{
				siteId = val5.GuidValue ?? Guid.Empty;
			}
			if (!((IField)val6).IsNull())
			{
				webId = val6.GuidValue ?? Guid.Empty;
			}
			empty = (Guid)queryExecutionContext.Configuration.QueryProperties["SourceId"];
			QuerySuggestionResults querySuggestionsWithResults = queryPipelineService.GetQuerySuggestionsWithResults(tenantId, siteId, webId, empty, (string)((IField)val).Value, new CultureInfo((string)((IField)val3).Value), (bool)((IField)val2).Value, 20, 3, fPreQuerySuggestions: false, fHitHighlighting: true, fCapitalizeFirstLetters: true, fPrefixMatchAllTerms: false, num, num2, fZeroTermsSuggestions: false);
			PersonalResultSuggestion[] personalResults = querySuggestionsWithResults.PersonalResults;
			foreach (PersonalResultSuggestion val10 in personalResults)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = val10.Title;
				dataRow[1] = val10.Url;
				string text = "<HHTitle>" + val10.HighlightedTitle + "</HHTitle>";
				SummarizerResult result = new SummarizerResult((byte[])null, text, (string)null, (SummarizerResultProperty[])null, 0, 0);
				dataRow[2] = SummarizerEvaluator.SummarizerProducer.TranslatePropertiesToXml(result, enableOrderingHitHighlightedProperty: false, -1, (string)((IField)val3).Value);
				dataTable.Rows.Add(dataRow);
			}
			ResultTable val11 = new ResultTable(dataTable, KnownTableTypes.PersonalFavoriteResults, dataTable.Rows.Count, dataTable.Rows.Count, true, 0);
			val11.QueryRuleId = QueryPipelineConstants.PersonalFavoriteQueryRuleId;
			int culture = (int)queryExecutionContext.Configuration.QueryProperties["UILanguage"];
			CultureInfo cultureInfo = new CultureInfo(culture);
			string text2 = StringResourceManager.GetStringWithCultureInfo((LocStringId)6627, cultureInfo);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = StringResourceManager.GetString((LocStringId)6627);
			}
			val11.Properties["ResultTitle"] = text2;
			val9.Add(val11);
			resultField.ResultTableCollectionValue = val9;
			((TransformationBasedProducer<PersonalFavoritesOperator>)this).SetNextRecord();
		}
	}

	internal const string ResultTitleProperty = "ResultTitle";

	internal PersonalFavoritesEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(PersonalFavoritesOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PersonalFavoritesProducer(base.QueryPipelineService);
	}
}
