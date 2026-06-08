using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class ActorIdsListExtractorProducer : TransformationBasedProducer<ActorIdsListExtractorOperator>
{
	private const string DefaultErrorMessage = "Failed to extract list of actor ids from the graph query tree.";

	private readonly LogContext log = ActorIdsListExtractorOperator.LogContext;

	private int correlationIdFieldPos;

	private int tenantIdFieldPos;

	private int userIdFieldPos;

	private int graphQueryTreeFieldPos;

	private int actorGuidTableFieldPos;

	private IUpdateableListField<long?> outputField;

	protected override void Initialize(TransformationHandler handler)
	{
		correlationIdFieldPos = ((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).Operator.CorrelationIdFieldName);
		tenantIdFieldPos = ((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).Operator.TenantIdFieldName);
		userIdFieldPos = ((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).Operator.UserIdFieldName);
		graphQueryTreeFieldPos = ((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).Operator.GraphQueryTreeFieldName);
		actorGuidTableFieldPos = ((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).Operator.ActorGuidTableFieldName);
		outputField = (IUpdateableListField<long?>)(object)handler.GetHolderFor(((RecordProducerBase<ActorIdsListExtractorOperator>)(object)this).Operator.OutputFieldName);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		Guid correlationId = GetCorrelationId(record);
		Guid tenantId = GetTenantId(record);
		long userId = GetUserId(record);
		TreeNode graphQueryTree = GetGraphQueryTree(record);
		IDictionary<Guid?, long?> actorGuidTable = GetActorGuidTable(record);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		GraphQueryActorVisitor graphQueryActorVisitor = new GraphQueryActorVisitor();
		IQuery val = GraphLookupUtils.CreateCheetahQuery(graphQueryTree, correlationId, tenantId, userId, actorGuidTable);
		val.Accept((IGraphQueryModelVisitor)(object)graphQueryActorVisitor);
		List<long> actorIds = graphQueryActorVisitor.ActorIds;
		if (actorIds.Count < 1)
		{
			ULS.SendTraceTag(6919264u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("No available actor ids found in the query.", new object[0]));
			throw new InvalidDataException("Failed to extract list of actor ids from the graph query tree.");
		}
		((IUpdateableField)outputField).Value = actorIds;
		stopwatch.Stop();
		ULS.SendTraceTag(6919265u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		base.SetNextRecord();
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (correlationIdFieldPos > -1)
		{
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[correlationIdFieldPos]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private Guid GetTenantId(IRecord record)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (tenantIdFieldPos > -1)
		{
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[tenantIdFieldPos]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private TreeNode GetGraphQueryTree(IRecord record)
	{
		TreeNode result = null;
		if (graphQueryTreeFieldPos > -1)
		{
			IField obj = ((IFieldTuple)record)[graphQueryTreeFieldPos];
			ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			if (val != null)
			{
				result = val.TreeNode;
			}
		}
		return result;
	}

	private IDictionary<Guid?, long?> GetActorGuidTable(IRecord record)
	{
		IDictionary<Guid?, long?> dictionary = new Dictionary<Guid?, long?>();
		if (actorGuidTableFieldPos > -1)
		{
			IDictionaryField<Guid?, long?> val = ((IFieldTuple)record)[actorGuidTableFieldPos] as IDictionaryField<Guid?, long?>;
			if (dictionary != null)
			{
				dictionary = val.Dictionary;
			}
		}
		return dictionary;
	}

	private long GetUserId(IRecord record)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		long result = -1L;
		if (userIdFieldPos > -1)
		{
			result = ((IInt64Field)((IFieldTuple)record)[userIdFieldPos]).Int64Value;
		}
		return result;
	}
}
