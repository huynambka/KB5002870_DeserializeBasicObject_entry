using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPExternalEmailHandler : SPEmailHandler
{
	private SPList m_List;

	public SPExternalEmailHandler(SPList list)
	{
		m_List = list;
	}

	public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
	{
		int num = 0;
		foreach (SPEventReceiverDefinition eventReceiver in m_List.EventReceivers)
		{
			if (eventReceiver.Type == SPEventReceiverType.EmailReceived)
			{
				if (string.IsNullOrEmpty(eventReceiver.Url))
				{
					num++;
					continue;
				}
				ULS.SendTraceTag(2159307u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Failed to invoke EmailReceived event receiver: {0}. Remote Event Receivers are not supported for this type of Event.", eventReceiver.Name);
			}
		}
		int num2 = 0;
		object[,] receivers = new object[SPEventManager.EventReceiverObjectSize, num];
		foreach (SPEventReceiverDefinition eventReceiver2 in m_List.EventReceivers)
		{
			if (eventReceiver2.Type == SPEventReceiverType.EmailReceived && string.IsNullOrEmpty(eventReceiver2.Url))
			{
				SPEventManager.SetReceiverInfo(receivers, num2, eventReceiver2);
				num2++;
			}
		}
		SPEventManager.RunEventReceiver runEventReceiver = SPEventManager.RunEmailEventReceiverHelper;
		SPEventManager.InvokeEventReceivers<SPEmailEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, (SPUserToken)null, Guid.Empty, runEventReceiver, (SPEventManager.RunRemoteEventReceiver)null, (object)receivers, (object)new SPEmailEventProperties(m_List, message), checkCancel: false, SPEventReceiverOperationsType.Generic);
		return SPEmailHandlerResult.DeleteMessageNow;
	}

	public override void EnsureFields()
	{
	}

	public override void FinishBatch()
	{
	}

	public override void LogSuccess()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLECUSTOM);
	}

	public override void LogFailure()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNCUSTOM);
	}
}
