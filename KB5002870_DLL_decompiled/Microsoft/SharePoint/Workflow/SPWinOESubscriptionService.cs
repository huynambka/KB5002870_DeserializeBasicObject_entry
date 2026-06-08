using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Transactions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal sealed class SPWinOESubscriptionService : WorkflowSubscriptionService
{
	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

	private SPWinOeHostServices hostServices;

	internal SPWinOESubscriptionService(SPWinOeHostServices hostServices)
	{
		if (hostServices == null)
		{
			throw new ArgumentNullException();
		}
		this.hostServices = hostServices;
	}

	public override void CreateSubscription(MessageEventSubscription sub)
	{
		try
		{
			hostServices.m_services[sub.InterfaceType]?.CreateSubscription(sub);
		}
		catch (Exception ex)
		{
			if (sub != null)
			{
				ULS.SendTraceTag(926049652u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Error in CreateSubscription for SubscriptionId {0}, InterfaceType {1}, Method {2}, Error {3}", sub.SubscriptionId.ToString(), sub.InterfaceType.ToString(), sub.QueueName, ex.ToString());
			}
			else
			{
				ULS.SendTraceTag(4763908u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Error in CreateSubscription - no Subscription, Error {0}", ex.ToString());
			}
			throw;
		}
	}

	public override void DeleteSubscription(Guid subID)
	{
		try
		{
			SPWorkflow currentWorkflow = hostServices.CurrentWorkflow;
			SPEventReceiverDefinition sPEventReceiverDefinition = currentWorkflow.EventReceivers[subID];
			SPWorkflowExternalDataExchangeService sPWorkflowExternalDataExchangeService = null;
			if (sPEventReceiverDefinition != null)
			{
				sPWorkflowExternalDataExchangeService = hostServices.m_services[sPEventReceiverDefinition.ContextType];
			}
			if (sPWorkflowExternalDataExchangeService != null)
			{
				sPWorkflowExternalDataExchangeService.DeleteSubscription(subID);
				return;
			}
			foreach (SPWorkflowExternalDataExchangeService service in hostServices.m_services)
			{
				try
				{
					service.DeleteSubscription(subID);
				}
				catch (Exception ex)
				{
					if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
					{
						ULS.SendExceptionTag(23454021u, ULSCat.msoulscat_WSS_Workflow, ex);
						ULS.SendTraceTag(895562348u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WorkflowService threw deleting subscription.");
					}
					else
					{
						ULS.SendTraceTag(23454022u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WorkflowService threw deleting subscription: {0}", ex.Message);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(926049653u, ULSCat.msoulscat_WSS_Workflow, ex2);
			}
			else
			{
				ULS.SendTraceTag(23454023u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", ex2.Message);
			}
			throw;
		}
	}

	internal static void CommitNewSubscription(Transaction txn, params object[] transData)
	{
		try
		{
			if (transData[0] is SPEventReceiverDefinition sPEventReceiverDefinition)
			{
				sPEventReceiverDefinition.Update();
			}
		}
		catch (Exception e)
		{
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	internal static void CommitNewSubscriptions(Transaction txn, IList<SPEventReceiverDefinition> erds)
	{
		try
		{
			if (erds == null || erds.Count == 0)
			{
				return;
			}
			if (erds.Count == 1)
			{
				erds[0].Update();
				return;
			}
			using SPSqlCommand sPSqlCommand = SPEventReceiverDefinition.GetSqlCommandToAddEventReceivers(erds, erds[0].ParentWeb.Site.ContentDatabase.SupportsEventUrlUse);
			using (SqlDataReader sqlDataReader = erds[0].ParentWeb.Site.SqlSession.ExecuteReader(sPSqlCommand))
			{
				if (!sqlDataReader.Read() || sqlDataReader.GetInt32(0) != 0)
				{
					throw new ArgumentException();
				}
			}
			erds[0].InvalidateCache(isMigration: false);
		}
		catch (Exception e)
		{
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}

	internal static void CommitDeleteSubscription(Transaction txn, params object[] transData)
	{
		try
		{
			if (transData[0] is SPEventReceiverDefinition sPEventReceiverDefinition)
			{
				sPEventReceiverDefinition.Delete();
			}
		}
		catch (Exception e)
		{
			SPWorkflowUtility.TraceChannelException(e);
			txn.Rollback();
			throw;
		}
	}
}
