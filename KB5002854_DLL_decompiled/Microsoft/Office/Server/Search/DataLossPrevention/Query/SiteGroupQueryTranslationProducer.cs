using System;
using System.ServiceModel.Security;
using System.Threading;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class SiteGroupQueryTranslationProducer : ScopeIteratorProducerBase<SiteGroupQueryTranslationOperator>
{
	private int selectPropertiesPosition = -1;

	private Guid tenantId = Guid.Empty;

	private int tenantIdPosition = -1;

	public SiteGroupQueryTranslationProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Initialize()
	{
		base.Initialize();
		selectPropertiesPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<SiteGroupQueryTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<SiteGroupQueryTranslationOperator>)(object)this).Operator.SelectPropertiesFieldName, true);
		tenantIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<SiteGroupQueryTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<SiteGroupQueryTranslationOperator>)(object)this).Operator.TenantIdFieldName, true);
	}

	protected override void ProcessRecordInScopeIterationMode()
	{
		tenantId = DLPUtilities.GetTenantIdFromRecord((IRecord)(object)holder, tenantIdPosition, true);
		try
		{
			if (holder[selectPropertiesPosition] is IUpdateableListField<string> val)
			{
				bool flag = false;
				bool flag2 = false;
				for (int i = 0; i < ((IListField)val).Count; i++)
				{
					if (flag2)
					{
						break;
					}
					string b = val[i];
					if (string.Equals("SiteTemplate", b, StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
					}
					else if (string.Equals("SiteGroup", b, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
					}
				}
				if (flag && !flag2)
				{
					val.Add("SiteTemplate");
				}
			}
			base.ProcessRecordInScopeIterationMode();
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
			ULS.SendTraceTag(18409057u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "SiteGroupQueryTranslationProducer.ProcessRecordInScopeIterationMode :: tenantId={0}; exception={1}", new object[2] { tenantId, ex5 });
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
			ULS.SendTraceTag(18409058u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "SiteGroupQueryTranslationProducer.ProcessScopeSubQueryTree :: argument={0}; Erroneously entered ProcessScopeSubQueryTree with an argument that is not a ScopeNode.  This should not have happened because the scopes of the associated operator should prevent it.", new object[1] { ((object)scopeSubQueryTree).ToString() });
			return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(18359942u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "SiteGroupQueryTranslationProducer.ProcessScopeSubQueryTree :: scope={0}; Processing a tree (or subtree) for data loss prevention translation from a virtual property to the actual index property.", new object[1] { val.Scope });
		}
		string scope = val.Scope;
		if (string.Equals("SiteGroup", scope, StringComparison.OrdinalIgnoreCase))
		{
			return PerformTranslation(scopeSubQueryTree, val);
		}
		ULS.SendTraceTag(18409059u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "SiteGroupQueryTranslationProducer.ProcessScopeSubQueryTree :: scope={0}; This is not a legal scope for this producer.  There must be some error in which the operator has the wrong scopes or a code change is incorrect.  Ignoring and continuing.", new object[1] { scope });
		return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
	}

	private TreeNode PerformTranslation(TreeNode scopeSubQueryTree, ScopeNode scopeNode)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		StringNode val = null;
		TokenNode val2 = null;
		TreeNode node = ((UnaryNode)scopeNode).Node;
		BoundaryNode val3 = (BoundaryNode)(object)((node is BoundaryNode) ? node : null);
		if (val3 != null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(18359943u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "SiteGroupQueryTranslationProducer.ProcessScopeSubQueryTree :: Boundary operator mode:{0}; Processing a boundary node in the query tree." + val3.BoundaryMode);
			}
			if ((int)val3.BoundaryMode != 2 && (int)val3.BoundaryMode != 0)
			{
				ULS.SendTraceTag(18409088u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "SiteGroupQueryTranslationProducer.ProcessScopeSubQueryTree :: Unexpected boundary operator mode.  For 'SensitiveType' queries, only equality is legal.  Boundary operator mode: " + val3.BoundaryMode);
				return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
			}
			TreeNode node2 = ((UnaryNode)val3).Node;
			val = (StringNode)(object)((node2 is StringNode) ? node2 : null);
			TreeNode node3 = ((UnaryNode)val3).Node;
			val2 = (TokenNode)(object)((node3 is TokenNode) ? node3 : null);
		}
		else
		{
			TreeNode node4 = ((UnaryNode)scopeNode).Node;
			val = (StringNode)(object)((node4 is StringNode) ? node4 : null);
			TreeNode node5 = ((UnaryNode)scopeNode).Node;
			val2 = (TokenNode)(object)((node5 is TokenNode) ? node5 : null);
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
			ULS.SendTraceTag(18409089u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "SiteGroupQueryTranslationProducer.ProcessScopeSubQueryTree :: Unexpected node type.  The query looks like it is a 'SiteGroup' style query, but the value portion is not a StringNode or a TokenNode, or the value in that node was null.  Node type: " + ((object)((UnaryNode)val3).Node).GetType());
			return base.ProcessScopeSubQueryTree(scopeSubQueryTree);
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(18359946u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "SiteGroupQueryTranslationProducer.ProcessScopeSubQueryTree :: siteGroupText={0}; About to create the subtree.", new object[1] { text });
		}
		return SiteGroupTranslator.SiteTemplateQuery(text);
	}
}
