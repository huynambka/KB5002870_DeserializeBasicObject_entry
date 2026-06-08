using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Iterators;
using Microsoft.Ceres.ContentEngine.Processing.BuiltIn.Iterators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class QueryScopeIteratorEvaluator : ProducerEvaluator<QueryScopeIteratorOperator>
{
	private sealed class QueryScopeIteratorProducer : MultiOutputProducer<QueryScopeIteratorOperator>
	{
		private sealed class ScopeNodeVisitor : QueryTreeNodeVisitor
		{
			private readonly HashSet<string> scopes;

			private readonly Func<TreeNode, TreeNode> callback;

			private bool includeScopeNode;

			private bool iterateAllScopeNodes;

			private Stack<TreeNode> parents = new Stack<TreeNode>();

			private TreeNode rootNode;

			public TreeNode Root => rootNode;

			public ScopeNodeVisitor(HashSet<string> scopes, Func<TreeNode, TreeNode> callback, bool includeScopeNode, TreeNode rootNode)
			{
				if (scopes.Count != 0)
				{
					this.scopes = scopes;
					iterateAllScopeNodes = false;
				}
				else
				{
					iterateAllScopeNodes = true;
				}
				this.callback = callback;
				this.includeScopeNode = includeScopeNode;
				this.rootNode = rootNode;
			}

			public override void Visit(ScopeNode node)
			{
				if (iterateAllScopeNodes || scopes.Contains(node.Scope))
				{
					ProcessScopeNode(node);
				}
				parents.Push((TreeNode)(object)node);
			}

			private void ProcessScopeNode(ScopeNode node)
			{
				if (includeScopeNode)
				{
					TreeNode newNode = callback((TreeNode)(object)node);
					AddToParent(newNode, node);
				}
				else
				{
					TreeNode node2 = callback(((UnaryNode)node).Node);
					((UnaryNode)node).Node = node2;
				}
			}

			private void AddToParent(TreeNode newNode, ScopeNode oldNode)
			{
				if (parents.Count == 0)
				{
					rootNode = newNode;
					return;
				}
				TreeNode val = parents.Peek();
				UnaryNode val2 = (UnaryNode)(object)((val is UnaryNode) ? val : null);
				if (val2 != null)
				{
					val2.Node = newNode;
					return;
				}
				TreeNode firstChild = val.FirstChild;
				TreeNode nextSibling = firstChild.NextSibling;
				if (((object)firstChild).Equals((object)oldNode))
				{
					newNode.NextSibling = nextSibling;
					val.FirstChild = newNode;
				}
				TreeNode val3 = firstChild;
				while (nextSibling != null)
				{
					if (((object)nextSibling).Equals((object)oldNode))
					{
						newNode.NextSibling = ((TreeNode)oldNode).NextSibling;
						val3.NextSibling = newNode;
						break;
					}
					val3 = nextSibling;
					nextSibling = nextSibling.NextSibling;
				}
			}

			public override void Exit(ScopeNode node)
			{
				parents.Pop();
			}

			public override void Visit(AlterationNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(AlterationNode node)
			{
				parents.Pop();
			}

			public override void Visit(AndNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(AndNode node)
			{
				parents.Pop();
			}

			public override void Visit(AndNotNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(AndNotNode node)
			{
				parents.Pop();
			}

			public override void Visit(CountNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(CountNode node)
			{
				parents.Pop();
			}

			public override void Visit(GeneralGroupNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(GeneralGroupNode node)
			{
				parents.Pop();
			}

			public override void Visit(GeneralOrderedGroupNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(GeneralOrderedGroupNode node)
			{
				parents.Pop();
			}

			public override void Visit(GeneralTreeNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(GeneralTreeNode node)
			{
				parents.Pop();
			}

			public override void Visit(NearNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(NearNode node)
			{
				parents.Pop();
			}

			public override void Visit(OnearNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(OnearNode node)
			{
				parents.Pop();
			}

			public override void Visit(OrNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(OrNode node)
			{
				parents.Pop();
			}

			public override void Visit<T>(NumericNode<T> node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit<T>(NumericNode<T> node)
			{
				parents.Pop();
			}

			public override void Visit<T>(RangeNode<T> node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit<T>(RangeNode<T> node)
			{
				parents.Pop();
			}

			public override void Visit(BoundaryNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(BoundaryNode node)
			{
				parents.Pop();
			}

			public override void Visit(FilterNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(FilterNode node)
			{
				parents.Pop();
			}

			public override void Visit(GeneralUnaryNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(GeneralUnaryNode node)
			{
				parents.Pop();
			}

			public override void Visit(NotNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(NotNode node)
			{
				parents.Pop();
			}

			public override void Visit(RankNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(RankNode node)
			{
				parents.Pop();
			}

			public override void Visit(StringNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(StringNode node)
			{
				parents.Pop();
			}

			public override void Visit(TokenNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(TokenNode node)
			{
				parents.Pop();
			}

			public override void Visit(WildcardNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(WildcardNode node)
			{
				parents.Pop();
			}

			public override void Visit(XRankNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(XRankNode node)
			{
				parents.Pop();
			}

			public override void Visit(WordsNode node)
			{
				parents.Push((TreeNode)(object)node);
			}

			public override void Exit(WordsNode node)
			{
				parents.Pop();
			}
		}

		private HashSet<string> scopesToProcess;

		private HashSet<string> staticScopesToProcess;

		private int queryTreePosition;

		private int positionInFragment;

		private IUpdateableRecord iteratorHolder;

		private IUpdateableRecord mainOutputHolder;

		private readonly IEvaluationContext context;

		private int mainOutputPos;

		private int iteratorOutputPos;

		private LoopFlow loopFlow;

		private bool lazyInitialized;

		private int inputScopesListPosition = -1;

		public QueryScopeIteratorProducer(IEvaluationContext evaluationContext)
		{
			context = evaluationContext;
		}

		protected override void Initialize()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected O, but got Unknown
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Expected O, but got Unknown
			queryTreePosition = ((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.QueryTreeFieldName);
			mainOutputPos = ((OperatorBase)(object)((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator).GetOutputPositionForDownstream(((AbstractIteratorOperator<QueryScopeIteratorOperator>)((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator).OutEdge);
			iteratorOutputPos = ((mainOutputPos == 0) ? 1 : 0);
			base.DoNotPropagateFlush(iteratorOutputPos);
			mainOutputHolder = ((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).InputProperties.RecordImplementation.CreateUpdatableRecord();
			base.SetOutputProperties(mainOutputPos, new RecordSetProperties(base.OutputType[mainOutputPos], (IRecord)(object)mainOutputHolder, ((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).InputProperties.RecordImplementation));
			IRecordSetTypeDescriptor iteratorEdgeTypeDescriptor = ((AbstractIteratorOperator<QueryScopeIteratorOperator>)((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator).IteratorEdgeTypeDescriptor;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(iteratorEdgeTypeDescriptor.RecordType);
			iteratorHolder = val.CreateUpdatableRecord();
			base.SetOutputProperties(iteratorOutputPos, new RecordSetProperties(base.OutputType[iteratorOutputPos], (IRecord)(object)iteratorHolder, val));
			if (!string.IsNullOrEmpty(((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.InputScopeListFieldName))
			{
				inputScopesListPosition = ((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.InputScopeListFieldName);
			}
			positionInFragment = ((IRecord)iteratorHolder).Descriptor.Type.Position(((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.FieldName);
			loopFlow = new LoopFlow((IIteratorOperator)(object)((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator, context, (Action<IRecord>)IterationPushAction);
		}

		private void IterationPushAction(IRecord toPush)
		{
			base.SetNextRecord(iteratorOutputPos, toPush);
			base.Flush(iteratorOutputPos);
		}

		private TreeNode ProcessSubTree(TreeNode subTree)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected O, but got Unknown
			iteratorHolder[positionInFragment].Value = subTree;
			IRecord val = loopFlow.Process((IRecord)(object)iteratorHolder);
			return (TreeNode)((IFieldTuple)val)[positionInFragment].Value;
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected O, but got Unknown
			if (!lazyInitialized)
			{
				LazyInitialize(record);
			}
			loopFlow.InitializeIfNeeded();
			for (int i = 0; i < ((IFieldTuple)record).Count; i++)
			{
				iteratorHolder[i + 1].UpdateFrom(((IFieldTuple)record)[i]);
			}
			iteratorHolder.Metadata.UpdateFrom(record.Metadata);
			mainOutputHolder.UpdateFrom(record);
			IUpdateableTreeNodeField val = (IUpdateableTreeNodeField)mainOutputHolder[queryTreePosition];
			TreeNode treeNode = val.TreeNode;
			ScopeNodeVisitor scopeNodeVisitor = new ScopeNodeVisitor(scopesToProcess, ProcessSubTree, ((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.IncludeScopeNode, treeNode);
			treeNode.Accept((IQueryTreeNodeVisitor)(object)scopeNodeVisitor);
			val.TreeNode = scopeNodeVisitor.Root;
			base.SetNextRecord(mainOutputPos, (IRecord)(object)mainOutputHolder);
		}

		private void FindScopesToProcess(IRecord record)
		{
			if (staticScopesToProcess == null)
			{
				scopesToProcess = ((((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.Scopes != null) ? new HashSet<string>(((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.Scopes) : new HashSet<string>());
				if (((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.InputFlow != null)
				{
					AddScopeNamesFromInput();
				}
				staticScopesToProcess = new HashSet<string>(scopesToProcess);
			}
			else
			{
				scopesToProcess = new HashSet<string>(staticScopesToProcess);
			}
			if (inputScopesListPosition < 0)
			{
				return;
			}
			IListField<string> val = (IListField<string>)(object)((IFieldTuple)record)[inputScopesListPosition];
			if (Fields.IsNull((IField)(object)val))
			{
				return;
			}
			foreach (string item in val.List)
			{
				scopesToProcess.Add(item);
			}
		}

		private void AddScopeNamesFromInput()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			NestedEvaluationHelper val = new NestedEvaluationHelper(context, (string)null);
			try
			{
				IFlowHandle val2 = val.SetupEvaluation((OperatorGraph)((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.InputFlow);
				IOutputRecordSet val3 = val2.OutputRecordSets[((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.InputFlowOutputName];
				if (((IRecordSet)val3).MoveNext() && ((IFieldTuple)((IRecordSet)val3).Current)[0] is IListField<string> val4 && val4.List != null)
				{
					scopesToProcess.UnionWith(val4.List);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private void LazyInitialize(IRecord record)
		{
			FindScopesToProcess(record);
			lazyInitialized = inputScopesListPosition < 0 && ((RecordProducerBase<QueryScopeIteratorOperator>)(object)this).Operator.InputFlow == null;
		}
	}

	private readonly QueryScopeIteratorOperator queryScopeIteratorOperator;

	protected override Edge MainOutput => ((OperatorBase)(object)queryScopeIteratorOperator).Outputs[((OperatorBase)(object)queryScopeIteratorOperator).GetOutputPositionForDownstream(((AbstractIteratorOperator<QueryScopeIteratorOperator>)queryScopeIteratorOperator).OutEdge)];

	internal QueryScopeIteratorEvaluator(QueryScopeIteratorOperator queryScopeIteratorOperator)
	{
		this.queryScopeIteratorOperator = queryScopeIteratorOperator;
	}

	protected override IRecordProducer GetProducer(QueryScopeIteratorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryScopeIteratorProducer(context);
	}
}
