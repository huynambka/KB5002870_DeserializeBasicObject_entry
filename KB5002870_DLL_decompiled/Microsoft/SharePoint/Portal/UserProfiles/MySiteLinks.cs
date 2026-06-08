using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(ServerTypeId = "{ABE75EDC-BF10-4a06-B14F-6EF77ED9B9C2}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MySiteLinks
{
	[ClientCallableProperty(SetProperty = false)]
	public string AllDocumentsLink { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AllSitesLink { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AllDocumentsLinkTarget { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AllSitesLinkTarget { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AllDocumentsLinkHref { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AllSitesLinkHref { get; private set; }

	[ClientCallableMethod(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	public static MySiteLinks GetMySiteLinks()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		MySiteLinks mySiteLinks = new MySiteLinks();
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			UserProfile userProfile = null;
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				userProfile = profileLoader.GetUserProfile();
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(8262148u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Suppressing UnauthorizedAccessException while trying to get user profile. My site links will not be initialized and operation will continue. Exception: {0}", ex.ToString());
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (userProfile != null)
			{
				bool flag = false;
				SPSite val2 = null;
				try
				{
					bool flag2 = false;
					bool flag3 = false;
					if (userProfile.IsPersonalSiteHybridRemote)
					{
						flag2 = true;
						UserProfileApplicationProxy userProfileApplicationProxy = profileLoader.UserProfileManager.UserProfileApplicationProxy;
						if ((userProfileApplicationProxy.RemotePersonalSitePages & UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage) == UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage)
						{
							flag3 = true;
						}
					}
					string text = ((flag3 && flag2) ? null : userProfile.MakePersonalSiteUrl());
					if (flag2)
					{
						mySiteLinks.AllDocumentsLink = MySiteDocumentLibraryUtil.GetGlobalMySiteDocumentLibraryFullUrl(userProfile, null);
						flag = true;
					}
					else if (userProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Storage))
					{
						mySiteLinks.AllDocumentsLink = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryByWebUrlOnly(text);
						if (!string.IsNullOrWhiteSpace(mySiteLinks.AllDocumentsLink))
						{
							mySiteLinks.AllDocumentsLinkHref = DeltaPage.ConvertRegularURLtoMDSURL(text, mySiteLinks.AllDocumentsLink);
						}
						flag = true;
					}
					if (flag3)
					{
						mySiteLinks.AllSitesLink = MySiteUtil.GetGlobalMySiteFollowedSitesUrl(userProfile, null);
						flag = true;
					}
					else if (userProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Social))
					{
						mySiteLinks.AllSitesLink = MySiteUtil.GetMySiteFollowedSitesUrl(userProfile, null);
						if (!string.IsNullOrWhiteSpace(mySiteLinks.AllSitesLink))
						{
							mySiteLinks.AllSitesLinkHref = DeltaPage.ConvertRegularURLtoMDSURL(text, mySiteLinks.AllSitesLink);
						}
						flag = true;
					}
					if (string.IsNullOrWhiteSpace(mySiteLinks.AllDocumentsLinkHref))
					{
						mySiteLinks.AllDocumentsLinkHref = mySiteLinks.AllDocumentsLink;
					}
					if (string.IsNullOrWhiteSpace(mySiteLinks.AllSitesLinkHref))
					{
						mySiteLinks.AllSitesLinkHref = mySiteLinks.AllSitesLink;
					}
				}
				finally
				{
					if (val2 != null)
					{
						val2.Dispose();
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(2422536u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "GetMySiteLinks: user has a profile but no personal site; not returning personal site links");
				}
			}
			else
			{
				ULS.SendTraceTag(2422537u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "GetMySiteLinks: user does not have a profile; not returning personal site links");
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(2422538u, ULSCat.msoulscat_SPS_UserProfiles, ex2);
			throw;
		}
		return mySiteLinks;
	}
}
