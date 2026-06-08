using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Transactions;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

internal class SPPendingWorkBatch : IPendingWork
{
	private Hashtable _hasCommit = new Hashtable();

	private SPSite m_site;

	private SPWinOeWorkflow m_workflow;

	internal SPPendingWorkBatch(SPWinOeWorkflow workflow, SPSite site)
	{
		m_workflow = workflow;
		m_site = site;
	}

	private static void AddToBatch(SPPendingWork workItem, bool bFirstWorkItem, Dictionary<SPWorkflowExternalDataExchangeService.BatchOperation, List<SPPendingWork>> workItemBatches)
	{
		List<SPPendingWork> list;
		if (bFirstWorkItem)
		{
			list = new List<SPPendingWork>();
			workItemBatches[workItem.Method] = list;
		}
		else
		{
			list = workItemBatches[workItem.Method];
		}
		list.Add(workItem);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Commit(Transaction transaction, ICollection items)
	{
		if (_hasCommit.Contains(items) && (bool)_hasCommit[items])
		{
			return;
		}
		try
		{
			TransactionScope transactionScope = null;
			Dictionary<SPWorkflowExternalDataExchangeService.BatchOperation, List<SPPendingWork>> dictionary = new Dictionary<SPWorkflowExternalDataExchangeService.BatchOperation, List<SPPendingWork>>();
			List<SPPendingWork> list = new List<SPPendingWork>();
			List<SPPendingWork> list2 = new List<SPPendingWork>();
			List<SPPendingWork> list3 = new List<SPPendingWork>();
			bool flag = false;
			bool flag2 = false;
			foreach (SPPendingWork item in items)
			{
				if (item != null && item.Method != null)
				{
					if (item.Method == new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription))
					{
						AddToBatch(item, !flag, dictionary);
						flag = true;
					}
					else if (item.Method == new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOEWSSService.CommitHistoryItem))
					{
						AddToBatch(item, !flag2, dictionary);
						flag2 = true;
					}
					else if ((item.Options & SPWorkflowPendingWorkOptions.BeginNoTransactionScope) != SPWorkflowPendingWorkOptions.None)
					{
						list2.Add(item);
					}
					else if ((item.Options & SPWorkflowPendingWorkOptions.RequireTransactionScope) != SPWorkflowPendingWorkOptions.None)
					{
						list3.Add(item);
					}
					else
					{
						list.Add(item);
					}
				}
			}
			using (transactionScope = new TransactionScope(TransactionScopeOption.Required))
			{
				if (flag)
				{
					ProcessWorkItemBatch(transaction, SPWinOESubscriptionService.CommitNewSubscription, dictionary[SPWinOESubscriptionService.CommitNewSubscription]);
				}
				transactionScope.Complete();
			}
			using (transactionScope = new TransactionScope(TransactionScopeOption.Suppress))
			{
				foreach (SPPendingWork item2 in list2)
				{
					item2.PerformWorkNow(transaction);
				}
				transactionScope.Complete();
			}
			using (transactionScope = new TransactionScope(TransactionScopeOption.Required))
			{
				foreach (SPPendingWork item3 in list3)
				{
					item3.PerformWorkNow(transaction);
				}
				transactionScope.Complete();
			}
			using (transactionScope = new TransactionScope(TransactionScopeOption.Suppress))
			{
				foreach (SPPendingWork item4 in list)
				{
					item4.PerformWorkNow(transaction);
				}
				if (flag2)
				{
					ProcessWorkItemBatch(transaction, SPWinOEWSSService.CommitHistoryItem, dictionary[SPWinOEWSSService.CommitHistoryItem]);
				}
				transactionScope.Complete();
			}
			_hasCommit[items] = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926049893u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Error in commiting pending workflow batch items: {0}", ex.ToString());
			transaction.Rollback();
			m_workflow.TerminateProcessing();
			m_workflow.DoneProcessingEvents();
			throw;
		}
		finally
		{
			_hasCommit[items] = true;
		}
	}

	private void ProcessWorkItemBatch(Transaction transaction, SPWorkflowExternalDataExchangeService.BatchOperation method, IList<SPPendingWork> workItemBatch)
	{
		if (workItemBatch == null || workItemBatch.Count == 0)
		{
			return;
		}
		if (method == new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription))
		{
			List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
			foreach (SPPendingWork item2 in workItemBatch)
			{
				if (item2.Args[0] is SPEventReceiverDefinition item)
				{
					list.Add(item);
				}
			}
			SPWinOESubscriptionService.CommitNewSubscriptions(transaction, list);
			return;
		}
		TransactionScope transactionScope;
		using (transactionScope = new TransactionScope(TransactionScopeOption.Suppress))
		{
			foreach (SPPendingWork item3 in workItemBatch)
			{
				item3.PerformWorkNow(transaction);
			}
			transactionScope.Complete();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Complete(bool succeeded, ICollection items)
	{
		foreach (SPPendingWork item in items)
		{
			item?.Cleanup(succeeded);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool MustCommit(ICollection items)
	{
		return true;
	}
}
