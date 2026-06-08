using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class ActorGuidExtractorProducer : TransformationBasedProducer<ActorGuidExtractorOperator>
{
	private readonly LogContext log = ActorGuidExtractorOperator.LogContext;

	private int graphQueryTreeFieldPos;

	private IUpdateableListField<Guid?> outputField;

	protected override void Initialize(TransformationHandler handler)
	{
		graphQueryTreeFieldPos = ((RecordProducerBase<ActorGuidExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ActorGuidExtractorOperator>)(object)this).Operator.GraphQueryTreeFieldName);
		outputField = (IUpdateableListField<Guid?>)(object)handler.GetHolderFor(((RecordProducerBase<ActorGuidExtractorOperator>)(object)this).Operator.OutputFieldName);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		TreeNode graphQueryTree = GetGraphQueryTree(record);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		GraphQueryActorGuidVisitor graphQueryActorGuidVisitor = new GraphQueryActorGuidVisitor();
		graphQueryTree.Accept((IQueryTreeNodeVisitor)(object)graphQueryActorGuidVisitor);
		List<Guid> actorGuids = graphQueryActorGuidVisitor.ActorGuids;
		if (actorGuids.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Guid item in actorGuids)
			{
				stringBuilder.Append(item.ToString());
				stringBuilder.Append(" ");
			}
			ULS.SendTraceTag(7999825u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Found ActorGuids : <name>{0}</name>", new object[1] { stringBuilder.ToString() }));
		}
		((IUpdateableField)outputField).Value = actorGuids;
		stopwatch.Stop();
		ULS.SendTraceTag(7999826u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		base.SetNextRecord();
	}

	private TreeNode GetGraphQueryTree(IRecord record)
	{
		TreeNode result = null;
		IField obj = ((IFieldTuple)record)[graphQueryTreeFieldPos];
		ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
		if (val != null)
		{
			result = val.TreeNode;
		}
		return result;
	}
}
