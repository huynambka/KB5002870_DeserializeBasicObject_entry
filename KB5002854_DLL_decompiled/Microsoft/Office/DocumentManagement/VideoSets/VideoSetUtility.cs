using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.VideoSets;

internal class VideoSetUtility
{
	internal const string UrlPathSeparator = "/";

	internal const string FilePathSeparator = "\\";

	internal const string Dot = ".";

	private const int IntegerDefaultValue = 0;

	private static Hashtable mediaFileExtensions = GetMediaFileExtensions();

	private static Hashtable audioFileExtenstions = GetAudioFileExtenstions();

	private static Hashtable imageFileExtensions = GetImageFileExtensions();

	public static Hashtable MediaFileExtensions => mediaFileExtensions;

	public static Hashtable AudioFileExtenstions => audioFileExtenstions;

	public static Hashtable ImageFileExtensions => imageFileExtensions;

	private static Hashtable GetMediaFileExtensions()
	{
		IEnumerable<string> enumerable = MediaWebPart.MediaFileExtensions;
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		foreach (string item in enumerable)
		{
			if (!hashtable.ContainsKey(item))
			{
				hashtable.Add(item, item);
			}
		}
		return hashtable;
	}

	private static Hashtable GetAudioFileExtenstions()
	{
		IEnumerable<string> html5AudioFileExtensions = MediaWebPart.Html5AudioFileExtensions;
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		foreach (string item in html5AudioFileExtensions)
		{
			if (!hashtable.ContainsKey(item))
			{
				hashtable.Add(item, item);
			}
		}
		return hashtable;
	}

	private static Hashtable GetImageFileExtensions()
	{
		IEnumerable<string> enumerable = MediaWebPart.ImageFileExtensions;
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		foreach (string item in enumerable)
		{
			if (!hashtable.ContainsKey(item))
			{
				hashtable.Add(item, item);
			}
		}
		return hashtable;
	}

	internal static bool IsLinkValidUrlString(string link)
	{
		string text = link;
		if (text.StartsWith("\\\\", StringComparison.OrdinalIgnoreCase) || text.StartsWith("//", StringComparison.OrdinalIgnoreCase))
		{
			text = "file:" + text;
		}
		if (text.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Replace("\\", "/");
		}
		if (!SPUrlUtility.IsProtocolAllowed(text, false))
		{
			return text.StartsWith("/", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static void RemoveVideoRenditionFromNewItemDropDownForAssetLibraries(SPWeb web, bool throwOnException)
	{
		if (web == null)
		{
			return;
		}
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessLists(web.GetListsOfType((SPBaseType)1), delegate(SPList list)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)list.BaseTemplate == 851)
			{
				RemoveVideoRenditionFromNewItemDropDown(list);
			}
		}, delegate(SPList list, Exception e)
		{
			ULS.SendExceptionTag(2184004u, ULSCat.msoulscat_DLC_DocumentSets, e, "RemoveVideoRenditionFromNewItemDropDownForAssetLibraries: throws an exception on the list {0}.", list.Title);
			return throwOnException;
		});
	}

	internal static void RemoveVideoRenditionFromNewItemDropDown(SPList list)
	{
		if (list != null)
		{
			RemoveVideoRenditionFromNewItemDropDown(list.RootFolder);
		}
	}

	internal static void RemoveVideoRenditionFromNewItemDropDown(SPFolder folder)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (folder == null)
		{
			return;
		}
		IList<SPContentType> contentTypeOrder = folder.ContentTypeOrder;
		IList<SPContentType> list = new List<SPContentType>();
		foreach (SPContentType item in contentTypeOrder)
		{
			SPContentTypeId id = item.Id;
			if (!((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.Video))
			{
				list.Add(item);
			}
			else
			{
				ULS.SendTraceTag(106560u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "RemoveVideoRenditionFromNewItemDropDown: find the video rendition, and remove it from new item drop down.");
			}
		}
		folder.UniqueContentTypeOrder = list;
		folder.Update();
	}

	internal static void EnsureCustomUploadPage(SPWeb web)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
		{
			if (string.IsNullOrEmpty(web.CustomUploadPage))
			{
				web.CustomUploadPage = EcmCommonUrls.GetLayoutsUrl(web, EcmCommonUrls.Id.UploadExPageUrl);
				web.Update();
			}
		});
	}

	internal static bool DoesListHasVideoSetContentType(SPList list, out SPContentTypeId videoSetCTId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		videoSetCTId = SPContentTypeId.Empty;
		if (list != null)
		{
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val = item;
				SPContentTypeId id = val.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.VideoSet))
				{
					result = true;
					videoSetCTId = val.Id;
					break;
				}
			}
		}
		return result;
	}

	internal static void PostProcessOnVideoSetForThumbnailAndMetadata(VideoSet videoSet)
	{
		PostProcessOnVideoSet(videoSet, extractThumbnailAndMetadata: true);
	}

	internal static void PostProcessOnVideoSet(VideoSet videoSet, bool extractThumbnailAndMetadata)
	{
		if (videoSet != null)
		{
			if (extractThumbnailAndMetadata)
			{
				VideoThumbnailingUtility.ExtractThumbnailAndMetadata(videoSet);
			}
			if (string.IsNullOrEmpty(videoSet.PreviewImageUrl))
			{
				videoSet.PreviewImageUrl = (string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/Media Player/VideoPreview.png");
			}
			videoSet.DefaultOwnerToCreatedBy();
			videoSet.Save();
		}
	}

	internal static bool IsVideoFile(string filePath, out string fileName, out string videoSetName, out string fileExtension)
	{
		if (filePath.Contains("/"))
		{
			fileName = GetFileName(filePath, "/");
		}
		else
		{
			fileName = GetFileName(filePath, "\\");
		}
		GetVideoSetNameAndFileExtensionFromFileName(fileName, out videoSetName, out fileExtension);
		return IsVideoFileExtension(fileExtension);
	}

	internal static bool IsVideoFileExtension(string fileExtension)
	{
		if (MediaFileExtensions.Contains(fileExtension))
		{
			return !AudioFileExtenstions.Contains(fileExtension);
		}
		return false;
	}

	internal static string GetFileName(string s, string separator)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(s))
		{
			int num = s.LastIndexOf(separator, StringComparison.OrdinalIgnoreCase);
			result = ((num < 0) ? s : s.Substring(num + 1));
		}
		return result;
	}

	internal static void GetVideoSetNameAndFileExtensionFromFileName(string fileName, out string videoSetName, out string fileExtension)
	{
		if (!string.IsNullOrEmpty(fileName))
		{
			int num = fileName.LastIndexOf(".", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				videoSetName = fileName.Substring(0, num);
				videoSetName = videoSetName.TrimEnd();
				fileExtension = fileName.Substring(num + 1);
			}
			else
			{
				videoSetName = fileName;
				fileExtension = string.Empty;
			}
		}
		else
		{
			videoSetName = string.Empty;
			fileExtension = string.Empty;
		}
	}

	internal static string MakeUniqueVideoSetName(string videoSetName, SPFolder parentFolder, SPWeb parentWeb, int maxRetryNumber)
	{
		string text = videoSetName;
		string url = parentFolder.Url;
		string empty = string.Empty;
		int num = 0;
		while (++num <= maxRetryNumber)
		{
			SPFolder folder = parentWeb.GetFolder(SPUrlUtility.CombineUrl(url, text));
			if (folder == null || !folder.Exists)
			{
				break;
			}
			empty = UniqueExtension.GetUniqueExtension();
			text = videoSetName + empty;
		}
		return text;
	}

	internal static int GetIntFromString(string strValue)
	{
		return GetIntFromString(strValue, 0);
	}

	internal static int GetIntFromString(string strValue, int defaultValue)
	{
		if (!int.TryParse(strValue, out var result))
		{
			return defaultValue;
		}
		return result;
	}
}
