using System;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

public class MarsLookupEvaluatorBinder : AbstractEvaluatorBinder
{
	private readonly Func<ISchemaCatalog> schema;

	private readonly IMarsLookupService service;

	internal IQueryHealthMonitoringService QueryHealthMonitoringService { get; set; }

	public MarsLookupEvaluatorBinder(IMarsLookupService service, Func<ISchemaCatalog> schemaCatalog)
	{
		this.service = service;
		schema = schemaCatalog;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(MarsLookupOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DescribeResultsOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryTermStatisticsOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(TermFrequencyOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(TermFrequencyReaderOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(GraphLookupOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(UserIdExtractorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ActorSecurityTrimmerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DocumentIdLookupOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(RefinementRetrievalOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SingleUserActorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ActorIdsListExtractorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ActorGuidExtractorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PeopleUpnDocIdMappingOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(IndexLookupTemplateExpansionOperator));
	}

	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is MarsLookupOperator)
		{
			return (Evaluator)(object)new MarsLookupEvaluator(service, schema, QueryHealthMonitoringService);
		}
		if (op is DescribeResultsOperator)
		{
			return (Evaluator)(object)new DescribeResultsEvaluator(service);
		}
		if (op is QueryTermStatisticsOperator)
		{
			return (Evaluator)(object)new QueryTermStatisticsEvaluator(service);
		}
		if (op is TermFrequencyOperator)
		{
			return (Evaluator)(object)new TermFrequencyEvaluator(service);
		}
		if (op is GraphLookupOperator)
		{
			return (Evaluator)(object)new GraphLookupEvaluator(service, schema, QueryHealthMonitoringService);
		}
		if (op is TermFrequencyReaderOperator)
		{
			return (Evaluator)(object)new TermFrequencyReaderEvaluator(service);
		}
		if (op is UserIdExtractorOperator)
		{
			return (Evaluator)(object)new UserIdExtractorEvaluator(service, QueryHealthMonitoringService);
		}
		if (op.GetType() == typeof(ActorSecurityTrimmerOperator))
		{
			return (Evaluator)(object)new ActorSecurityTrimmerEvaluator(service);
		}
		if (op is DocumentIdLookupOperator)
		{
			return (Evaluator)(object)new DocumentIdLookupEvaluator(service, QueryHealthMonitoringService);
		}
		if (op is RefinementRetrievalOperator)
		{
			return (Evaluator)(object)new RefinementRetrievalEvaluator(service, schema);
		}
		if (op is SingleUserActorOperator)
		{
			return (Evaluator)(object)new SingleUserActorEvaluator();
		}
		if (op is ActorIdsListExtractorOperator)
		{
			return (Evaluator)(object)new ActorIdsListExtractorEvaluator();
		}
		if (op is ActorGuidExtractorOperator)
		{
			return (Evaluator)(object)new ActorGuidExtractorEvaluator();
		}
		if (op is PeopleUpnDocIdMappingOperator)
		{
			return (Evaluator)(object)new PeopleUpnDocIdMappingEvaluator(service);
		}
		if (op is IndexLookupTemplateExpansionOperator)
		{
			return (Evaluator)(object)new IndexLookupTemplateExpansionEvaluator(service);
		}
		return null;
	}

	internal IMarsLookupService GetMarsLookupService()
	{
		return service;
	}
}
