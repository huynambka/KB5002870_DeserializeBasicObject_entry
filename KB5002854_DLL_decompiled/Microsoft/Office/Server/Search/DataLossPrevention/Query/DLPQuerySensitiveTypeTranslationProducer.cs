using System;
using System.ServiceModel.Security;
using System.Threading;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class DLPQuerySensitiveTypeTranslationProducer : ScopeIteratorProducerBase<DLPQuerySensitiveTypeTranslationOperator>
{
	private int selectPropertiesPosition = -1;

	private Guid siteSubscriptionId = Guid.Empty;

	private int siteSubscriptionIdPosition = -1;

	private bool hasSensitiveTypeProperty;

	private bool hasClassificationTypeProperty;

	private bool hasClassificationCountProperty;

	private bool hasClassificationConfidenceProperty;

	private bool shouldWriteLogEntry;

	public DLPQuerySensitiveTypeTranslationProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Initialize()
	{
		base.Initialize();
		selectPropertiesPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySensitiveTypeTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySensitiveTypeTranslationOperator>)(object)this).Operator.SelectPropertiesFieldName, true);
		siteSubscriptionIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySensitiveTypeTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySensitiveTypeTranslationOperator>)(object)this).Operator.TenantIdFieldName, true);
	}

	protected override void ProcessRecordInScopeIterationMode()
	{
		hasSensitiveTypeProperty = false;
		hasClassificationTypeProperty = false;
		hasClassificationCountProperty = false;
		hasClassificationConfidenceProperty = false;
		shouldWriteLogEntry = false;
		siteSubscriptionId = DLPUtilities.GetTenantIdFromRecord((IRecord)(object)holder, siteSubscriptionIdPosition, true);
		if (siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(18748672u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "DLPQuerySensitiveTypeTranslationProducer.ProcessRecordInScopeIterationMode :: siteSubscriptionId is empty Guid, unexpected and give up!");
			return;
		}
		try
		{
			IUpdateableListField<string> val = holder[selectPropertiesPosition] as IUpdateableListField<string>;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			if (val != null)
			{
				for (int i = 0; i < ((IListField)val).Count; i++)
				{
					if (flag3)
					{
						break;
					}
					string b = val[i];
					if (string.Equals("SensitiveType", b, StringComparison.OrdinalIgnoreCase))
					{
						flag3 = true;
						shouldWriteLogEntry = true;
					}
					else if (string.Equals("SensitiveMatchCount", b, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						shouldWriteLogEntry = true;
					}
					else if (string.Equals("SensitiveMatchConfidence", b, StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						shouldWriteLogEntry = true;
					}
					else if (string.Equals("ClassificationType", b, StringComparison.OrdinalIgnoreCase))
					{
						flag4 = true;
						shouldWriteLogEntry = true;
					}
					else if (string.Equals("ClassificationCount", b, StringComparison.OrdinalIgnoreCase))
					{
						flag5 = true;
						shouldWriteLogEntry = true;
					}
					else if (string.Equals("ClassificationConfidence", b, StringComparison.OrdinalIgnoreCase))
					{
						flag6 = true;
						shouldWriteLogEntry = true;
					}
				}
				if (!flag3 && (flag2 || flag))
				{
					val.Add("SensitiveType");
				}
			}
			base.ProcessRecordInScopeIterationMode();
			if (shouldWriteLogEntry)
			{
				ULS.SendTraceTag(18409051u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPQuerySensitiveTypeTranslationProducer.ProcessRecordInScopeIterationMode :: Data-loss-prevention classification query processed; query_SensitiveType={0}, query_ClassificationType={1}, query_ClassificationCount={2}, query_ClassificationConfidence={3}, select_SensitiveMatchCount={4}, select_SensitiveMatchConfidence={5}, select_SensitiveMatchType={6}, select_ClassificationCount={7}, select_ClassificationConfidence={8}, select_ClassificationType={9}", new object[10] { hasSensitiveTypeProperty, hasClassificationTypeProperty, hasClassificationCountProperty, hasClassificationConfidenceProperty, flag, flag2, flag3, flag5, flag6, flag4 });
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (SecurityAccessDeniedException)
		{
			throw;
		}
		catch (ArgumentException)
		{
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(18409052u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "DLPQuerySensitiveTypeTranslationProducer.ProcessRecordInScopeIterationMode :: siteSubscriptionId={0}; exception={1}", new object[2] { siteSubscriptionId, ex5 });
			throw;
		}
	}

	protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
	{
		if (scopeSubQueryTree == null)
		{
			throw new ArgumentNullException("scopeSubQueryTree");
		}
		ScopeNode val = (ScopeNode)(object)((scopeSubQueryTree is ScopeNode) ? scopeSubQueryTree : null);
		if (val == null || val.Scope == null)
		{
			ULS.SendTraceTag(18409053u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: argument={0}; Erroneously entered ProcessScopeSubQueryTree with an argument that is not a ScopeNode.  This should not have happened because the scopes of the associated operator should prevent it.", new object[1] { ((object)scopeSubQueryTree).ToString() });
			return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(18359904u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: scope={0}; Processing a tree (or subtree) for data loss prevention translation from a virtual property to the actual index property.", new object[1] { val.Scope });
		}
		string scope = val.Scope;
		if (string.Equals("SensitiveType", scope, StringComparison.OrdinalIgnoreCase))
		{
			return PerformceTranslation(scopeSubQueryTree, val, siteSubscriptionId);
		}
		if (string.Equals("SensitiveMatchConfidence", scope, StringComparison.OrdinalIgnoreCase) || string.Equals("SensitiveMatchCount", scope, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(scope + " is illegal to use in a query.  You may use it as a select property.  In queries, use SensitiveType");
		}
		if (string.Equals("ClassificationType", scope, StringComparison.OrdinalIgnoreCase))
		{
			hasClassificationTypeProperty = true;
			shouldWriteLogEntry = true;
			return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
		}
		if (string.Equals("ClassificationCount", scope, StringComparison.OrdinalIgnoreCase))
		{
			hasClassificationCountProperty = true;
			shouldWriteLogEntry = true;
			return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
		}
		if (string.Equals("ClassificationConfidence", scope, StringComparison.OrdinalIgnoreCase))
		{
			hasClassificationConfidenceProperty = true;
			shouldWriteLogEntry = true;
			return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
		}
		ULS.SendTraceTag(18409054u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: scope={0}; This is not a legal scope for this producer.  There must be some error in which the operator has the wrong scopes or a code change is incorrect.  Ignoring and continuing.", new object[1] { scope });
		return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
	}

	private TreeNode PerformceTranslation(TreeNode scopeSubQueryTree, ScopeNode scopeNode, Guid customRuleSetId)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		try
		{
			hasSensitiveTypeProperty = true;
			shouldWriteLogEntry = true;
			string text = null;
			StringNode val = null;
			TokenNode val2 = null;
			TreeNode node = ((UnaryNode)scopeNode).Node;
			BoundaryNode val3 = (BoundaryNode)(object)((node is BoundaryNode) ? node : null);
			TreeNode node2 = ((UnaryNode)scopeNode).Node;
			WildcardNode val4 = (WildcardNode)(object)((node2 is WildcardNode) ? node2 : null);
			if (val3 != null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(18359905u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: Boundary operator mode:{0}; Processing a boundary node in the query tree." + val3.BoundaryMode);
				}
				if ((int)val3.BoundaryMode != 2 && (int)val3.BoundaryMode != 0)
				{
					ULS.SendTraceTag(18409055u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: Unexpected boundary operator mode.  For 'SensitiveType' queries, only equality is legal.  Boundary operator mode: " + val3.BoundaryMode);
					return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
				}
				TreeNode node3 = ((UnaryNode)val3).Node;
				val = (StringNode)(object)((node3 is StringNode) ? node3 : null);
				TreeNode node4 = ((UnaryNode)val3).Node;
				val2 = (TokenNode)(object)((node4 is TokenNode) ? node4 : null);
			}
			else if (val4 != null)
			{
				text = val4.Token + '*';
			}
			else
			{
				TreeNode node5 = ((UnaryNode)scopeNode).Node;
				val = (StringNode)(object)((node5 is StringNode) ? node5 : null);
				TreeNode node6 = ((UnaryNode)scopeNode).Node;
				val2 = (TokenNode)(object)((node6 is TokenNode) ? node6 : null);
			}
			if (val != null)
			{
				text = val.Text;
			}
			else if (val2 != null)
			{
				text = val2.Token;
			}
			if (text == null)
			{
				ULS.SendTraceTag(18409056u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: Unexpected node type.  The query looks like it is a 'SensitiveType' style query, but the value portion is not a StringNode, TokenNode, or WildcardNode, or the value in that node was null.  Node type: " + ((object)((UnaryNode)val3).Node).GetType());
				return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(18359936u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: encoding={0}, tenant={1}; About to parse the encoding.", new object[2] { text, customRuleSetId });
			}
			SensitiveTypeWildcardExpander val5 = new SensitiveTypeWildcardExpander(text, DLPQuerySensitiveTypeTranslationOperator.Store, (customRuleSetId == Guid.Empty) ? ClassificationConstants.OobPackageId : customRuleSetId);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(18359937u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySensitiveTypeTranslationProducer.ProcessScopeSubQueryTree :: About to create the new subtree.");
			}
			return val5.CreateSubtree();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18748674u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "DLPQuerySensitiveTypeTranslationProducer.PerformceTranslation throw exception. TenantId={0}, Exception:{1}", new object[2] { customRuleSetId, ex });
			throw;
		}
	}
}
