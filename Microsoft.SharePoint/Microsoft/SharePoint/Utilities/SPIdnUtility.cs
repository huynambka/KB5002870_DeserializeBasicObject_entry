using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020038DB RID: 14555
	internal static class SPIdnUtility
	{
		// Token: 0x06021B6E RID: 138094 RVA: 0x00BBF144 File Offset: 0x00BBD344
		public static bool IsIDNFlightEnabled()
		{
			bool flag = false;
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IDN, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
			return flag;
		}
	}
}
