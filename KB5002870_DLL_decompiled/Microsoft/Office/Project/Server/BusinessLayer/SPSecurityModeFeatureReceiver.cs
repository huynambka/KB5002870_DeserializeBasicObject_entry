using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPSecurityModeFeatureReceiver : SPFeatureReceiver
{
	private static readonly Guid PwaSiteFeatureID = new Guid("697C64B9-3DFF-4981-9394-0A62632120EC");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(837283u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "SPSecurityModeFeatureReceiver: Entering FeatureActivated");
		SPWeb val = LookupSPWeb(properties);
		if (val != null)
		{
			if (val.Site.Features[PwaSiteFeatureID] == null)
			{
				ULS.SendTraceTag(6381667u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "SPSecurityModeFeatureReceiver: ProjectInstance not provisioned yet, will be handled by post provisioning.");
			}
			else
			{
				using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(val.Site.ID, val.Site.Zone);
				new Security(context).HandlePWAWebFeatureActivation(val);
			}
		}
		ULS.SendTraceTag(837312u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "SPSecurityModeFeatureReceiver: Leaving FeatureActivated");
	}

	private SPWeb LookupSPWeb(SPFeatureReceiverProperties properties)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)properties.Definition.Scope != 3)
		{
			ULS.SendTraceTag(837313u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "SPSecurityModeFeatureReceiver: Feature definition scope was unexpected: {0}", properties.Definition.Scope);
			return null;
		}
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(837314u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "SPSecurityModeFeatureReceiver: Cannot obtain web object.");
			return null;
		}
		return val;
	}
}
