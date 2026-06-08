using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class SPClaimHierarchyProviderFeatureReceiver : SPFeatureReceiver
{
	public abstract string ClaimHierarchyProviderAssembly { get; }

	public abstract string ClaimHierarchyProviderType { get; }

	public abstract string ClaimHierarchyProviderDisplayName { get; }

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1701148465u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Registering Claim Hierarchy Provider '{0}'", ClaimHierarchyProviderDisplayName);
		try
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			local.UpdateClaimHierarchyProviderInfo(ClaimHierarchyProviderAssembly, ClaimHierarchyProviderType);
			local.Update();
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1701148466u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error registering Claim Hierarchy Provider '{0}', exception {1}.", ClaimHierarchyProviderDisplayName, ex);
			throw;
		}
		ULS.SendTraceTag(1701148467u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done registering Claim Hierarchy Provider '{0}'", ClaimHierarchyProviderDisplayName);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1701148468u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Clearing Claim Hierarchy Provider '{0}'", ClaimHierarchyProviderDisplayName);
		try
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			local.ResetClaimHierarchyProvider();
			local.Update();
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1701148469u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error clearing Claim Hierarchy Provider '{0}', exception {1}.", ClaimHierarchyProviderDisplayName, ex);
		}
		ULS.SendTraceTag(1701148470u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done clearing Claim Hierarchy Provider '{0}'", ClaimHierarchyProviderDisplayName);
	}
}
