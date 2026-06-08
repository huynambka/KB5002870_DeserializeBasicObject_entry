using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;
using Microsoft.IdentityModel.Claims;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class UserIdExtractorProducer : SingleOutputProducer<UserIdExtractorOperator>
{
	private const int DefaultUserId = -1;

	private const string DefaultErrorMessage = "We didn't understand your search terms.";

	private const int MaxHitsForUserLookup = 1000;

	private readonly IUpdateableRecord holder;

	private readonly LogContext log = UserIdExtractorOperator.LogContext;

	private readonly IMarsLookupService lookupService;

	private int inputFieldCount;

	private IUpdateableInt64Field outputField;

	private IUpdateableDictionaryField<Guid?, long?> actorGuidTableOutputField;

	private int outputFieldPos;

	private int actorGuidTableOutputPos;

	private Dictionary<Guid?, long?> actorGuidTable = new Dictionary<Guid?, long?>();

	public UserIdExtractorProducer(IMarsLookupService lookupService, IQueryHealthMonitoringService queryHealthMonitoringService, IRecordSetTypeDescriptor outputType)
	{
		this.lookupService = lookupService;
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(outputType.RecordType);
		holder = val.CreateUpdatableRecord();
	}

	protected override void Initialize()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		((RecordProducerBase<UserIdExtractorOperator>)(object)this).Initialize();
		IRecordTypeDescriptor recordType = ((RecordProducerBase<UserIdExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType;
		inputFieldCount = recordType.Count;
		((RecordProducerBase<UserIdExtractorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<UserIdExtractorOperator>)(object)this).OutputType, (IRecord)(object)holder);
		outputFieldPos = ((RecordProducerBase<UserIdExtractorOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.OutputFieldName);
		outputField = (IUpdateableInt64Field)holder[outputFieldPos];
		actorGuidTableOutputPos = ((RecordProducerBase<UserIdExtractorOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.ActorGuidTableOutputFieldName);
		actorGuidTableOutputField = (IUpdateableDictionaryField<Guid?, long?>)(object)holder[actorGuidTableOutputPos];
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		Guid correlationId = GetCorrelationId(record);
		Guid tenantId = GetTenantId(record);
		GenerationId generationId = GetGenerationId(record);
		List<Guid?> actorGuids = GetActorGuids(record);
		TimeSpan timeout = GetTimeout(record);
		string indexSystemName = GetIndexSystemName(record);
		string defaultIndexScope = MarsLookupUtils.DefaultIndexScope;
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		string name = identity.Name;
		bool flag = IsAuthenticated(identity);
		bool flag2 = string.IsNullOrEmpty(name);
		if (!flag)
		{
			ULS.SendTraceTag(5022872u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("User {0} is not authenticated, cannot proceed execution.", new object[1] { name }));
			throw new UnauthorizedAccessException("We didn't understand your search terms.");
		}
		string accountName = string.Empty;
		string userName = string.Empty;
		if (!flag2)
		{
			accountName = GetPlainAccountName(name);
			userName = GetUserName(accountName);
		}
		bool flag3 = LogCorrelationId(correlationId);
		try
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			long num;
			if (flag2)
			{
				num = -1L;
				ULS.SendTraceTag(4794586u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Setting default user id - {0} for empty identity name.", new object[1] { -1 }));
			}
			else
			{
				num = QueryUserId(indexSystemName, ((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.UserNameProperty, ((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.AccountNameProperty, ((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.AADObjectIdProperty, userName, accountName, generationId, tenantId, correlationId, defaultIndexScope, timeout, actorGuids);
				if (num == -1)
				{
					Stopwatch stopwatch2 = new Stopwatch();
					try
					{
						stopwatch.Stop();
						stopwatch2.Start();
						LogDiagnostics(indexSystemName, ((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.AccountNameProperty, accountName, generationId, tenantId, correlationId, defaultIndexScope, timeout);
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (ThreadAbortException)
					{
						throw;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(7471297u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Failure diagnostics threw an exception: {0}", new object[1] { Logs.ExceptionInfo(ex3) }));
					}
					finally
					{
						stopwatch2.Stop();
						ULS.SendTraceTag(7471298u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Failure diagnostics has taken: {0} ms.", new object[1] { stopwatch2.ElapsedMilliseconds }));
						stopwatch.Start();
					}
				}
			}
			holder.UpdateFrom(record, inputFieldCount);
			outputField.Int64Value = num;
			actorGuidTableOutputField.Dictionary = actorGuidTable;
			base.SetNextRecord((IRecord)(object)holder);
			stopwatch.Stop();
			ULS.SendTraceTag(3678355u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		}
		finally
		{
			if (flag3)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	private long QueryUserId(string indexSystemName, string userNameProperty, string accountNameProperty, string aadObjectIdProperty, string userName, string accountName, GenerationId generationId, Guid tenantId, Guid correlationId, string indexScope, TimeSpan timeout, List<Guid?> actorGuids)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected O, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected O, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected O, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected O, but got Unknown
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		ULS.SendTraceTag(3678356u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Querying UserId, IndexSystemName='{0}', UserNameProperty='{1}', UserName='<name>{2}</name>', AccountNameProperty={3}, AccountName=<name>{4}</name>", new object[5] { indexSystemName, userNameProperty, userName, accountNameProperty, accountName }));
		long num = -1L;
		OrNode val = new OrNode();
		ScopeNode val2 = new ScopeNode(userNameProperty);
		StringNode val3 = new StringNode(userName);
		val3.Linguistics = false;
		((TreeNode)val2).FirstChild = (TreeNode)(object)val3;
		ScopeNode val4 = val2;
		((GroupNode)val).AddNode((TreeNode)(object)val4);
		if (actorGuids.Count > 0)
		{
			ScopeNode val5 = new ScopeNode(aadObjectIdProperty);
			OrNode val6 = new OrNode();
			foreach (Guid? actorGuid in actorGuids)
			{
				TokenNode val7 = new TokenNode(actorGuid.ToString());
				val7.Linguistics = false;
				TokenNode val8 = val7;
				((GroupNode)val6).AddNode((TreeNode)(object)val8);
			}
			((TreeNode)val5).FirstChild = (TreeNode)(object)val6;
			((GroupNode)val).AddNode((TreeNode)(object)val5);
		}
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(3678357u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Query tree - '<name>{0}</name>'", new object[1] { ((object)val).ToString() }));
		}
		IQuery val9 = QueryTreeSerializer.ToCheetah((TreeNode)(object)val, null, correlationId, tenantId);
		byte[] array = Packer.Pack((ICheetahMessage)(object)val9);
		List<FieldSpec> list = new List<FieldSpec>();
		FieldSpec val10 = new FieldSpec();
		val10.FieldType = (IndexSystemFieldType)1;
		val10.MultiValue = false;
		val10.Name = accountNameProperty;
		val10.PhysicalName = accountNameProperty;
		val10.ResultName = accountNameProperty;
		list.Add(val10);
		FieldSpec val11 = new FieldSpec();
		val11.FieldType = (IndexSystemFieldType)1;
		val11.MultiValue = false;
		val11.Name = userNameProperty;
		val11.PhysicalName = userNameProperty;
		val11.ResultName = userNameProperty;
		list.Add(val11);
		FieldSpec val12 = new FieldSpec();
		val12.FieldType = (IndexSystemFieldType)1;
		val12.MultiValue = false;
		val12.Name = aadObjectIdProperty;
		val12.PhysicalName = aadObjectIdProperty;
		val12.ResultName = aadObjectIdProperty;
		list.Add(val12);
		IList<FieldSpec> list2 = list;
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary, tenantId);
		QueryResult val13 = lookupService.ExecuteQueryWithPropertyBag(array, (long?)((GenerationId)(ref generationId)).AsInt64(), tenantId, Guid.Empty, correlationId, string.Empty, 1000, 0, string.Empty, list2, "-[docid]", (IEnumerable<string>)null, indexSystemName, string.Empty, 1, timeout, indexScope, (QueryHints)0, dictionary, false);
		int num2 = 0;
		FieldOccurrence val14 = new FieldOccurrence(accountNameProperty, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false);
		IUpdateableStringField val15 = (IUpdateableStringField)RecordImplDescriptors.StandardImplementation(val14).CreateField();
		FieldOccurrence val16 = new FieldOccurrence(userNameProperty, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false);
		IUpdateableStringField val17 = (IUpdateableStringField)RecordImplDescriptors.StandardImplementation(val16).CreateField();
		FieldOccurrence val18 = new FieldOccurrence(aadObjectIdProperty, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false);
		IUpdateableStringField val19 = (IUpdateableStringField)RecordImplDescriptors.StandardImplementation(val18).CreateField();
		int num3 = val13.DocIds.Count();
		IList<IFieldResultsReader> fieldResults = val13.FieldResults;
		for (int i = 0; i < num3; i++)
		{
			fieldResults[0].TransferValueToField(i, (IUpdateableField)(object)val15);
			fieldResults[1].TransferValueToField(i, (IUpdateableField)(object)val17);
			fieldResults[2].TransferValueToField(i, (IUpdateableField)(object)val19);
			if (val15 == null || string.IsNullOrEmpty(val15.StringValue))
			{
				ULS.SendTraceTag(6136724u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("AccountName field is null or empty. DocId:<name>{0}</name>", new object[1] { val13.DocIds[i] }));
				continue;
			}
			if (val17 == null || string.IsNullOrEmpty(val17.StringValue))
			{
				ULS.SendTraceTag(7999827u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("UserName field is null or empty. DocId:<name>{0}</name>", new object[1] { val13.DocIds[i] }));
				continue;
			}
			string plainAccountName = GetPlainAccountName(val15.StringValue);
			string stringValue = val17.StringValue;
			if (plainAccountName.Equals(accountName, StringComparison.InvariantCultureIgnoreCase) && stringValue.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
			{
				if (val13.DocIds[i] > num)
				{
					num = val13.DocIds[i];
				}
				num2++;
			}
			Guid result = Guid.Empty;
			if (val19 == null || val19.StringValue == null || !Guid.TryParse(val19.StringValue, out result) || !actorGuids.Contains(result))
			{
				continue;
			}
			if (actorGuidTable.ContainsKey(result))
			{
				if (actorGuidTable[result] < val13.DocIds[i])
				{
					actorGuidTable[result] = val13.DocIds[i];
					ULS.SendTraceTag(7999828u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("AAD Object ID Translation - Updated Mapping, AADObjectId : {0}, DocID : {1}", new object[2]
					{
						result,
						val13.DocIds[i]
					}));
				}
			}
			else
			{
				actorGuidTable.Add(result, val13.DocIds[i]);
				ULS.SendTraceTag(7999829u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("AAD Object ID Translation - Added Mapping, AADObjectId : {0}, DocID : {1}", new object[2]
				{
					result,
					val13.DocIds[i]
				}));
			}
		}
		string text = $"Recieved Hit(s) For Lookup : {num3}, Matched Hits : {num2}, Lookup {userNameProperty} : <name>{userName}</name>, Expected {accountNameProperty} : <name>{accountName}</name>, Returning Id : <name>{num}</name>";
		switch (num2)
		{
		case 0:
			if (num3 > 0)
			{
				ULS.SendTraceTag(6030627u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Username/AccountName mismatch. {0}", new object[1] { text }));
			}
			else
			{
				ULS.SendTraceTag(6030656u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("No hits from FS. {0}", new object[1] { text }));
			}
			break;
		case 1:
			if (num3 > 1)
			{
				ULS.SendTraceTag(6030657u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Multiple hits from FS, One matching 'AccountName' found. {0}", new object[1] { text }));
			}
			else
			{
				ULS.SendTraceTag(6030658u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("One lookup hit, and One matching 'AccountName' found. {0},", new object[1] { text }));
			}
			break;
		default:
			ULS.SendTraceTag(6030659u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Multiple 'AccountName' Matches Found, returning highest ID. Recieved Hits For Lookup : {0}, Matched Hits : {1}, Lookup {2} : <name>{3}</name>, Expected {4} : <name>{5}</name>, Returning Id : <name>{6}</name>", new object[7] { num3, num2, userNameProperty, userName, accountNameProperty, accountName, num }));
			break;
		}
		return num;
	}

	private void LogDiagnostics(string indexSystemName, string accountNameProperty, string accountName, GenerationId generationId, Guid tenantId, Guid correlationId, string indexScope, TimeSpan timeout)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		ULS.SendTraceTag(7471299u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("FailureDiagnostics: Querying AccountName, IndexSystemName='{0}', AccountNameProperty={1}, AccountName=<name>{2}</name>", new object[3] { indexSystemName, accountNameProperty, accountName }));
		string[] array = (accountName.Contains('@') ? accountName.Split('@') : ((!accountName.Contains('\\')) ? new string[0] : accountName.Split('\\')));
		if (array.Length < 2)
		{
			ULS.SendTraceTag(7471300u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("FailureDiagnostics: Invalid Account Name Format.", new object[0]));
			return;
		}
		array[0] = array[0].ToLower(CultureInfo.InvariantCulture);
		array[1] = array[1].ToLower(CultureInfo.InvariantCulture);
		ScopeNode val = new ScopeNode(accountNameProperty);
		OnearNode val2 = new OnearNode();
		((TreeNode)val2).FirstChild = (TreeNode)new TokenNode(array[0]);
		((TreeNode)val2).NextSibling = (TreeNode)new TokenNode(array[1]);
		((TreeNode)val).FirstChild = (TreeNode)(object)val2;
		ScopeNode val3 = val;
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(7471301u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("FailureDiagnostics: Query tree - '<name>{0}</name>'", new object[1] { ((object)val3).ToString() }));
		}
		IQuery val4 = QueryTreeSerializer.ToCheetah((TreeNode)(object)val3, null, correlationId, tenantId);
		byte[] array2 = Packer.Pack((ICheetahMessage)(object)val4);
		List<FieldSpec> list = new List<FieldSpec>();
		FieldSpec val5 = new FieldSpec();
		val5.FieldType = (IndexSystemFieldType)1;
		val5.MultiValue = false;
		val5.Name = accountNameProperty;
		val5.PhysicalName = accountNameProperty;
		val5.ResultName = accountNameProperty;
		list.Add(val5);
		IList<FieldSpec> list2 = list;
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary, tenantId);
		QueryResult val6 = lookupService.ExecuteQueryWithPropertyBag(array2, (long?)((GenerationId)(ref generationId)).AsInt64(), tenantId, Guid.Empty, correlationId, string.Empty, 1000, 0, string.Empty, list2, "-[docid]", (IEnumerable<string>)null, indexSystemName, string.Empty, 1, timeout, indexScope, (QueryHints)0, dictionary, false);
		FieldOccurrence val7 = new FieldOccurrence(accountNameProperty, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false);
		IUpdateableField val8 = RecordImplDescriptors.StandardImplementation(val7).CreateField();
		StringBuilder stringBuilder = new StringBuilder();
		string value = "";
		int num = val6.DocIds.Count();
		int num2 = 0;
		IFieldResultsReader val9 = val6.FieldResults[0];
		for (int i = 0; i < num; i++)
		{
			val9.TransferValueToField(i, val8);
			if (val8.Value == null || string.IsNullOrEmpty(val8.Value.ToString()))
			{
				ULS.SendTraceTag(7471302u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("FailureDiagnostics: AccountName field is null or empty. DocId:{0}", new object[1] { val6.DocIds[i] }));
				continue;
			}
			string plainAccountName = GetPlainAccountName(val8.Value.ToString());
			if (plainAccountName.Equals(accountName, StringComparison.InvariantCultureIgnoreCase))
			{
				num2++;
				stringBuilder.Append(value);
				stringBuilder.Append(val6.DocIds[i]);
				value = ",";
			}
		}
		string text = $"AccountName:<name>{accountName}</name>, HitCount:{num}, AbsoluteMatches:{num2}, DocIds:[{stringBuilder.ToString()}]";
		if (num2 > 0)
		{
			ULS.SendTraceTag(7471303u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("FailureDiagnostics: Found Matches on AccountName. {0}", new object[1] { text }));
		}
		else
		{
			ULS.SendTraceTag(7471304u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("FailureDiagnostics: No Matches on AccountName. {0}", new object[1] { text }));
		}
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.CorrelationIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.CorrelationIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private List<Guid?> GetActorGuids(IRecord record)
	{
		List<Guid?> list = new List<Guid?>();
		if (Fields.IsFieldNameSet(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.ActorGuidListFieldName))
		{
			IListField<Guid?> val = (IListField<Guid?>)(object)record[((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.ActorGuidListFieldName];
			if (val == null)
			{
				return new List<Guid?>();
			}
			IList<Guid?> list2 = val.List;
			if (list2 == null)
			{
				return new List<Guid?>();
			}
			list.AddRange(list2);
		}
		return list;
	}

	private string GetIndexSystemName(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.IndexSystemFieldName))
		{
			text = ((IStringField)record[((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.IndexSystemFieldName]).StringValue;
		}
		ULS.SendTraceTag(4318688u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator using Index System : {0} ", new object[1] { text }));
		return text;
	}

	private Guid GetTenantId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.TenantIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.TenantIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private GenerationId GetGenerationId(IRecord record)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GenerationId last = GenerationId.Last;
		if (Fields.IsFieldNameSet(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.GenerationIdFieldName))
		{
			long int64Value = ((IInt64Field)record[((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.GenerationIdFieldName]).Int64Value;
			((GenerationId)(ref last))._002Ector(int64Value);
		}
		return last;
	}

	private TimeSpan GetTimeout(IRecord record)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		if (Fields.IsFieldNameSet(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.TimeoutFieldName))
		{
			int num2 = record.Descriptor.Type.Position(((RecordProducerBase<UserIdExtractorOperator>)(object)this).Operator.TimeoutFieldName);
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
			ULS.SendTraceTag(3678359u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("CorrelationStart, Not starting a correlation \r\n                        as either the id for correlation is already set or its value is Guid.Empty", new object[0]));
		}
		return result;
	}

	private string GetPlainAccountName(string identity)
	{
		return GetRightMostChunk(identity, '|').ToLowerInvariant();
	}

	private string GetUserName(string accountName)
	{
		return GetRightMostChunk(accountName, '\\').ToLowerInvariant();
	}

	private string GetRightMostChunk(string input, char separator)
	{
		string[] array = input.Split(separator);
		return array[array.Length - 1];
	}

	private bool IsAuthenticated(IIdentity identity)
	{
		bool result = false;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			Claim val2 = ((IEnumerable<Claim>)val.Claims).FirstOrDefault((Claim x) => x.ClaimType.Equals("http://sharepoint.microsoft.com/claims/2009/08/isauthenticated", StringComparison.InvariantCultureIgnoreCase) && x.Issuer.Equals("SharePoint", StringComparison.InvariantCultureIgnoreCase) && x.OriginalIssuer.Equals("SecurityTokenService", StringComparison.InvariantCultureIgnoreCase) && x.ValueType.Equals("http://www.w3.org/2001/XMLSchema#string", StringComparison.InvariantCultureIgnoreCase));
			result = val2 != null && val2.Value != null && val2.Value.Equals("True", StringComparison.InvariantCultureIgnoreCase);
		}
		return result;
	}
}
