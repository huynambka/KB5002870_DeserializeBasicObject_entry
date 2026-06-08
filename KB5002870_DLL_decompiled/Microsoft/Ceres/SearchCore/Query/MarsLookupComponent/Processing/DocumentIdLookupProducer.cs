using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class DocumentIdLookupProducer : SingleOutputProducer<DocumentIdLookupOperator>
{
	private const int documentIdBucketFieldIndex = 0;

	private const int documentTitleBucketFieldIndex = 1;

	private readonly IMarsLookupService lookupService;

	private readonly LogContext log = DocumentIdLookupOperator.LogContext;

	private readonly IUpdateableRecord holder;

	private int correlationIdFieldIndex = -1;

	private int tenantIdFieldIndex = -1;

	private int usersFieldIndex = -1;

	private int documentsFieldIndex = -1;

	private static string titlePropertyName = "Title";

	private static string pathPropertyName = "Path";

	private static string accountNamePropertyName = "AccountName";

	private static string userNamePropertyName = "UserName";

	public DocumentIdLookupProducer(IMarsLookupService lookupService, IQueryHealthMonitoringService queryHealthMonitoringService, IRecordSetTypeDescriptor outputType)
	{
		this.lookupService = lookupService;
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(outputType.RecordType);
		holder = val.CreateUpdatableRecord();
	}

	protected override void Initialize()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Initialize();
		correlationIdFieldIndex = ((RecordProducerBase<DocumentIdLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.CorrelationIdFieldName);
		tenantIdFieldIndex = ((RecordProducerBase<DocumentIdLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.TenantIdFieldName);
		documentsFieldIndex = ((RecordProducerBase<DocumentIdLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.DocumentsFieldName);
		usersFieldIndex = ((RecordProducerBase<DocumentIdLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.UsersFieldName);
		((RecordProducerBase<DocumentIdLookupOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).OutputType, (IRecord)(object)holder);
	}

	public override void ProcessRecord(IRecord record)
	{
		Guid correlationId = GetCorrelationId(record);
		Guid tenantId = GetTenantId(record);
		TimeSpan timeout = GetTimeout(record);
		string indexSystemName = GetIndexSystemName(record);
		string defaultIndexScope = MarsLookupUtils.DefaultIndexScope;
		bool flag = LogCorrelationId(correlationId);
		try
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			holder.UpdateFrom(record, ((IFieldTuple)record).Count);
			IUpdateableDictionaryField<string, List<KeyValuePair<FieldOccurrence, IField>>> val = holder[documentsFieldIndex] as IUpdateableDictionaryField<string, List<KeyValuePair<FieldOccurrence, IField>>>;
			IUpdateableDictionaryField<string, long?> val2 = holder[usersFieldIndex] as IUpdateableDictionaryField<string, long?>;
			if (((IDictionaryField)val).Count > 0 || ((IDictionaryField)val2).Count > 0)
			{
				if (log.IsVerboseEnabled())
				{
					ULS.SendTraceTag(5825029u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Lookup document ids in full-text index.", new object[0]));
				}
				ResolveDocumentIds(correlationId, tenantId, indexSystemName, defaultIndexScope, timeout, val, val2);
			}
			base.SetNextRecord((IRecord)(object)holder);
			stopwatch.Stop();
			ULS.SendTraceTag(5825031u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(7882626u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("DocumentIdLookupProducer threw an exception: {0}", new object[1] { Logs.ExceptionInfo(ex3) }));
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	private void ResolveDocumentIds(Guid correlationId, Guid tenantId, string indexSystemName, string indexScope, TimeSpan timeout, IUpdateableDictionaryField<string, List<KeyValuePair<FieldOccurrence, IField>>> documentsField, IUpdateableDictionaryField<string, long?> usersField)
	{
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected O, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected O, but got Unknown
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		if (log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(5825032u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Querying IndexSystemName='{0}', urls=<name>'{1}'</name>, users=<name>'{2}'</name>", new object[3]
			{
				indexSystemName,
				(documentsField.Dictionary != null) ? string.Join(",", documentsField.Dictionary.Keys) : string.Empty,
				(usersField.Dictionary != null) ? string.Join(",", usersField.Dictionary.Keys) : string.Empty
			}));
		}
		List<string> list = ((usersField.Dictionary != null) ? new List<string>(usersField.Dictionary.Keys) : new List<string>());
		List<string> list2 = new List<string>();
		if (list != null)
		{
			foreach (string item in list)
			{
				if (!string.IsNullOrEmpty(item))
				{
					string[] array = item.Split('|');
					list2.Add(array[array.Length - 1]);
				}
				else
				{
					list2.Add(string.Empty);
				}
			}
		}
		List<string> list3 = ((documentsField.Dictionary != null) ? new List<string>(documentsField.Dictionary.Keys) : new List<string>());
		List<string> list4 = new List<string>();
		TreeNode val = BuildQueryTree(list3, list4, list2);
		if (log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(5825033u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Query tree - '<name>{0}</name>'", new object[1] { ((object)val).ToString() }));
		}
		IQuery val2 = QueryTreeSerializer.ToCheetah(val, null, correlationId, tenantId);
		byte[] array2 = Packer.Pack((ICheetahMessage)(object)val2);
		List<FieldSpec> list5 = new List<FieldSpec>();
		FieldSpec val3 = new FieldSpec();
		val3.FieldType = (IndexSystemFieldType)1;
		val3.MultiValue = false;
		val3.Name = pathPropertyName;
		val3.PhysicalName = pathPropertyName;
		val3.ResultName = pathPropertyName;
		list5.Add(val3);
		FieldSpec val4 = new FieldSpec();
		val4.FieldType = (IndexSystemFieldType)1;
		val4.MultiValue = false;
		val4.Name = titlePropertyName;
		val4.PhysicalName = titlePropertyName;
		val4.ResultName = titlePropertyName;
		list5.Add(val4);
		List<FieldSpec> list6 = list5;
		FieldOccurrence val5 = new FieldOccurrence(pathPropertyName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false);
		IUpdateableField val6 = RecordImplDescriptors.StandardImplementation(val5).CreateField();
		FieldOccurrence val7 = new FieldOccurrence(titlePropertyName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 1, false);
		IUpdateableField val8 = RecordImplDescriptors.StandardImplementation(val7).CreateField();
		IUpdateableField val9 = null;
		if (list2.Count > 0)
		{
			FieldSpec val10 = new FieldSpec();
			val10.FieldType = (IndexSystemFieldType)1;
			val10.MultiValue = false;
			val10.Name = accountNamePropertyName;
			val10.PhysicalName = accountNamePropertyName;
			val10.ResultName = accountNamePropertyName;
			list6.Add(val10);
			FieldOccurrence val11 = new FieldOccurrence(accountNamePropertyName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 2, false);
			val9 = RecordImplDescriptors.StandardImplementation(val11).CreateField();
		}
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		Dictionary<long, string> dictionary2 = new Dictionary<long, string>();
		int num = 100;
		int num2 = 0;
		int num3 = 0;
		do
		{
			IDictionary<string, object> dictionary3 = new Dictionary<string, object>();
			ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary3, tenantId);
			QueryResult val12 = lookupService.ExecuteQueryWithPropertyBag(array2, (long?)null, tenantId, Guid.Empty, correlationId, string.Empty, num, num2, string.Empty, (IList<FieldSpec>)list6, (string)null, (IEnumerable<string>)null, indexSystemName, string.Empty, 1, timeout, indexScope, (QueryHints)0, dictionary3, false);
			ULS.SendTraceTag(5825034u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Found {0} results.", new object[1] { val12.DocIds.Count() }));
			num3 = val12.DocIds.Count();
			IFieldResultsReader val13 = val12.FieldResults[0];
			IFieldResultsReader val14 = val12.FieldResults[1];
			IFieldResultsReader val15 = null;
			if (list2.Count > 0)
			{
				val15 = val12.FieldResults[2];
			}
			for (int i = 0; i < num3; i++)
			{
				val13.TransferValueToField(i, val6);
				if (val6.Value != null)
				{
					if (dictionary.ContainsKey(val6.Value.ToString()) && VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-1022554136)) && IsDocIdInOldContentPushRange(val12.DocIds[i]))
					{
						if (log.IsVerboseEnabled())
						{
							ULS.SendTraceTag(19243933u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Skipping duplicate result within content push range for {0}, id {1}.", new object[2]
							{
								val6.Value.ToString(),
								val12.DocIds[i]
							}));
						}
						continue;
					}
					dictionary[val6.Value.ToString()] = val12.DocIds[i];
				}
				val14.TransferValueToField(i, val8);
				if (val8.Value != null)
				{
					dictionary2[val12.DocIds[i]] = val8.Value.ToString();
				}
				if (val15 != null)
				{
					val15.TransferValueToField(i, val9);
					if (val9.Value != null && !string.IsNullOrEmpty(val9.Value.ToString()))
					{
						string foundAccount = val9.Value.ToString();
						long id = val12.DocIds[i];
						ResolveAccounts(usersField, list2, list, foundAccount, id);
						ResolveAccounts(usersField, list, list, foundAccount, id);
					}
				}
			}
			num2 += num3;
		}
		while (num3 == num);
		for (int j = 0; j < list4.Count; j++)
		{
			if (string.IsNullOrEmpty(list4[j]) || !dictionary.TryGetValue(list4[j], out var value))
			{
				value = -1L;
			}
			if (log.IsVerboseEnabled())
			{
				ULS.SendTraceTag(5825035u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Resolved '{0}' to {1}.", new object[2]
				{
					list3[j],
					value
				}));
			}
			IList<KeyValuePair<FieldOccurrence, IField>> list7 = documentsField[list3[j]];
			if (list7.Count > 0)
			{
				((IUpdateableInt64Field)list7[0].Value).Int64Value = value;
			}
			if (list7.Count > 1)
			{
				if (value != -1 && dictionary2.ContainsKey(value))
				{
					((IUpdateableStringField)list7[1].Value).StringValue = dictionary2[value];
				}
				else
				{
					((IUpdateableStringField)list7[1].Value).StringValue = string.Empty;
				}
			}
		}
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
		if (Fields.IsFieldNameSet(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.IndexSystemFieldName))
		{
			result = ((IStringField)record[((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.IndexSystemFieldName]).StringValue;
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
			ULS.SendTraceTag(5825036u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("TenantId is not set", new object[0]));
			throw new EvaluationException("TenantId is not set");
		}
		return val.GuidValue.Value;
	}

	private TimeSpan GetTimeout(IRecord record)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		if (Fields.IsFieldNameSet(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.TimeoutFieldName))
		{
			int num2 = record.Descriptor.Type.Position(((RecordProducerBase<DocumentIdLookupOperator>)(object)this).Operator.TimeoutFieldName);
			if (num2 > -1)
			{
				num = ((IInt32Field)((IFieldTuple)record)[num2]).Int32Value;
			}
		}
		return (num < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num);
	}

	internal static bool IsDocIdInOldContentPushRange(long docId)
	{
		if (docId >= 4294967296L && docId <= 8589934592L)
		{
			return true;
		}
		return false;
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
			ULS.SendTraceTag(5825037u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("CorrelationStart, Not starting a correlation \r\n                        as either the id for correlation is already set or its value is Guid.Empty", new object[0]));
		}
		return result;
	}

	private TreeNode BuildQueryTree(IList<string> urls, List<string> normalizedUrls, List<string> users)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		OrNode val = new OrNode();
		HashSet<string> hashSet = new HashSet<string>();
		if (urls != null)
		{
			for (int i = 0; i < urls.Count; i++)
			{
				string text = urls[i];
				if (string.IsNullOrWhiteSpace(text))
				{
					normalizedUrls.Add(text);
					continue;
				}
				string text2 = UrlFunctions.NormalizePathUrlWithAppendix(text);
				normalizedUrls.Add(text2);
				TokenNode val2 = new TokenNode(text2);
				val2.Linguistics = true;
				val2.Weight = 1f;
				TokenNode firstChild = val2;
				if (!hashSet.Contains(text2))
				{
					hashSet.Add(text2);
					TreeNode val3 = (TreeNode)new ScopeNode(pathPropertyName);
					val3.FirstChild = (TreeNode)(object)firstChild;
					((GroupNode)val).AddNode(val3);
					if (log.IsVerboseEnabled())
					{
						ULS.SendTraceTag(5825038u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, log.Format("Add doc '{0}' to resolve.", new object[1] { text2 }));
					}
				}
			}
		}
		if (users != null)
		{
			for (int j = 0; j < users.Count; j++)
			{
				string[] array = users[j].Split('\\');
				string text3 = array[array.Length - 1];
				ScopeNode val4 = new ScopeNode(userNamePropertyName);
				StringNode val5 = new StringNode(text3);
				val5.Linguistics = false;
				((TreeNode)val4).FirstChild = (TreeNode)(object)val5;
				ScopeNode val6 = val4;
				((GroupNode)val).AddNode((TreeNode)(object)val6);
			}
		}
		return (TreeNode)(object)val;
	}

	private void ResolveAccounts(IUpdateableDictionaryField<string, long?> users, List<string> normalizedAccounts, List<string> originalAccounts, string foundAccount, long id)
	{
		int startIndex = 0;
		while ((startIndex = normalizedAccounts.FindIndex(startIndex, (string x) => x.Equals(foundAccount, StringComparison.OrdinalIgnoreCase))) >= 0)
		{
			string text = originalAccounts[startIndex];
			long num = users[text] ?? (-1);
			if (id > num)
			{
				users[text] = id;
				if (log.IsVerboseEnabled() && !string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(8766097u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Resolved user <name>'{0}'</name> as {1}.", new object[2] { text, id }));
				}
			}
			startIndex++;
		}
	}
}
