using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class QueryRewriteProducer : TransformationBasedProducer<QueryRewriteOperator>
{
	private int queryTreePosition;

	protected override void Initialize(TransformationHandler handler)
	{
		queryTreePosition = ((RecordProducerBase<QueryRewriteOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<QueryRewriteOperator>)(object)this).Operator.QueryTreeFieldName);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		ITreeNodeField val = (ITreeNodeField)((IFieldTuple)record)[queryTreePosition];
		if (val == null)
		{
			ULS.SendTraceTag(7709851u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "QueryRewrite: Received null reference");
			base.SetNextRecord();
			return;
		}
		if (val.TreeNode != null && Rewrite(val.TreeNode))
		{
			ULS.SendTraceTag(7709852u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "QueryRewrite: Query was rewritten");
		}
		base.SetNextRecord();
	}

	private bool Flatten(TreeNode node, Predicate<TreeNode> parentPred, Predicate<TreeNode> childPred, Action<TreeNode, TreeNode> updateAction)
	{
		if (parentPred(node) && node.Children().Any((TreeNode c) => childPred(c)))
		{
			List<TreeNode> list = new List<TreeNode>();
			foreach (TreeNode item in node.Children())
			{
				if (childPred(item))
				{
					updateAction(node, item);
					list.AddRange(item.Children());
				}
				else
				{
					list.Add(item);
				}
			}
			node.FirstChild = list[0];
			TreeNode val = list.First();
			using (IEnumerator<TreeNode> enumerator2 = list.Skip(1).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					TreeNode val2 = (val.NextSibling = enumerator2.Current);
					val = val2;
				}
			}
			return true;
		}
		return false;
	}

	private bool Rewrite(TreeNode node)
	{
		if (node == null)
		{
			return false;
		}
		bool flag = false;
		foreach (TreeNode item in node.Children())
		{
			flag = flag || Rewrite(item);
		}
		bool flag2 = true;
		while (flag2)
		{
			if (node is NearNode)
			{
				_ = (double)((NearNode)((node is NearNode) ? node : null)).ExtraTermsAllowed / (double)(node.Children().Count() - 1);
			}
			flag2 = Flatten(node, (TreeNode n) => n is NearNode, (TreeNode c) => c is NearNode, delegate(TreeNode n, TreeNode c)
			{
				NearNode val = (NearNode)(object)((n is NearNode) ? n : null);
				NearNode val2 = (NearNode)(object)((c is NearNode) ? c : null);
				if (val != null && val2 != null)
				{
					val.ExtraTermsAllowed += val2.ExtraTermsAllowed;
				}
			});
			if (node is NearNode && node.Children().Any((TreeNode c) => c is AndNode) && (node.Children().Count((TreeNode c) => c is AndNode) != 1 || node.Children().Count() != 2))
			{
				throw new InvalidOperationException("Only single AND nodes inside binary NEAR nodes are allowed");
			}
			flag2 = Flatten(node, (TreeNode n) => n is NearNode, (TreeNode c) => c is AndNode, delegate(TreeNode n, TreeNode c)
			{
				NearNode val = (NearNode)(object)((n is NearNode) ? n : null);
				if (val != null)
				{
					val.ExtraTermsAllowed *= 2;
				}
			}) || Flatten(node, (TreeNode n) => n is OnearNode, (TreeNode c) => c is OnearNode, delegate(TreeNode n, TreeNode c)
			{
				OnearNode val = (OnearNode)(object)((n is OnearNode) ? n : null);
				OnearNode val2 = (OnearNode)(object)((c is OnearNode) ? c : null);
				if (val != null && val2 != null)
				{
					val.ExtraTermsAllowed += val2.ExtraTermsAllowed;
				}
			});
			flag = flag || flag2;
		}
		return flag;
	}
}
