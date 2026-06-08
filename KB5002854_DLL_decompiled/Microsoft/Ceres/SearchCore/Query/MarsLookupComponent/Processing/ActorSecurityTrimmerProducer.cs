using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Indexes.FastServerIndex;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class ActorSecurityTrimmerProducer : SingleOutputProducer<ActorSecurityTrimmerOperator>
{
	private const string DefaultErrorMessage = "Failed to do Actor Security Trimming.";

	private const int MaxResultsCutoff = 1000;

	private readonly IUpdateableRecord holder;

	private readonly IMarsLookupService lookupService;

	private readonly LogContext log = ActorSecurityTrimmerOperator.LogContext;

	private int trimHits = 1000;

	private int inputFieldCount;

	private int outpoutFieldPosition;

	private IUpdateableListField<long?> outputField;

	public ActorSecurityTrimmerProducer(IMarsLookupService lookupService, IRecordSetTypeDescriptor outputType)
	{
		this.lookupService = lookupService;
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(outputType.RecordType);
		holder = val.CreateUpdatableRecord();
	}

	protected override void Initialize()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Initialize();
		IRecordTypeDescriptor recordType = ((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).InputProperties.RecordSetType.RecordType;
		inputFieldCount = recordType.Count;
		((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).OutputType, (IRecord)(object)holder);
		outpoutFieldPosition = ((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.ActorIdsFieldName);
		outputField = (IUpdateableListField<long?>)(object)holder[outpoutFieldPosition];
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Guid correlationId = GetCorrelationId(record);
		GenerationId generationId = GetGenerationId(record);
		TimeSpan timeout = GetTimeout(record);
		string indexSystemName = GetIndexSystemName(record);
		string defaultIndexScope = MarsLookupUtils.DefaultIndexScope;
		Guid tenantId = GetTenantId(record);
		long userId = GetUserId(record);
		TreeNode securityPreFilterTree = GetSecurityPreFilterTree(record);
		string claimSet = GetClaimSet(record);
		byte[] claimSetHash = GetClaimSetHash(record);
		List<long> actorIds = GetActorIds(record);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		List<long> list = new List<long>();
		if (actorIds.Count < 1)
		{
			ULS.SendTraceTag(6411036u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("No available actor ids found in the query.", new object[0]));
			throw new InvalidDataException("Failed to do Actor Security Trimming.");
		}
		ULS.SendTraceTag(6411038u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Available actorIds found in the query : <name>'{1}'</name>", new object[2]
		{
			userId,
			string.Join(",", actorIds)
		}));
		list = GetSecurityTrimmedActorIds(securityPreFilterTree, claimSet, claimSetHash, actorIds, generationId, tenantId, correlationId, indexSystemName, defaultIndexScope, timeout);
		ULS.SendTraceTag(6411039u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Valid actorIds Count {0} - List of Ids <name>'{1}'</name>", new object[2]
		{
			list.Count,
			string.Join(",", list)
		}));
		holder.UpdateFrom(record, inputFieldCount);
		((IUpdateableField)outputField).Value = list;
		base.SetNextRecord((IRecord)(object)holder);
		stopwatch.Stop();
		ULS.SendTraceTag(6411040u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
	}

	private List<long> GetSecurityTrimmedActorIds(TreeNode securityPreFilterTree, string claimSet, byte[] claimSetHash, List<long> actorIds, GenerationId generationId, Guid tenantId, Guid correlationId, string indexSystemName, string indexScope, TimeSpan timeout)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		bool flag = VariantConfiguration.IsFeatureEnabled((ExpFeatureId)453138747);
		bool flag2 = VariantConfiguration.IsFeatureEnabled((ExpFeatureId)1654287269);
		if (flag || flag2)
		{
			if (claimSet == null)
			{
				ULS.SendTraceTag(18359828u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("ClaimSet is null. Failing to do actor security trimming. ", new object[0]));
				throw new InvalidDataException("Failed to do Actor Security Trimming.");
			}
		}
		else if (securityPreFilterTree == null)
		{
			ULS.SendTraceTag(6411041u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("SecurityPreFilterTree was null. Failing to do actor security trimming. ", new object[0]));
			throw new InvalidDataException("Failed to do Actor Security Trimming.");
		}
		OrNode val = new OrNode();
		ScopeNode val2 = new ScopeNode("IndexDocId");
		((UnaryNode)val2).Node = (TreeNode)(object)val;
		ScopeNode val3 = val2;
		foreach (long actorId in actorIds)
		{
			((GroupNode)val).AddNode((TreeNode)(object)new NumericNode<long>
			{
				Value = actorId
			});
		}
		if (actorIds.Count > 1000)
		{
			trimHits = actorIds.Count;
			ULS.SendTraceTag(18097743u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Requested query has exceeded default max-cut off. Extending to : {0}", new object[1] { trimHits }));
		}
		string text = "Sending the claim set to index using";
		string text2;
		if (flag || flag2)
		{
			text += " a set ClaimSet field in property bag";
			text2 = claimSet;
		}
		else
		{
			text += " a non-set ClaimSet field in property bag";
			text2 = null;
		}
		TreeNode val4;
		if (flag && !flag2)
		{
			text += " and not adding security pre-filter to query tree";
			val4 = (TreeNode)(object)val3;
		}
		else
		{
			text += " and a set security pre-filter query tree";
			AndNode val5 = new AndNode();
			((GroupNode)val5).AddNode((TreeNode)(object)val3);
			((GroupNode)val5).AddNode(securityPreFilterTree);
			val4 = (TreeNode)(object)val5;
		}
		ULS.SendTraceTag(18359829u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, text);
		if (log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(6411042u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Query tree - '<name>{0}</name>' {1} {2} {3}", new object[4]
			{
				((object)val4).ToString(),
				indexSystemName,
				tenantId,
				indexScope
			}));
			ULS.SendTraceTag(18359830u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Query claim set  - '<name>{0}</name>'", new object[1] { claimSet ?? "<null list>" }));
		}
		IQuery val6 = QueryTreeSerializer.ToCheetah(val4, null, correlationId, tenantId);
		byte[] array = Packer.Pack((ICheetahMessage)(object)val6);
		IList<FieldSpec> list = new List<FieldSpec>();
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		ExtendedPropertyBagHelpers.AddPerQueryFlights(dictionary, (IDictionary<string, string>)FastServerFlightAdapter.GetPerQueryFlights(tenantId));
		if (flag || flag2)
		{
			dictionary[ExtendedPropertyDefinitions.ClaimSet] = ExtendedPropertyCompression.CompressString(text2);
			dictionary[ExtendedPropertyDefinitions.ExpectSecurityTrimming] = true;
		}
		if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)(-662711198)))
		{
			dictionary[ExtendedPropertyDefinitions.ClaimSetHash] = claimSetHash;
		}
		ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary, tenantId);
		QueryResult val7 = lookupService.ExecuteQueryWithPropertyBag(array, (long?)((GenerationId)(ref generationId)).AsInt64(), tenantId, Guid.Empty, correlationId, string.Empty, trimHits, 0, string.Empty, list, "-[docid]", (IEnumerable<string>)null, indexSystemName, string.Empty, 1, timeout, indexScope, (QueryHints)0, dictionary, false);
		if (val7 != null && val7.DocIds != null && val7.DocIds.Any((long id) => !actorIds.Contains(id)))
		{
			ULS.SendTraceTag(18097744u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("ASTrimmer failed as it produced more results than expected. Requested : <name>{0}</name>, Returned : <name>{1}</name>", new object[2]
			{
				string.Join(" ", actorIds.ToArray()),
				string.Join(" ", val7.DocIds)
			}));
			throw new InvalidDataException(string.Format("{0}. AST produced invalid results.", "Failed to do Actor Security Trimming."));
		}
		return new List<long>(val7.DocIds);
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.CorrelationIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.CorrelationIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private string GetIndexSystemName(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.IndexSystemFieldName))
		{
			text = ((IStringField)record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.IndexSystemFieldName]).StringValue;
		}
		ULS.SendTraceTag(6411043u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator using Index System : {0} ", new object[1] { text }));
		return text;
	}

	private Guid GetTenantId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.TenantIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.TenantIdFieldName]).GuidValue;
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
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.GenerationIdFieldName))
		{
			long int64Value = ((IInt64Field)record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.GenerationIdFieldName]).Int64Value;
			((GenerationId)(ref last))._002Ector(int64Value);
		}
		return last;
	}

	private TimeSpan GetTimeout(IRecord record)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.TimeoutFieldName))
		{
			int num2 = record.Descriptor.Type.Position(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.TimeoutFieldName);
			if (num2 > -1)
			{
				num = ((IInt32Field)((IFieldTuple)record)[num2]).Int32Value;
			}
		}
		return (num < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num);
	}

	private TreeNode GetSecurityPreFilterTree(IRecord record)
	{
		TreeNode result = null;
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.SecurityPreFilterTreeFieldName))
		{
			IField obj = record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.SecurityPreFilterTreeFieldName];
			ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			if (val == null)
			{
				return null;
			}
			result = val.TreeNode;
		}
		return result;
	}

	private string GetClaimSet(IRecord record)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.ClaimSetFieldName))
		{
			return ((IStringField)record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.ClaimSetFieldName]).StringValue;
		}
		return null;
	}

	private byte[] GetClaimSetHash(IRecord record)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.ClaimSetHashFieldName))
		{
			return ((IBlobField)record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.ClaimSetHashFieldName]).BlobValue;
		}
		return null;
	}

	private long GetUserId(IRecord record)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		long result = -1L;
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.UserIdFieldName))
		{
			result = ((IInt64Field)record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.UserIdFieldName]).Int64Value;
		}
		return result;
	}

	private List<long> GetActorIds(IRecord record)
	{
		List<long> list = new List<long>();
		if (Fields.IsFieldNameSet(((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.ActorIdsFieldName) && record[((RecordProducerBase<ActorSecurityTrimmerOperator>)(object)this).Operator.ActorIdsFieldName] is IListField<long?> val && ((IField)val).Value is IList<long?> source)
		{
			list.AddRange(from actorId in source
				where actorId.HasValue
				select actorId.Value);
		}
		return list;
	}
}
