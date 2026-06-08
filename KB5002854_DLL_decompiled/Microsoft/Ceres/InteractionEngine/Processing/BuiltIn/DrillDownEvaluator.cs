using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class DrillDownEvaluator : ProducerEvaluator<DrillDownOperator>
{
	private sealed class DrillDownProducer : TransformationBasedProducer<DrillDownOperator>
	{
		private sealed class StringToTokenConverter : QueryTreeNodeVisitor
		{
			private readonly Stack<TreeNode> visited = new Stack<TreeNode>();

			public TreeNode Root { get; private set; }

			public override bool VisitChildren => true;

			public StringToTokenConverter(TreeNode root)
			{
				Root = root;
			}

			public override void Visit(GeneralGroupNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(GeneralGroupNode node)
			{
				visited.Pop();
			}

			public override void Visit(GeneralOrderedGroupNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(GeneralOrderedGroupNode node)
			{
				visited.Pop();
			}

			public override void Visit(GeneralUnaryNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(GeneralUnaryNode node)
			{
				visited.Pop();
			}

			public override void Visit(AndNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(AndNode node)
			{
				visited.Pop();
			}

			public override void Visit(OrNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(OrNode node)
			{
				visited.Pop();
			}

			public override void Visit(RankNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(RankNode node)
			{
				visited.Pop();
			}

			public override void Visit(XRankNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(XRankNode node)
			{
				visited.Pop();
			}

			public override void Visit(AndNotNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(AndNotNode node)
			{
				visited.Pop();
			}

			public override void Visit(AlterationNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(AlterationNode node)
			{
				visited.Pop();
			}

			public override void Visit(ScopeNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(ScopeNode node)
			{
				visited.Pop();
			}

			public override void Visit(FilterNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(FilterNode node)
			{
				visited.Pop();
			}

			public override void Visit(NotNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(NotNode node)
			{
				visited.Pop();
			}

			public override void Visit(BoundaryNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(BoundaryNode node)
			{
				visited.Pop();
			}

			public override void Visit(CountNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(CountNode node)
			{
				visited.Pop();
			}

			public override void Visit(StringNode node)
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected O, but got Unknown
				if (node.Text.StartsWith("ǂǂ"))
				{
					TokenNode val = new TokenNode(node.Text);
					val.Linguistics = false;
					TokenNode val2 = val;
					if (visited.Count > 0)
					{
						StableSwapStringNode(visited.Peek(), node, val2);
					}
					else
					{
						Root = (TreeNode)(object)val2;
					}
				}
				else
				{
					node.Linguistics = false;
				}
			}

			public override void Exit(StringNode node)
			{
			}

			public override void Visit(NearNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(NearNode node)
			{
				visited.Pop();
			}

			public override void Visit(OnearNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(OnearNode node)
			{
				visited.Pop();
			}

			public override void Visit(WordsNode node)
			{
				visited.Push((TreeNode)(object)node);
			}

			public override void Exit(WordsNode node)
			{
				visited.Pop();
			}

			private static void StableSwapStringNode(TreeNode parent, StringNode orignalChild, TokenNode newChild)
			{
				if ((object)parent.FirstChild == orignalChild)
				{
					parent.FirstChild = (TreeNode)(object)newChild;
					((TreeNode)newChild).NextSibling = ((TreeNode)orignalChild).NextSibling;
					((TreeNode)orignalChild).FirstChild = null;
					return;
				}
				TreeNode val = parent.FirstChild;
				for (TreeNode nextSibling = val.NextSibling; nextSibling != null; nextSibling = nextSibling.NextSibling)
				{
					if ((object)nextSibling == orignalChild)
					{
						val.NextSibling = (TreeNode)(object)newChild;
						((TreeNode)newChild).NextSibling = nextSibling.NextSibling;
						nextSibling.FirstChild = null;
						break;
					}
					val = nextSibling;
				}
			}
		}

		private int queryPosition;

		private int filterPosition;

		private int tenantIdFieldPosition;

		private int siteIdFieldPosition;

		private int indexSystemFieldPosition;

		protected override void Initialize(TransformationHandler handler)
		{
			queryPosition = ((RecordProducerBase<DrillDownOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DrillDownOperator>)(object)this).Operator.QueryTreeField);
			filterPosition = ((RecordProducerBase<DrillDownOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DrillDownOperator>)(object)this).Operator.RefinementFiltersField);
			tenantIdFieldPosition = ((RecordProducerBase<DrillDownOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DrillDownOperator>)(object)this).Operator.TenantIdFieldName);
			siteIdFieldPosition = ((RecordProducerBase<DrillDownOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DrillDownOperator>)(object)this).Operator.SiteIdFieldName);
			indexSystemFieldPosition = ((RecordProducerBase<DrillDownOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DrillDownOperator>)(object)this).Operator.IndexSystemFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			IUpdateableTreeNodeField val = (IUpdateableTreeNodeField)((IFieldTuple)record)[queryPosition];
			TreeNode treeNode = val.TreeNode;
			IList<string> list = ((IListField<string>)(object)((IFieldTuple)record)[filterPosition]).List;
			if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)604555452))
			{
				ULS.SendTraceTag(23458307u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : UseFqlInDrillDownEvaluator is lit up.");
				Guid tenantId = Guid.Empty;
				if (tenantIdFieldPosition >= 0 && (int)(IGuidField)((IFieldTuple)record)[tenantIdFieldPosition] != 0)
				{
					Guid? guidValue = ((IGuidField)((IFieldTuple)record)[tenantIdFieldPosition]).GuidValue;
					tenantId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
				}
				Guid siteCollectionId = Guid.Empty;
				if (siteIdFieldPosition >= 0 && (int)(IGuidField)((IFieldTuple)record)[siteIdFieldPosition] != 0)
				{
					Guid? guidValue2 = ((IGuidField)((IFieldTuple)record)[siteIdFieldPosition]).GuidValue;
					siteCollectionId = (guidValue2.HasValue ? guidValue2.Value : Guid.Empty);
				}
				string indexSystem = null;
				if (indexSystemFieldPosition >= 0 && (int)(IStringField)((IFieldTuple)record)[indexSystemFieldPosition] != 0)
				{
					indexSystem = ((IStringField)((IFieldTuple)record)[indexSystemFieldPosition]).StringValue;
				}
				ISchemaCatalogLookup schemaCatalogLookup = NlpEvaluatorBinderSource.GetSchemaCatalogLookup();
				val.TreeNode = AddDrillDownFilter(treeNode, list, schemaCatalogLookup, tenantId, siteCollectionId, indexSystem);
			}
			else
			{
				val.TreeNode = AddDrillDownFilter(treeNode, list);
			}
			base.SetNextRecord();
		}

		private static TreeNode AddDrillDownFilter(TreeNode query, IList<string> scopeFields, ISchemaCatalogLookup schemaLookup = null, Guid tenantId = default(Guid), Guid siteCollectionId = default(Guid), string indexSystem = "")
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Expected O, but got Unknown
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Expected O, but got Unknown
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Expected O, but got Unknown
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				if (scopeFields == null)
				{
					ULS.SendTraceTag(2199643u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : No scope filters applied");
				}
				else
				{
					foreach (string scopeField in scopeFields)
					{
						ULS.SendTraceTag(2199644u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Applying scope filter {0}: ", new object[1] { scopeField });
					}
				}
			}
			if (query == null || scopeFields == null)
			{
				return query;
			}
			IEnumerable<string> enumerable = scopeFields.Where((string item) => !string.IsNullOrEmpty(item));
			if (enumerable.Count() == 0)
			{
				return query;
			}
			AndNode val = new AndNode();
			((GroupNode)val).AddNode(query);
			FilterNode val2 = new FilterNode();
			if (enumerable.Count() == 1)
			{
				TreeNode node = CreateDrillDownFilter(scopeFields[0], schemaLookup, tenantId, siteCollectionId, indexSystem);
				((UnaryNode)val2).Node = node;
				((GroupNode)val).AddNode((TreeNode)(object)val2);
			}
			else
			{
				AndNode val3 = new AndNode();
				foreach (string item in enumerable)
				{
					((GroupNode)val3).AddNode(CreateDrillDownFilter(item, schemaLookup, tenantId, siteCollectionId, indexSystem));
				}
				((UnaryNode)val2).Node = (TreeNode)(object)val3;
				((GroupNode)val).AddNode((TreeNode)(object)val2);
			}
			return (TreeNode)(object)val;
		}

		private static TreeNode CreateDrillDownFilter(string scopeField, ISchemaCatalogLookup schemaLookup = null, Guid tenantId = default(Guid), Guid siteCollectionId = default(Guid), string indexSystem = "")
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			FqlParser fqlParser = new FqlParser();
			try
			{
				TreeNode val = null;
				val = ((!VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)604555452)) ? fqlParser.Parse(scopeField) : fqlParser.Parse(scopeField, schemaLookup, tenantId, siteCollectionId, indexSystem));
				StringToTokenConverter stringToTokenConverter = new StringToTokenConverter(val);
				val.Accept((IQueryTreeNodeVisitor)(object)stringToTokenConverter);
				return stringToTokenConverter.Root;
			}
			catch (ParseException innerException)
			{
				string text = "Unable to parse refinement for input: " + scopeField;
				throw new EvaluationException(text, (Exception)new InvalidRefinementException(text, innerException));
			}
		}
	}

	private static string componentName = typeof(DrillDownEvaluator).FullName;

	protected override IRecordProducer GetProducer(DrillDownOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DrillDownProducer();
	}
}
