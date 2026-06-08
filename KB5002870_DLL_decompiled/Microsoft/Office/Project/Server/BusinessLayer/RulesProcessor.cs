using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RulesProcessor
{
	private Dictionary<Guid, string> _rulesToApprove;

	private IPlatformContext _context;

	private Guid _manager;

	private HashSet<Guid> _projectsForPublish;

	public RulesProcessor(IPlatformContext context, Guid manager, int lcid)
	{
		_manager = manager;
		_context = context;
		_rulesToApprove = new Dictionary<Guid, string>();
		_projectsForPublish = new HashSet<Guid>();
	}

	public RulesProcessor(IPlatformContext context, Guid manager)
	{
		_manager = manager;
		_context = context;
		_rulesToApprove = new Dictionary<Guid, string>();
		_projectsForPublish = new HashSet<Guid>();
	}

	public void ProcessRules(RulesDataSet rules, StatusTransactionDataSet approvals)
	{
		RulesTaskUpdateCriteriaEvaluater eval = new RulesTaskUpdateCriteriaEvaluater(_context, rules, approvals);
		bool flag = rules.Rules.Columns.Contains("RULE_AUTOMATIC_PUBLISH");
		foreach (RulesDataSet.RulesRow rule in rules.Rules)
		{
			Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
			Dictionary<Guid, Guid> dictionary2 = new Dictionary<Guid, Guid>();
			Dictionary<Guid, Guid> dictionary3 = new Dictionary<Guid, Guid>();
			BuildDictionaries(rules.RulesLists, rule, dictionary, dictionary2, dictionary3);
			bool addAutoPublishProjects = flag && !rule.IsRULE_AUTOMATIC_PUBLISHNull() && rule.RULE_AUTOMATIC_PUBLISH;
			ProcessSingleRule(approvals, rule, dictionary, dictionary2, dictionary3, eval, addAutoPublishProjects);
		}
		AcceptApprovals();
	}

	public void ProcessSingleRule(RulesDataSet rules, StatusTransactionDataSet approvals)
	{
		RulesTaskUpdateCriteriaEvaluater eval = new RulesTaskUpdateCriteriaEvaluater(_context, rules, approvals);
		RulesDataSet.RulesRow rulesRow = (RulesDataSet.RulesRow)rules.Rules.Rows[0];
		bool addAutoPublishProjects = rules.Rules.Columns.Contains("RULE_AUTOMATIC_PUBLISH") && !rulesRow.IsRULE_AUTOMATIC_PUBLISHNull() && rulesRow.RULE_AUTOMATIC_PUBLISH;
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		Dictionary<Guid, Guid> dictionary2 = new Dictionary<Guid, Guid>();
		Dictionary<Guid, Guid> dictionary3 = new Dictionary<Guid, Guid>();
		BuildDictionaries(rules.RulesLists, rulesRow, dictionary, dictionary2, dictionary3);
		ProcessSingleRule(approvals, rulesRow, dictionary, dictionary2, dictionary3, eval, addAutoPublishProjects);
		AcceptApprovals();
	}

	private static void BuildDictionaries(RulesDataSet.RulesListsDataTable rulesLists, RulesDataSet.RulesRow ruleRow, Dictionary<Guid, Guid> projectsList, Dictionary<Guid, Guid> resourcesList, Dictionary<Guid, Guid> delegateesList)
	{
		RulesDataSet.RulesListsRow[] array = (RulesDataSet.RulesListsRow[])rulesLists.Select($"RULE_UID = '{ruleRow.RULE_UID}' AND ITEM_TYPE = {0}");
		RulesDataSet.RulesListsRow[] array2 = (RulesDataSet.RulesListsRow[])rulesLists.Select($"RULE_UID = '{ruleRow.RULE_UID}' AND ITEM_TYPE = {1}");
		RulesDataSet.RulesListsRow[] array3 = (RulesDataSet.RulesListsRow[])rulesLists.Select($"RULE_UID = '{ruleRow.RULE_UID}' AND ITEM_TYPE = {2}");
		RulesDataSet.RulesListsRow[] array4 = array;
		foreach (RulesDataSet.RulesListsRow rulesListsRow in array4)
		{
			if (!rulesListsRow.IsNull(rulesLists.ITEM_UIDColumn.Ordinal))
			{
				projectsList.Add(rulesListsRow.ITEM_UID, rulesListsRow.ITEM_UID);
			}
		}
		RulesDataSet.RulesListsRow[] array5 = array2;
		foreach (RulesDataSet.RulesListsRow rulesListsRow2 in array5)
		{
			if (!rulesListsRow2.IsNull(rulesLists.ITEM_UIDColumn.Ordinal))
			{
				resourcesList.Add(rulesListsRow2.ITEM_UID, rulesListsRow2.ITEM_UID);
			}
		}
		RulesDataSet.RulesListsRow[] array6 = array3;
		foreach (RulesDataSet.RulesListsRow rulesListsRow3 in array6)
		{
			if (!rulesListsRow3.IsNull(rulesLists.ITEM_UIDColumn.Ordinal))
			{
				delegateesList.Add(rulesListsRow3.ITEM_UID, rulesListsRow3.ITEM_UID);
			}
		}
	}

	private void ProcessSingleRule(StatusTransactionDataSet approvals, RulesDataSet.RulesRow rule, Dictionary<Guid, Guid> projectUIDs, Dictionary<Guid, Guid> resourceUIDs, Dictionary<Guid, Guid> delegateeUIDs, RulesTaskUpdateCriteriaEvaluater eval, bool addAutoPublishProjects)
	{
		_context.Error.SendTraceTag(7910429u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Processing rule {0}", PIIUtility.FormatForPIIScrub(rule.RULE_NAME));
		if ((rule.RULE_TYPE & 1) > 0)
		{
			ProcessNewTaskAndAssignmentRule(approvals, rule, projectUIDs, resourceUIDs, delegateeUIDs, addAutoPublishProjects);
		}
		if ((rule.RULE_TYPE & 2) > 0)
		{
			ProcessDelegationRule(approvals, rule, projectUIDs, resourceUIDs, delegateeUIDs, addAutoPublishProjects);
		}
		if ((rule.RULE_TYPE & 8) > 0)
		{
			ProcessDeleteRule(approvals, rule, projectUIDs, resourceUIDs, delegateeUIDs, addAutoPublishProjects);
		}
		if ((rule.RULE_TYPE & 4) > 0)
		{
			ProcessUpdateTasksRule(approvals, rule, projectUIDs, resourceUIDs, delegateeUIDs, eval, addAutoPublishProjects);
		}
	}

	private void ProcessNewTaskAndAssignmentRule(StatusTransactionDataSet approvals, RulesDataSet.RulesRow rule, Dictionary<Guid, Guid> projectUIDs, Dictionary<Guid, Guid> resourceUIDs, Dictionary<Guid, Guid> delegateeUIDs, bool addAutoPublishProjects)
	{
		foreach (StatusTransactionDataSet.StatusTransactionsRow statusTransaction in approvals.StatusTransactions)
		{
			ApprovalScore approvalScore = new ApprovalScore();
			approvalScore.PassesTypeCriteria = IsCorrectType(statusTransaction, new StatusApprovalTypes[2]
			{
				StatusApprovalTypes.CreateTask,
				StatusApprovalTypes.CreateAssignment
			});
			approvalScore.PassesProjectCriteria = IsItemInScope(statusTransaction.PROJ_UID, rule.RULE_IS_EXCL_PROJECT, projectUIDs);
			approvalScore.PassesResourceCriteria = IsItemInScope(statusTransaction.SUBMITTER_RES_UID, rule.RULE_IS_EXCL_RESOURCE, resourceUIDs);
			if (approvalScore.PassesAllCriteria)
			{
				if (!_rulesToApprove.ContainsKey(statusTransaction.ASSN_UID))
				{
					ApproveRule(statusTransaction.ASSN_UID, rule.RULE_NAME);
				}
				if (addAutoPublishProjects)
				{
					TrackProjectForPublish(statusTransaction.PROJ_UID);
				}
			}
			else
			{
				_context.Error.SendTraceTag(947153208u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Rule '{0}' was rejected for assignment '{1}' by the rules processing system.", PIIUtility.FormatForPIIScrub(rule.RULE_NAME), statusTransaction.ASSN_UID);
			}
		}
	}

	private void ProcessDelegationRule(StatusTransactionDataSet approvals, RulesDataSet.RulesRow rule, Dictionary<Guid, Guid> projectUIDs, Dictionary<Guid, Guid> resourceUIDs, Dictionary<Guid, Guid> delegateeUIDs, bool addAutoPublishProjects)
	{
		foreach (StatusTransactionDataSet.StatusTransactionsRow statusTransaction in approvals.StatusTransactions)
		{
			ApprovalScore approvalScore = new ApprovalScore();
			approvalScore.PassesTypeCriteria = IsCorrectType(statusTransaction, new StatusApprovalTypes[2]
			{
				StatusApprovalTypes.Delegate,
				StatusApprovalTypes.ReAssign
			});
			approvalScore.PassesProjectCriteria = IsItemInScope(statusTransaction.PROJ_UID, rule.RULE_IS_EXCL_PROJECT, projectUIDs);
			approvalScore.PassesResourceCriteria = IsItemInScope(statusTransaction.SUBMITTER_RES_UID, rule.RULE_IS_EXCL_RESOURCE, resourceUIDs);
			approvalScore.PassesDelegationCriteria = !statusTransaction.IsDELEGATEE_RES_UIDNull() && IsItemInScope(statusTransaction.DELEGATEE_RES_UID, rule.RULE_IS_EXCL_DELEGATEE, delegateeUIDs);
			if (approvalScore.PassesAllDelegationCriteria)
			{
				if (!_rulesToApprove.ContainsKey(statusTransaction.ASSN_UID))
				{
					ApproveRule(statusTransaction.ASSN_UID, rule.RULE_NAME);
				}
				if (addAutoPublishProjects)
				{
					TrackProjectForPublish(statusTransaction.PROJ_UID);
				}
			}
			else
			{
				_context.Error.SendTraceTag(947153209u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Rule '{0}' was rejected for assignment '{1}' by the rules processing system.", PIIUtility.FormatForPIIScrub(rule.RULE_NAME), statusTransaction.ASSN_UID);
			}
		}
	}

	private void ProcessDeleteRule(StatusTransactionDataSet approvals, RulesDataSet.RulesRow rule, Dictionary<Guid, Guid> projectUIDs, Dictionary<Guid, Guid> resourceUIDs, Dictionary<Guid, Guid> delegateeUIDs, bool addAutoPublishProjects)
	{
		foreach (StatusTransactionDataSet.StatusTransactionsRow statusTransaction in approvals.StatusTransactions)
		{
			ApprovalScore approvalScore = new ApprovalScore();
			approvalScore.PassesTypeCriteria = IsCorrectType(statusTransaction, new StatusApprovalTypes[3]
			{
				StatusApprovalTypes.Decline,
				StatusApprovalTypes.DeleteTask,
				StatusApprovalTypes.DeleteAssignment
			});
			approvalScore.PassesProjectCriteria = IsItemInScope(statusTransaction.PROJ_UID, rule.RULE_IS_EXCL_PROJECT, projectUIDs);
			approvalScore.PassesResourceCriteria = IsItemInScope(statusTransaction.SUBMITTER_RES_UID, rule.RULE_IS_EXCL_RESOURCE, resourceUIDs);
			if (approvalScore.PassesAllCriteria)
			{
				if (!_rulesToApprove.ContainsKey(statusTransaction.ASSN_UID))
				{
					ApproveRule(statusTransaction.ASSN_UID, rule.RULE_NAME);
				}
				if (addAutoPublishProjects)
				{
					TrackProjectForPublish(statusTransaction.PROJ_UID);
				}
			}
			else
			{
				_context.Error.SendTraceTag(947153249u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Rule '{0}' was rejected for assignment '{1}' by the rules processing system.", PIIUtility.FormatForPIIScrub(rule.RULE_NAME), statusTransaction.ASSN_UID);
			}
		}
	}

	private void ProcessUpdateTasksRule(StatusTransactionDataSet approvals, RulesDataSet.RulesRow rule, Dictionary<Guid, Guid> projectUIDs, Dictionary<Guid, Guid> resourceUIDs, Dictionary<Guid, Guid> delegateeUIDs, RulesTaskUpdateCriteriaEvaluater eval, bool addAutoPublishProjects)
	{
		foreach (StatusTransactionDataSet.StatusTransactionsRow statusTransaction in approvals.StatusTransactions)
		{
			ApprovalScore approvalScore = new ApprovalScore();
			StatusApprovalTypes[] types = new StatusApprovalTypes[1];
			approvalScore.PassesTypeCriteria = IsCorrectType(statusTransaction, types) && eval.IsConditionTrue(rule, statusTransaction);
			approvalScore.PassesProjectCriteria = IsItemInScope(statusTransaction.PROJ_UID, rule.RULE_IS_EXCL_PROJECT, projectUIDs);
			approvalScore.PassesResourceCriteria = IsItemInScope(statusTransaction.SUBMITTER_RES_UID, rule.RULE_IS_EXCL_RESOURCE, resourceUIDs);
			_context.Error.SendTraceTag(7910430u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Transaction {0} rules criteria results. TypeCriteria: {1},ProjectCriteria {2}, ResourceCriteria {3}", statusTransaction.ASSN_TRANS_UID, approvalScore.PassesTypeCriteria, approvalScore.PassesProjectCriteria, approvalScore.PassesResourceCriteria);
			if (approvalScore.PassesAllCriteria)
			{
				if (!_rulesToApprove.ContainsKey(statusTransaction.ASSN_UID))
				{
					ApproveRule(statusTransaction.ASSN_UID, rule.RULE_NAME);
				}
				if (addAutoPublishProjects)
				{
					TrackProjectForPublish(statusTransaction.PROJ_UID);
				}
			}
			else
			{
				_context.Error.SendTraceTag(947153250u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Rule '{0}' was rejected for assignment '{1}' by the rules processing system.", PIIUtility.FormatForPIIScrub(rule.RULE_NAME), statusTransaction.ASSN_UID);
			}
		}
	}

	private static bool IsCorrectType(StatusTransactionDataSet.StatusTransactionsRow approvalRow, StatusApprovalTypes[] types)
	{
		bool result = false;
		foreach (StatusApprovalTypes statusApprovalTypes in types)
		{
			if ((StatusApprovalTypes)approvalRow.ASSN_TRANS_TYPE_ENUM == statusApprovalTypes)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private static bool IsItemInScope(Guid itemUID, bool isExcludeList, Dictionary<Guid, Guid> itemUIDCompareValues)
	{
		bool flag = itemUIDCompareValues.ContainsKey(itemUID);
		if (isExcludeList)
		{
			return !flag;
		}
		return flag;
	}

	private void AcceptApprovals()
	{
		Statusing statusing = new Statusing(_context);
		Guid[] acceptedApprovalsArray = GetAcceptedApprovalsArray();
		if (acceptedApprovalsArray != null && acceptedApprovalsArray.Length > 0)
		{
			statusing.UpdateStatusApprovalsFromLists(_manager, new Guid[0], acceptedApprovalsArray, new Guid[0], string.Empty, bypassSecurity: true);
			statusing.QueueApplyAutoStatusApprovalsAndAutoPublish(PSUtility.NewSequentialUid(), _manager, PSResourceManager.PSI.GetString("RULES_AUTOAPPROVAL_COMMENT"), _projectsForPublish);
		}
	}

	private Guid[] GetAcceptedApprovalsArray()
	{
		Guid[] array = new Guid[_rulesToApprove.Keys.Count];
		_rulesToApprove.Keys.CopyTo(array, 0);
		return array;
	}

	private void ApproveRule(Guid assignmentUID, string ruleName)
	{
		_rulesToApprove.Add(assignmentUID, ruleName);
		_context.Error.SendTraceTag(947153251u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Rule '{0}' was accepted for assignment '{1}' by the rules processing system.", PIIUtility.FormatForPIIScrub(ruleName), assignmentUID);
	}

	private void TrackProjectForPublish(Guid projUid)
	{
		if (!_projectsForPublish.Contains(projUid))
		{
			_projectsForPublish.Add(projUid);
		}
	}
}
