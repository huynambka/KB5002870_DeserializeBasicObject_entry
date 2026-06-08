using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.BusinessLayer.WebPartUpgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PWAPagesFeatureEventHandler : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2425888u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Legacy PWAPagesFeatureEventHandler: Entering feature installed. It's ok because the feature may installed from different code paths");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2425889u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "Legacy PWAPageFeatureEventHandler. This should never happen. The PWAPages feature should never be activated in the 14 code path");
		ULS.SendTraceTag(2425890u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, "Legacy PWAPageFeatureEventHandler. This should never happen. The PWAPages feature should never be activated in the 14 code path");
		DeactivateSelf(properties);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2425891u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Legacy PWAPageFeatureEventHandler. Deactivating the PWAPages feature from the 14 code path");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2425920u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Legacy PWAPageFeatureEventHandler. Uninstalling the feature from the 14 code path");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(2425921u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "Legacy PWAPageFeatureEventHandler. This should never happen. The PWAPages feature should never be upgraded in the 14 code path");
		DeactivateSelf(properties);
	}

	private void DeactivateSelf(SPFeatureReceiverProperties properties)
	{
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(2425922u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Legacy PWAPagesFeatureEventHandler: Cannot obtain web object.");
			return;
		}
		try
		{
			ULS.SendTraceTag(2425923u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Legacy PWAPageFeatureEventHandler. Deactivating the PWAPages feature beacuse it shouldn't be activated in this code path");
			val.Features.Remove(feature.DefinitionId, true);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(2425924u, ULSCat.msoulscat_PS_ProjectWebAccess, ex);
		}
	}
}
