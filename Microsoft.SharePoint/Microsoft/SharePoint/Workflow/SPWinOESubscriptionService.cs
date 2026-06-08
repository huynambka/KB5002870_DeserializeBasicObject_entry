using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Transactions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D9 RID: 9433
	internal sealed class SPWinOESubscriptionService : WorkflowSubscriptionService
	{
		// Token: 0x060170F9 RID: 94457 RVA: 0x008C983B File Offset: 0x008C7A3B
		internal SPWinOESubscriptionService(SPWinOeHostServices hostServices)
		{
			if (hostServices == null)
			{
				throw new ArgumentNullException();
			}
			this.hostServices = hostServices;
		}

		// Token: 0x060170FA RID: 94458 RVA: 0x008C9854 File Offset: 0x008C7A54
		public override void CreateSubscription(MessageEventSubscription sub)
		{
			try
			{
				SPWorkflowExternalDataExchangeService spworkflowExternalDataExchangeService = this.hostServices.m_services[sub.InterfaceType];
				if (spworkflowExternalDataExchangeService != null)
				{
					spworkflowExternalDataExchangeService.CreateSubscription(sub);
				}
			}
			catch (Exception ex)
			{
				if (sub != null)
				{
					ULS.SendTraceTag(926049652U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Error in CreateSubscription for SubscriptionId {0}, InterfaceType {1}, Method {2}, Error {3}", new object[]
					{
						sub.SubscriptionId.ToString(),
						sub.InterfaceType.ToString(),
						sub.QueueName,
						ex.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(4763908U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Error in CreateSubscription - no Subscription, Error {0}", new object[] { ex.ToString() });
				}
				throw;
			}
		}

		// Token: 0x060170FB RID: 94459 RVA: 0x008C9920 File Offset: 0x008C7B20
		public override void DeleteSubscription(Guid subID)
		{
			try
			{
				SPWorkflow currentWorkflow = this.hostServices.CurrentWorkflow;
				SPEventReceiverDefinition speventReceiverDefinition = currentWorkflow.EventReceivers[subID];
				SPWorkflowExternalDataExchangeService spworkflowExternalDataExchangeService = null;
				if (speventReceiverDefinition != null)
				{
					spworkflowExternalDataExchangeService = this.hostServices.m_services[speventReceiverDefinition.ContextType];
				}
				if (spworkflowExternalDataExchangeService != null)
				{
					spworkflowExternalDataExchangeService.DeleteSubscription(subID);
				}
				else
				{
					foreach (object obj in this.hostServices.m_services)
					{
						SPWorkflowExternalDataExchangeService spworkflowExternalDataExchangeService2 = (SPWorkflowExternalDataExchangeService)obj;
						try
						{
							spworkflowExternalDataExchangeService2.DeleteSubscription(subID);
						}
						catch (Exception ex)
						{
							if (!SPKillSwitch.IsActivated(SPWinOESubscriptionService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
							{
								ULS.SendExceptionTag(23454021U, ULSCat.msoulscat_WSS_Workflow, ex);
								ULS.SendTraceTag(895562348U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WorkflowService threw deleting subscription.");
							}
							else
							{
								ULS.SendTraceTag(23454022U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WorkflowService threw deleting subscription: {0}", new object[] { ex.Message });
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				if (!SPKillSwitch.IsActivated(SPWinOESubscriptionService.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(926049653U, ULSCat.msoulscat_WSS_Workflow, ex2);
				}
				else
				{
					ULS.SendTraceTag(23454023U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", new object[] { ex2.Message });
				}
				throw;
			}
		}

		// Token: 0x060170FC RID: 94460 RVA: 0x008C9AD8 File Offset: 0x008C7CD8
		internal static void CommitNewSubscription(Transaction txn, params object[] transData)
		{
			try
			{
				SPEventReceiverDefinition speventReceiverDefinition = transData[0] as SPEventReceiverDefinition;
				if (speventReceiverDefinition != null)
				{
					speventReceiverDefinition.Update();
				}
			}
			catch (Exception ex)
			{
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x060170FD RID: 94461 RVA: 0x008C9B18 File Offset: 0x008C7D18
		internal static void CommitNewSubscriptions(Transaction txn, IList<SPEventReceiverDefinition> erds)
		{
			try
			{
				if (erds != null && erds.Count != 0)
				{
					if (erds.Count == 1)
					{
						erds[0].Update();
					}
					else
					{
						using (SPSqlCommand sqlCommandToAddEventReceivers = SPEventReceiverDefinition.GetSqlCommandToAddEventReceivers(erds, erds[0].ParentWeb.Site.ContentDatabase.SupportsEventUrlUse))
						{
							using (SqlDataReader sqlDataReader = erds[0].ParentWeb.Site.SqlSession.ExecuteReader(sqlCommandToAddEventReceivers))
							{
								if (!sqlDataReader.Read() || sqlDataReader.GetInt32(0) != 0)
								{
									throw new ArgumentException();
								}
							}
							erds[0].InvalidateCache(false);
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x060170FE RID: 94462 RVA: 0x008C9C08 File Offset: 0x008C7E08
		internal static void CommitDeleteSubscription(Transaction txn, params object[] transData)
		{
			try
			{
				SPEventReceiverDefinition speventReceiverDefinition = transData[0] as SPEventReceiverDefinition;
				if (speventReceiverDefinition != null)
				{
					speventReceiverDefinition.Delete();
				}
			}
			catch (Exception ex)
			{
				SPWorkflowUtility.TraceChannelException(ex);
				txn.Rollback();
				throw;
			}
		}

		// Token: 0x0400EF6F RID: 61295
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		// Token: 0x0400EF70 RID: 61296
		private SPWinOeHostServices hostServices;
	}
}
