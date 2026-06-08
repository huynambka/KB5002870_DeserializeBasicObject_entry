using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013AE RID: 5038
	internal class SPExternalEmailHandler : SPEmailHandler
	{
		// Token: 0x0600C963 RID: 51555 RVA: 0x00507CF1 File Offset: 0x00505EF1
		public SPExternalEmailHandler(SPList list)
		{
			this.m_List = list;
		}

		// Token: 0x0600C964 RID: 51556 RVA: 0x00507D00 File Offset: 0x00505F00
		public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
		{
			int num = 0;
			foreach (object obj in this.m_List.EventReceivers)
			{
				SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
				if (speventReceiverDefinition.Type == SPEventReceiverType.EmailReceived)
				{
					if (string.IsNullOrEmpty(speventReceiverDefinition.Url))
					{
						num++;
					}
					else
					{
						ULS.SendTraceTag(2159307U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Failed to invoke EmailReceived event receiver: {0}. Remote Event Receivers are not supported for this type of Event.", new object[] { speventReceiverDefinition.Name });
					}
				}
			}
			int num2 = 0;
			object[,] array = new object[SPEventManager.EventReceiverObjectSize, num];
			foreach (object obj2 in this.m_List.EventReceivers)
			{
				SPEventReceiverDefinition speventReceiverDefinition2 = (SPEventReceiverDefinition)obj2;
				if (speventReceiverDefinition2.Type == SPEventReceiverType.EmailReceived && string.IsNullOrEmpty(speventReceiverDefinition2.Url))
				{
					SPEventManager.SetReceiverInfo(array, num2, speventReceiverDefinition2);
					num2++;
				}
			}
			SPEventManager.RunEventReceiver runEventReceiver = new SPEventManager.RunEventReceiver(SPEventManager.RunEmailEventReceiverHelper);
			SPEventManager.InvokeEventReceivers<SPEmailEventReceiver>(SPRemoteEventReceiverCallType.TwoWay, null, Guid.Empty, runEventReceiver, null, array, new SPEmailEventProperties(this.m_List, message), false, SPEventReceiverOperationsType.Generic);
			return SPEmailHandlerResult.DeleteMessageNow;
		}

		// Token: 0x0600C965 RID: 51557 RVA: 0x00507E5C File Offset: 0x0050605C
		public override void EnsureFields()
		{
		}

		// Token: 0x0600C966 RID: 51558 RVA: 0x00507E5E File Offset: 0x0050605E
		public override void FinishBatch()
		{
		}

		// Token: 0x0600C967 RID: 51559 RVA: 0x00507E60 File Offset: 0x00506060
		public override void LogSuccess()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLECUSTOM);
		}

		// Token: 0x0600C968 RID: 51560 RVA: 0x00507E6C File Offset: 0x0050606C
		public override void LogFailure()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNCUSTOM);
		}

		// Token: 0x04008220 RID: 33312
		private SPList m_List;
	}
}
