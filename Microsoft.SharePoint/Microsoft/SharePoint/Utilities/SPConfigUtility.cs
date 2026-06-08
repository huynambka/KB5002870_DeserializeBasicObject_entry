using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FA7 RID: 8103
	internal static class SPConfigUtility
	{
		// Token: 0x06013FB9 RID: 81849 RVA: 0x007BB3CC File Offset: 0x007B95CC
		internal static bool GetIsSPO(bool defaultValue)
		{
			bool flag = defaultValue;
			try
			{
				flag = SPFarm.IsSPO;
			}
			catch (Exception ex)
			{
				SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185433U), TraceSeverity.Unexpected, "Exception loading flag status. Exception: '{0}'.", new object[] { ex });
				flag = defaultValue;
			}
			SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185434U), TraceSeverity.Verbose, "GetIsSPO returning '{0}'.", new object[] { flag });
			return flag;
		}

		// Token: 0x06013FBA RID: 81850 RVA: 0x007BB444 File Offset: 0x007B9644
		internal static bool IsCodeEnabled(ExpFeatureId feature, SPConfigUtility.FlightEnvironment envSupported)
		{
			bool flag;
			if (SPConfigUtility.FlightEnvironment.SPOOnly == envSupported)
			{
				if (SPConfigUtility.GetIsSPO(true))
				{
					flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(feature);
					SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185435U), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}', isSPO is 'true', Flight enabled is '{3}'.", new object[] { flag, feature, envSupported, flag });
				}
				else
				{
					flag = false;
					SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185436U), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',isSPO is 'false'", new object[] { flag, feature, envSupported });
				}
			}
			else if (SPConfigUtility.FlightEnvironment.OnPremOnly == envSupported)
			{
				if (SPConfigUtility.GetIsSPO(false))
				{
					flag = false;
					SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185437U), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',isSPO is 'true'", new object[] { flag, feature, envSupported });
				}
				else
				{
					flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(feature);
					SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185438U), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',isSPO is 'false',Flight enabled is '{3}'.", new object[] { flag, feature, envSupported, flag });
				}
			}
			else if (SPConfigUtility.FlightEnvironment.OnPremAndSPO == envSupported)
			{
				flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(feature);
				SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185439U), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',Flight enabled is '{3}'.", new object[] { flag, feature, envSupported, flag });
			}
			else
			{
				flag = false;
				SPConfigUtility.LogTraceTag(TaggingUtilities.ReserveTag(8185440U), TraceSeverity.Unexpected, "IsCodeEnabled returning 'false'. Invalid argument for envSupported: '{0}'.", new object[] { envSupported });
			}
			return flag;
		}

		// Token: 0x06013FBB RID: 81851 RVA: 0x007BB618 File Offset: 0x007B9818
		private static ULSCat GetTraceCategory()
		{
			return ULSCat.msoulscat_WSS_Configuration;
		}

		// Token: 0x06013FBC RID: 81852 RVA: 0x007BB62C File Offset: 0x007B982C
		private static void LogTraceTag(uint tag, TraceSeverity severity, string message, params object[] values)
		{
			ULS.SendTraceTag(tag, SPConfigUtility.GetTraceCategory(), SPDiagnosticsService.TraceSeverityToULSTraceSeverity(severity), message, values);
		}

		// Token: 0x02001FA8 RID: 8104
		internal enum FlightEnvironment
		{
			// Token: 0x0400D177 RID: 53623
			SPOOnly = 1,
			// Token: 0x0400D178 RID: 53624
			OnPremOnly,
			// Token: 0x0400D179 RID: 53625
			OnPremAndSPO
		}
	}
}
