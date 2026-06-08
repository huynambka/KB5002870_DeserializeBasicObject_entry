using System;
using System.Data;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class QueryScopeNormalizerEvaluator : ProducerEvaluator<QueryScopeNormalizerOperator>
{
	private sealed class QueryScopeNormalizerProducer : QueryNormalizerProducer<QueryScopeNormalizerOperator>
	{
		private SchemaUsageAnalyzer classifier;

		internal QueryScopeNormalizerProducer(IEvaluationContext context)
			: base(context)
		{
		}

		protected override void ProcessRecordInStandaloneMode()
		{
			IUpdateableField obj = holder[((ScopeIteratorOperatorBase<QueryScopeNormalizerOperator>)(object)((RecordProducerBase<QueryScopeNormalizerOperator>)(object)this).Operator).QueryTreeFieldName];
			IUpdateableTreeNodeField val = (IUpdateableTreeNodeField)(object)((obj is IUpdateableTreeNodeField) ? obj : null);
			if (val != null && val.TreeNode != null)
			{
				val.TreeNode = (TreeNode)(object)NormalizeScope(val.TreeNode);
			}
		}

		protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
		{
			return (TreeNode)(object)NormalizeScope(scopeSubQueryTree);
		}

		protected override void PreIteration()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			if (!KillSwitch.IsActivated(SchemaDescriptionKillSwitch, SchemaDescriptionKillSwitchLastModifiedDate, SchemaDescriptionKillSwitchDescription))
			{
				classifier = new SchemaUsageAnalyzer();
			}
		}

		protected override void PostIteration()
		{
			if (!KillSwitch.IsActivated(SchemaDescriptionKillSwitch, SchemaDescriptionKillSwitchLastModifiedDate, SchemaDescriptionKillSwitchDescription))
			{
				ULS.SendTraceTag(21538566u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, string.Format("SS={0},SPL=[{1}]", classifier, string.Join(",", classifier.GetPids())));
				classifier = null;
			}
		}

		private ScopeNode NormalizeScope(TreeNode treeNode)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			IUpdateableGuidField val = (IUpdateableGuidField)holder[((QueryNormalizerOperator<QueryScopeNormalizerOperator>)(object)((RecordProducerBase<QueryScopeNormalizerOperator>)(object)this).Operator).TenantIdFieldName];
			IUpdateableGuidField val2 = (IUpdateableGuidField)holder[((QueryNormalizerOperator<QueryScopeNormalizerOperator>)(object)((RecordProducerBase<QueryScopeNormalizerOperator>)(object)this).Operator).SiteCollectionIdFieldName];
			IUpdateableStringField val3 = (IUpdateableStringField)holder[((QueryNormalizerOperator<QueryScopeNormalizerOperator>)(object)((RecordProducerBase<QueryScopeNormalizerOperator>)(object)this).Operator).IndexSystemFieldName];
			Guid tenantId = val.GuidValue ?? Guid.Empty;
			Guid siteCollectionId = val2.GuidValue ?? Guid.Empty;
			string stringValue = val3.StringValue;
			ScopeNode val4 = (ScopeNode)(object)((treeNode is ScopeNode) ? treeNode : null);
			if (val4 == null)
			{
				throw new EvaluateException("Input query tree node is not of type ScopeNode");
			}
			string scope = (KillSwitch.IsActivated(SchemaDescriptionKillSwitch, SchemaDescriptionKillSwitchLastModifiedDate, SchemaDescriptionKillSwitchDescription) ? Normalize(tenantId, siteCollectionId, stringValue, val4.Scope) : Normalize(tenantId, siteCollectionId, stringValue, val4.Scope, classifier));
			val4.Scope = scope;
			return val4;
		}
	}

	private static readonly Guid SchemaDescriptionKillSwitch = new Guid("C51B0360-A562-4441-B3EB-58BE6414136E");

	private static readonly string SchemaDescriptionKillSwitchLastModifiedDate = "1/17/2017";

	private static readonly string SchemaDescriptionKillSwitchDescription = "SchemaDescriptionKillSwitch";

	protected override IRecordProducer GetProducer(QueryScopeNormalizerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryScopeNormalizerProducer(context);
	}
}
