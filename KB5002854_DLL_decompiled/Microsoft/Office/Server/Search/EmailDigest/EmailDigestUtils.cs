using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web;
using Microsoft.Ceres.SearchAnalytics.Analytics.GraphIndexFeeder;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal static class EmailDigestUtils
{
	[DataContract]
	internal enum ClientName
	{
		[EnumMember]
		Unknown,
		[EnumMember]
		Word,
		[EnumMember]
		PowerPoint,
		[EnumMember]
		Excel,
		[EnumMember]
		PDF
	}

	private const string ULSPrefix = "EmailDigestUtils::";

	private const string ResponseEndedKey = "ResponseEnded";

	private const string RedirectPath = "{0}/{1}/email.ashx?url={2}&id={3}&docid={4}";

	internal const string IconFileExtension = ".png";

	internal const string DelveIconName = "Delve_1.4xTiny";

	private const int EnableEmailDigestOptOutForceParameter = 113;

	private static string layoutFolder = "_layouts/15";

	public static void SetLayoutFolder(string layoutFolderPath)
	{
		CommonUtils.SetLayoutFolder(layoutFolderPath);
	}

	public static string GetLayoutFolder()
	{
		return CommonUtils.GetLayoutFolder();
	}

	internal static DocTypePicture GetDocumentTypePicture(ClientName clientType)
	{
		Stream stream = null;
		string fileIconName = GetFileIconName(clientType);
		try
		{
			if (!string.IsNullOrEmpty(fileIconName))
			{
				stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(fileIconName + ".png");
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(7644226u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestUtils::Could not get file icon. Exception: {0}", ex);
		}
		if (stream == null)
		{
			ULS.SendTraceTag(7644227u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestUtils::Could not get file icon. {0}", clientType.ToString());
		}
		else
		{
			ULS.SendTraceTag(7644228u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestUtils::Creating icon link, length {0}", stream.Length);
		}
		DocTypePicture docTypePicture = new DocTypePicture();
		docTypePicture.Data = stream;
		docTypePicture.Id = fileIconName;
		docTypePicture.MimeType = "image/png";
		docTypePicture.Link = "cid:" + fileIconName;
		return docTypePicture;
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
			ULS.SendTraceTag(7644229u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestUtils::Could not get picture from disk. Exception: {0}", ex);
			mimeType = string.Empty;
			return null;
		}
	}

	internal static ClientName GetFileClientFromExtension(string fileExtension)
	{
		if (string.IsNullOrEmpty(fileExtension))
		{
			ULS.SendTraceTag(7644230u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestUtils::Unknown file extension");
			return ClientName.Unknown;
		}
		try
		{
			if (fileExtension.StartsWith("doc", StringComparison.InvariantCultureIgnoreCase))
			{
				return ClientName.Word;
			}
			if (fileExtension.StartsWith("ppt", StringComparison.InvariantCultureIgnoreCase))
			{
				return ClientName.PowerPoint;
			}
			if (fileExtension.StartsWith("xls", StringComparison.InvariantCultureIgnoreCase))
			{
				return ClientName.Excel;
			}
			if (fileExtension.StartsWith("pdf", StringComparison.InvariantCultureIgnoreCase))
			{
				return ClientName.PDF;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644231u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestUtils::Could get picture for extension. Exception: {0}", ex);
			return ClientName.Unknown;
		}
		ULS.SendTraceTag(7644232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestUtils::Unrecognized file extension {0}", fileExtension);
		return ClientName.Unknown;
	}

	private static string GetFileIconName(ClientName clientName)
	{
		try
		{
			switch (clientName)
			{
			case ClientName.Word:
				return "docx";
			case ClientName.PowerPoint:
				return "pptx";
			case ClientName.Excel:
				return "xlsx";
			case ClientName.PDF:
				return "pdf";
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644233u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestUtils::Could not get client for clientname. Exception: {0}", ex.GetType());
			return string.Empty;
		}
		return string.Empty;
	}

	internal static string GetRedirectUrl(string delveUserPath, Guid Id, string docId = null)
	{
		try
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/email.ashx?url={2}&id={3}&docid={4}", new Uri(delveUserPath).GetLeftPart(UriPartial.Authority), layoutFolder, delveUserPath, Id, docId);
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(7644234u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestUtils::Delve url is empty. {0}", ex.GetType());
			return string.Empty;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7644235u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestUtils::Delve url could not be processed. {0}", ex2.GetType());
			return string.Empty;
		}
	}

	internal static Guid GetGuidFromStringId(string requestId)
	{
		return CommonUtils.GetGuidFromStringId(requestId);
	}

	internal static string GetLocalizedViewText(string views)
	{
		if (string.IsNullOrEmpty(views) || views.Equals("0"))
		{
			return string.Empty;
		}
		string localizedCountValue = SPLocUtility.GetLocalizedCountValue(CommonStrings()["Views"], IntervalStrings()["ViewsIntervals"], int.Parse(views));
		return string.Format(localizedCountValue, views);
	}

	public static void WriteSlapiLog(SPSimpleUsageEvent spSimpleUsageEvent)
	{
		CommonUtils.WriteSlapiLog(spSimpleUsageEvent);
	}

	internal static string AddZeroWidthSpaces(string title)
	{
		for (int i = 28; i < title.Length; i += 35)
		{
			title = title.Insert(i, "&#8203;");
		}
		return title;
	}

	internal static Dictionary<string, string> CommonStrings()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("EmailDigest", SearchCommon.GetLocResourceString(LocStringId.EmailDigestSubjectText));
		dictionary.Add("WeeklyActivity", SearchCommon.GetLocResourceString(LocStringId.EmailDigestWeeklyActivityText));
		dictionary.Add("DelveIntro", SearchCommon.GetLocResourceString(LocStringId.EmailDigestDelveIntroText));
		dictionary.Add("SeeDelve", SearchCommon.GetLocResourceString(LocStringId.EmailDigestSeeDelveText));
		dictionary.Add("Unsubscribe", SearchCommon.GetLocResourceString(LocStringId.EmailDigestDelveUnsubscribeText));
		dictionary.Add("Microsoft", SearchCommon.GetLocResourceString(LocStringId.EmailDigestDelveMicrosoftText));
		dictionary.Add("Views", SearchCommon.GetLocResourceString(LocStringId.EmailDigestDelveViewsText));
		return dictionary;
	}

	internal static Dictionary<EdgeType, string> TidbitStrings()
	{
		Dictionary<EdgeType, string> dictionary = new Dictionary<EdgeType, string>();
		dictionary.Add((EdgeType)1039, SearchCommon.GetLocResourceString(LocStringId.EmailDigestTidbitModifiedAction));
		dictionary.Add((EdgeType)1036, SearchCommon.GetLocResourceString(LocStringId.EmailDigestTidbitViewedAction));
		dictionary.Add((EdgeType)1021, SearchCommon.GetLocResourceString(LocStringId.EmailDigestTidbitModifiedAction));
		dictionary.Add((EdgeType)1037, SearchCommon.GetLocResourceString(LocStringId.EmailDigestTidbitLikedAction));
		return dictionary;
	}

	internal static Dictionary<string, string> IntervalStrings()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ViewedTidbitIntervals", SearchCommon.GetLocResourceString(LocStringId.EmailDigestTidbitViewedIntervals));
		dictionary.Add("ViewsIntervals", SearchCommon.GetLocResourceString(LocStringId.EmailDigestDelveViewsIntervals));
		dictionary.Add("LikedTidbitIntervals", SearchCommon.GetLocResourceString(LocStringId.EmailDigestTidbitLikedIntervals));
		return dictionary;
	}

	internal static bool IsEmailDigestOptOutForceEnabled()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			ISet<int> serverDebugFlags = local.ServerDebugFlags;
			if (serverDebugFlags.Contains(113))
			{
				return true;
			}
		}
		return false;
	}

	internal static void SendSpecificHttpStatusCode(HttpContext context, HttpStatusCode statusCode)
	{
		SendResponse(context, (int)statusCode);
	}

	internal static void SendResponse(HttpContext context, int code, Dictionary<string, string> headers = null)
	{
		HttpResponse response = context.Response;
		object obj = context.Items["ResponseEnded"];
		if (obj != null && (bool)obj)
		{
			return;
		}
		context.Items["ResponseEnded"] = true;
		ULS.SendTraceTag(7644236u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Sending HTTP response {0}.", code);
		context.ClearError();
		response.StatusCode = code;
		response.Clear();
		if (headers != null)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				response.Headers[header.Key] = header.Value;
			}
		}
		response.End();
	}
}
