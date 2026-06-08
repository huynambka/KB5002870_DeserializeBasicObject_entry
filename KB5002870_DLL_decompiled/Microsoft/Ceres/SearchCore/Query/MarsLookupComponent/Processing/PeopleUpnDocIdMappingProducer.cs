using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.IndexTokenizer;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class PeopleUpnDocIdMappingProducer : TransformationBasedProducer<PeopleUpnDocIdMappingOperator>
{
	private const int MaxHitsForUserLookup = 1000;

	private static readonly Guid KillSwitchPeopleUpnDocIdMapping = new Guid("E73B2BD6-8DD7-41DE-B37B-E2EFB0E33CCD");

	private static string userNamePropertyName = "UserName";

	private static string aadoidPropertyName = "AADObjectID";

	private static string enableUpnToDocIdMappingName = "EnableUpnToDocIdMapping";

	private static string dynamicContextListsName = "DynamicContextLists";

	private static string peopleListName = "PeopleList";

	private static string isPartialUpnDocIdMapping = "IsPartialUpnDocIdMapping";

	private readonly LogContext log = PeopleUpnDocIdMappingOperator.LogContext;

	private readonly IMarsLookupService lookupService;

	private int propertyBagFieldIndex = -1;

	private int correlationIdFieldIndex = -1;

	private int tenantIdFieldIndex = -1;

	private int indexSystemFieldIndex = -1;

	private int siteCollectionIdFieldIndex = -1;

	private JavaScriptSerializer jss;

	private IndexTokenizer indexTokenizer;

	public PeopleUpnDocIdMappingProducer(IMarsLookupService lookupService)
	{
		this.lookupService = lookupService;
	}

	protected override void Initialize(TransformationHandler handler)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		propertyBagFieldIndex = ((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.PropertyBagFieldName);
		correlationIdFieldIndex = ((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.CorrelationIdFieldName);
		tenantIdFieldIndex = ((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.TenantIdFieldName);
		indexSystemFieldIndex = ((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.IndexSystemFieldName);
		siteCollectionIdFieldIndex = ((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SiteCollectionIdFieldName);
		jss = new JavaScriptSerializer();
		indexTokenizer = new IndexTokenizer();
	}

	public override void ProcessRecordCore(IRecord record)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (!KillSwitch.IsActivated(KillSwitchPeopleUpnDocIdMapping, "11/15/2017", "Perform people upn to docid mapping."))
		{
			Guid correlationId = GetCorrelationId(record);
			bool flag = LogCorrelationId(correlationId);
			try
			{
				if (propertyBagFieldIndex > -1)
				{
					IField obj = ((IFieldTuple)record)[propertyBagFieldIndex];
					IUpdateableBucketField val = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
					if (val != null)
					{
						IField obj2 = ((IBucketField)val)[enableUpnToDocIdMappingName];
						IBooleanField val2 = (IBooleanField)(object)((obj2 is IBooleanField) ? obj2 : null);
						if (val2 != null)
						{
							if (val2.BooleanValue)
							{
								IField obj3 = ((IBucketField)val)[dynamicContextListsName];
								IUpdateableStringField val3 = (IUpdateableStringField)(object)((obj3 is IUpdateableStringField) ? obj3 : null);
								if (val3 != null)
								{
									string stringValue = val3.StringValue;
									val3.StringValue = ReplacePeopleIdWithDocId(stringValue, record, correlationId);
								}
							}
						}
						else
						{
							IField obj4 = ((IBucketField)val)[enableUpnToDocIdMappingName];
							IStringField val4 = (IStringField)(object)((obj4 is IStringField) ? obj4 : null);
							if (val4 != null && (string.Equals(val4.StringValue, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(val4.StringValue, "1", StringComparison.OrdinalIgnoreCase)))
							{
								IField obj5 = ((IBucketField)val)[dynamicContextListsName];
								IUpdateableStringField val5 = (IUpdateableStringField)(object)((obj5 is IUpdateableStringField) ? obj5 : null);
								if (val5 != null)
								{
									string stringValue2 = val5.StringValue;
									val5.StringValue = ReplacePeopleIdWithDocId(stringValue2, record, correlationId);
								}
							}
						}
					}
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24421187u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("PeopleUpnDocIdMappingProducer threw an exception: {0}", new object[1] { Logs.ExceptionInfo(ex2) }));
			}
			finally
			{
				if (flag)
				{
					ULS.CorrelationEnd();
				}
			}
		}
		else
		{
			ULS.SendTraceTag(24421188u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "KillSwitchPeopleUpnDocIdMapping is activated and people upn to docid mapping is skipped.");
		}
		stopwatch.Stop();
		ULS.SendTraceTag(24421189u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("PeopleUpnDocIdMapping has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		base.SetNextRecord();
	}

	private int GetSchemaId(ISchemaCatalogLookup schemaLookup, IRecord record)
	{
		string indexSystemName = GetIndexSystemName(record);
		if (!string.IsNullOrWhiteSpace(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.TenantIdFieldName) || !string.IsNullOrWhiteSpace(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SiteCollectionIdFieldName))
		{
			Guid siteCollectionId = GetSiteCollectionId(record);
			Guid tenantId = GetTenantId(record);
			return schemaLookup.GetSchemaId(tenantId, siteCollectionId, indexSystemName);
		}
		return schemaLookup.GetSchemaId(indexSystemName);
	}

	private bool True(string keep)
	{
		return true;
	}

	private string ReplacePeopleIdWithDocId(string strValue, IRecord record, Guid correlationId)
	{
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Expected O, but got Unknown
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected O, but got Unknown
		IField obj = ((IFieldTuple)record)[propertyBagFieldIndex];
		IUpdateableBucketField val = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
		Guid tenantId = GetTenantId(record);
		TimeSpan timeout = GetTimeout(record);
		string indexSystemName = GetIndexSystemName(record);
		string defaultIndexScope = MarsLookupUtils.DefaultIndexScope;
		strValue = StripEscapedCharacters(strValue);
		Dictionary<string, object> dictionary = jss.Deserialize<Dictionary<string, object>>(strValue);
		dynamic val2 = dictionary[peopleListName];
		if (val2 != null)
		{
			List<string> list = new List<string>(val2.Keys);
			Guid result;
			bool flag = Guid.TryParse(list.FirstOrDefault(), out result);
			ULS.SendTraceTag(25700420u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("PeopleUpnDocIdMapping: Mapping {0}", new object[1] { flag ? "AADOIDs" : "UPNs" }));
			string text = (flag ? aadoidPropertyName : userNamePropertyName);
			TreeNode query = BuildQueryTree(list, text);
			IQuery val3 = QueryTreeSerializer.ToCheetah(query, null, correlationId, tenantId);
			byte[] array = Packer.Pack((ICheetahMessage)(object)val3);
			ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
			int schemaId = GetSchemaId(schemaLookup, record);
			bool skipped = true;
			FieldSpec fieldSpec = schemaLookup.GetFieldSpec(schemaId, text, True, out skipped);
			List<FieldSpec> list2 = new List<FieldSpec>();
			list2.Add(fieldSpec);
			IList<FieldSpec> list3 = list2;
			fieldSpec.PhysicalName = schemaLookup.GetPhysicalFieldName(schemaId, fieldSpec.Name);
			IDictionary<string, object> dictionary2 = new Dictionary<string, object>();
			ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary2, tenantId);
			QueryResult val4 = lookupService.ExecuteQueryWithPropertyBag(array, (long?)null, tenantId, Guid.Empty, correlationId, string.Empty, 1000, 0, string.Empty, list3, "-[docid]", (IEnumerable<string>)null, indexSystemName, string.Empty, 1, timeout, defaultIndexScope, (QueryHints)0, dictionary2, true);
			val.AddField(isPartialUpnDocIdMapping, (IField)(object)StandardFields.GetPrimitiveBooleanField(val4.IsPartial), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>(val2, StringComparer.OrdinalIgnoreCase);
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			FieldOccurrence val5 = new FieldOccurrence(text, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false);
			IUpdateableStringField val6 = (IUpdateableStringField)RecordImplDescriptors.StandardImplementation(val5).CreateField();
			int num = val4.DocIds.Length;
			IList<IFieldResultsReader> fieldResults = val4.FieldResults;
			for (int i = 0; i < num; i++)
			{
				fieldResults[0].TransferValueToField(i, (IUpdateableField)(object)val6);
				if (val6 == null || string.IsNullOrEmpty(val6.StringValue))
				{
					ULS.SendTraceTag(24421190u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("PeopleUpnDocIdMapping: {0} field is null or empty. DocId:<name>{0}</name>", new object[2]
					{
						text,
						val4.DocIds[i]
					}));
					continue;
				}
				string stringValue = val6.StringValue;
				if (dictionary3.TryGetValue(stringValue, out var value))
				{
					string key = val4.DocIds[i].ToString();
					dictionary3.Remove(stringValue);
					if (!dictionary4.ContainsKey(key))
					{
						dictionary4.Add(key, value);
					}
				}
			}
			if (dictionary3.Count > 0)
			{
				string text2 = string.Join("</name>,<name>", dictionary3.Keys);
				ULS.SendTraceTag(24421191u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("PeopleUpnDocIdMapping: Failed to lookup DocId for {0} people:<name>{1}</name>", new object[2] { dictionary3.Count, text2 }));
			}
			dictionary[peopleListName] = dictionary4;
			strValue = jss.Serialize(dictionary);
		}
		return strValue;
	}

	private TreeNode BuildQueryTree(List<string> userList, string propertyName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (string user in userList)
		{
			object obj;
			if (!(propertyName == aadoidPropertyName))
			{
				StringNode val2 = new StringNode(user);
				val2.Linguistics = false;
				obj = val2;
			}
			else
			{
				TokenNode val3 = new TokenNode(user);
				val3.Linguistics = false;
				obj = val3;
			}
			TreeNode firstChild = (TreeNode)obj;
			ScopeNode val4 = new ScopeNode(propertyName);
			((TreeNode)val4).FirstChild = firstChild;
			ScopeNode val5 = val4;
			((GroupNode)val).AddNode((TreeNode)(object)val5);
		}
		return (TreeNode)(object)val;
	}

	private string StripEscapedCharacters(string str)
	{
		if (str != null)
		{
			str = str.Replace("\\", string.Empty);
		}
		return str;
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if ((int)(IGuidField)((IFieldTuple)record)[correlationIdFieldIndex] != 0)
		{
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[correlationIdFieldIndex]).GuidValue;
			result = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
		}
		return result;
	}

	private string GetIndexSystemName(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.IndexSystemFieldName))
		{
			result = ((IStringField)record[((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.IndexSystemFieldName]).StringValue;
		}
		return result;
	}

	private Guid GetSiteCollectionId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SiteCollectionIdFieldName))
		{
			result = ((IGuidField)record[((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.SiteCollectionIdFieldName]).GuidValue ?? Guid.Empty;
		}
		return result;
	}

	private Guid GetTenantId(IRecord record)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		IField obj = ((IFieldTuple)record)[tenantIdFieldIndex];
		IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
		if (val == null || !val.GuidValue.HasValue)
		{
			ULS.SendTraceTag(24421192u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("TenantId is not set", new object[0]));
			throw new EvaluationException("TenantId is not set");
		}
		return val.GuidValue.Value;
	}

	private TimeSpan GetTimeout(IRecord record)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		if (Fields.IsFieldNameSet(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.TimeoutFieldName))
		{
			int num2 = record.Descriptor.Type.Position(((RecordProducerBase<PeopleUpnDocIdMappingOperator>)(object)this).Operator.TimeoutFieldName);
			if (num2 > -1)
			{
				num = ((IInt32Field)((IFieldTuple)record)[num2]).Int32Value;
			}
		}
		return (num < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num);
	}

	private bool LogCorrelationId(Guid correlationIdToSet)
	{
		bool result = false;
		if (ULS.CorrelationGet() != correlationIdToSet && correlationIdToSet != Guid.Empty)
		{
			ULS.CorrelationStart(correlationIdToSet);
			result = true;
		}
		else if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(24421193u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("CorrelationStart, Not starting a correlation \r\n                        as either the id for correlation is already set or its value is Guid.Empty", new object[0]));
		}
		return result;
	}
}
