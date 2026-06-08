using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.FileServices;

internal class ProfileProxyProvider
{
	private class OnpremProfileProxy : IProfileProxy
	{
		public string GetMySiteUrl(bool forceProvision)
		{
			ULS.SendTraceTag(7647892u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "OnpremProfileProxy:GetMySiteUrl");
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				try
				{
					ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
					if (profileLoader == null)
					{
						ULS.SendTraceTag(7647893u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile loader!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a ProfileLoader.");
					}
					UserProfile userProfile = profileLoader.GetUserProfile();
					if (userProfile == null)
					{
						ULS.SendTraceTag(7647894u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the user profile!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a UserProfile.");
					}
					string result = null;
					SPSite personalSite = userProfile.PersonalSite;
					if (personalSite != null)
					{
						FileServiceHelper.EnqueueForDisposalOnRequestEnd((IDisposable)personalSite, "GetMySiteUrl");
						result = personalSite.Url;
					}
					else if (RESTfulOperationContext.Current != null && (FeatureHelper.Instance.IsKilled(FileServiceConstants.AuthZChecksKillSwitch, "05/29/2018", "AuthZChecksKillSwitch") || forceProvision) && RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
					{
						if (restRequestProcessor.HttpMethod == "HEAD")
						{
							ULS.SendTraceTag(17131270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Personal site not created. Sending a 404 since it is a HEAD request.");
							string message = "The requested drive does not exist.";
							throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
						}
						ULS.SendTraceTag(7647895u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Personal site not created. Triggering provisioning");
						result = FileServiceUtility.ProvisionPersonalDocumentLibraryAndThrow();
					}
					return result;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7647896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception: {0}", new object[1] { ex.ToString() });
					throw;
				}
			}
		}

		public string GetMySiteUrlFromOid(Guid oid, bool forceProvision)
		{
			ULS.SendTraceTag(16799513u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "OnpremProfileProxy:GetMySiteUrlFromOid");
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				try
				{
					ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
					if (profileLoader == null)
					{
						ULS.SendTraceTag(16799514u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile loader!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a ProfileLoader.");
					}
					UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
					if (userProfileManager == null)
					{
						ULS.SendTraceTag(16799515u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile manager!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a UserProfileManager.");
					}
					UserProfile userProfile = userProfileManager.GetUserProfile(oid);
					if (userProfile == null)
					{
						ULS.SendTraceTag(16799516u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a UserProfile.");
					}
					SPSite personalSite = userProfile.PersonalSite;
					if (personalSite == null)
					{
						ULS.SendTraceTag(16799517u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Personal site does not exist.");
						string message = "The requested drive does not exist.";
						throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
					}
					return personalSite.Url;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(16799518u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception: {0}", new object[1] { ex.ToString() });
					throw;
				}
			}
		}

		public Guid GetUserIdFromUpn(DirectorySession fbiSession, string upn)
		{
			throw new NotImplementedException();
		}

		public string GetMySiteUrlFromUpn(string upn, bool forceProvision)
		{
			ULS.SendTraceTag(16799519u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "OnpremProfileProxy:GetMySiteUrlFromOid");
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				try
				{
					ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
					if (profileLoader == null)
					{
						ULS.SendTraceTag(16799520u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile loader!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a ProfileLoader.");
					}
					UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
					if (userProfileManager == null)
					{
						ULS.SendTraceTag(16799521u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile manager!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a UserProfileManager.");
					}
					UserProfile userProfile = userProfileManager.GetUserProfile(FileServiceHelper.GetEncodedUpn(upn));
					if (userProfile == null)
					{
						ULS.SendTraceTag(16799522u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile!");
						throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Could not obtain a UserProfile.");
					}
					SPSite personalSite = userProfile.PersonalSite;
					if (personalSite == null)
					{
						ULS.SendTraceTag(16799523u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Personal site does not exist.");
						string message = "The requested drive does not exist.";
						throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
					}
					return personalSite.Url;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(16799552u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception: {0}", new object[1] { ex.ToString() });
					throw;
				}
			}
		}
	}

	private class SpoProfileProxy : IProfileProxy
	{
		public string GetMySiteUrl(bool forceProvision)
		{
			Guid result = Guid.Empty;
			if (Guid.TryParse(SPIdentityContext.Current.ObjectId, out result))
			{
				return GetMySiteUrlFromOid(result, forceProvision);
			}
			return GetMySiteUrlFromUpn(GetCallersUpn(), forceProvision);
		}

		public string GetMySiteUrlFromOid(Guid oid, bool forceProvision)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			DirectorySession fbiSession = new DirectorySession("OneDriveAPI");
			return GetMySiteUrlFromUserId(fbiSession, oid, forceProvision);
		}

		public string GetMySiteUrlFromUpn(string upn, bool forceProvision)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			DirectorySession fbiSession = new DirectorySession("OneDriveAPI");
			Guid userIdFromUpn = GetUserIdFromUpn(fbiSession, upn);
			return GetMySiteUrlFromUserId(fbiSession, userIdFromUpn, forceProvision);
		}

		private static string GetCallersUpn()
		{
			IEnumerable<Claim> upnClaims = SPIdentityContext.Current.GetUpnClaims();
			if (upnClaims == null || !upnClaims.Any())
			{
				ULS.SendTraceTag(7647898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "This call is treated as authenticated, but the upn claim is either missing or empty.");
				throw new UnauthenticatedFileServiceException(null);
			}
			string value = upnClaims.First().Value;
			ULS.SendTraceTag(16807511u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Resolved caller to UPN='{0}'", new object[1] { value });
			return value;
		}

		public Guid GetUserIdFromUpn(DirectorySession fbiSession, string upn)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			Guid oid = Guid.Empty;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				oid = fbiSession.GetUserId("PrincipalName", (object)upn);
			});
			if (oid == Guid.Empty)
			{
				ULS.SendTraceTag(16799553u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Couldn't find user with UPN='{0}'", new object[1] { upn });
				throw new UserNotFoundException("The specified user was not found");
			}
			ULS.SendTraceTag(16799554u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Resolved UPN='{0}' to OID='{1}'", new object[2] { upn, oid });
			return oid;
		}

		private static string GetMySiteUrlFromUserId(DirectorySession fbiSession, Guid oid, bool forceProvision)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			try
			{
				UserRequestSchema fbiRequestSchema = new UserRequestSchema();
				((RequestSchema)fbiRequestSchema).Resources.Add("MySite");
				User fbiUser = null;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					fbiUser = fbiSession.GetUser(oid, fbiRequestSchema);
				});
				if (fbiUser == null)
				{
					ULS.SendTraceTag(7647900u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Couldn't find user with OID='{0}'", new object[1] { oid });
					throw new UserNotFoundException("The specified user was not found");
				}
				string text = null;
				IResource resource = ((DirectoryObject)fbiUser).GetResource("MySite");
				if (((IDirectoryObjectAttribute)resource).IsInitialized)
				{
					text = ((IDirectoryObjectAttribute)resource).Value as string;
				}
				if (forceProvision && string.IsNullOrEmpty(text))
				{
					if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor { HttpMethod: "HEAD" })
					{
						ULS.SendTraceTag(17131271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Personal site not created. Sending a 404 since it is a HEAD request.");
						string message = "The requested drive does not exist.";
						throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
					}
					bool flag = oid.ToString().Equals(SPIdentityContext.Current.ObjectId, StringComparison.OrdinalIgnoreCase);
					ULS.SendTraceTag(7647901u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The user with OID='{0}' has no MySite. Provision {1} be attempted {2}.", new object[3]
					{
						oid,
						flag ? "will" : "will not",
						flag ? "for the caller" : "for the target"
					});
					if (!flag)
					{
						string message2 = "The requested drive does not exist.";
						throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
					}
					text = FileServiceUtility.ProvisionPersonalDocumentLibraryAndThrow();
				}
				ULS.SendTraceTag(7647902u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "MySite for user with OID='{0}' is '{1}'", new object[2] { oid, text });
				return text;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17311941u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception: {0}", new object[1] { ex.ToString() });
				throw;
			}
		}
	}

	private static Lazy<OnpremProfileProxy> s_onpremProfile = new Lazy<OnpremProfileProxy>(() => new OnpremProfileProxy());

	private static Lazy<SpoProfileProxy> s_spoProfile = new Lazy<SpoProfileProxy>(() => new SpoProfileProxy());

	public static bool IsSpoDeployment => SPEnvironment.IsSpo;

	public static IProfileProxy GetProfileProxy()
	{
		if (IsSpoDeployment)
		{
			return s_spoProfile.Value;
		}
		return s_onpremProfile.Value;
	}
}
