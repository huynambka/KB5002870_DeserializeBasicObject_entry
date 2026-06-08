using System;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPShareWithEveryoneFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2478092u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPShareWithEveryoneFeatureReceiver.FeatureActivated: Starting");
		if (!(properties.Feature.Parent is SPSite sPSite))
		{
			ULS.SendTraceTag(2478093u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Feature receiver properties did not have a site in scope");
			throw new SPException(SPResource.GetString("FeatureIsNotSiteScope"));
		}
		bool useClaimsAuthentication = sPSite.WebApplication.UseClaimsAuthentication;
		ULS.SendTraceTag(2478094u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Site URL = '{0}'; useClaimsAuthentication = '{1}'", sPSite.Url, useClaimsAuthentication);
		if (useClaimsAuthentication)
		{
			string versionedString = SPResource.GetVersionedString15(sPSite, sPSite.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue");
			EnsureClaimUser(sPSite, includeShareByEmailGuestUsers: true, versionedString);
			string displayName = SPResource.GetString(sPSite.RootWeb.UICulture, "AllUsersExceptExternalClaimValue");
			EnsureClaimUser(sPSite, includeShareByEmailGuestUsers: false, displayName);
		}
		else
		{
			string value = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
			string versionedString2 = SPResource.GetVersionedString15(sPSite, sPSite.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue");
			EnsureUser(sPSite, value, versionedString2);
		}
		ULS.SendTraceTag(2478095u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPShareWithEveryoneFeatureReceiver.FeatureActivated: Complete");
	}

	private static void EnsureClaimUser(SPSite site, bool includeShareByEmailGuestUsers, string displayName)
	{
		Uri context = new Uri(site.Url);
		SPClaimProviderOperationOptions mode = SPClaimProviderOperationOptions.None;
		string[] providerNames = null;
		SPAllUsersClaimArguments arguments = new SPAllUsersClaimArguments(context, authenticatedUsers: true, includeShareByEmailGuestUsers);
		SPClaim sPClaim = SPClaimProviderOperations.CreateClaim(context, mode, providerNames, arguments);
		if (sPClaim != null)
		{
			ULS.SendTraceTag(2478096u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Found a claim for includeShareByEmailGuestUsers = '{0}'.  Ensuring that the corresponding user has the correct display name.", includeShareByEmailGuestUsers);
			string logonName = SPClaimProviderManager.Local.EncodeClaim(sPClaim);
			EnsureUser(site, logonName, displayName);
		}
		else
		{
			ULS.SendTraceTag(2478097u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Did not find a claim for includeShareByEmailGuestUsers = '{0}'.  No corresponding user to create or modify.", includeShareByEmailGuestUsers);
		}
	}

	private static void EnsureUser(SPSite site, string logonName, string displayName)
	{
		SPWeb rootWeb = site.RootWeb;
		SPUser sPUser = null;
		try
		{
			sPUser = rootWeb.EnsureUser(logonName);
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(2478098u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Exception encountered calling EnsureUser with login name '{0}': {1}.", logonName, ex);
		}
		if (sPUser != null)
		{
			sPUser.Name = displayName;
			sPUser.Update();
			ULS.SendTraceTag(2478099u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Modified the display name of the user corresponding to login name '{0}'.", logonName);
		}
		else
		{
			ULS.SendTraceTag(2478100u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "EnsureUser did not return a user corresponding to login name '{0}'.", logonName);
		}
	}
}
