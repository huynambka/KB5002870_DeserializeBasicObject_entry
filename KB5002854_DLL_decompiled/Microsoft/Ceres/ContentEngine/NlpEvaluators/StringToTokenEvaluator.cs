using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class StringToTokenEvaluator : ProducerEvaluator<StringToTokenOperator>
{
	private sealed class StringToTokenProducer : ScopeIteratorProducerBase<StringToTokenOperator>
	{
		private string currentScope;

		private readonly Dictionary<string, Func<StringNode, TreeNode>> customFunctions = new Dictionary<string, Func<StringNode, TreeNode>>();

		public StringToTokenProducer(IEvaluationContext context)
			: base(context)
		{
		}

		protected override void InitializeInSubProducers()
		{
			if (((RecordProducerBase<StringToTokenOperator>)(object)this).Operator.ScopeFunctions == null)
			{
				return;
			}
			foreach (KeyValuePair<string, StringToTokenOperator.ScopeFunction> scopeFunction in ((RecordProducerBase<StringToTokenOperator>)(object)this).Operator.ScopeFunctions)
			{
				if (scopeFunction.Value == StringToTokenOperator.ScopeFunction.SetAndMode)
				{
					customFunctions[scopeFunction.Key] = SetAndMode;
				}
			}
		}

		private TreeNode SetAndMode(StringNode stringNode)
		{
			ULS.SendTraceTag(17360784u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Setting StringNode mode to AND");
			stringNode.Mode = (StringOperatorMode)1;
			return (TreeNode)(object)stringNode;
		}

		protected override void ProcessRecordInStandaloneMode()
		{
			object value = holder[queryTreeFieldPosition].Value;
			AndNode val = (AndNode)((value is AndNode) ? value : null);
			object value2 = holder[queryTreeFieldPosition].Value;
			BoundaryNode val2 = (BoundaryNode)((value2 is BoundaryNode) ? value2 : null);
			object value3 = holder[queryTreeFieldPosition].Value;
			StringNode val3 = (StringNode)((value3 is StringNode) ? value3 : null);
			if (val != null)
			{
				holder[queryTreeFieldPosition].Value = ConvertAndNode(val, string.Empty);
			}
			else if (val2 != null)
			{
				holder[queryTreeFieldPosition].Value = ConvertStringNodeToBoundaryTokenNode(val2, string.Empty);
			}
			else if (val3 != null)
			{
				holder[queryTreeFieldPosition].Value = ConvertStringNodeToTokenNode(val3);
			}
		}

		protected override TreeNode ProcessNormalizedScopeSubQueryTree(TreeNode scopeSubQueryTree, string normalizedScope)
		{
			return DoProcessNormalizedScopeSubQueryTree(scopeSubQueryTree, normalizedScope, first: true);
		}

		private TreeNode DoProcessNormalizedScopeSubQueryTree(TreeNode scopeSubQueryTree, string normalizedScope, bool first)
		{
			ScopeNode val = (ScopeNode)(object)((scopeSubQueryTree is ScopeNode) ? scopeSubQueryTree : null);
			AndNode val2 = (AndNode)(object)((scopeSubQueryTree is AndNode) ? scopeSubQueryTree : null);
			BoundaryNode val3 = (BoundaryNode)(object)((scopeSubQueryTree is BoundaryNode) ? scopeSubQueryTree : null);
			StringNode val4 = (StringNode)(object)((scopeSubQueryTree is StringNode) ? scopeSubQueryTree : null);
			if (val != null)
			{
				currentScope = val.Scope;
				((UnaryNode)val).Node = DoProcessNormalizedScopeSubQueryTree(((UnaryNode)val).Node, first ? normalizedScope : currentScope, first: false);
				return (TreeNode)(object)val;
			}
			if (val2 != null)
			{
				return ConvertAndNode(val2, normalizedScope);
			}
			if (val3 != null)
			{
				if (currentScope == null || !ProcessScope(currentScope))
				{
					return ConvertStringNodeToBoundaryTokenNode(val3, normalizedScope);
				}
				return ConvertBoundaryStringNodeToTokenNode(val3);
			}
			if (val4 != null)
			{
				if (customFunctions.TryGetValue(normalizedScope, out var value))
				{
					return value(val4);
				}
				return ConvertStringNodeToTokenNode(val4);
			}
			return scopeSubQueryTree;
		}

		private TreeNode ConvertAndNode(AndNode andNode, string normalizedScope)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			AndNode val = new AndNode();
			List<TreeNode> list = new List<TreeNode>(((GroupNode)andNode).Nodes);
			foreach (TreeNode item in list)
			{
				((GroupNode)val).AddNode(ProcessNormalizedScopeSubQueryTree(item, normalizedScope));
			}
			return (TreeNode)(object)val;
		}

		private static TreeNode ConvertBoundaryStringNodeToTokenNode(BoundaryNode boundaryNode)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			TreeNode node = ((UnaryNode)boundaryNode).Node;
			StringNode val = (StringNode)(object)((node is StringNode) ? node : null);
			if (val != null)
			{
				return (TreeNode)new TokenNode(val.Text);
			}
			return (TreeNode)(object)boundaryNode;
		}

		private TreeNode ConvertStringNodeToBoundaryTokenNode(BoundaryNode boundaryNode, string normalizedScope)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			TreeNode node = ((UnaryNode)boundaryNode).Node;
			StringNode val = (StringNode)(object)((node is StringNode) ? node : null);
			if (val != null)
			{
				if (customFunctions.TryGetValue(normalizedScope, out var value))
				{
					value(val);
				}
				else
				{
					TreeNode node2 = (TreeNode)new TokenNode(val.Text);
					((UnaryNode)boundaryNode).Node = node2;
				}
			}
			return (TreeNode)(object)boundaryNode;
		}

		private static TreeNode ConvertStringNodeToTokenNode(StringNode stringNode)
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected O, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			if (stringNode.Wildcard && stringNode.Text != null && stringNode.Text.Contains("*"))
			{
				return (TreeNode)new WildcardNode(stringNode.Text);
			}
			if ((int)stringNode.Mode == 0 && stringNode.Text != null && stringNode.Text.EndsWith("*"))
			{
				return (TreeNode)new WildcardNode(stringNode.Text);
			}
			return (TreeNode)new TokenNode(stringNode.Text);
		}
	}

	protected override IRecordProducer GetProducer(StringToTokenOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new StringToTokenProducer(context);
	}
}
