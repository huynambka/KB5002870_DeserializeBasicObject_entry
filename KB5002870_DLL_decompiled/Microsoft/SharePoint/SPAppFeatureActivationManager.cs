using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal static class SPAppFeatureActivationManager
{
	internal static void EnsureAppFeatureStatus(SPWeb web, bool fForce, out bool fromRevokedApp, SPFeatureDefinition definition)
	{
		fromRevokedApp = false;
		if (web == null || !(null != definition))
		{
			return;
		}
		SPAppInstance sPAppInstance = null;
		try
		{
			SPFeatureDefinitionContext sPFeatureDefinitionContext = definition.SPFeatureDefinitionContext;
			if (sPFeatureDefinitionContext is SPUserCodeFeatureDefinitionContext { AppInstanceId: var appInstanceId } && appInstanceId.HasValue)
			{
				sPAppInstance = web.GetAppInstanceById(appInstanceId.Value);
			}
		}
		catch (Exception)
		{
		}
		if (sPAppInstance != null && (sPAppInstance.Status == SPAppInstanceStatus.Disabling || sPAppInstance.Status == SPAppInstanceStatus.Disabled))
		{
			fromRevokedApp = true;
			ULS.SendTraceTag(2372623u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Can not activate feature {0} (ID: {1}) defined in the app {2}(ID: {3}) that has been revoked", definition.DisplayName, definition.Id, sPAppInstance.Title, sPAppInstance.Id));
			if (!fForce)
			{
				throw new SPException(SPResource.GetString("CannotActivateFeatureInKilledApp", definition.DisplayName, definition.Id, sPAppInstance.Title, sPAppInstance.Id));
			}
		}
	}
}
