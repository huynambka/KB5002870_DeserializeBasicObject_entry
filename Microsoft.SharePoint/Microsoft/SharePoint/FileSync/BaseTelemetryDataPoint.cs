using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033C3 RID: 13251
	internal abstract class BaseTelemetryDataPoint : ISyncTelementry
	{
		// Token: 0x17009FFB RID: 40955
		// (get) Token: 0x0601F026 RID: 127014
		protected abstract string DataPointName { get; }

		// Token: 0x0601F027 RID: 127015 RVA: 0x00AAD1C2 File Offset: 0x00AAB3C2
		protected virtual void AddDataPoints(Dictionary<string, string> DataPoints)
		{
			this.m_BaseDataPoints = DataPoints;
		}

		// Token: 0x0601F028 RID: 127016 RVA: 0x00AAD1CB File Offset: 0x00AAB3CB
		protected virtual void AddDataPoints(string DataPointKey, string DataPointValue)
		{
			if (this.m_BaseDataPoints == null)
			{
				this.m_BaseDataPoints = new Dictionary<string, string>();
			}
			this.m_BaseDataPoints[DataPointKey] = DataPointValue;
		}

		// Token: 0x0601F029 RID: 127017 RVA: 0x00AAD1ED File Offset: 0x00AAB3ED
		public virtual string UserName()
		{
			return TelemetryHelper.UserName();
		}

		// Token: 0x0601F02A RID: 127018
		public abstract void WriteDataPointToLog();

		// Token: 0x0601F02B RID: 127019 RVA: 0x00AAD1F4 File Offset: 0x00AAB3F4
		protected virtual string BuildTelemetryLogEntry()
		{
			string text = this.DataPointName + ":";
			List<string> list = this.m_BaseDataPoints.Keys.ToList<string>();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text);
			foreach (string text2 in list)
			{
				stringBuilder.Append("[");
				stringBuilder.Append(text2.ToString());
				stringBuilder.Append(":");
				stringBuilder.Append(this.m_BaseDataPoints[text2]);
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040198F9 RID: 104697
		protected const string DataPointBeginDelimitor = "[";

		// Token: 0x040198FA RID: 104698
		protected const string DataPointEndDelimitor = "]";

		// Token: 0x040198FB RID: 104699
		protected const string ValueDelimitor = ":";

		// Token: 0x040198FC RID: 104700
		protected Dictionary<string, string> m_BaseDataPoints;
	}
}
