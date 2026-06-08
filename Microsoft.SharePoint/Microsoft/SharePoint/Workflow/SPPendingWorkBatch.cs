using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Transactions;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024EA RID: 9450
	internal class SPPendingWorkBatch : IPendingWork
	{
		// Token: 0x06017222 RID: 94754 RVA: 0x008D4A7C File Offset: 0x008D2C7C
		internal SPPendingWorkBatch(SPWinOeWorkflow workflow, SPSite site)
		{
			this.m_workflow = workflow;
			this.m_site = site;
		}

		// Token: 0x06017223 RID: 94755 RVA: 0x008D4AA0 File Offset: 0x008D2CA0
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

		// Token: 0x06017224 RID: 94756 RVA: 0x008D4ADC File Offset: 0x008D2CDC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Commit(Transaction transaction, ICollection items)
		{
			if (this._hasCommit.Contains(items) && (bool)this._hasCommit[items])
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
				foreach (object obj in items)
				{
					SPPendingWork sppendingWork = (SPPendingWork)obj;
					if (sppendingWork != null && sppendingWork.Method != null)
					{
						if (sppendingWork.Method == new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription))
						{
							SPPendingWorkBatch.AddToBatch(sppendingWork, !flag, dictionary);
							flag = true;
						}
						else if (sppendingWork.Method == new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOEWSSService.CommitHistoryItem))
						{
							SPPendingWorkBatch.AddToBatch(sppendingWork, !flag2, dictionary);
							flag2 = true;
						}
						else if ((sppendingWork.Options & SPWorkflowPendingWorkOptions.BeginNoTransactionScope) != SPWorkflowPendingWorkOptions.None)
						{
							list2.Add(sppendingWork);
						}
						else if ((sppendingWork.Options & SPWorkflowPendingWorkOptions.RequireTransactionScope) != SPWorkflowPendingWorkOptions.None)
						{
							list3.Add(sppendingWork);
						}
						else
						{
							list.Add(sppendingWork);
						}
					}
				}
				TransactionScope transactionScope2;
				transactionScope = (transactionScope2 = new TransactionScope(TransactionScopeOption.Required));
				try
				{
					if (flag)
					{
						this.ProcessWorkItemBatch(transaction, new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription), dictionary[new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription)]);
					}
					transactionScope.Complete();
				}
				finally
				{
					if (transactionScope2 != null)
					{
						((IDisposable)transactionScope2).Dispose();
					}
				}
				TransactionScope transactionScope3;
				transactionScope = (transactionScope3 = new TransactionScope(TransactionScopeOption.Suppress));
				try
				{
					foreach (SPPendingWork sppendingWork2 in list2)
					{
						sppendingWork2.PerformWorkNow(transaction);
					}
					transactionScope.Complete();
				}
				finally
				{
					if (transactionScope3 != null)
					{
						((IDisposable)transactionScope3).Dispose();
					}
				}
				TransactionScope transactionScope4;
				transactionScope = (transactionScope4 = new TransactionScope(TransactionScopeOption.Required));
				try
				{
					foreach (SPPendingWork sppendingWork3 in list3)
					{
						sppendingWork3.PerformWorkNow(transaction);
					}
					transactionScope.Complete();
				}
				finally
				{
					if (transactionScope4 != null)
					{
						((IDisposable)transactionScope4).Dispose();
					}
				}
				TransactionScope transactionScope5;
				transactionScope = (transactionScope5 = new TransactionScope(TransactionScopeOption.Suppress));
				try
				{
					foreach (SPPendingWork sppendingWork4 in list)
					{
						sppendingWork4.PerformWorkNow(transaction);
					}
					if (flag2)
					{
						this.ProcessWorkItemBatch(transaction, new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOEWSSService.CommitHistoryItem), dictionary[new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOEWSSService.CommitHistoryItem)]);
					}
					transactionScope.Complete();
				}
				finally
				{
					if (transactionScope5 != null)
					{
						((IDisposable)transactionScope5).Dispose();
					}
				}
				this._hasCommit[items] = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926049893U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Error in commiting pending workflow batch items: {0}", new object[] { ex.ToString() });
				transaction.Rollback();
				this.m_workflow.TerminateProcessing();
				this.m_workflow.DoneProcessingEvents();
				throw;
			}
			finally
			{
				this._hasCommit[items] = true;
			}
		}

		// Token: 0x06017225 RID: 94757 RVA: 0x008D4ED8 File Offset: 0x008D30D8
		private void ProcessWorkItemBatch(Transaction transaction, SPWorkflowExternalDataExchangeService.BatchOperation method, IList<SPPendingWork> workItemBatch)
		{
			if (workItemBatch == null || workItemBatch.Count == 0)
			{
				return;
			}
			if (method == new SPWorkflowExternalDataExchangeService.BatchOperation(SPWinOESubscriptionService.CommitNewSubscription))
			{
				List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
				foreach (SPPendingWork sppendingWork in workItemBatch)
				{
					SPEventReceiverDefinition speventReceiverDefinition = sppendingWork.Args[0] as SPEventReceiverDefinition;
					if (speventReceiverDefinition != null)
					{
						list.Add(speventReceiverDefinition);
					}
				}
				SPWinOESubscriptionService.CommitNewSubscriptions(transaction, list);
				return;
			}
			TransactionScope transactionScope2;
			TransactionScope transactionScope = (transactionScope2 = new TransactionScope(TransactionScopeOption.Suppress));
			try
			{
				foreach (SPPendingWork sppendingWork2 in workItemBatch)
				{
					sppendingWork2.PerformWorkNow(transaction);
				}
				transactionScope.Complete();
			}
			finally
			{
				if (transactionScope2 != null)
				{
					((IDisposable)transactionScope2).Dispose();
				}
			}
		}

		// Token: 0x06017226 RID: 94758 RVA: 0x008D4FCC File Offset: 0x008D31CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Complete(bool succeeded, ICollection items)
		{
			foreach (object obj in items)
			{
				SPPendingWork sppendingWork = (SPPendingWork)obj;
				if (sppendingWork != null)
				{
					sppendingWork.Cleanup(succeeded);
				}
			}
		}

		// Token: 0x06017227 RID: 94759 RVA: 0x008D5024 File Offset: 0x008D3224
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool MustCommit(ICollection items)
		{
			return true;
		}

		// Token: 0x0400EFC0 RID: 61376
		private Hashtable _hasCommit = new Hashtable();

		// Token: 0x0400EFC1 RID: 61377
		private SPSite m_site;

		// Token: 0x0400EFC2 RID: 61378
		private SPWinOeWorkflow m_workflow;
	}
}
