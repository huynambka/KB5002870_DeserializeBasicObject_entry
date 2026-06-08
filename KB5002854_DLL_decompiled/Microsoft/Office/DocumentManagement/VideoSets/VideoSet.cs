using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.VideoSets;

[ClientCallableType(ServerTypeId = "999F0B44-5022-4C04-A0C3-D0705E44395F", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class VideoSet : DocumentSet
{
	internal const string AdditionalContentFolderName = "Additional Content";

	internal const string PreviewImagesFolderName = "Preview Images";

	internal const string DefaultPreviewImageSource = "/Style Library/Media Player/VideoPreview.png";

	private const string MigrateVideoInputFileParamName = "videoFile";

	private int frameWidth;

	private bool isFrameWidthInit;

	private int frameHeight;

	private bool isFrameHeightInit;

	private string previewImageUrl;

	private string defaultEncoding;

	private string userOverrideEncoding;

	private string externalLink;

	private string embedCode;

	private bool showDownloadLink;

	private bool isShowDownloadLinkInitialized;

	private SPFieldUserValue owner;

	private IEnumerable<VideoRendition> renditions;

	internal string ServerRelativeUrl => base.Folder.ServerRelativeUrl;

	public override string WelcomePageUrl => GetWelcomePageUrl(SPUrlUtility.CombineUrl(base.Folder.ServerRelativeUrl, "Additional Content"));

	internal int FrameWidth
	{
		get
		{
			if (!isFrameWidthInit)
			{
				string strValue = CommonUtilities.GetFieldValueIfContains(base.Item, DlcFieldIds.VideoFrameWidth) as string;
				frameWidth = VideoSetUtility.GetIntFromString(strValue);
				isFrameWidthInit = true;
			}
			return frameWidth;
		}
		set
		{
			frameWidth = value;
			base.Item[DlcFieldIds.VideoFrameWidth] = frameWidth;
		}
	}

	internal int FrameHeight
	{
		get
		{
			if (!isFrameHeightInit)
			{
				string strValue = CommonUtilities.GetFieldValueIfContains(base.Item, DlcFieldIds.VideoFrameHeight) as string;
				frameHeight = VideoSetUtility.GetIntFromString(strValue);
				isFrameHeightInit = true;
			}
			return frameHeight;
		}
		set
		{
			frameHeight = value;
			base.Item[DlcFieldIds.VideoFrameHeight] = frameHeight;
		}
	}

	internal string PreviewImageUrl
	{
		get
		{
			if (previewImageUrl == null)
			{
				previewImageUrl = CommonUtilities.GetUrlFieldValue(base.Item, SPBuiltInFieldId.AlternateThumbnailUrl);
			}
			return previewImageUrl;
		}
		set
		{
			previewImageUrl = value;
			CommonUtilities.SetUrlFieldValue(base.Item, SPBuiltInFieldId.AlternateThumbnailUrl, previewImageUrl);
		}
	}

	internal string DefaultEncoding
	{
		get
		{
			if (defaultEncoding == null)
			{
				defaultEncoding = CommonUtilities.GetUrlFieldValue(base.Item, FieldId.VideoSetDefaultEncoding);
			}
			return defaultEncoding;
		}
		set
		{
			defaultEncoding = value;
			CommonUtilities.SetUrlFieldValue(base.Item, FieldId.VideoSetDefaultEncoding, defaultEncoding);
		}
	}

	internal string UserOverrideEncoding
	{
		get
		{
			if (userOverrideEncoding == null)
			{
				userOverrideEncoding = CommonUtilities.GetUrlFieldValue(base.Item, FieldId.VideoSetUserOverrideEncoding);
			}
			return userOverrideEncoding;
		}
		set
		{
			userOverrideEncoding = value;
			CommonUtilities.SetUrlFieldValue(base.Item, FieldId.VideoSetUserOverrideEncoding, userOverrideEncoding);
		}
	}

	internal string ExternalLink
	{
		get
		{
			if (externalLink == null)
			{
				externalLink = CommonUtilities.GetUrlFieldValue(base.Item, FieldId.VideoSetExternalLink);
			}
			return externalLink;
		}
		set
		{
			externalLink = value;
			CommonUtilities.SetUrlFieldValue(base.Item, FieldId.VideoSetExternalLink, externalLink);
		}
	}

	internal string ExternalEmbedCode
	{
		get
		{
			if (embedCode == null)
			{
				embedCode = CommonUtilities.GetTextFieldValue(base.Item, FieldId.VideoSetEmbedCode);
			}
			return embedCode;
		}
		set
		{
			embedCode = value;
			CommonUtilities.SetTextFieldValue(base.Item, FieldId.VideoSetEmbedCode, embedCode);
		}
	}

	internal bool ShowDownloadLink
	{
		get
		{
			if (!isShowDownloadLinkInitialized)
			{
				showDownloadLink = CommonUtilities.GetBooleanValueFromField(base.Item, FieldId.VideoSetShowDownloadLink);
				isShowDownloadLinkInitialized = true;
			}
			return showDownloadLink;
		}
		set
		{
			showDownloadLink = value;
			base.Item[FieldId.VideoSetShowDownloadLink] = value;
		}
	}

	internal SPFieldUserValue Owner
	{
		get
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			if (owner == null)
			{
				string text = CommonUtilities.GetFieldValueIfContains(base.Item, FieldId.VideoSetOwner) as string;
				if (!string.IsNullOrEmpty(text))
				{
					owner = new SPFieldUserValue(base.Item.Web, text);
				}
			}
			return owner;
		}
		set
		{
			owner = value;
			CommonUtilities.SetTextFieldValue(base.Item, FieldId.VideoSetOwner, (owner == null) ? null : ((object)owner).ToString());
		}
	}

	internal IEnumerable<VideoRendition> Renditions
	{
		get
		{
			if (renditions == null)
			{
				renditions = VideoRenditionSerializer.DeserializeFromString(CommonUtilities.GetFieldValueIfContains(base.Item, FieldId.VideoSetRenditionsInfo) as string);
			}
			return renditions;
		}
		set
		{
			renditions = value;
			string text = ((renditions == null) ? string.Empty : VideoRenditionSerializer.SerializeToString(renditions));
			CommonUtilities.SetTextFieldValue(base.Item, FieldId.VideoSetRenditionsInfo, text);
		}
	}

	protected VideoSet(SPFolder folder)
		: base(folder)
	{
	}

	protected VideoSet(SPFolder folder, SPListItem item)
		: base(folder, item)
	{
	}

	internal static VideoSet GetVideoSet(SPFolder folder)
	{
		return new VideoSet(folder);
	}

	internal static VideoSet GetVideoSet(SPFolder folder, SPListItem item)
	{
		return new VideoSet(folder, item);
	}

	[ClientCallableExceptionConstraint(FixedId = "InvalidOperationException", ErrorType = typeof(InvalidOperationException), Condition = "Cannot create video set because another file or folder with this name already exists.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static string CreateVideo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFolder parentFolder, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string name, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentTypeId ctid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		VideoSet videoSet = CreateVideoSet(parentFolder, name, ctid);
		VideoSetUtility.PostProcessOnVideoSet(videoSet, extractThumbnailAndMetadata: false);
		return videoSet.ParentList.ParentWeb.Site.MakeFullUrl(videoSet.Folder.ServerRelativeUrl);
	}

	internal static VideoSet CreateVideoSet(SPFolder parentFolder, string name, SPContentTypeId ctid)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		VideoSet videoSet = null;
		if (parentFolder != null && !string.IsNullOrEmpty(name))
		{
			DocumentSet documentSet = DocumentSet.Create(parentFolder, name, ctid, null, bProvisionDefaultContent: true, null, null);
			if (documentSet != null)
			{
				SPWeb parentWeb = parentFolder.ParentWeb;
				SPListItem listItem = parentWeb.GetListItem(documentSet.Folder.ServerRelativeUrl);
				videoSet = new VideoSet(listItem.Folder, listItem);
				SPContentType folderCT = parentWeb.AvailableContentTypes[SPBuiltInContentTypeId.Folder];
				AddFolderInVideoSet(videoSet, folderCT, "Preview Images", noCrawl: true);
				SPFolder folder = AddFolderInVideoSet(videoSet, folderCT, "Additional Content", noCrawl: true);
				VideoSetUtility.RemoveVideoRenditionFromNewItemDropDown(folder);
				AddDocumentIntoNewItemDropDown(folder);
				SPUserEngagement.WriteLog("VideoSetCreation", (Dictionary<string, object>)null);
			}
		}
		return videoSet;
	}

	private static SPFolder AddFolderInVideoSet(VideoSet videoSet, SPContentType folderCT, string folderName, bool noCrawl)
	{
		SPFolder val = videoSet.Folder.SubFolders.Add(folderName);
		SPListItem item = val.Item;
		item[SPBuiltInFieldId.ContentType] = folderCT.Name;
		CommonUtility.SetItemNoCrawl(item, noCrawl, updateItem: false);
		item.SystemUpdate();
		return val;
	}

	private static void AddDocumentIntoNewItemDropDown(SPFolder folder)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (folder == null)
		{
			return;
		}
		SPWeb parentWeb = folder.ParentWeb;
		SPContentType val = parentWeb.AvailableContentTypes[SPBuiltInContentTypeId.Document];
		if (val == null)
		{
			return;
		}
		SPList val2 = parentWeb.Lists[folder.ParentListId];
		if (val2 == null)
		{
			return;
		}
		SPContentType val3 = val2.ContentTypes[val.Name];
		if (val3 == null)
		{
			return;
		}
		IList<SPContentType> uniqueContentTypeOrder = folder.UniqueContentTypeOrder;
		IList<SPContentType> list = new List<SPContentType>();
		bool flag = true;
		foreach (SPContentType item in uniqueContentTypeOrder)
		{
			if (((object)val.Id/*cast due to .constrained prefix*/).Equals((object)item.Parent.Id))
			{
				flag = false;
			}
			else
			{
				list.Add(item);
			}
		}
		if (flag)
		{
			list.Add(val3);
			folder.UniqueContentTypeOrder = list;
			folder.Update();
		}
	}

	internal void FixUp()
	{
		string text = CommonUtilities.EnsureEndsWithPathSeparator(SPUrlUtility.CombineUrl(base.ParentList.ParentWeb.Url, base.Item.Url));
		ULS.SendTraceTag(2479688u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "Entering videoset Fixup for {0}", text);
		if (string.IsNullOrEmpty(ExternalEmbedCode) && string.IsNullOrEmpty(ExternalLink))
		{
			int num = DefaultEncoding.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			string text2 = DefaultEncoding.Substring(0, num + 1);
			ULS.SendTraceTag(2479689u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "Old default encoding: {0}", defaultEncoding);
			DefaultEncoding = DefaultEncoding.Replace(text2, text);
			ULS.SendTraceTag(2479690u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "New default encoding: {0}", defaultEncoding);
			if (!string.IsNullOrEmpty(UserOverrideEncoding))
			{
				ULS.SendTraceTag(2479691u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "Old user override encoding: {0}", userOverrideEncoding);
				UserOverrideEncoding = UserOverrideEncoding.Replace(text2, text);
				ULS.SendTraceTag(2479692u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "New user override encoding: {0}", userOverrideEncoding);
			}
			if (Renditions != null)
			{
				IEnumerable<VideoRendition> enumerable = Renditions;
				text2 = SPHttpUtility.UrlPathDecode(text2, false);
				foreach (VideoRendition item in enumerable)
				{
					string text3 = item.Source.ToString();
					Uri source = new Uri(text3.Replace(text2, text));
					ULS.SendTraceTag(2479693u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "Old rendition: {0}", item.Source);
					item.Source = source;
					ULS.SendTraceTag(2479694u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "New rendition: {0}", item.Source);
				}
				Renditions = enumerable;
			}
		}
		int num2 = PreviewImageUrl.IndexOf(SPHttpUtility.UrlPathEncode("Preview Images", false), StringComparison.Ordinal);
		if (num2 != -1)
		{
			string text4 = PreviewImageUrl.Substring(num2);
			ULS.SendTraceTag(2479695u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "Old thumbnail: {0}", previewImageUrl);
			PreviewImageUrl = text + text4;
			ULS.SendTraceTag(2479696u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "New thumbnail: {0}", previewImageUrl);
		}
		Save();
	}

	internal void Save()
	{
		((SPItem)base.Item).Update();
	}

	internal void Delete()
	{
		base.Folder.Delete();
	}

	internal static bool IsVideoSet(SPContentTypeId ctId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return ((SPContentTypeId)(ref ctId)).IsChildOf(DlcContentTypeIds.VideoSet);
	}

	internal static bool IsVideoSet(string progID)
	{
		return "Sharepoint.VideoSet".Equals(progID, StringComparison.OrdinalIgnoreCase);
	}

	internal void DefaultOwnerToCreatedBy()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (Owner == null)
		{
			Owner = new SPFieldUserValue(base.Item.Web, base.Item[FieldId.CreatedBy] as string);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "InvalidOperationException", ErrorType = typeof(InvalidOperationException), Condition = "Cannot upload video because another file or folder with this name already exists.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static string UploadVideo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPList list, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string fileName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Stream file, bool overwriteIfExists, string parentFolderPath)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (string.IsNullOrWhiteSpace(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		SPFolder folder = null;
		if (string.IsNullOrWhiteSpace(parentFolderPath) || !SPFolderHierarchy.TryGetFolderByUrl(list.ParentWeb, parentFolderPath, fCheckIfExists: true, out folder) || (folder.Item != null && folder.Item.ParentList.ID != list.ID))
		{
			folder = list.RootFolder;
		}
		bool flag = false;
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			SPContentTypeId id = val.Id;
			if (((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.VideoSet))
			{
				flag = true;
				break;
			}
		}
		SPSite site = list.ParentWeb.Site;
		if (!flag)
		{
			UploadFileToFolder(list, folder, fileName, file, overwriteIfExists);
			return site.MakeFullUrl(SPUrlUtility.CombineUrl(folder.ServerRelativeUrl, fileName));
		}
		VideoSetUtility.GetVideoSetNameAndFileExtensionFromFileName(fileName, out var videoSetName, out var _);
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(folder, videoSetName, fEnsure: false);
		bool flag2 = subFolder != null && subFolder.Exists;
		bool flag3 = flag2 && IsVideoSet(subFolder.Item.ContentTypeId);
		if (flag2 && !flag3)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewDocSet_ErrorMessage_SetAlreadyExists, CultureInfo.CurrentUICulture), new object[1] { videoSetName }));
		}
		UploadFileToFolder(list, flag2 ? subFolder : folder, fileName, file, overwriteIfExists);
		return site.MakeFullUrl(SPUrlUtility.CombineUrl(folder.ServerRelativeUrl, videoSetName));
	}

	private static void UploadFileToFolder(SPList list, SPFolder folder, string fileName, Stream file, bool overwriteIfExists)
	{
		string text = SPUrlUtility.CombineUrl(folder.ServerRelativeUrl, fileName);
		SPFile file2 = list.ParentWeb.GetFile(text);
		if (file2.Exists && overwriteIfExists)
		{
			file2.SaveBinary(file);
		}
		else if (!file2.Exists)
		{
			folder.Files.Add(text, file);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentException", ErrorType = typeof(ArgumentException), Condition = "Video cannot be found at the specified path.")]
	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Video cannot be found for a blank or null path.")]
	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static string GetEmbedCode([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string videoPath, [ClientCallableParameter] EmbedCodeConfiguration properties)
	{
		VideoSetEmbedCodeGenerator videoSetEmbedCodeGenerator = new VideoSetEmbedCodeGenerator(videoPath, properties);
		return videoSetEmbedCodeGenerator.GetEmbedCode();
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Video file parent hierarchy cannot be established.")]
	[ClientCallableExceptionConstraint(FixedId = "FileNotFoundException", ErrorType = typeof(FileNotFoundException), Condition = "Video file cannot be found.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static SPListItem MigrateVideo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFile videoFile)
	{
		if (videoFile == null || !videoFile.Exists || videoFile.Item == null)
		{
			throw new FileNotFoundException("videoFile");
		}
		SPListItem result = videoFile.Item;
		if (VideoSetUtility.IsVideoFile(videoFile.Url, out var fileName, out var videoSetName, out var _))
		{
			result = VideoSetEventReceiver.TryGrowVideoFileIntoVideoSet(videoFile.Item, videoFile.Item.ParentList, videoFile.Item.Web, fileName, videoSetName);
		}
		else
		{
			ULS.SendTraceTag(1905814u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoSet.MigrateVideo: will not try to grow file into videoset since it does not have a well-known video extension.");
		}
		return result;
	}
}
