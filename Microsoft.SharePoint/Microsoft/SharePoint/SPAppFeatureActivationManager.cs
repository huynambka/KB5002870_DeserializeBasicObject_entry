using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001263 RID: 4707
	internal static class SPAppFeatureActivationManager
	{
		// Token: 0x0600BA91 RID: 47761 RVA: 0x004BC1E4 File Offset: 0x004BA3E4
		internal static void EnsureAppFeatureStatus(SPWeb web, bool fForce, out bool fromRevokedApp, SPFeatureDefinition definition)
		{
			fromRevokedApp = false;
			if (web != null && null != definition)
			{
				SPAppInstance spappInstance = null;
				try
				{
					SPFeatureDefinitionContext spfeatureDefinitionContext = definition.SPFeatureDefinitionContext;
					SPUserCodeFeatureDefinitionContext spuserCodeFeatureDefinitionContext = spfeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
					if (spuserCodeFeatureDefinitionContext != null)
					{
						Guid? appInstanceId = spuserCodeFeatureDefinitionContext.AppInstanceId;
						if (appInstanceId != null)
						{
							spappInstance = web.GetAppInstanceById(appInstanceId.Value);
						}
					}
				}
				catch (Exception)
				{
				}
				if (spappInstance != null && (spappInstance.Status == SPAppInstanceStatus.Disabling || spappInstance.Status == SPAppInstanceStatus.Disabled))
				{
					fromRevokedApp = true;
					ULS.SendTraceTag(2372623U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Can not activate feature {0} (ID: {1}) defined in the app {2}(ID: {3}) that has been revoked", new object[] { definition.DisplayName, definition.Id, spappInstance.Title, spappInstance.Id }) });
					if (!fForce)
					{
						throw new SPException(SPResource.GetString("CannotActivateFeatureInKilledApp", new object[] { definition.DisplayName, definition.Id, spappInstance.Title, spappInstance.Id }));
					}
				}
			}
		}
	}
}
