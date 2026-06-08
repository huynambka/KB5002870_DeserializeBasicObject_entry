using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.EmailDigest.ViralNotification;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

internal static class CommonUtils
{
	private const string ULSPrefix = "CommonUtil::";

	private const string ViralOriginParameter = "delveviral";

	private const string DelveLink = "{0}/{1}/me.aspx";

	private const string DelveProfileLink = "{0}/{1}/me.aspx?v=profile&origin=delveviral";

	private const string UnsubscribePath = "{0}/{1}/unsubscribe.aspx?id={2}";

	internal const string sourceTypeUrlParameter = "sourceType";

	internal static string layoutFolder = "_layouts/15";

	internal static List<Type> KnownXsltTypes = new List<Type>
	{
		typeof(ViralNotificationXsltTypeA),
		typeof(WeeklyEmailDigestXslt),
		typeof(ViralEmailV1)
	};

	internal static void SetLayoutFolder(string layoutFolderPath)
	{
		layoutFolder = layoutFolderPath;
	}

	internal static string GetLayoutFolder()
	{
		return layoutFolder;
	}

	internal static DelveIcon GetDelveIcon(string delveIconName, string iconFileExtension)
	{
		Stream stream = null;
		try
		{
			stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(delveIconName + iconFileExtension);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(7644000u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CommonUtil::Could not get Delve icon. Exception: {0}", ex);
		}
		if (stream == null)
		{
			ULS.SendTraceTag(7644001u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CommonUtil::Could not get Delve icon. {0}");
		}
		else
		{
			ULS.SendTraceTag(7644002u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CommonUtil::Creating Delve icon link, length {0}", stream.Length);
		}
		DelveIcon delveIcon = new DelveIcon();
		delveIcon.Data = stream;
		delveIcon.Id = delveIconName;
		delveIcon.MimeType = "image/png";
		delveIcon.Link = "cid:" + delveIconName;
		return delveIcon;
	}

	internal static Stream GetImageFromTemplateLibrary(string filename, out string mimeType)
	{
		try
		{
			string fileName = Path.Combine(PictureHttpModule.ImagesFolderPath, filename);
			FileInfo fileInfo = new FileInfo(fileName);
			mimeType = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(filename));
			return fileInfo.OpenRead();
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(7644003u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CommonUtil::Could not get picture from disk. Exception: {0}", ex);
			mimeType = string.Empty;
			return null;
		}
	}

	internal static void WriteSlapiLog(SPSimpleUsageEvent spSimpleUsageEvent)
	{
		SPSimpleUsageEventLog.WriteLog(spSimpleUsageEvent);
	}

	internal static Guid GetGuidFromStringId(string requestId)
	{
		if (!Guid.TryParse(requestId, out var result))
		{
			return default(Guid);
		}
		return result;
	}

	internal static string GetUnsubscribeLink(string delveUserPath, Guid contentId)
	{
		try
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/unsubscribe.aspx?id={2}", new object[3]
			{
				new Uri(delveUserPath).GetLeftPart(UriPartial.Authority),
				layoutFolder,
				contentId
			});
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(7644032u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CommonUtil::Delve url is empty. {0}-{1}", ex.GetType(), ex.StackTrace);
			return string.Empty;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7644033u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CommonUtil::Delve url could not be processed. {0}-{1}", ex2.GetType(), ex2.StackTrace);
			return string.Empty;
		}
	}

	public static string GetCurrentUserHostUrl(string currentUserEmailAddress, SPServiceContext serviceContext)
	{
		if (!string.IsNullOrEmpty(currentUserEmailAddress))
		{
			try
			{
				UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader(serviceContext).GetUserProfileManager();
				UserProfile userProfileByEmail = userProfileManager.GetUserProfileByEmail(currentUserEmailAddress);
				string result = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/me.aspx?v=profile&origin=delveviral", new object[2]
				{
					userProfileByEmail.MySiteHostUrl,
					GetLayoutFolder()
				});
				ULS.SendTraceTag(7644034u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CommonUtil::Profile site host url found");
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7644035u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CommonUtil::Getting user profile host url failed: {0}-{1}", ex.GetType(), ex.StackTrace);
			}
		}
		return string.Empty;
	}
}
