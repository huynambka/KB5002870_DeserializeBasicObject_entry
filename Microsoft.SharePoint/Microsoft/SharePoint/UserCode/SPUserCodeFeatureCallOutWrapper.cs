using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F5E RID: 8030
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPUserCodeFeatureCallOutWrapper : SPUserCodeRemoteExecutionWrapper
	{
		// Token: 0x06013DB1 RID: 81329 RVA: 0x007B1404 File Offset: 0x007AF604
		internal override object ExecuteInternal(object userCodeObject, SPUserCodeRemoteExecutionContext context)
		{
			SPFeatureReceiver spfeatureReceiver = userCodeObject as SPFeatureReceiver;
			Verify.NotNullTag(1717908596U, ULSCat.msoulscat_WSS_UserCode, spfeatureReceiver, "argument1 should be SPFeatureReceiver", new object[0]);
			SPUserCodeFeatureCallOutContext spuserCodeFeatureCallOutContext = context as SPUserCodeFeatureCallOutContext;
			Verify.NotNullTag(1717908597U, ULSCat.msoulscat_WSS_UserCode, spuserCodeFeatureCallOutContext, "argument2 should be SPUserCodeFeatureCallOutContext", new object[0]);
			using (SPFeatureReceiverProperties spfeatureReceiverProperties = new SPFeatureReceiverProperties())
			{
				spfeatureReceiverProperties.SetUserCodeSiteId(spuserCodeFeatureCallOutContext.SiteId);
				SPWeb spweb = null;
				if (spuserCodeFeatureCallOutContext.FeatureScope == SPFeatureScope.Web)
				{
					if (spuserCodeFeatureCallOutContext.WebId != Guid.Empty)
					{
						spweb = spfeatureReceiverProperties.UserCodeSite.OpenWeb(spuserCodeFeatureCallOutContext.WebId);
					}
					else
					{
						spweb = spfeatureReceiverProperties.UserCodeSite.OpenWeb();
					}
				}
				SPFeature spfeature = new SPFeature(spuserCodeFeatureCallOutContext.FeatureScope, (spuserCodeFeatureCallOutContext.FeatureScope == SPFeatureScope.Site) ? spfeatureReceiverProperties.UserCodeSite : null, spweb, spuserCodeFeatureCallOutContext.FeatureId, context.SolutionId, SPFeatureFlags.SiteDeployedSolution);
				if (spuserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureInstalled || spuserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureUninstalling)
				{
					spfeatureReceiverProperties.Definition = spfeature.Definition;
				}
				else
				{
					spfeatureReceiverProperties.SetFeature(spfeature);
				}
				if (spuserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureInstalled)
				{
					spfeatureReceiver.FeatureInstalled(spfeatureReceiverProperties);
				}
				else if (spuserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureUninstalling)
				{
					spfeatureReceiver.FeatureUninstalling(spfeatureReceiverProperties);
				}
				else if (spuserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureActivated)
				{
					spfeatureReceiver.FeatureActivated(spfeatureReceiverProperties);
				}
				else if (spuserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureDeactivating)
				{
					spfeatureReceiver.FeatureDeactivating(spfeatureReceiverProperties);
				}
				else if (spuserCodeFeatureCallOutContext.Operation == SPFeatureCallOutOperation.FeatureUpgrading)
				{
					spfeatureReceiver.FeatureUpgrading(spfeatureReceiverProperties, spuserCodeFeatureCallOutContext.CustomActionName, spuserCodeFeatureCallOutContext.GetParameters());
				}
			}
			return null;
		}
	}
}
