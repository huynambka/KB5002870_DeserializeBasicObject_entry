using System;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x0200375A RID: 14170
	internal struct ThrottleConfigValues
	{
		// Token: 0x06020D1F RID: 134431 RVA: 0x00B5DC3C File Offset: 0x00B5BE3C
		public ThrottleConfigValues(int maxValue, int defaultValue, bool enabled, Guid proxyId)
		{
			this.Max = maxValue;
			this.Default = defaultValue;
			this.Enabled = enabled;
			this.ProxyId = proxyId;
		}

		// Token: 0x0401AADD RID: 109277
		public int Max;

		// Token: 0x0401AADE RID: 109278
		public int Default;

		// Token: 0x0401AADF RID: 109279
		public bool Enabled;

		// Token: 0x0401AAE0 RID: 109280
		public Guid ProxyId;
	}
}
