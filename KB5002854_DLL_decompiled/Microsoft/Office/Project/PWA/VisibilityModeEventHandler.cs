using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA;

public class VisibilityModeEventHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = VisibilityModeHelper.GetWeb(properties);
		if (web.Features[WSS.PWSManagedFeatureUid] != null)
		{
			throw new SPException("Cannot enable Visibility mode while Managed mode is enabled");
		}
		PSQuickLaunchHelper.AddQuickLaunchLink(properties);
		VisibilityModeHelper.UpdateProjectMode(web, isVisibility: true);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_005c: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = VisibilityModeHelper.GetWeb(properties);
		if (!VisibilityModeHelper.ValidateSwitchingAllowed(web, newModeIsManaged: true, out var message))
		{
			throw new SPException(message);
		}
		PSQuickLaunchHelper.RemoveQuickLaunchLink(properties);
		VisibilityModeHelper.UpdateProjectMode(web, isVisibility: false);
		try
		{
			VisibilityModeHelper.RemoveProjectServerWebPropertiesIfServiceIsGone(web);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(3551947u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "VisibilityMode-FeatureDeActivating: The Tasks list is no longer available to be updated on the Web [Url={0}].", web.Url);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (ex3.ErrorCode == -2130575312)
			{
				ULS.SendTraceTag(3551948u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "VisibilityMode-FeatureDeActivating: The Tasks list is no longer available to be updated on the Web [Url={0}].", web.Url);
				return;
			}
			ULS.SendTraceTag(3551949u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "VisibilityMode-FeatureDeActivating: Unexpected error is being bubbled up to caller on the Web [Url={0}], {1}", web.Url, ex3);
			throw;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		if (string.Equals(upgradeActionName, "Update Project Details Link"))
		{
			PSQuickLaunchHelper.UpdateLinks(properties);
		}
	}
}
