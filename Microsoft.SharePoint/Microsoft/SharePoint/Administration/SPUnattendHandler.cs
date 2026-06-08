using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A50 RID: 2640
	internal abstract class SPUnattendHandler
	{
		// Token: 0x06006E30 RID: 28208 RVA: 0x00338EA0 File Offset: 0x003370A0
		protected bool HasInitializationSettingsValue(SPFarmInitializationSettings settings, string key, string expectValue)
		{
			string text;
			return settings.IsEnabled && !string.IsNullOrEmpty(key) && settings.TryGetValue(key, out text) && expectValue.Equals(text, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06006E31 RID: 28209 RVA: 0x00338ED2 File Offset: 0x003370D2
		protected bool TryGetInitializationSettingValue(SPFarmInitializationSettings settings, string key, out string value)
		{
			value = null;
			return settings.IsEnabled && !string.IsNullOrEmpty(key) && settings.TryGetValue(key, out value);
		}

		// Token: 0x17001F35 RID: 7989
		// (get) Token: 0x06006E32 RID: 28210
		public abstract string ExpectKey { get; }

		// Token: 0x17001F36 RID: 7990
		// (get) Token: 0x06006E33 RID: 28211
		public abstract string ExpectValue { get; }

		// Token: 0x06006E34 RID: 28212 RVA: 0x00338EF1 File Offset: 0x003370F1
		public virtual bool ShouldRun(SPFarmInitializationSettings settings)
		{
			return this.HasInitializationSettingsValue(settings, this.ExpectKey, this.ExpectValue);
		}
	}
}
