using System;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

public class UserPhotoPage : LayoutsPageBase
{
	private static class RequestedSize
	{
		public const string Small = "S";

		public const string Medium = "M";

		public const string Large = "L";
	}

	private static class RequestedDefault
	{
		public const string User = "USER";

		public const string Site = "SITE";

		public const string SquareSite = "SQUARESITE";

		public const string None = "NONE";
	}

	private bool isOwnPicture;

	internal static DateTime DefaultModifiedDateTime => PictureHttpModule.expiredDate;

	internal static DateTime DefaultErrorRecordedDateTime => PictureHttpModule.expiredDate;

	protected override void OnLoad(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		string text = null;
		string text2 = null;
		try
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				bool flag = false;
				text = HttpUtility.UrlDecode(((Page)this).Request.QueryString["Size"]);
				text2 = HttpUtility.UrlDecode(((Page)this).Request.QueryString["Default"]);
				string text3 = HttpUtility.UrlDecode(((Page)this).Request.QueryString["AccountName"]);
				string text4 = HttpUtility.UrlDecode(((Page)this).Request.QueryString["UserName"]);
				string text5 = HttpUtility.UrlDecode(((Page)this).Request.QueryString["URL"]);
				string accountNameOrEmail = string.Empty;
				ULS.SendTraceTag(2208645u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UserPhoto.aspx: Request received: AccountName=<name>{0}</name>, Size={1}, URL={2}, Default={3}, UserName =<name>{4}</name>,", text3, text, text5, text2, text4);
				if (string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
				{
					using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProfileResolvePrincipal", TaggingUtilities.ReserveTag(18384386u), TaggingUtilities.ReserveTag(18384387u), TaggingUtilities.ReserveTag(18384388u), (SPLogType)0);
					SPPrincipalInfo val2 = SPUtility.ResolvePrincipal(SPContext.Current.Web, text4, (SPPrincipalType)1, (SPPrincipalSource)4, (SPUserCollection)null, false);
					if (val2 != null)
					{
						text4 = val2.LoginName;
						sPReliabilityMonitor.Success();
						accountNameOrEmail = text4;
					}
					else
					{
						ULS.SendTraceTag(8241231u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Cannot resolve principal in UserPhoto.aspx.OnLoad");
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8241232u), new Exception("Failed to resolve principal in UserPhoto.aspx.OnLoad."));
					}
				}
				else
				{
					accountNameOrEmail = text3;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "M";
				}
				string accountName = string.Empty;
				string pictureUrl = string.Empty;
				string userGuid = string.Empty;
				UserProfile userProfile = null;
				((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
				bool isOAuthRequest = SPS2SAppContext.IsOAuthRequest;
				if (!isOAuthRequest)
				{
					userProfile = TryGetProfileByAccountNameOrEmail(accountNameOrEmail, out accountName, out pictureUrl, out userGuid);
				}
				ULS.SendTraceTag(22376980u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "isAppRequest = {0}, profile = {1}", isOAuthRequest, userProfile == null);
				if (userProfile == null)
				{
					if (isOAuthRequest)
					{
						if (string.IsNullOrEmpty(text5) && TryGetProfileByAccountNameOrEmail(accountNameOrEmail, out accountName, out pictureUrl, out userGuid) != null)
						{
							text5 = pictureUrl;
						}
						HandleAppRequest(text5, text, text2);
						flag = true;
					}
					else
					{
						if (!string.IsNullOrEmpty(text5))
						{
							ULS.SendTraceTag(539108622u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Picture Url request {0}", text5);
						}
						if (!TryStreamRequestedUrlToResponse(text5))
						{
							StreamDefaultPictureToResponse(text, text2);
						}
						flag = true;
					}
				}
				else
				{
					if (PeopleManager.IsPersonCurrentUser(userProfile))
					{
						isOwnPicture = true;
					}
					if (string.IsNullOrEmpty(pictureUrl))
					{
						if (isOwnPicture)
						{
							pictureUrl = PictureHttpModule.SetDefaultPictureForUser(accountName);
							ULS.SendTraceTag(2208646u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Copied default photo for user {0} and will return photo", userGuid);
						}
						else
						{
							StreamDefaultPictureToResponse(text, text2);
							flag = true;
						}
					}
					else
					{
						ULS.SendTraceTag(2208647u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UserPhoto.aspx: Found requested user photo for user {0}", userGuid);
					}
					if (!string.IsNullOrEmpty(pictureUrl))
					{
						flag = StreamUserPhotoToResponse(pictureUrl, text);
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(2208649u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "UserPhoto.aspx: Failed to return any stream to the client, falling back to placeholder");
					StreamDefaultPictureToResponse(text, text2);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(2482969u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Returning placeholder image due to UnauthorizedAccessException: {0}", ex.ToString());
			StreamDefaultPictureToResponse(text, text2);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2208650u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "UserPhoto.aspx: Unhandled exception: {0}", ex2.ToString());
			StreamDefaultPictureToResponse(text, text2);
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	private void HandleAppRequest(string requestedUrl, string requestedSize, string requestedDefault)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		bool flag = false;
		ULS.SendTraceTag(2762755u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Suppressing app principal to retrieve user photo from Profile Pictures folder");
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.Current, IgnoreUserPrivacy: false, backwardCompatible: false);
			string mySiteHostUrl = userProfileManager.MySiteHostUrl;
			SPSite val = new SPSite(mySiteHostUrl);
			try
			{
				SPSite val2 = new SPSite(requestedUrl);
				try
				{
					if (val.ID == val2.ID)
					{
						string text = SPUrlUtility.CombineUrl(PictureHttpModule.GetUserPhotosLibraryServerRelativeUrl(val), UserProfileGlobal.GetImportPhotoFolderName(val.RootWeb.Locale));
						Uri uri = new Uri(requestedUrl);
						string text2 = HttpUtility.UrlDecode(uri.AbsolutePath);
						ULS.SendTraceTag(2762756u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Comparing to path of Profile Pictures folder at {0} to requested picture at {1}", text, text2);
						if (text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
						{
							if (TryStreamRequestedUrlToResponse(requestedUrl))
							{
								flag = true;
							}
						}
						else
						{
							ULS.SendTraceTag(2762757u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Requested photo was not in Profile Pictures folder, returning placeholder image instead");
						}
					}
					else
					{
						ULS.SendTraceTag(2762758u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Requested photo was not in My Site host, returning placeholder image instead");
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (!flag)
		{
			StreamDefaultPictureToResponse(requestedSize, requestedDefault);
			flag = true;
		}
	}

	private static void EnforceTenantCompatibilityPrecheck(string requestedUrl)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		SPSite val = null;
		try
		{
			val = new SPSite(requestedUrl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7975705u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: SPSite at requested url {0} could not be loaded. {1}", requestedUrl, ex.ToString());
		}
		if (val == null)
		{
			return;
		}
		try
		{
			SPSocialUtil.EnforceTenantCompatibility(SPServiceContext.Current, val, throwIfIncompatible: true);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(7975706u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Subscription Precheck failed for requested url {0}, SiteId = {1}", requestedUrl, val.ID.ToString());
			throw;
		}
		finally
		{
			val.Dispose();
			val = null;
		}
	}

	private bool StreamUserPhotoToResponse(string pictureUrl, string requestedSize)
	{
		bool result = false;
		pictureUrl = requestedSize.ToUpperInvariant() switch
		{
			"S" => UserProfileGlobal.GetSmallThumbnailUrl(pictureUrl), 
			"L" => UserProfileGlobal.GetLargeThumbnailUrl(pictureUrl), 
			_ => UserProfileGlobal.GetMediumThumbnailUrl(pictureUrl), 
		};
		EnforceTenantCompatibilityPrecheck(pictureUrl);
		Uri uri = new Uri(pictureUrl);
		using (SPS2SAppExecutionContext sPS2SAppExecutionContext = new SPS2SAppExecutionContext(uri))
		{
			sPS2SAppExecutionContext.UseAuthorityOnlyRouting = true;
			ULS.SendTraceTag(22376981u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "StreamUserPhotoToResponse: ctx.IsLocal={0}", sPS2SAppExecutionContext.IsLocal);
			if (sPS2SAppExecutionContext.IsLocal)
			{
				SPSite site = sPS2SAppExecutionContext.Site;
				SPSocialUtil.EnforceTenantCompatibility(SPServiceContext.Current, site, throwIfIncompatible: true);
				PictureHttpModule pictureHttpModule = new PictureHttpModule(HttpContext.Current);
				string localPath = uri.LocalPath;
				SPWeb web = sPS2SAppExecutionContext.Web;
				pictureHttpModule.ProcessPictureRequest(localPath, web);
				result = StreamUrlToResponse(pictureUrl, web);
			}
			else
			{
				result = StreamUrlToResponse(pictureUrl, sPS2SAppExecutionContext);
			}
		}
		return result;
	}

	private bool TryStreamRequestedUrlToResponse(string requestedUrl)
	{
		bool result = false;
		try
		{
			if (!string.IsNullOrEmpty(requestedUrl))
			{
				EnforceTenantCompatibilityPrecheck(requestedUrl);
				using SPS2SAppExecutionContext sPS2SAppExecutionContext = new SPS2SAppExecutionContext(new Uri(requestedUrl));
				sPS2SAppExecutionContext.UseAuthorityOnlyRouting = true;
				if (sPS2SAppExecutionContext.IsLocal)
				{
					SPSite site = sPS2SAppExecutionContext.Site;
					SPSocialUtil.EnforceTenantCompatibility(SPServiceContext.Current, site, throwIfIncompatible: true);
					SPWeb web = sPS2SAppExecutionContext.Web;
					result = StreamUrlToResponse(requestedUrl, web);
				}
				else
				{
					if (!UserProfile.ValidateIsPictureUrlSafe(requestedUrl, SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId), allowNonSpServerUrls: false))
					{
						ULS.SendTraceTag(509089806u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unexpected URL {0}", requestedUrl);
						return result;
					}
					result = StreamUrlToResponse(requestedUrl, sPS2SAppExecutionContext);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2471889u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Photo at requested url {0} could not be returned: {1}", requestedUrl, ex.ToString());
			result = false;
		}
		return result;
	}

	private bool StreamUrlToResponse(string url, SPWeb web)
	{
		bool result = false;
		try
		{
			Uri uri = new Uri(url);
			SPFile file = web.GetFile(uri.AbsolutePath);
			if (file != null && file.Exists)
			{
				string mimeTypeFromExtension = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(uri.LocalPath));
				StreamFileToResponse(file, mimeTypeFromExtension);
				ULS.SendTraceTag(2208648u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UserPhoto.aspx: Successfully streamed local photo to client");
				result = true;
			}
			else
			{
				ULS.SendTraceTag(4571667u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Photo at local url {0} was null or did not exist", url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2762759u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Photo at local url {0} could not be returned: {1}", url, ex.ToString());
			result = false;
		}
		return result;
	}

	private bool StreamUrlToResponse(string url, SPS2SAppExecutionContext ctx)
	{
		bool result = false;
		try
		{
			ClientContext clientContext = ctx.ClientContext;
			try
			{
				Uri uri = new Uri(url);
				File fileByServerRelativeUrl = clientContext.Web.GetFileByServerRelativeUrl(uri.AbsolutePath);
				ClientResult<Stream> val = fileByServerRelativeUrl.OpenBinaryStream();
				((ClientRuntimeContext)clientContext).Load<File>(fileByServerRelativeUrl, new Expression<Func<File, object>>[2]
				{
					(File f) => f.ETag,
					(File f) => f.Exists
				});
				((ClientRuntimeContext)clientContext).ExecuteQuery();
				using Stream stream = val.Value;
				if (fileByServerRelativeUrl.Exists)
				{
					string eTag = fileByServerRelativeUrl.ETag;
					if (!string.IsNullOrEmpty(eTag))
					{
						((Page)this).Response.Cache.SetETag(eTag);
					}
					string mimeTypeFromExtension = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(uri.LocalPath));
					StreamToResponse(stream, mimeTypeFromExtension, Path.GetFileName(uri.LocalPath));
					ULS.SendTraceTag(2762760u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UserPhoto.aspx: Successfully streamed photo to client via S2S call");
					result = true;
				}
				else
				{
					ULS.SendTraceTag(4571668u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Photo at url {0} was returned via S2S call, but did not exist.", url);
				}
			}
			finally
			{
				((IDisposable)clientContext)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2762761u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Photo at url {0} could not be returned via S2S call: {1}", url, ex.ToString());
			result = false;
		}
		return result;
	}

	private void StreamDefaultPictureToResponse(string requestedSize, string requestedDefault)
	{
		if (requestedDefault == null)
		{
			requestedDefault = "USER";
		}
		if (!UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos)
		{
			requestedDefault = "USER";
		}
		ULS.SendTraceTag(2757404u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UserPhoto.aspx: Streaming default {0} picture of size {1}", requestedDefault, requestedSize);
		string text = null;
		switch (requestedDefault.ToUpperInvariant())
		{
		case "SITE":
			text = SPUtility.DefaultSiteIconFileName;
			break;
		case "SQUARESITE":
			text = requestedSize.ToUpperInvariant() switch
			{
				"S" => SPUtility.SquareSiteIconFileNameSmall, 
				"M" => SPUtility.SquareSiteIconFileNameMedium, 
				_ => SPUtility.SquareSiteIconFileNameLarge, 
			};
			break;
		case "NONE":
			((Page)this).Response.StatusCode = 404;
			((Page)this).Response.Flush();
			return;
		default:
			if (requestedSize == null)
			{
				requestedSize = "M";
			}
			text = requestedSize.ToUpperInvariant() switch
			{
				"L" => UserProfileGlobal.PROFILEIMAGE_DEFAULT_LARGE, 
				_ => UserProfileGlobal.PROFILEIMAGE_DEFAULT_MEDIUM, 
			};
			break;
		}
		string fileName = Path.Combine(PictureHttpModule.ImagesFolderPath, text);
		FileInfo fileInfo = new FileInfo(fileName);
		using FileStream stream = fileInfo.OpenRead();
		string mimeTypeFromExtension = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(text));
		StreamToResponse(stream, mimeTypeFromExtension, text);
	}

	private void StreamFileToResponse(SPFile file, string contentType)
	{
		if (contentType == null || !contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
		{
			throw new UnauthorizedAccessException();
		}
		Stream stream = null;
		string text = ((Page)this).Request.Headers["If-None-Match"];
		string text2 = string.Empty;
		try
		{
			stream = file.OpenBinaryStream((SPOpenBinaryOptions)0, text, ref text2);
		}
		catch (SPException)
		{
			text2 = text;
		}
		finally
		{
			if (!string.IsNullOrEmpty(text2))
			{
				((Page)this).Response.Cache.SetETag(text2);
			}
			StreamToResponse(stream, contentType, file.Name);
			if (stream != null)
			{
				stream.Dispose();
				stream = null;
			}
		}
	}

	internal void StreamToResponse(Stream stream, string contentType, string filename)
	{
		((Page)this).Response.Clear();
		((Page)this).Response.BufferOutput = false;
		((Page)this).Response.Cache.SetCacheability(HttpCacheability.ServerAndPrivate);
		if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos)
		{
			int requestedCacheSeconds = GetRequestedCacheSeconds();
			((Page)this).Response.Cache.SetMaxAge(TimeSpan.FromSeconds(requestedCacheSeconds));
		}
		else
		{
			((Page)this).Response.Cache.SetMaxAge(TimeSpan.FromDays(1.0));
		}
		((Page)this).Response.ContentType = contentType;
		((Page)this).Response.AppendHeader("Content-Type", contentType);
		((Page)this).Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename);
		if (stream != null)
		{
			int num = checked((int)stream.Length);
			((Page)this).Response.AppendHeader("Content-Length", num.ToString(CultureInfo.InvariantCulture));
			stream.CopyTo(((Page)this).Response.OutputStream);
			((Page)this).Response.Flush();
		}
		else
		{
			((Page)this).Response.AppendHeader("Content-Length", "0");
			((Page)this).Response.StatusCode = 304;
			HttpContext.Current.ApplicationInstance.CompleteRequest();
		}
	}

	private int GetRequestedCacheSeconds()
	{
		int num = 86400;
		if (isOwnPicture)
		{
			return num;
		}
		string value = HttpUtility.UrlDecode(((Page)this).Request.QueryString["Cache"]);
		string value2 = HttpUtility.UrlDecode(((Page)this).Request.QueryString["t"]);
		if (!string.IsNullOrEmpty(value2))
		{
			num = 31536000;
		}
		int num2 = num;
		if (!string.IsNullOrEmpty(value))
		{
			try
			{
				num2 = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				if (num2 < 0)
				{
					ULS.SendTraceTag(2757405u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Requested max-age of less than zero: {0}.  Setting to default max-age.", num2);
					num2 = num;
				}
			}
			catch (OverflowException ex)
			{
				ULS.SendTraceTag(2757406u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Set max-age to default as an overflow exception occurred when interpreting the requested cache-time: {0}", ex.ToString());
				num2 = num;
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(2757407u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Set max-age to default as a format exception occurred when interpreting the requested cache-time: {0}", ex2.ToString());
				num2 = num;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2757408u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Set max-age to default as an exception occurred when interpreting the requested cache-time: {0}", ex3.ToString());
				num2 = num;
			}
		}
		return num2;
	}

	private static UserProfile TryGetProfileByAccountNameOrEmail(string accountNameOrEmail, out string accountName, out string pictureUrl, out string userGuid)
	{
		accountName = string.Empty;
		pictureUrl = string.Empty;
		userGuid = string.Empty;
		if (string.IsNullOrEmpty(accountNameOrEmail))
		{
			return null;
		}
		UserProfile userProfile = null;
		try
		{
			UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
			if (userProfileManager != null)
			{
				try
				{
					ULS.SendTraceTag(34996546u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: try GetUserProfile using: <name> {0} </name>", accountNameOrEmail);
					userProfile = userProfileManager.GetUserProfile(accountNameOrEmail);
				}
				catch (UserNotFoundException)
				{
					try
					{
						ULS.SendTraceTag(34996547u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: try GetUserProfileByEmail using: <name> {0} </name>", accountNameOrEmail);
						userProfile = userProfileManager.GetUserProfileByEmail(accountNameOrEmail);
					}
					catch (UserNotFoundException)
					{
						ULS.SendTraceTag(2208652u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Could not find user profile for account name {0}", accountNameOrEmail);
					}
				}
			}
			if (userProfile != null)
			{
				accountName = userProfile["AccountName"].Value as string;
				pictureUrl = userProfile["PictureURL"].Value as string;
				userGuid = ((Guid)userProfile["UserProfile_GUID"].Value).ToString("D", CultureInfo.InvariantCulture);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2487246u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "UserPhoto.aspx: Could not access user profile for account name {0}: {1}", accountNameOrEmail, ex3.ToString());
			userProfile = null;
			accountName = string.Empty;
			pictureUrl = string.Empty;
			userGuid = string.Empty;
		}
		return userProfile;
	}
}
