using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033C4 RID: 13252
	internal class QuotaDataPoint : BaseTelemetryDataPoint
	{
		// Token: 0x17009FFC RID: 40956
		// (get) Token: 0x0601F02D RID: 127021 RVA: 0x00AAD2C0 File Offset: 0x00AAB4C0
		protected override string DataPointName
		{
			get
			{
				return "QuotaTelemetry";
			}
		}

		// Token: 0x0601F02F RID: 127023 RVA: 0x00AAD2CF File Offset: 0x00AAB4CF
		public void AddDataPoints(QuotaDataPoint.Key DataPointKey, string DataPointValue)
		{
			this.AddDataPoints(DataPointKey.ToString(), DataPointValue);
		}

		// Token: 0x0601F030 RID: 127024 RVA: 0x00AAD300 File Offset: 0x00AAB500
		public void AddDataPoints(Dictionary<QuotaDataPoint.Key, string> DataPoints)
		{
			this.m_BaseDataPoints = DataPoints.ToDictionary<KeyValuePair<QuotaDataPoint.Key, string>, string, string>((KeyValuePair<QuotaDataPoint.Key, string> k) => k.Key.ToString(), (KeyValuePair<QuotaDataPoint.Key, string> k) => k.Value);
		}

		// Token: 0x0601F031 RID: 127025 RVA: 0x00AAD354 File Offset: 0x00AAB554
		public override void WriteDataPointToLog()
		{
			string text = this.BuildTelemetryLogEntry();
			ULS.SendTraceTag(4485205U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text);
		}

		// Token: 0x020033C5 RID: 13253
		public enum Key
		{
			// Token: 0x04019900 RID: 104704
			UserName,
			// Token: 0x04019901 RID: 104705
			ListID,
			// Token: 0x04019902 RID: 104706
			QuotaState
		}
	}
}
