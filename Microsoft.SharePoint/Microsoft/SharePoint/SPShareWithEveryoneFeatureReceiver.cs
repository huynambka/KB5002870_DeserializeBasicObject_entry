using System;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x0200164A RID: 5706
	internal sealed class SPShareWithEveryoneFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600E832 RID: 59442 RVA: 0x005B1214 File Offset: 0x005AF414
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(2478092U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPShareWithEveryoneFeatureReceiver.FeatureActivated: Starting");
			SPSite spsite = properties.Feature.Parent as SPSite;
			if (spsite == null)
			{
				ULS.SendTraceTag(2478093U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Feature receiver properties did not have a site in scope");
				throw new SPException(SPResource.GetString("FeatureIsNotSiteScope", new object[0]));
			}
			bool useClaimsAuthentication = spsite.WebApplication.UseClaimsAuthentication;
			ULS.SendTraceTag(2478094U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Site URL = '{0}'; useClaimsAuthentication = '{1}'", new object[] { spsite.Url, useClaimsAuthentication });
			if (useClaimsAuthentication)
			{
				string versionedString = SPResource.GetVersionedString15(spsite, spsite.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue", new object[0]);
				SPShareWithEveryoneFeatureReceiver.EnsureClaimUser(spsite, true, versionedString);
				string @string = SPResource.GetString(spsite.RootWeb.UICulture, "AllUsersExceptExternalClaimValue", new object[0]);
				SPShareWithEveryoneFeatureReceiver.EnsureClaimUser(spsite, false, @string);
			}
			else
			{
				string value = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
				string versionedString2 = SPResource.GetVersionedString15(spsite, spsite.RootWeb.UICulture, "AllUsersAuthenticatedClaimValue", new object[0]);
				SPShareWithEveryoneFeatureReceiver.EnsureUser(spsite, value, versionedString2);
			}
			ULS.SendTraceTag(2478095U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPShareWithEveryoneFeatureReceiver.FeatureActivated: Complete");
		}

		// Token: 0x0600E833 RID: 59443 RVA: 0x005B1364 File Offset: 0x005AF564
		private static void EnsureClaimUser(SPSite site, bool includeShareByEmailGuestUsers, string displayName)
		{
			Uri uri = new Uri(site.Url);
			SPClaimProviderOperationOptions spclaimProviderOperationOptions = SPClaimProviderOperationOptions.None;
			string[] array = null;
			SPAllUsersClaimArguments spallUsersClaimArguments = new SPAllUsersClaimArguments(uri, true, includeShareByEmailGuestUsers);
			SPClaim spclaim = SPClaimProviderOperations.CreateClaim(uri, spclaimProviderOperationOptions, array, spallUsersClaimArguments);
			if (spclaim != null)
			{
				ULS.SendTraceTag(2478096U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Found a claim for includeShareByEmailGuestUsers = '{0}'.  Ensuring that the corresponding user has the correct display name.", new object[] { includeShareByEmailGuestUsers });
				string text = SPClaimProviderManager.Local.EncodeClaim(spclaim);
				SPShareWithEveryoneFeatureReceiver.EnsureUser(site, text, displayName);
				return;
			}
			ULS.SendTraceTag(2478097U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Did not find a claim for includeShareByEmailGuestUsers = '{0}'.  No corresponding user to create or modify.", new object[] { includeShareByEmailGuestUsers });
		}

		// Token: 0x0600E834 RID: 59444 RVA: 0x005B1408 File Offset: 0x005AF608
		private static void EnsureUser(SPSite site, string logonName, string displayName)
		{
			SPWeb rootWeb = site.RootWeb;
			SPUser spuser = null;
			try
			{
				spuser = rootWeb.EnsureUser(logonName);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2478098U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Exception encountered calling EnsureUser with login name '{0}': {1}.", new object[] { logonName, ex });
			}
			if (spuser != null)
			{
				spuser.Name = displayName;
				spuser.Update();
				ULS.SendTraceTag(2478099U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Modified the display name of the user corresponding to login name '{0}'.", new object[] { logonName });
				return;
			}
			ULS.SendTraceTag(2478100U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "EnsureUser did not return a user corresponding to login name '{0}'.", new object[] { logonName });
		}
	}
}
