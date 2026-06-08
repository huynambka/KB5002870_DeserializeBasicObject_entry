using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUserCodeFeatureCallOutWrapper : SPUserCodeRemoteExecutionWrapper
{
	internal override object ExecuteInternal(object userCodeObject, SPUserCodeRemoteExecutionContext context)
	{
		SPFeatureReceiver sPFeatureReceiver = userCodeObject as SPFeatureReceiver;
		Verify.NotNullTag(1717908596u, ULSCat.msoulscat_WSS_UserCode, sPFeatureReceiver, "argument1 should be SPFeatureReceiver");
		SPUserCodeFeatureCallOutContext sPUserCodeFeatureCallOutContext = context as SPUserCodeFeatureCallOutContext;
		Verify.NotNullTag(1717908597u, ULSCat.msoulscat_WSS_UserCode, sPUserCodeFeatureCallOutContext, "argument2 should be SPUserCodeFeatureCallOutContext");
		using (SPFeatureReceiverProperties sPFeatureReceiverProperties = new SPFeatureReceiverProperties())
		{
			sPFeatureReceiverProperties.SetUserCodeSiteId(sPUserCodeFeatureCallOutContext.SiteId);
			SPWeb webScope = null;
			if (sPUserCodeFeatureCallOutContext.FeatureScope == SPFeatureScope.Web)
			{
				webScope = ((!(sPUserCodeFeatureCallOutContext.WebId != Guid.Empty)) ? sPFeatureReceiverProperties.UserCodeSite.OpenWeb() : sPFeatureReceiverProperties.UserCodeSite.OpenWeb(sPUserCodeFeatureCallOutContext.WebId));
			}
			SPFeature sPFeature = new SPFeature(sPUserCodeFeatureCallOutContext.FeatureScope, (sPUserCodeFeatureCallOutContext.FeatureScope == SPFeatureScope.Site) ? sPFeatureReceiverProperties.UserCodeSite : null, webScope, sPUserCodeFeatureCallOutContext.FeatureId, context.SolutionId, SPFeatureFlags.SiteDeployedSolution);
			if (sPUserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureInstalled || sPUserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureUninstalling)
			{
				sPFeatureReceiverProperties.Definition = sPFeature.Definition;
			}
			else
			{
				sPFeatureReceiverProperties.SetFeature(sPFeature);
			}
			if (sPUserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureInstalled)
			{
				sPFeatureReceiver.FeatureInstalled(sPFeatureReceiverProperties);
			}
			else if (sPUserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureUninstalling)
			{
				sPFeatureReceiver.FeatureUninstalling(sPFeatureReceiverProperties);
			}
			else if (sPUserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureActivated)
			{
				sPFeatureReceiver.FeatureActivated(sPFeatureReceiverProperties);
			}
			else if (sPUserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureDeactivating)
			{
				sPFeatureReceiver.FeatureDeactivating(sPFeatureReceiverProperties);
			}
			else if (sPUserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureUpgrading)
			{
				sPFeatureReceiver.FeatureUpgrading(sPFeatureReceiverProperties, sPUserCodeFeatureCallOutContext.CustomActionName, sPUserCodeFeatureCallOutContext.GetParameters());
			}
		}
		return null;
	}
}
