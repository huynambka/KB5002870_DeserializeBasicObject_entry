using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal class EmailDigestProfilePictureSource : IProfilePictureSource
{
	private const string ULSPrefix = "EmailDigestProfilePicture::";

	private const string DefaultPictureMime = "image/png";

	private readonly EmailDigestTenantCache tenantCache;

	private readonly SPServiceContext serviceContext;

	public EmailDigestProfilePictureSource(SPServiceContext serviceContext, EmailDigestTenantCache tenantCache)
	{
		this.serviceContext = serviceContext;
		this.tenantCache = tenantCache;
	}

	public UserPicture GetDocumentProfilePicture(string userEmail)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		if (userEmail == null)
		{
			throw new ArgumentNullException("userEmail");
		}
		string mimeType = "image/png";
		ULS.SendTraceTag(7644123u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Get profile picture for user");
		if (tenantCache.UserPicturesCache.ContainsKey(userEmail))
		{
			ULS.SendTraceTag(7644124u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::User profile picture found in cache for id {0}", tenantCache.UserPicturesCache[userEmail].Id);
			return tenantCache.UserPicturesCache[userEmail];
		}
		if (!string.IsNullOrEmpty(userEmail))
		{
			try
			{
				UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader(serviceContext).GetUserProfileManager();
				UserProfile userProfileByEmail = userProfileManager.GetUserProfileByEmail(userEmail);
				string pictureUrl = userProfileByEmail.PictureUrl;
				if (pictureUrl != null)
				{
					SPSite val = new SPSite(userProfileManager.MySiteHostUrl);
					try
					{
						SPWeb rootWeb = val.RootWeb;
						Uri uri = new Uri(pictureUrl);
						mimeType = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(uri.LocalPath));
						ULS.SendTraceTag(7644125u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Mime type {0}", mimeType);
						SPFile file = rootWeb.GetFile(uri.AbsolutePath);
						if (file != null && file.Exists)
						{
							ULS.SendTraceTag(7644126u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Got profile picture's SPFile");
							using Stream stream = file.OpenBinaryStream();
							SPChunkedStream val2 = new SPChunkedStream();
							if (stream != null)
							{
								stream.Position = 0L;
								stream.CopyTo((Stream)(object)val2);
								((Stream)(object)val2).Position = 0L;
							}
							if (((Stream)(object)val2).Length > 0)
							{
								ULS.SendTraceTag(7644127u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Obtained stream of length {0}", ((Stream)(object)val2).Length);
								return CreatePicture((Stream)(object)val2, mimeType, userEmail);
							}
							ULS.SendTraceTag(7644128u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestProfilePicture::Got empty stream for user");
						}
						else
						{
							ULS.SendTraceTag(7644129u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Could not get profile picture's SPFile");
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7644130u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestProfilePicture::Checking user profile failed: {0}", ex.GetType());
			}
		}
		else
		{
			ULS.SendTraceTag(7644131u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::User email not present. This is expected for non-user related tidbits");
		}
		ULS.SendTraceTag(7644160u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Could not get a profile picture from user profile or this is a non-user tidbit. Falling back to the default image");
		if (tenantCache.CachedDefaultUserProfilePictureStream != null && tenantCache.CachedDefaultUserProfilePictureStream.Length > 0)
		{
			ULS.SendTraceTag(7644161u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Found picture in cache");
		}
		else
		{
			ULS.SendTraceTag(7644162u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::No picture in cache. Getting the picture from the library");
			tenantCache.CachedDefaultUserProfilePictureStream = EmailDigestUtils.GetImageFromTemplateLibrary(UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL, out mimeType);
		}
		return CreatePicture(tenantCache.CachedDefaultUserProfilePictureStream, mimeType, userEmail);
	}

	private UserPicture CreatePicture(Stream stream, string mimeType, string userEmail)
	{
		Guid guid = Guid.NewGuid();
		if (stream != null && stream.Length > 0)
		{
			ULS.SendTraceTag(7644163u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestProfilePicture::Creating user profile with id {0}, mimetype {1}, length {2}", guid, mimeType, stream.Length);
		}
		else
		{
			ULS.SendTraceTag(7644164u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestProfilePicture::Picture stream is null");
		}
		UserPicture userPicture = new UserPicture();
		userPicture.Data = stream;
		userPicture.Id = guid;
		userPicture.MimeType = mimeType;
		userPicture.Link = "cid:" + guid;
		UserPicture userPicture2 = userPicture;
		tenantCache.UserPicturesCache.Add(userEmail, userPicture2);
		return userPicture2;
	}
}
