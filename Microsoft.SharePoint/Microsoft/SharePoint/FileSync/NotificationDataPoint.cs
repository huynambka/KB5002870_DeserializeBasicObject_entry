using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033C6 RID: 13254
	internal class NotificationDataPoint : BaseTelemetryDataPoint
	{
		// Token: 0x17009FFD RID: 40957
		// (get) Token: 0x0601F034 RID: 127028 RVA: 0x00AAD37A File Offset: 0x00AAB57A
		protected override string DataPointName
		{
			get
			{
				return "NotificationTelemetry";
			}
		}

		// Token: 0x0601F036 RID: 127030 RVA: 0x00AAD389 File Offset: 0x00AAB589
		public void AddDataPoints(NotificationDataPoint.Key DataPointKey, string DataPointValue)
		{
			this.AddDataPoints(DataPointKey.ToString(), DataPointValue);
		}

		// Token: 0x0601F037 RID: 127031 RVA: 0x00AAD3BC File Offset: 0x00AAB5BC
		public void AddDataPoints(Dictionary<NotificationDataPoint.Key, string> DataPoints)
		{
			this.m_BaseDataPoints = DataPoints.ToDictionary<KeyValuePair<NotificationDataPoint.Key, string>, string, string>((KeyValuePair<NotificationDataPoint.Key, string> k) => k.Key.ToString(), (KeyValuePair<NotificationDataPoint.Key, string> k) => k.Value);
		}

		// Token: 0x0601F038 RID: 127032 RVA: 0x00AAD410 File Offset: 0x00AAB610
		public override void WriteDataPointToLog()
		{
			string text = this.BuildTelemetryLogEntry();
			ULS.SendTraceTag(4777282U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text);
		}

		// Token: 0x020033C7 RID: 13255
		public enum NotificationOperation
		{
			// Token: 0x04019906 RID: 104710
			Subscribe,
			// Token: 0x04019907 RID: 104711
			UnSubscribe,
			// Token: 0x04019908 RID: 104712
			GetSubscription
		}

		// Token: 0x020033C8 RID: 13256
		public enum Key
		{
			// Token: 0x0401990A RID: 104714
			UserName,
			// Token: 0x0401990B RID: 104715
			ListID,
			// Token: 0x0401990C RID: 104716
			SubscriptionID,
			// Token: 0x0401990D RID: 104717
			NotificationOp,
			// Token: 0x0401990E RID: 104718
			ScenarioType,
			// Token: 0x0401990F RID: 104719
			ChannelUri,
			// Token: 0x04019910 RID: 104720
			StartTime,
			// Token: 0x04019911 RID: 104721
			ExpiryTime
		}
	}
}
