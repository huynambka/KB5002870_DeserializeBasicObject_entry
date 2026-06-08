using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class SPClaimProviderFeatureReceiver : SPFeatureReceiver
{
	public abstract string ClaimProviderAssembly { get; }

	public abstract string ClaimProviderType { get; }

	public abstract string ClaimProviderDisplayName { get; }

	public abstract string ClaimProviderDescription { get; }

	public virtual bool ClaimProviderEnabled => true;

	public virtual bool ClaimProviderUsedByDefault => true;

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1647458354u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Registering Claim Provider '{0}'", ClaimProviderDisplayName);
		SPClaimProviderManager manager = GetManager();
		try
		{
			SPClaimProviderDefinition definition = GetDefinition();
			definition.IsEnabled = ClaimProviderEnabled;
			definition.IsUsedByDefault = ClaimProviderUsedByDefault;
			manager.AddClaimProvider(definition);
			manager.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1647458355u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error registering Claim Provider '{0}', exception: {1}.", ClaimProviderDisplayName, ex);
			throw;
		}
		ULS.SendTraceTag(1647458356u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done registering Claim Provider '{0}'", ClaimProviderDisplayName);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		SPClaimProviderDefinition definition = GetDefinition();
		definition.IsEnabled = true;
		RemoveClaimProvider(definition.ClaimProvider.Name);
	}

	protected void RemoveClaimProvider(string claimProviderName)
	{
		if (claimProviderName == null)
		{
			throw new ArgumentNullException("claimProviderName");
		}
		if (string.IsNullOrEmpty(claimProviderName))
		{
			throw new ArgumentException("claimProviderName");
		}
		ULS.SendTraceTag(1647458357u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Removing Claim Provider '{0}'", claimProviderName);
		SPClaimProviderManager manager = GetManager();
		if (manager.DoesClaimProviderExist(claimProviderName))
		{
			manager.DeleteClaimProvider(claimProviderName);
			manager.Update();
		}
		ULS.SendTraceTag(1647458358u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Done removing Claim Provider '{0}'", claimProviderName);
	}

	private SPClaimProviderDefinition GetDefinition()
	{
		return new SPClaimProviderDefinition(ClaimProviderDisplayName, ClaimProviderDescription, ClaimProviderAssembly, ClaimProviderType);
	}

	private static SPClaimProviderManager GetManager()
	{
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		if (null == local)
		{
			ULS.SendTraceTag(1647458360u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProviderManager not provisioned.");
			throw new InvalidOperationException();
		}
		return local;
	}
}
