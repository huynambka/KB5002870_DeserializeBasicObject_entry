using System;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.DataModel.Types;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Services.Exchange;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class SearchResultCollectorProducer : TransformationBasedProducer<SearchResultCollectorOperator>
{
	private readonly SearchResultCollectorOperator op;

	private IUpdateableSearchResultCollectionField holder;

	private SearchResultCollection currentCollection;

	internal SearchResultCollectorProducer(SearchResultCollectorOperator op)
	{
		this.op = op;
	}

	protected override void Initialize(TransformationHandler handler)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (handler == null)
		{
			throw new ArgumentNullException("handler", "Argument to TransformationBasedProducer.Initialize cannot be null");
		}
		ref IUpdateableSearchResultCollectionField reference = ref holder;
		IUpdateableField holderFor = handler.GetHolderFor(op.SearchResultOutputFieldName);
		reference = (IUpdateableSearchResultCollectionField)(object)((holderFor is IUpdateableSearchResultCollectionField) ? holderFor : null);
		if (holder == null)
		{
			throw new EvaluationException("Result output field of SearchResultCollectorProducer isn't a search result collection.");
		}
		currentCollection = null;
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		if (currentCollection == null)
		{
			currentCollection = new SearchResultCollection();
		}
		currentCollection.Add(record);
	}

	public override void Flush()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		holder.SearchResultCollectionValue = (ISearchResultCollection)(((object)currentCollection) ?? ((object)new SearchResultCollection()));
		currentCollection = null;
		base.SetNextRecord();
	}
}
