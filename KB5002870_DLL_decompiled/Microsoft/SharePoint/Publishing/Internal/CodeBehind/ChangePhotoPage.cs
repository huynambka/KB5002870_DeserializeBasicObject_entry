using System;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

public class ChangePhotoPage : LayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		try
		{
			int iD = ((SPMember)SPContext.Current.Web.CurrentUser).ID;
			ULS.SendTraceTag(2208609u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ChangePhoto.aspx: Request received for user with ID {0}", iD);
			UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
			if (userProfile == null)
			{
				ULS.SendTraceTag(2208610u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ChangePhoto.aspx: Profile not found for user with ID {0}", iD);
				throw new UserNotFoundException(StringResourceManager.GetString("Exception_UserProfile_cs9"));
			}
			string photoUploadUrl = GetPhotoUploadUrl(userProfile);
			string text = ((userProfile.PublicUrl != null) ? userProfile.PublicUrl.AbsoluteUri : string.Empty);
			bool flag = HttpContext.Current.Request.QueryString["IsDlg"] != null;
			if (string.IsNullOrEmpty(photoUploadUrl))
			{
				string editProfileUrl = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current, text);
				string text2 = UrlUtility.SafeAppendQueryStringParameter(editProfileUrl, "changephoto", "1");
				ULS.SendTraceTag(2208643u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ChangePhoto.aspx: Redirecting client to default edit profile page at {0}", text2);
				SPUtility.Redirect(text2, (SPRedirectFlags)2, HttpContext.Current);
			}
			else if (flag)
			{
				ULS.SendTraceTag(2433350u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ChangePhoto.aspx: Dialog mode, redirecting client to custom URL {0}", photoUploadUrl);
				SPUtility.Redirect(photoUploadUrl, (SPRedirectFlags)2, HttpContext.Current);
			}
			else
			{
				string text3 = UrlUtility.SafeAppendQueryStringParameter(text, "photouploaddlg", "1");
				ULS.SendTraceTag(2372056u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ChangePhoto.aspx: Redirecting client to profile page with photouploaddlg argument: {0}", text3);
				SPUtility.Redirect(text3, (SPRedirectFlags)2, HttpContext.Current);
			}
		}
		catch (ThreadAbortException ex)
		{
			ULS.SendTraceTag(2433351u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ChangePhoto.aspx: Catching ThreadAbortException due to redirect: {0}", ex.ToString());
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2208644u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ChangePhoto.aspx: Rethrowing unhandled exception: {0}", ex2.ToString());
			throw;
		}
	}

	private static string GetPhotoUploadUrl(UserProfile profile)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		string photoUploadUrl = string.Empty;
		if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos)
		{
			profile.UpdatePictureTimestamp(allowUnsafeUpdates: true);
		}
		SPWebApplication webApplication = SPContext.Current.Site.WebApplication;
		if (webApplication.UserPhotoImportEnabled)
		{
			ULS.SendTraceTag(2208611u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ChangePhoto.aspx: Setting properties on user photo because UserPhotoImportEnabled is true");
			bool pictureFound = false;
			try
			{
				CodeToRunElevated val = null;
				ULS.SendTraceTag(2208640u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ChangePhoto.aspx: Successfully found requested user photo");
				string pictureUrl = profile["PictureURL"].Value as string;
				if (!string.IsNullOrEmpty(pictureUrl))
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_000c: Expected O, but got Unknown
							SPSite val2 = new SPSite(pictureUrl);
							try
							{
								SPWeb val3 = val2.OpenWeb();
								try
								{
									Uri uri = new Uri(pictureUrl);
									SPFile file = val3.GetFile(uri.AbsolutePath);
									if (file != null && file.Exists)
									{
										pictureFound = true;
										if (UserProfileGlobal.IsPictureImportEnabled(file))
										{
											photoUploadUrl = file.GetProperty((object)"ExternalEcpPhotoUrl") as string;
										}
										object picLastModified = file.GetProperty((object)"PictureLastTimeModified");
										CmsSecurityUtilities.RunWithAllowUnsafeUpdates(val3, delegate
										{
											if (picLastModified == null)
											{
												file.SetProperty((object)"PictureLastTimeModified", (object)PictureHttpModule.spPicDate);
											}
											else if (PictureHttpModule.spPicDate != (DateTime)picLastModified)
											{
												file.SetProperty((object)"PictureLastTimeModified", (object)UserPhotoPage.DefaultModifiedDateTime);
											}
											file.SetProperty((object)"PictureLastTimeErrorRecorded", (object)UserPhotoPage.DefaultErrorRecordedDateTime);
											file.Update();
										});
									}
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2208641u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "ChangePhoto.aspx: Exception while retrieving user photo: {0}", ex.ToString());
			}
			if (!pictureFound)
			{
				string defaultPictureForUser = profile["AccountName"].Value as string;
				string text = ((Guid)profile["UserProfile_GUID"].Value).ToString("D", CultureInfo.InvariantCulture);
				PictureHttpModule.SetDefaultPictureForUser(defaultPictureForUser);
				ULS.SendTraceTag(2208642u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ChangePhoto.aspx: Copied default photo for user with ID {0} to user photos library", text);
			}
		}
		return photoUploadUrl;
	}
}
