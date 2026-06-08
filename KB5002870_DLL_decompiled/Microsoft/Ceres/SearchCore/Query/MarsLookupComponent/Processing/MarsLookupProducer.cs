using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Indexes.FastServerIndex;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class MarsLookupProducer : BasicMarsLookupProducer<MarsLookupOperator>
{
	private interface IForwarder
	{
		void Forward(IRecord source, IUpdateableRecord target);
	}

	private sealed class FieldForwarder : IForwarder
	{
		private readonly int sourcePos;

		private readonly int targetPos;

		public FieldForwarder(int sourcePos, int targetPos)
		{
			this.sourcePos = sourcePos;
			this.targetPos = targetPos;
		}

		public void Forward(IRecord source, IUpdateableRecord target)
		{
			target[targetPos].UpdateFrom(((IFieldTuple)source)[sourcePos]);
		}
	}

	private class BucketFieldForwarder : IForwarder
	{
		private string fieldName;

		private int propertyBagPos;

		private int targetPos;

		private ITypeDescriptor typeDescriptor;

		public BucketFieldForwarder(int propertyBagPos, string fieldName, ITypeDescriptor typeDescriptor, int targetPos)
		{
			this.propertyBagPos = propertyBagPos;
			this.fieldName = fieldName;
			this.typeDescriptor = typeDescriptor;
			this.targetPos = targetPos;
		}

		public void Forward(IRecord source, IUpdateableRecord target)
		{
			IField obj = ((IFieldTuple)source)[propertyBagPos];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val != null)
			{
				ITypeDescriptor type = val.GetType(fieldName);
				if (type != null && ((object)type).Equals((object)typeDescriptor))
				{
					target[targetPos].UpdateFrom(val[fieldName]);
					return;
				}
			}
			target[targetPos].Value = null;
		}
	}

	private const long DefaultTimeoutMillis = 60000L;

	private const string TaxonomyIdPrefix = "owstaxId";

	private const string TaxonomyUnderscoreIdPrefix = "ows_taxId_";

	private const string HasParseExceptionFieldName = "HasParseException";

	private const string PartitionKeyFieldName = "PartitionKey";

	private const string PartitionKeyIndexProperty = "PartitionKey";

	private const string RequestSortBlobPropertyName = "RequestSortBlob";

	private const string RequestCollapseValuesPropertyName = "RequestCollapseValues";

	private const string IsPartialUpnDocIdMappingFieldName = "IsPartialUpnDocIdMapping";

	private static readonly HashSet<string> FeatureLoggingClientTypeExclusionList = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CSOM", "ObjectModel", "DLPSearch", "Monitoring", "Undefined" };

	private static readonly HashSet<string> FeatureLoggingClientTypeInclusionlist = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "EnterpriseSearchCenter", "SiteSearch", "UI", "OneDriveWeb", "SPHomeWeb", "BasicSearchCenter" };

	private static readonly Guid PrivacyIndicatorLoggingKillSwitch = new Guid("1A7B2449-2A43-478C-94CC-0C2EE8ACA357");

	private static string PrivacyIndicatorLoggingKillSwitchLastModifiedDate = "12/4/2016";

	private static string PrivacyIndicatorLoggingKillSwitchDescription = "PrivacyIndicatorLoggingKillSwitch";

	private static readonly Guid QueryTreeProfileLoggingKillSwitch = new Guid("99DFC33E-8A6C-4224-B85C-4B51F0FD4BDD");

	private Func<bool> killSwitchCheck;

	private readonly object killSwitchCheckMutex = new object();

	private bool outputRefiners;

	private readonly RefinerProducer refinerProducer;

	private int refinerOutputIndex;

	private readonly ResultProducer resultProducer;

	private int resultOutputIndex;

	private IList<IForwarder> resultForwardFields;

	private IList<IForwarder> refinerForwardFields;

	private readonly IQueryHealthMonitoringService queryHealthMonitoringService;

	private static readonly List<RefinerSpec> emptyRefinerList = new List<RefinerSpec>(0);

	private int cachePrewarmingFieldPosition;

	private int propertyBagPosition;

	private bool PrivacyIndicatorLoggingKilled()
	{
		if (killSwitchCheck == null)
		{
			lock (killSwitchCheckMutex)
			{
				if (killSwitchCheck == null)
				{
					Type type = Type.GetType("Microsoft.SharePoint.Internal.SPKillSwitch, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
					if (type != null)
					{
						MethodInfo method = type.GetMethod("IsActivated", BindingFlags.Static | BindingFlags.Public);
						Expression arg = Expression.Constant(PrivacyIndicatorLoggingKillSwitch);
						Expression arg2 = Expression.Constant(PrivacyIndicatorLoggingKillSwitchLastModifiedDate);
						Expression arg3 = Expression.Constant(PrivacyIndicatorLoggingKillSwitchDescription);
						MethodCallExpression body = Expression.Call(method, arg, arg2, arg3);
						killSwitchCheck = Expression.Lambda<Func<bool>>(body, new ParameterExpression[0]).Compile();
					}
					else
					{
						killSwitchCheck = () => true;
					}
				}
			}
		}
		return killSwitchCheck();
	}

	public MarsLookupProducer(IMarsLookupService lookupService, Func<ISchemaCatalog> schemaCatalog, IQueryHealthMonitoringService queryHealthMonitoringService)
		: base(lookupService, schemaCatalog)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		resultProducer = new ResultProducer();
		refinerProducer = new RefinerProducer();
		this.queryHealthMonitoringService = queryHealthMonitoringService;
		cachePrewarmingFieldPosition = -1;
		log = new LogContext(typeof(MarsLookupProducer));
	}

	protected override void Initialize()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		base.Initialize();
		resultOutputIndex = MarsLookupUtils.GetOutput(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ResultOutputLabel, out outputRefiners, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Outputs);
		IRecordTypeDescriptor recordType = ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Outputs[resultOutputIndex].RecordSetType.RecordType;
		resultProducer.Initialize(recordType);
		if (((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.PropertyBagFieldName != null)
		{
			propertyBagPosition = ((RecordProducerBase<MarsLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.PropertyBagFieldName);
		}
		if (((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ForwardToResultsFields != null)
		{
			resultForwardFields = CreateForwarders(((RecordProducerBase<MarsLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType, recordType, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ForwardToResultsFields, propertyBagPosition);
		}
		((MultiOutputProducer<MarsLookupOperator>)this).SetOutputProperties(resultOutputIndex, new RecordSetProperties(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Outputs[resultOutputIndex].RecordSetType, (IRecord)(object)resultProducer.Holder));
		refinerOutputIndex = MarsLookupUtils.GetOutput(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.RefinerOutputLabel, out outputRefiners, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Outputs);
		if (outputRefiners)
		{
			IRecordSetTypeDescriptor recordSetType = ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Outputs[refinerOutputIndex].RecordSetType;
			if (((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ForwardToRefinersFields != null)
			{
				refinerForwardFields = CreateForwarders(((RecordProducerBase<MarsLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType, recordSetType.RecordType, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ForwardToRefinersFields, propertyBagPosition);
			}
			refinerProducer.Initialize(recordSetType);
			((MultiOutputProducer<MarsLookupOperator>)this).SetOutputProperties(refinerOutputIndex, refinerProducer.OutputProperties);
		}
		cachePrewarmingFieldPosition = ((RecordProducerBase<MarsLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.CachePreWarmingFieldName);
	}

	private static IList<IForwarder> CreateForwarders(IRecordTypeDescriptor source, IRecordTypeDescriptor target, IEnumerable<string> fields, int propertyBagPos)
	{
		List<IForwarder> list = new List<IForwarder>();
		foreach (string field in fields)
		{
			int num = source.Position(field);
			if (num < 0)
			{
				if (propertyBagPos > -1 && MarsLookupUtils.ResolvePropertyBagField(source.Name(propertyBagPos), field, out var typeDescriptor, out var fieldName))
				{
					int num2 = target.Position(fieldName);
					if (num2 > -1)
					{
						list.Add(new BucketFieldForwarder(propertyBagPos, fieldName, typeDescriptor, num2));
					}
				}
			}
			else
			{
				int num3 = target.Position(field);
				if (num >= 0 && num3 >= 0)
				{
					list.Add(new FieldForwarder(num, num3));
				}
			}
		}
		return list;
	}

	public static IQuery CreateCheetahQuery(TreeNode queryTree, IList<byte[]> termStatistics, Guid corrId, Guid tenantId)
	{
		return QueryTreeSerializer.ToCheetah(queryTree, termStatistics, corrId, tenantId);
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_15c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Expected O, but got Unknown
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1227: Unknown result type (might be due to invalid IL or missing references)
		//IL_122e: Expected O, but got Unknown
		Guid correlationId = GetCorrelationId(record);
		bool flag = LogCorrelationId(correlationId);
		Stopwatch stopwatch = new Stopwatch();
		try
		{
			stopwatch.Start();
			base.ProcessRecord(record);
			bool flag2 = false;
			bool flag3 = false;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = string.Empty;
			string text5 = string.Empty;
			bool flag4 = false;
			bool requestSortBlob = false;
			bool requestCollapseValues = false;
			bool flag5 = false;
			IUpdateableBucketField val = null;
			if (Fields.IsFieldNameSet("PropertyBag"))
			{
				int num = record.Descriptor.Type.Position("PropertyBag");
				if (num > -1)
				{
					IField obj = ((IFieldTuple)record)[num];
					val = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
					if (val != null)
					{
						IField obj2 = ((IBucketField)val)["HasParseException"];
						IBooleanField val2 = (IBooleanField)(object)((obj2 is IBooleanField) ? obj2 : null);
						if (val2 != null)
						{
							flag2 = val2.BooleanValue;
						}
						IField obj3 = ((IBucketField)val)["AllowPartialResults"];
						IBooleanField val3 = (IBooleanField)(object)((obj3 is IBooleanField) ? obj3 : null);
						if (val3 != null)
						{
							flag3 = val3.BooleanValue;
						}
						IField obj4 = ((IBucketField)val)[ExtendedPropertyDefinitions.DynamicContextLists];
						IStringField val4 = (IStringField)(object)((obj4 is IStringField) ? obj4 : null);
						if (val4 != null)
						{
							text2 = val4.StringValue;
						}
						IField obj5 = ((IBucketField)val)["RoutingId"];
						IStringField val5 = (IStringField)(object)((obj5 is IStringField) ? obj5 : null);
						if (val5 != null)
						{
							text = val5.StringValue;
						}
						IField obj6 = ((IBucketField)val)["PartitionKey"];
						IStringField val6 = (IStringField)(object)((obj6 is IStringField) ? obj6 : null);
						if (val6 != null && !((IField)val6).IsNull())
						{
							text3 = val6.StringValue;
						}
						IField obj7 = ((IBucketField)val)["ClientType"];
						IStringField val7 = (IStringField)(object)((obj7 is IStringField) ? obj7 : null);
						if (val7 != null)
						{
							text4 = val7.StringValue;
						}
						IField obj8 = ((IBucketField)val)["ClientFunction"];
						IStringField val8 = (IStringField)(object)((obj8 is IStringField) ? obj8 : null);
						if (val8 != null)
						{
							text5 = val8.StringValue;
						}
						IField obj9 = ((IBucketField)val)["SearchAllTenantContent"];
						IBooleanField val9 = (IBooleanField)(object)((obj9 is IBooleanField) ? obj9 : null);
						if (val9 != null)
						{
							flag4 = val9.BooleanValue;
						}
						IField obj10 = ((IBucketField)val)["RequestSortBlob"];
						IBooleanField val10 = (IBooleanField)(object)((obj10 is IBooleanField) ? obj10 : null);
						if (val10 != null && !((IField)val10).IsNull())
						{
							requestSortBlob = val10.BooleanValue;
						}
						IField obj11 = ((IBucketField)val)["RequestCollapseValues"];
						IBooleanField val11 = (IBooleanField)(object)((obj11 is IBooleanField) ? obj11 : null);
						if (val11 != null && !((IField)val11).IsNull())
						{
							requestCollapseValues = val11.BooleanValue;
						}
						IField obj12 = ((IBucketField)val)["IsPartialUpnDocIdMapping"];
						IBooleanField val12 = (IBooleanField)(object)((obj12 is IBooleanField) ? obj12 : null);
						if (val12 != null)
						{
							flag5 = val12.BooleanValue;
						}
					}
				}
			}
			CheckSchemaServiceStatus();
			ForwardFields(record);
			ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
			string indexSystemName;
			Guid tenantId;
			int schemaId = ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.GetSchemaId(schemaLookup, record, out indexSystemName, out tenantId);
			List<FieldSpec> list = new List<FieldSpec>();
			List<FieldSpec> list2 = new List<FieldSpec>();
			HashSet<string> missing = new HashSet<string>();
			if (Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ExtraFieldsFieldName))
			{
				HashSet<string> hashSet = new HashSet<string>();
				hashSet.Add(MarsLookupUtils.ResultRankFieldName.ToLowerInvariant());
				hashSet.Add(MarsLookupUtils.ResultDocIdFieldName.ToLowerInvariant());
				HashSet<string> hashSet2 = hashSet;
				if (((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Fields != null)
				{
					foreach (FieldSpec fieldSpecification in ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.FieldSpecifications)
					{
						list.Add(fieldSpecification);
						hashSet2.Add(fieldSpecification.ResultName.ToLowerInvariant());
					}
				}
				if (((IListField<string>)(object)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ExtraFieldsFieldName]).List != null)
				{
					IList<string> list3 = ((IListField<string>)(object)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ExtraFieldsFieldName]).List;
					int count = list3.Count;
					CollectionUtils.RemoveIf<string>((ICollection<string>)list3, (Predicate<string>)string.IsNullOrWhiteSpace);
					int count2 = list3.Count;
					if (count != count2)
					{
						ULS.SendTraceTag(17322328u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Removed {0} entries with invalid name", new object[1] { count - count2 });
					}
					CollectionUtils.AddAll<FieldSpec, FieldSpec>((ICollection<FieldSpec>)list, schemaLookup.GetFieldSpecs(schemaId, list3, hashSet2.Add, delegate(string m)
					{
						missing.Add(m);
					}, normalizeNames: false));
					if (missing.Count > 0)
					{
						if (missing.Contains(MarsLookupUtils.RankDetailFieldName, StringComparer.InvariantCultureIgnoreCase))
						{
							list.Add(CreateRankDetailFieldSpec());
							missing.RemoveWhere((string x) => x.Equals(MarsLookupUtils.RankDetailFieldName, StringComparison.InvariantCultureIgnoreCase));
						}
						if (missing.Count > 0 && log.IsVerboseEnabled())
						{
							ULS.SendTraceTag(2401250u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("{0} not exist in the schema, but are requested anyway to support implicit properties.", new object[1] { missing.Count }));
						}
					}
				}
			}
			else if (((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Fields != null)
			{
				list = ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.FieldSpecifications.ToList();
			}
			bool flag6 = false;
			string privacyIndicatorFieldName = "PrivacyIndicator";
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<List<int>> list4 = new List<List<int>>();
			int num2 = 0;
			foreach (FieldSpec item2 in list)
			{
				item2.PhysicalName = (MarsLookupUtils.IsRankDetail(item2) ? MarsLookupUtils.RankDetailFieldName : schemaLookup.GetPhysicalFieldName(schemaId, item2.Name));
				if (!dictionary.ContainsKey(item2.PhysicalName))
				{
					dictionary.Add(item2.PhysicalName, list2.Count);
					list2.Add(item2);
					list4.Add(new List<int>());
				}
				dictionary.TryGetValue(item2.PhysicalName, out var value);
				list4[value].Add(num2);
				num2++;
				if (MarsLookupUtils.IsPrivacyIndicator(item2))
				{
					privacyIndicatorFieldName = item2.ResultName;
					flag6 = true;
				}
			}
			foreach (string item3 in missing)
			{
				string implicitPhysicalName;
				bool multiValue = IsTaxonomyField(item3, out implicitPhysicalName);
				FieldSpec val13 = new FieldSpec();
				val13.Name = item3;
				val13.PhysicalName = implicitPhysicalName;
				val13.ResultName = item3;
				val13.FieldType = (IndexSystemFieldType)1;
				val13.MultiValue = multiValue;
				FieldSpec item = val13;
				list.Add(item);
				if (!dictionary.ContainsKey(implicitPhysicalName))
				{
					dictionary.Add(implicitPhysicalName, list2.Count);
					list2.Add(item);
					list4.Add(new List<int>());
				}
				dictionary.TryGetValue(implicitPhysicalName, out var value2);
				list4[value2].Add(num2);
				num2++;
			}
			bool flag7 = !PrivacyIndicatorLoggingKilled() && ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.LogPrivateDocumentsInResult;
			bool flag8 = flag7 && !flag6;
			if (flag8)
			{
				int count3 = list2.Count;
				bool skipped;
				FieldSpec fieldSpec = schemaLookup.GetFieldSpec(schemaId, "PrivacyIndicator", True, out skipped);
				fieldSpec.PhysicalName = schemaLookup.GetPhysicalFieldName(schemaId, fieldSpec.Name);
				list.Add(fieldSpec);
				list2.Add(fieldSpec);
				list4.Add(new List<int>());
				list4[count3].Add(num2);
				privacyIndicatorFieldName = "PrivacyIndicator";
			}
			dictionary = null;
			IEnumerable<RefinerSpec> enumerable = ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.RefinerSpecs ?? emptyRefinerList;
			if (Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ExtraRefinersFieldName))
			{
				IList<string> list5 = ((IListField<string>)(object)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ExtraRefinersFieldName]).List;
				if (list5 != null)
				{
					IEnumerable<RefinerSpec> source = list5.Select((string refiner) => schemaLookup.NormalizeRefiner(schemaId, refiner));
					enumerable = enumerable.Concat(source.Where((RefinerSpec rs) => rs != null)).ToList();
				}
			}
			IField obj13 = record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.QueryTreeFieldName];
			ITreeNodeField val14 = (ITreeNodeField)(object)((obj13 is ITreeNodeField) ? obj13 : null);
			long? num3 = ((((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.GenerationIdFieldName == null) ? ((long?)null) : ((IInt64Field)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.GenerationIdFieldName]).NullableInt64Value);
			long num4 = 0L;
			if (Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TimeoutFieldName))
			{
				int num5 = record.Descriptor.Type.Position(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TimeoutFieldName);
				if (num5 > -1)
				{
					num4 = ((IInt32Field)((IFieldTuple)record)[num5]).NullableInt32Value ?? 0;
				}
			}
			TimeSpan timeSpan = ((num4 < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num4));
			if (!Guid.TryParse(text3, out var result))
			{
				result = Guid.Empty;
			}
			IRecordTypeDescriptor recordType = ((RecordProducerBase<MarsLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType;
			string text6 = MarsLookupUtils.DefaultIndexScope;
			if (Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.IndexScopeFieldName))
			{
				string stringValue = ((IStringField)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.IndexScopeFieldName]).StringValue;
				if (stringValue != null)
				{
					text6 = stringValue;
				}
			}
			if (text == null)
			{
				text = (recordType.Contains("SearchTerms") ? ((IStringField)record["SearchTerms"]).StringValue : null);
				text = text ?? string.Empty;
				if (val != null)
				{
					val.AddField("RoutingId", (IField)(object)StandardFields.GetStandardStringField(text), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				}
			}
			else
			{
				ULS.SendTraceTag(18359833u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Overriding routing ID for query based on value from property bag");
			}
			if (val14.TreeNode == null)
			{
				ULS.SendTraceTag(2401283u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("The query tree submitted to MLO was null. Not processing any query.", new object[0]));
				if (QueryOutputProducer.MetadataHolder != null)
				{
					QueryOutputProducer.MetadataHolder.Clear();
				}
				ProduceQueryOutput();
				return;
			}
			int num6 = ((cachePrewarmingFieldPosition > -1) ? (((IInt32Field)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.CachePreWarmingFieldName]).NullableInt32Value ?? 0) : 0);
			TreeNode treeNode = val14.TreeNode;
			TimeSpan elapsed;
			QueryResult val17;
			TimeSpan timeSpan2;
			if (num6 > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("The MLO now sends the following warmup to the Mars Lookup Service:");
				stringBuilder.Append("        ").AppendLine("Warmup specification: " + num6);
				stringBuilder.Append("        ").Append("CorrelationId: ").AppendLine(correlationId.ToString());
				stringBuilder.Append("        ").Append("TenantId: ").AppendLine(tenantId.ToString());
				stringBuilder.Append("        ").AppendLine("Generation id: " + num3);
				stringBuilder.Append("        ").Append("Index system: ").AppendLine(indexSystemName);
				stringBuilder.Append("        ").Append("Timeout: ").AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { timeSpan }));
				stringBuilder.Append("        ").Append("IndexScope: ").AppendLine(text6);
				stringBuilder.Append("        ").Append("Routing id: ").Append(text);
				ULS.SendTraceTag(5014532u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format(stringBuilder.ToString(), new object[0]));
				bool flag9 = ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName != null && !flag4;
				if (!SecurityTrimmingHelper.VerifySecurityTree(flag9, treeNode, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName ?? "docacl"))
				{
					throw new InvalidOperationException("Security query tree validation failed.");
				}
				TreeNode val15 = treeNode.DeepCopy();
				SecurityTrimmingHelper.DetachPlaceholderFilterFromQueryTree(ref val15, flag9, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName ?? "docacl");
				if (val15 == null)
				{
					throw new InvalidOperationException("No query tree is returned from DetachPlaceholderFilterFromQueryTree.");
				}
				IQuery val16 = CreateCheetahQuery(val15, null, correlationId, tenantId);
				elapsed = stopwatch.Elapsed;
				IDictionary<string, object> extendedPropertyDictionary = GetExtendedPropertyDictionary(record, tenantId, flag3);
				extendedPropertyDictionary.Add(ExtendedPropertyDefinitions.ClientTypePropertyName, text4);
				extendedPropertyDictionary.Add(ExtendedPropertyDefinitions.ClientFunctionPropertyName, text5);
				ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, extendedPropertyDictionary, tenantId);
				val17 = LookupService.ExecuteWarmupQueryWithPropertyBag(Packer.Pack((ICheetahMessage)(object)val16), num3, tenantId, result, correlationId, text, indexSystemName, num6, text6, timeSpan, extendedPropertyDictionary);
				timeSpan2 = stopwatch.Elapsed - elapsed;
			}
			else
			{
				string text7 = null;
				if (Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.SortFieldName))
				{
					IField val18 = record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.SortFieldName];
					if (val18 is IListField<string> val19 && val19.List != null)
					{
						text7 = string.Join(" ", val19.List);
					}
					else
					{
						IStringField val20 = (IStringField)(object)((val18 is IStringField) ? val18 : null);
						if (val20 != null)
						{
							text7 = val20.StringValue;
						}
					}
				}
				int num7 = ((!Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TrimHitsFieldName)) ? (-1) : (((IInt32Field)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TrimHitsFieldName]).NullableInt32Value ?? (-1)));
				int num8 = (Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TrimOffsetFieldName) ? (((IInt32Field)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TrimOffsetFieldName]).NullableInt32Value ?? (-1)) : 0);
				IListField<byte[]> val21 = ((!Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TermStatisticsFieldName)) ? null : ((IListField<byte[]>)(object)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TermStatisticsFieldName]));
				string text8 = ((!Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.RankingModelIdFieldName)) ? string.Empty : ((IStringField)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.RankingModelIdFieldName]).StringValue);
				string text9 = ((!Fields.IsFieldNameSet(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.CollapseSpecificationFieldName)) ? string.Empty : ((IStringField)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.CollapseSpecificationFieldName]).StringValue);
				text9 = text9 ?? string.Empty;
				int num9 = ((((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TotalRowsExactMinimumFieldName != null) ? (((IInt32Field)record[((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.TotalRowsExactMinimumFieldName]).NullableInt32Value ?? 0) : 0);
				if (num9 < num7 + num8)
				{
					num9 = num7 + num8;
				}
				if (log.IsVerboseExEnabled())
				{
					if (list != null)
					{
						ToStringUtils.ConcatenateToString<string>(list.Select((FieldSpec fs) => ((object)fs).ToString()));
					}
					if (list2 != null)
					{
						ToStringUtils.ConcatenateToString<string>(list2.Select((FieldSpec fs) => ((object)fs).ToString()));
					}
					if (list4 != null)
					{
						ToStringUtils.ConcatenateToString<string>(list4.Select((List<int> l) => ToStringUtils.ConcatenateToString<int>((IEnumerable<int>)l)));
					}
					if (enumerable != null)
					{
						ToStringUtils.ConcatenateToString<RefinerSpec>(enumerable);
					}
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.AppendLine("The MLO now sends the following query to the Mars Lookup Service:");
					stringBuilder2.Append("        ").Append("CorrelationId: ").AppendLine(correlationId.ToString());
					stringBuilder2.Append("        ").Append("TenantId: ").AppendLine(tenantId.ToString());
					stringBuilder2.Append("        ").AppendLine("Max results to return: " + num7);
					stringBuilder2.Append("        ").AppendLine("Ranking model id: " + text8);
					stringBuilder2.Append("        ").AppendLine("Offset in result: " + num8);
					stringBuilder2.Append("        ").AppendLine("Generation id: " + num3);
					stringBuilder2.Append("        ").Append("Index system: ").AppendLine(indexSystemName);
					stringBuilder2.Append("        ").Append("Total rows exact minimum: ").AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { num9 }));
					stringBuilder2.Append("        ").Append("Timeout: ").AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { timeSpan }));
					stringBuilder2.Append("        ").Append("IndexScope: ").AppendLine(text6);
					stringBuilder2.Append("        ").Append("Routing id: ").Append(text);
					ULS.SendTraceTag(2401251u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format(stringBuilder2.ToString(), new object[0]));
				}
				IList<byte[]> termStatistics = val21?.List;
				bool flag10 = ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName != null && !flag4;
				if (!SecurityTrimmingHelper.VerifySecurityTree(flag10, treeNode, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName ?? "docacl"))
				{
					throw new InvalidOperationException("Security query tree validation failed.");
				}
				TreeNode val22 = treeNode.DeepCopy();
				SecurityTrimmingHelper.DetachPlaceholderFilterFromQueryTree(ref val22, flag10, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName ?? "docacl");
				if (val22 == null)
				{
					throw new InvalidOperationException("No query tree is returned from DetachPlaceholderFilterFromQueryTree.");
				}
				IQuery val23 = CreateCheetahQuery(val22, termStatistics, correlationId, tenantId);
				IQueryContext queryContext = GetQueryContext(((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.QueryContextFields, record, text4, text5);
				if (queryContext != null)
				{
					val23.Context = queryContext;
				}
				val23.CollapseSpecification = text9;
				val23.TotalRowsExactMinimum = num9;
				elapsed = stopwatch.Elapsed;
				IDictionary<string, object> extendedPropertyDictionary2 = GetExtendedPropertyDictionary(record, tenantId, flag3);
				if (text2 != null)
				{
					extendedPropertyDictionary2.Add(ExtendedPropertyDefinitions.DynamicContextLists, text2);
				}
				TreeNode filterTree = GetFilterTree(text3);
				if (filterTree != null)
				{
					byte[] value3 = Packer.Pack((ICheetahMessage)(object)QueryTreeSerializer.ToCheetah(filterTree, null, correlationId, tenantId));
					extendedPropertyDictionary2.Add(ExtendedPropertyDefinitions.SerializedFilterQuery, value3);
				}
				extendedPropertyDictionary2.Add(ExtendedPropertyDefinitions.ClientTypePropertyName, text4);
				extendedPropertyDictionary2.Add(ExtendedPropertyDefinitions.ClientFunctionPropertyName, text5);
				ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, extendedPropertyDictionary2, tenantId);
				if (flag7)
				{
					try
					{
						SchemaUsageAnalyzer val24 = new SchemaUsageAnalyzer();
						foreach (FieldSpec item4 in list)
						{
							val24.ClassifyProperty(schemaId, item4.ResultName, item4.PhysicalName, item4.Pid);
						}
						int num10 = 0;
						int num11 = 0;
						if (enumerable != null)
						{
							foreach (RefinerSpec item5 in enumerable)
							{
								if (item5.NormalizedName.StartsWith("Refinable"))
								{
									num11++;
								}
								else
								{
									num10++;
								}
							}
						}
						int num12 = 0;
						int num13 = 0;
						if (text7 != null && !string.Equals(text7, "-[rank] +[docid]", StringComparison.Ordinal))
						{
							string[] array = text7.Split(' ');
							foreach (string text10 in array)
							{
								string text11 = text10.Replace("[", string.Empty);
								text11 = text11.Replace("]", string.Empty);
								text11 = text11.Replace("-", string.Empty);
								text11 = text11.Replace("+", string.Empty);
								if (text11.StartsWith("Refinable", StringComparison.OrdinalIgnoreCase))
								{
									num13++;
								}
								else
								{
									num12++;
								}
							}
						}
						int num15 = 0;
						if (text9 != null)
						{
							num15 = text9.Split(' ').Length;
						}
						string text12 = ((object)val24).ToString();
						string text13 = $"[O={num12},C={num13}]";
						string text14 = $"[O={num10},C={num11}]";
						string text15 = $"[T={num15}]";
						ULS.SendTraceTag(20828579u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "H={0},O={1},RF={2},IRF={3},S={4},R={5},C={6},QFMP={7},SSMP={8},RFMP={9},CSMP={10},SPPL=[{11}]", new object[12]
						{
							num7,
							num8,
							list2.Count,
							missing.Count,
							GetSafeSortingInfo(text7),
							GetSafeRefinersInfo(enumerable),
							GetSafeCollapsingInfo(text9),
							text12,
							text13,
							text14,
							text15,
							string.Join(",", val24.GetPids())
						});
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (ThreadAbortException)
					{
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(20828608u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Uncaught exception while logging query features: {0}", new object[1] { Logs.ExceptionInfo(ex3) });
					}
				}
				if (!KillSwitch.IsActivated(QueryTreeProfileLoggingKillSwitch, "06/30/2017", "Query Tree Profile Logging KillSwitch."))
				{
					try
					{
						string text16 = treeNode.ToLoggingString();
						ULS.SendTraceTag(24381569u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("The profile of the query tree submitted to MLO is {0}", new object[1] { text16 }));
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(24381570u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("There is an exception of logging query tree profile: {0}", new object[1] { ex4.ToString() }));
					}
				}
				val17 = LookupService.ExecuteQueryWithPropertyBag(Packer.Pack((ICheetahMessage)(object)val23), num3, tenantId, result, correlationId, text, num7, num8, text8, (IList<FieldSpec>)list2, text7, enumerable.Select((RefinerSpec spec) => spec.NormalizedSpec), indexSystemName, text9, num9, timeSpan, text6, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.Hints, extendedPropertyDictionary2, flag3);
				timeSpan2 = stopwatch.Elapsed - elapsed;
			}
			if (queryHealthMonitoringService != null)
			{
				queryHealthMonitoringService.LogIndexLookupInfo(LookupService.GetApplicationId(), correlationId.ToString(), Convert.ToInt32(timeSpan2.TotalMilliseconds), string.Empty);
			}
			if (val17 == null)
			{
				queryHealthMonitoringService.LogIndexLookupInfo(LookupService.GetApplicationId(), correlationId.ToString(), Convert.ToInt32(timeSpan2.TotalMilliseconds), string.Empty);
			}
			if (log.IsVerboseExEnabled())
			{
				if (val17 == null)
				{
					ULS.SendTraceTag(2401281u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("The results returned to MLO from MLS was null.", new object[0]));
				}
				else
				{
					ULS.SendTraceTag(2401282u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("The MLO recieved results from the Mars Lookup Service:number of returned results: " + val17.ReturnedResults, new object[0]));
				}
			}
			string text17 = "";
			if (QueryOutputProducer.MetadataHolder != null)
			{
				QueryOutputProducer.MetadataHolder.Clear();
				QueryOutputProducer.MetadataHolder.AddField("TotalHits", (IField)(object)StandardFields.GetPrimitiveInt64Field(val17.TotalResults), MarsLookupOperator.TotalHitsFieldType);
				QueryOutputProducer.MetadataHolder.AddField("QueryGeneration", (IField)(object)StandardFields.GetPrimitiveInt64Field(val17.GenerationIdUsed), (ITypeDescriptor)(object)BuiltInTypes.Int64Type);
				QueryOutputProducer.MetadataHolder.AddField("TotalHitsIncludingDuplicates", (IField)(object)StandardFields.GetPrimitiveInt64Field(val17.TotalResultsIncludingDuplicates), MarsLookupOperator.TotalHitsFieldType);
				QueryOutputProducer.MetadataHolder.AddField("HasParseException", (IField)(object)StandardFields.GetPrimitiveBooleanField(flag2), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
				QueryOutputProducer.MetadataHolder.AddField("IsPartial", (IField)(object)StandardFields.GetPrimitiveBooleanField(val17.IsPartial), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
				QueryOutputProducer.MetadataHolder.AddField("SimpleQueryMode", (IField)(object)StandardFields.GetPrimitiveBooleanField(val17.SimpleQueryMode), MarsLookupOperator.SimpleQueryModeFieldType);
				QueryOutputProducer.MetadataHolder.AddField("IsPartialUpnDocIdMapping", (IField)(object)StandardFields.GetPrimitiveBooleanField(flag5), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
				text17 = $"(TotalHits={val17.TotalResults}, TotalHitsIncludingDuplicates={val17.TotalResultsIncludingDuplicates}, SimpleQueryMode={val17.SimpleQueryMode})";
				ULS.SendTraceTag(4543944u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "MarsLookupProducer Metadata (TotalHits=" + val17.TotalResults + " and TotalHitsIncludingDuplicates=" + val17.TotalResultsIncludingDuplicates);
			}
			else
			{
				text17 = "(TotalHits and TotalHitsIncludingDuplicates will not be set correctly in result)";
			}
			ProduceQueryOutput();
			int newOpCount = ((((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.FieldSpecifications != null) ? ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.FieldSpecifications.Count : 0);
			resultProducer.InitQueryResult(val17, newOpCount, list);
			bool flag11 = false;
			BitArray bitArray = new BitArray(25);
			for (int num16 = 0; num16 < val17.ReturnedResults; num16++)
			{
				resultProducer.ProduceNextResult(list4, requestSortBlob, requestCollapseValues);
				if (flag7)
				{
					bool flag12 = IsPrivateDocument(resultProducer.Holder, privacyIndicatorFieldName, flag8);
					flag11 = flag11 || flag12;
					if (num16 < 25)
					{
						bitArray.Set(num16, flag12);
					}
				}
				((MultiOutputProducer<MarsLookupOperator>)this).SetNextRecord(resultOutputIndex, (IRecord)(object)resultProducer.Holder);
				((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.QueueListenerEvent();
			}
			if (flag7)
			{
				ULS.SendTraceTag(20739084u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "ClientType: {0}, ClientFunction: {1}, SearchAllTenant: {2}, ContainsPrivateDocs: {3}", new object[4] { text4, text5, flag4, flag11 });
			}
			if (val17 != null && val17.DocIds != null)
			{
				string text18;
				if (flag7)
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					int num17 = 0;
					foreach (long item6 in val17.DocIds.Take(25))
					{
						bool flag13 = bitArray[num17++];
						stringBuilder3.Append(item6).Append(":").Append(flag13 ? "1," : "0,");
					}
					text18 = ((stringBuilder3.Length > 0) ? stringBuilder3.ToString(0, stringBuilder3.Length - 1) : string.Empty);
				}
				else
				{
					text18 = string.Join(",", val17.DocIds.Take(25));
				}
				ULS.SendTraceTag(18678475u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Returning {0} hits. Top {1} docIds: ({2})", new object[3]
				{
					val17.ReturnedResults,
					Math.Min(25L, val17.ReturnedResults),
					text18
				}));
			}
			if (outputRefiners)
			{
				refinerProducer.InitRefinerResult(val17, enumerable);
				while (refinerProducer.ProduceNextResult())
				{
					((MultiOutputProducer<MarsLookupOperator>)this).SetNextRecord(refinerOutputIndex, refinerProducer.OutputProperties.Holder);
					((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.QueueListenerEvent();
				}
				ProduceQueryOutput();
			}
			TimeSpan timeSpan3 = stopwatch.Elapsed - elapsed - timeSpan2;
			ULS.SendTraceTag(7342102u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("MLO query stats: (Preprocessing={0}, Lookup={1}, Postprocessing={2}) {3}", new object[4]
			{
				Convert.ToInt32(elapsed.TotalMilliseconds),
				Convert.ToInt32(timeSpan2.TotalMilliseconds),
				Convert.ToInt32(timeSpan3.TotalMilliseconds),
				text17
			}));
		}
		finally
		{
			stopwatch.Stop();
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	private string GetSafeCollapsingInfo(string collapseSpecification)
	{
		if (!string.IsNullOrWhiteSpace(collapseSpecification))
		{
			if (!string.Equals(collapseSpecification, "DocumentSignature", StringComparison.Ordinal))
			{
				return "2";
			}
			return "1";
		}
		return "0";
	}

	private string GetSafeRefinersInfo(IEnumerable<RefinerSpec> refinerSpecs)
	{
		IList<RefinerSpec> list = (refinerSpecs as IList<RefinerSpec>) ?? refinerSpecs.ToList();
		if (refinerSpecs == null || !list.Any())
		{
			return "0";
		}
		return list.Count.ToString();
	}

	private string GetSafeSortingInfo(string sortSpec)
	{
		if (!string.IsNullOrWhiteSpace(sortSpec))
		{
			if (!string.Equals(sortSpec, "-[rank] +[docid]", StringComparison.Ordinal))
			{
				return "2";
			}
			return "1";
		}
		return "0";
	}

	private bool IsPrivateDocument(IUpdateableRecord holder, string privacyIndicatorFieldName, bool addPrivacyIndicatorLoggingField)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (holder == null || !((IRecord)holder).Descriptor.Type.Contains(MarsLookupUtils.ResultOtherFieldName))
		{
			return false;
		}
		bool result = false;
		IUpdateableBucketField val = (IUpdateableBucketField)holder[MarsLookupUtils.ResultOtherFieldName];
		IField obj = ((IBucketField)val)[privacyIndicatorFieldName];
		IStringField val2 = (IStringField)(object)((obj is IStringField) ? obj : null);
		if (val2 != null)
		{
			result = string.Equals("0", val2.StringValue, StringComparison.Ordinal);
		}
		if (addPrivacyIndicatorLoggingField)
		{
			val.RemoveField(privacyIndicatorFieldName);
		}
		return result;
	}

	private bool True(string keep)
	{
		return true;
	}

	internal static bool IsTaxonomyField(string fieldName, out string implicitPhysicalName)
	{
		implicitPhysicalName = fieldName;
		if (fieldName != null)
		{
			if (fieldName.StartsWith("owstaxId", StringComparison.OrdinalIgnoreCase))
			{
				return NormalizePrefix(fieldName, "owstaxId", ref implicitPhysicalName);
			}
			if (fieldName.StartsWith("ows_taxId_", StringComparison.OrdinalIgnoreCase))
			{
				return NormalizePrefix(fieldName, "ows_taxId_", ref implicitPhysicalName);
			}
		}
		return false;
	}

	private static bool NormalizePrefix(string fieldName, string prefix, ref string implicitPhysicalName)
	{
		StringBuilder stringBuilder = new StringBuilder(fieldName.Length);
		stringBuilder.Append(prefix).Append(fieldName.Substring(prefix.Length));
		implicitPhysicalName = stringBuilder.ToString();
		return true;
	}

	private FieldSpec CreateRankDetailFieldSpec()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FieldSpec val = new FieldSpec();
		val.FieldType = (IndexSystemFieldType)1;
		val.Name = MarsLookupUtils.RankDetailFieldName;
		val.PhysicalName = MarsLookupUtils.RankDetailFieldName;
		val.ResultName = MarsLookupUtils.RankDetailFieldName;
		return val;
	}

	private IDictionary<string, object> GetExtendedPropertyDictionary(IRecord record, Guid tenantId, bool allowPartialResults)
	{
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		ExtendedPropertyBagHelpers.AddBooleanFieldFromRecordToPropertyBag(record, dictionary, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.PrevalidationsOnSimpleModeFieldName, ExtendedPropertyDefinitions.PrevalidationsOnSimpleMode);
		ExtendedPropertyBagHelpers.AddBooleanFieldFromRecordToPropertyBag(record, dictionary, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.EnableSkiplistsDuringQueryFieldName, ExtendedPropertyDefinitions.EnableSkiplistsDuringQuery);
		bool flag = VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1654287269);
		bool flag2 = VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)453138747);
		if (flag || flag2)
		{
			ExtendedPropertyBagHelpers.AddStringFieldFromRecordToPropertyBag(record, dictionary, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName, ExtendedPropertyDefinitions.ClaimSet, true, (Predicate<string>)((string x) => SecurityTrimmingHelper.ClaimSetValidator(x, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName != null)));
			dictionary.Add(ExtendedPropertyDefinitions.ExpectSecurityTrimming, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetFieldName != null);
		}
		if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)453138747, tenantId.ToString()))
		{
			AddBlobFieldFromRecordToPropertyBag(record, dictionary, ((RecordProducerBase<MarsLookupOperator>)(object)this).Operator.ClaimSetHashFieldName, ExtendedPropertyDefinitions.ClaimSetHash);
		}
		dictionary.Add(ExtendedPropertyDefinitions.AllowPartialResults, allowPartialResults);
		ExtendedPropertyBagHelpers.AddPerQueryFlights(dictionary, (IDictionary<string, string>)FastServerFlightAdapter.GetPerQueryFlights(tenantId));
		return dictionary;
	}

	private void AddBlobFieldFromRecordToPropertyBag(IRecord record, IDictionary<string, object> extendedPropertyDictionary, string fieldName, string propertyName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int num = ((RecordProducerBase<MarsLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(fieldName);
		if (num > -1)
		{
			byte[] blobValue = ((IBlobField)((IFieldTuple)record)[num]).BlobValue;
			extendedPropertyDictionary.Add(propertyName, blobValue);
		}
	}

	private static IQueryContext GetQueryContext(IEnumerable<string> contextFields, IRecord record, string clientType, string clientFunction)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		QueryContext result = null;
		if (contextFields != null)
		{
			IList<IKeyValuePair> list = new List<IKeyValuePair>();
			foreach (string contextField in contextFields)
			{
				int num = record.Descriptor.Type.Position(contextField);
				if (num > -1)
				{
					list.Add((IKeyValuePair)new KeyValuePair(contextField, ((object)((IFieldTuple)record)[num]).ToString()));
				}
			}
			list.Add((IKeyValuePair)new KeyValuePair("DateTimeUtcNow", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture)));
			if (!string.IsNullOrEmpty(clientType))
			{
				list.Add((IKeyValuePair)new KeyValuePair("ClientType", clientType));
			}
			if (!string.IsNullOrEmpty(clientFunction))
			{
				list.Add((IKeyValuePair)new KeyValuePair("ClientFunction", clientFunction));
			}
			if (Flighting.IsFeatureEnabled("TWSUseFeatureLoggingClientTypeExclusionList"))
			{
				bool flag = true;
				if (!string.IsNullOrEmpty(clientType) && FeatureLoggingClientTypeExclusionList.Contains(clientType))
				{
					flag = false;
				}
				list.Add((IKeyValuePair)new KeyValuePair("IsFeatureLogging", flag.ToString()));
				ULS.SendTraceTag(34996443u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "UseFeatureLoggingClientTypeBlacklist flight is lit up. The clienttype in use is {0}. isFeatureLogging is set to {1}", new object[2] { clientType, flag });
			}
			else if (Flighting.IsFeatureEnabled("TWSUseFeatureLoggingClientTypeInclusionList"))
			{
				bool flag2 = false;
				if (!string.IsNullOrEmpty(clientType) && FeatureLoggingClientTypeInclusionlist.Contains(clientType))
				{
					flag2 = true;
				}
				list.Add((IKeyValuePair)new KeyValuePair("IsFeatureLogging", flag2.ToString()));
				ULS.SendTraceTag(34996444u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "UseFeatureLoggingClientTypeWhitelist flight is lit up. The clienttype in use is {0}. isFeatureLogging is set to {1}", new object[2] { clientType, flag2 });
			}
			result = new QueryContext(list);
		}
		return (IQueryContext)(object)result;
	}

	private void ForwardFields(IRecord source)
	{
		if (resultForwardFields != null && resultProducer != null)
		{
			foreach (IForwarder resultForwardField in resultForwardFields)
			{
				resultForwardField.Forward(source, resultProducer.Holder);
			}
		}
		if (refinerForwardFields == null || refinerProducer == null)
		{
			return;
		}
		foreach (IForwarder refinerForwardField in refinerForwardFields)
		{
			refinerForwardField.Forward(source, refinerProducer.Holder);
		}
	}

	private TreeNode GetFilterTree(string partitionKeys)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		if (string.IsNullOrEmpty(partitionKeys))
		{
			return null;
		}
		ULS.SendTraceTag(20321308u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Adding a query filter tree with partition keys {0}={1}", new object[2] { "PartitionKey", partitionKeys });
		List<TreeNode> list = new List<TreeNode>();
		string[] array = partitionKeys.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string input in array2)
		{
			if (Guid.TryParse(input, out var result))
			{
				list.Add((TreeNode)new TokenNode(result.ToString()));
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		ScopeNode val = new ScopeNode("PartitionKey");
		if (list.Count == 1)
		{
			((UnaryNode)val).Node = list[0];
		}
		else
		{
			OrNode val2 = new OrNode();
			foreach (TreeNode item in list)
			{
				((GroupNode)val2).AddNode(item);
			}
			((UnaryNode)val).Node = (TreeNode)(object)val2;
		}
		if (log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(20321309u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, "Adding a query filter tree = {0}", new object[1] { ((object)val).ToString() });
		}
		return (TreeNode)(object)val;
	}
}
