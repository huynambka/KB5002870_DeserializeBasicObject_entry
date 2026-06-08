using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200002D RID: 45
	internal class DarkDeployment_FeatureRequest : SPSimpleUsageEvent
	{
		// Token: 0x06000296 RID: 662 RVA: 0x0007347D File Offset: 0x0007167D
		public DarkDeployment_FeatureRequest(string pFeatureName, string pReturnedValue)
		{
			this.FeatureName = pFeatureName;
			this.ReturnedValue = pReturnedValue;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00073493 File Offset: 0x00071693
		internal DarkDeployment_FeatureRequest()
		{
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0007349C File Offset: 0x0007169C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "FeatureName", this.FeatureName },
					{ "ReturnedValue", this.ReturnedValue }
				};
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000734D2 File Offset: 0x000716D2
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("DarkDeployment_FeatureRequest", this.PropertyDictionary);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000734E4 File Offset: 0x000716E4
		public static void WriteLog(string pFeatureName, string pReturnedValue)
		{
			SPSimpleUsageEventLog.WriteLog("DarkDeployment_FeatureRequest", new Dictionary<string, object>
			{
				{ "FeatureName", pFeatureName },
				{ "ReturnedValue", pReturnedValue }
			});
		}

		// Token: 0x0400006A RID: 106
		internal string FeatureName;

		// Token: 0x0400006B RID: 107
		internal string ReturnedValue;
	}
}
