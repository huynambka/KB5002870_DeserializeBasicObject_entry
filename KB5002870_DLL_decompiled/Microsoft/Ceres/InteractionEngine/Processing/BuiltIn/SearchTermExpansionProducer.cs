using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class SearchTermExpansionProducer : TransformationBasedProducer<SearchTermExpansionOperator>
{
	private SearchTermExpansionOperator op;

	private IUpdateableListField<string> holder;

	private HashSet<string> addedTerms;

	private int queryTreePosition;

	public SearchTermExpansionProducer(SearchTermExpansionOperator op)
	{
		this.op = op;
	}

	protected override void Initialize(TransformationHandler handler)
	{
		holder = handler.GetHolderFor(op.SearchTermsFieldName) as IUpdateableListField<string>;
		addedTerms = new HashSet<string>();
		queryTreePosition = ((RecordProducerBase<SearchTermExpansionOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(op.QueryTreeFieldName);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableListField)holder).Clear();
		addedTerms.Clear();
		IterateToCollectSearchTerms(((ITreeNodeField)((IFieldTuple)record)[queryTreePosition]).TreeNode);
		base.SetNextRecord();
	}

	private void IterateToCollectSearchTerms(TreeNode node)
	{
		if (node == null || node is FilterNode)
		{
			return;
		}
		ScopeNode val = (ScopeNode)(object)((node is ScopeNode) ? node : null);
		if (val != null && op.ScopeFilters != null && op.ScopeFilters.Contains(val.Scope))
		{
			return;
		}
		if (node.FirstChild == null)
		{
			StringNode val2 = (StringNode)(object)((node is StringNode) ? node : null);
			WildcardNode val3 = (WildcardNode)(object)((node is WildcardNode) ? node : null);
			TokenNode val4 = (TokenNode)(object)((node is TokenNode) ? node : null);
			if (val2 != null)
			{
				PotentiallyAdd(val2.Text);
			}
			else if (val3 != null)
			{
				PotentiallyAdd(val3.Token);
			}
			else if (val4 != null)
			{
				PotentiallyAdd(val4.Token);
			}
		}
		for (TreeNode val5 = node.FirstChild; val5 != null; val5 = val5.NextSibling)
		{
			IterateToCollectSearchTerms(val5);
		}
	}

	private void PotentiallyAdd(string text)
	{
		if (addedTerms.Add(text))
		{
			ULS.SendTraceTag(3723740u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, "Determined a search term");
			holder.Add(text);
		}
	}
}
