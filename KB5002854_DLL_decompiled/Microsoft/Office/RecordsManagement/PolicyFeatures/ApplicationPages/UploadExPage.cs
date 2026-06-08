using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class UploadExPage : UploadPage
{
	protected InputFormTextBox uploadLocation;

	protected InputFormTextBox uploadLocationMultiple;

	protected InputFormSection UploadDocumentSection;

	protected Button selectTargetButton;

	protected Button selectTargetButtonMultiple;

	protected SPPageStatusSetter PageStatus;

	protected InputFormSection SelectListSection;

	private bool enforceRouting;

	private bool enforceRoutingInit;

	private bool insideDocSetInit;

	private bool insideDocSet;

	private bool insideVideoSet;

	private bool isDocLibInit;

	private bool isDocLib;

	private bool isSourceUrlDocLibInit;

	private bool isSourceUrlDocLib;

	private SPDocumentLibrary enforceRoutingList;

	private SPFolder docSetRootFolder;

	private static Guid s_guidUseSPResourcePath = new Guid("{834659FF-8B76-45B1-B948-F7C15E78BF7E}");

	private bool listHasVideoSetCTInit;

	private bool listHasVideoSetCT;

	private SPContentTypeId listVideoSetCTId;

	private VideoSet currentVideoSet;

	private bool isVideoSetCreated;

	private bool isVideoFile;

	private bool isCurrentFolderReset;

	private bool listHasFolders;

	private bool listHasFoldersInit;

	protected bool InDropOffLibrary
	{
		get
		{
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(((SPList)base.CurrentList).ParentWeb);
			Guid guid = new Guid(((Page)(object)this).Request.QueryString[QueryStringParameterNames.List]);
			return guid == ecmDocumentRoutingWeb.DropOffZone.ID;
		}
	}

	protected bool ShowFolderPicker
	{
		get
		{
			if (!base.IsGeneralUpload && IsDocumentLibrary && !EnforceRouting && (!InsideDocSet || SPUtility.ContextCompatibilityLevel >= 15) && !insideVideoSet)
			{
				return ListHasFolders;
			}
			return false;
		}
	}

	protected bool InsideDocSet
	{
		get
		{
			if (!insideDocSetInit)
			{
				string text = ((Page)(object)this).Request.QueryString[QueryStringParameterNames.RootFolder];
				if (!string.IsNullOrEmpty(text))
				{
					SPFolder parentFolder = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "UploadExPage.InsideDocSetKillSwitchId")) ? ((UnsecuredLayoutsPageBase)this).Web.GetFolder(text) : ((UnsecuredLayoutsPageBase)this).Web.GetFolder(SPResourcePath.FromDecodedUrl(text)));
					insideDocSet = SPFolderHierarchy.IsInsideDocSetOrChildContentType(parentFolder, (SPList)(object)base.CurrentList, out insideVideoSet, out docSetRootFolder);
				}
				else
				{
					insideDocSet = false;
				}
				insideDocSetInit = true;
			}
			return insideDocSet;
		}
	}

	protected bool ListHasVideoSetCT
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			if (!listHasVideoSetCTInit)
			{
				listHasVideoSetCT = false;
				string text = ((Page)(object)this).Request.QueryString[QueryStringParameterNames.ContentTypeId];
				if (!string.IsNullOrEmpty(text))
				{
					SPContentTypeId val = default(SPContentTypeId);
					((SPContentTypeId)(ref val))._002Ector(text);
					if (((SPContentTypeId)(ref val)).IsChildOf(DlcContentTypeIds.VideoSet))
					{
						listHasVideoSetCT = true;
						listVideoSetCTId = val;
					}
				}
				if (!listHasVideoSetCT)
				{
					listHasVideoSetCT = VideoSetUtility.DoesListHasVideoSetContentType((SPList)(object)CurrentList, out listVideoSetCTId);
				}
				listHasVideoSetCTInit = true;
			}
			return listHasVideoSetCT;
		}
	}

	protected SPContentTypeId ListVideoSetCTId => listVideoSetCTId;

	protected VideoSet CurrentVideoSet
	{
		get
		{
			return currentVideoSet;
		}
		set
		{
			currentVideoSet = value;
		}
	}

	protected bool IsVideoSetCreated => isVideoSetCreated;

	private InputFormTextBox UploadLocation
	{
		get
		{
			if (!base.MultipleUploadMode)
			{
				return uploadLocation;
			}
			return uploadLocationMultiple;
		}
	}

	private Button SelectTargetButton
	{
		get
		{
			if (!base.MultipleUploadMode)
			{
				return selectTargetButton;
			}
			return selectTargetButtonMultiple;
		}
	}

	protected bool ListHasFolders
	{
		get
		{
			if (!listHasFoldersInit)
			{
				listHasFolders = SPFolderHierarchy.ListHasFolders((SPList)(object)CurrentList);
				listHasFoldersInit = true;
			}
			return listHasFolders;
		}
	}

	protected override string CurrentFolderServerRelativeUrl
	{
		get
		{
			if (IsDocumentLibrary)
			{
				if (EnforceRouting)
				{
					return SPResourcePath.ToDecodedUrl(((SPList)CurrentList).RootFolder.ServerRelativePath);
				}
				if (string.IsNullOrEmpty(((TextBox)(object)UploadLocation).Text))
				{
					return base.CurrentFolderServerRelativeUrl;
				}
				if (isCurrentFolderReset && CurrentVideoSet != null && CurrentVideoSet.Folder != null)
				{
					return SPResourcePath.ToDecodedUrl(CurrentVideoSet.Folder.ServerRelativePath);
				}
				string text = SPResourcePath.ToDecodedUrl(((SPList)CurrentList).RootFolder.ServerRelativePath) + ((TextBox)(object)UploadLocation).Text;
				return text.TrimEnd('/');
			}
			return base.CurrentFolderServerRelativeUrl;
		}
	}

	protected bool EnforceRouting
	{
		get
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Expected O, but got Unknown
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected O, but got Unknown
			if (!enforceRoutingInit)
			{
				enforceRoutingList = null;
				SPList currentList = (SPList)(object)base.CurrentList;
				EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(currentList.ParentWeb);
				if (ecmDocumentRoutingWeb.IsRoutingEnabled)
				{
					if (!InsideDocSet && (currentList.ID == ecmDocumentRoutingWeb.DropOffZone.ID || ecmDocumentRoutingWeb.EnforceRouting))
					{
						if (currentList.ID != ecmDocumentRoutingWeb.DropOffZone.ID)
						{
							if (Utility.IsTargetLibraryElevated(SPResourcePath.ToDecodedUrl(currentList.RootFolder.ServerRelativePath), currentList.ParentWeb))
							{
								enforceRouting = true;
								enforceRoutingList = (SPDocumentLibrary)ecmDocumentRoutingWeb.DropOffZone;
							}
							else
							{
								enforceRouting = false;
							}
						}
						else
						{
							enforceRouting = true;
							enforceRoutingList = (SPDocumentLibrary)ecmDocumentRoutingWeb.DropOffZone;
						}
					}
					else
					{
						enforceRouting = false;
					}
				}
				else
				{
					enforceRouting = false;
				}
				enforceRoutingInit = true;
			}
			return enforceRouting;
		}
	}

	protected bool IsSourceUrlDocumentLibrary
	{
		get
		{
			if (!isSourceUrlDocLibInit)
			{
				string text = SPHttpUtility.UrlKeyValueDecode(base.SourceUrl);
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						Uri uri = new Uri(text, UriKind.RelativeOrAbsolute);
						isSourceUrlDocLib = SPContext.Current.Web.GetList(uri.IsAbsoluteUri ? uri.AbsolutePath : uri.OriginalString) is SPDocumentLibrary;
					}
					catch (UriFormatException)
					{
					}
					catch (FileNotFoundException)
					{
					}
				}
				isSourceUrlDocLibInit = true;
			}
			return isSourceUrlDocLib;
		}
	}

	protected bool IsDocumentLibrary
	{
		get
		{
			if (!isDocLibInit)
			{
				isDocLib = base.CurrentList != null;
				isDocLibInit = true;
			}
			return isDocLib;
		}
	}

	protected override SPDocumentLibrary CurrentList
	{
		get
		{
			if (base.IsGeneralUpload || !EnforceRouting || !enforceRoutingInit || !IsDocumentLibrary)
			{
				return base.CurrentList;
			}
			return enforceRoutingList;
		}
	}

	protected override string SourceUrl
	{
		get
		{
			string text = base.SourceUrl;
			if (IsSourceUrlDocumentLibrary)
			{
				Uri result = null;
				if (Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out result))
				{
					string query = string.Empty;
					string text2 = string.Empty;
					int num = result.OriginalString.IndexOf("?", StringComparison.OrdinalIgnoreCase);
					if (result.IsAbsoluteUri)
					{
						query = result.Query;
						text2 = result.GetLeftPart(UriPartial.Path);
					}
					else if (num >= 0)
					{
						query = result.OriginalString.Substring(num + 1);
						text2 = result.OriginalString.Substring(0, num);
					}
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
					if (CurrentVideoSet == null)
					{
						nameValueCollection[QueryStringParameterNames.RootFolder] = CurrentFolderServerRelativeUrl;
					}
					else
					{
						nameValueCollection[QueryStringParameterNames.RootFolder] = SPResourcePath.ToDecodedUrl(CurrentVideoSet.Folder.ParentFolder.ServerRelativePath);
					}
					text = text2;
					text += CommonUtilities.ToQueryString(nameValueCollection, false);
				}
			}
			return text;
		}
	}

	protected bool CheckAssetLibraryForFileExtension
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			if (CurrentList != null && (int)((SPList)CurrentList).BaseTemplate == 851)
			{
				return !InsideDocSet;
			}
			return false;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		if (!base.IsGeneralUpload && EnforceRouting)
		{
			((SPSecurableObject)CurrentList).CheckPermissions((SPBasePermissions)2);
		}
		customPage = true;
		base.OnPreInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (CurrentList == null || !IsDocumentLibrary)
		{
			return;
		}
		SPPageContentManager.RegisterOnSubmitStatement(((Control)(object)this).Page, typeof(UploadExPage), "restoreform", "ForceRestoreToOriginalFormAction();");
		if (ShowFolderPicker)
		{
			ScriptLink.RegisterOnDemand((Page)(object)this, "PickerTreeDialog.js", SPUtility.ContextCompatibilityLevel < 15);
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "UploadExPage.OnPreRenderKillSwitchId"))
			{
				ObjectSerializer.GetObjectSerializer(((UnsecuredLayoutsPageBase)this).Web.GetFolder(SPResourcePath.FromDecodedUrl(CurrentFolderServerRelativeUrl)));
			}
			else
			{
				ObjectSerializer.GetObjectSerializer(((UnsecuredLayoutsPageBase)this).Web.GetFolder(CurrentFolderServerRelativeUrl));
			}
			SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(UploadExPage), "libraryUrl", "var libraryUrl = '" + SPEncode.ScriptEncode(SPResourcePath.ToDecodedUrl(((SPList)CurrentList).RootFolder.ServerRelativePath)) + "';\n");
			SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(UploadExPage), "webUrl", "var webUrl = '" + SPEncode.ScriptEncode(((SPList)CurrentList).ParentWeb.Url) + "';\n");
			SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(UploadExPage), "currAnchor", "var currAnchor = '" + SmtUtilities.SerializedListId((SPList)(object)CurrentList) + "';\n");
			SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(UploadExPage), "uplocid", "var uplocid = '" + ((Control)(object)UploadLocation).ClientID + "';\n");
			if (base.MultipleUploadMode)
			{
				SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(UploadExPage), "isPopUI", "var isPopUI = " + ((UnsecuredLayoutsPageBase)this).IsDialogMode.ToString().ToLower(CultureInfo.InvariantCulture) + ";\n");
				SPPageContentManager.RegisterOnSubmitStatement((Page)(object)this, typeof(UploadExPage), "updatedest", "updateDestination();");
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (CurrentList == null || !IsDocumentLibrary)
		{
			return;
		}
		if (EnforceRouting)
		{
			UploadDocumentSection.Title = (string)((TemplateControl)(object)this).GetGlobalResourceObject("dlcpolicy", "uploadex_submit_title");
			ListTitle.Text = SPHttpUtility.HtmlEncode(EcmCommonUrls.GetList(((SPList)CurrentList).ParentWeb, EcmCommonUrls.Id.DropOffZone).Title);
			PageStatus.AddStatus((string)((TemplateControl)(object)this).GetGlobalResourceObject("dlcpolicy", "uploadex_routing_title_with_colon"), (string)((TemplateControl)(object)this).GetGlobalResourceObject("dlcpolicy", "uploadex_document_submit_warning"));
			return;
		}
		if (!((Page)(object)this).IsPostBack)
		{
			((TextBox)(object)UploadLocation).Text = ListRelativeUrlFromServerRelativeUrl(base.CurrentFolderServerRelativeUrl) + "/";
		}
		if (!base.MultipleUploadMode)
		{
			return;
		}
		if (!((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			SPSite site = ((SPList)CurrentList).ParentWeb.Site;
			if (ShowFolderPicker)
			{
				ConfirmationURL.Text = SPHttpUtility.HtmlEncode(site.MakeFullUrl("/"));
			}
			else if (insideVideoSet && docSetRootFolder != null)
			{
				ConfirmationURL.Text = SPHttpUtility.HtmlEncode(site.MakeFullUrl(SPResourcePath.ToDecodedUrl(docSetRootFolder.ServerRelativePath)));
			}
			else
			{
				ConfirmationURL.Text = SPHttpUtility.HtmlEncode(site.MakeFullUrl(CurrentFolderServerRelativeUrl));
			}
		}
		if (ShowFolderPicker)
		{
			Destination.Text = SPHttpUtility.HtmlEncode(SPResourcePath.ToDecodedUrl(((SPList)CurrentList).RootFolder.ServerRelativePath));
		}
		else
		{
			Destination.Text = SPHttpUtility.HtmlEncode(base.CurrentFolderServerRelativeUrl);
		}
	}

	protected override int GetBestDefaultIndex(List<SPDocumentLibrary> lists)
	{
		string text = ((Page)(object)this).Request.QueryString[QueryStringParameterNames.DefaultList];
		if (lists == null || lists.Count <= 1 || string.IsNullOrEmpty(text) || !text.Equals("Asset", StringComparison.OrdinalIgnoreCase))
		{
			return base.GetBestDefaultIndex(lists);
		}
		return CommonUtilities.GetBestDefaultAssetLibraryIndex(((UnsecuredLayoutsPageBase)this).Web, lists, (List<string>)null);
	}

	protected override void OnSubmit(object o, EventArgs e)
	{
		if (IsDocumentLibrary && !EnforceRouting)
		{
			_ = SPResourcePath.ToDecodedUrl(((SPList)CurrentList).RootFolder.ServerRelativePath) + ((TextBox)(object)UploadLocation).Text;
			SPResourcePath serverRelativePath = ((SPList)CurrentList).RootFolder.ServerRelativePath;
			try
			{
				SPContext.Current.Web.GetList(serverRelativePath);
			}
			catch (FileNotFoundException)
			{
				UploadLocation.IsValid = false;
				((TextBox)(object)UploadLocation).Text = ListRelativeUrlFromServerRelativeUrl(base.CurrentFolderServerRelativeUrl) + "/";
				UploadLocation.ErrorMessage = (string)((TemplateControl)(object)this).GetGlobalResourceObject("dlcpolicy", "uploadex_invalid_location");
				return;
			}
		}
		base.OnSubmit(o, e);
	}

	protected override void PreProcessOfSingleFileUpload()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		isVideoFile = VideoSetUtility.IsVideoFile(InputFile.PostedFile.FileName, out var fileName, out var videoSetName, out var _);
		isVideoSetCreated = false;
		isCurrentFolderReset = false;
		if (!isVideoFile || InsideDocSet || !ListHasVideoSetCT)
		{
			return;
		}
		DuplicateCheck(videoSetName, fileName);
		if (CurrentVideoSet == null)
		{
			CurrentVideoSet = VideoSet.CreateVideoSet(base.CurrentFolder, videoSetName, ListVideoSetCTId);
			if (CurrentVideoSet != null)
			{
				isVideoSetCreated = true;
				CurrentVideoSet.DefaultEncoding = CommonUtilities.ConcatUrls(CurrentVideoSet.ServerRelativeUrl, fileName);
				CurrentVideoSet.Save();
			}
			else
			{
				ULS.SendTraceTag(1835742839u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.High, "VideoSet PreProcessOfSingleFileUpload: A VideoSet with name {0} under folder {1} should be created but failed.", videoSetName, CurrentFolderServerRelativeUrl);
			}
		}
		if (CurrentVideoSet != null)
		{
			base.CurrentFolder = CurrentVideoSet.Folder;
			isCurrentFolderReset = true;
		}
	}

	protected override void PostProcessOfSingleFileUpload()
	{
		if (!base.IsFileSuccessfullyUploaded)
		{
			if (CurrentVideoSet != null)
			{
				base.CurrentFolder = CurrentVideoSet.Folder.ParentFolder;
				if (IsVideoSetCreated)
				{
					CurrentVideoSet.Delete();
				}
			}
		}
		else if (IsVideoSetCreated)
		{
			VideoSetUtility.PostProcessOnVideoSetForThumbnailAndMetadata(CurrentVideoSet);
		}
	}

	private void DuplicateCheck(string videoSetName, string fileName)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(base.CurrentFolder, videoSetName, fEnsure: false);
		if (subFolder == null)
		{
			return;
		}
		if (OverwriteSingle.Checked)
		{
			bool flag = true;
			if (subFolder.Item != null)
			{
				SPContentTypeId contentTypeId = subFolder.Item.ContentTypeId;
				if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.VideoSet))
				{
					string text = CommonUtilities.ConcatUrls(SPResourcePath.ToDecodedUrl(subFolder.ServerRelativePath), fileName);
					SPFile val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "UploadExPage.DuplicateCheckKillSwitchId")) ? ((UnsecuredLayoutsPageBase)this).Web.GetFile(text) : ((UnsecuredLayoutsPageBase)this).Web.GetFile(SPResourcePath.FromDecodedUrl(text)));
					if (val != null && val.Exists)
					{
						CurrentVideoSet = VideoSet.GetVideoSet(subFolder);
						flag = false;
					}
				}
			}
			if (flag)
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.UploadVideo_ErrorMessage_Duplicate, CultureInfo.CurrentUICulture), new object[1] { videoSetName }));
			}
			return;
		}
		throw new SPException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.UploadVideo_ErrorMessage_Duplicate, CultureInfo.CurrentUICulture), new object[1] { videoSetName }));
	}

	protected override string GetEditFormUrl(SPFile spfile)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (base.IsFileSuccessfullyUploaded && IsVideoSetCreated)
		{
			return GetVideoSetEditFormUrl(ListVideoSetCTId);
		}
		return base.GetEditFormUrl(spfile);
	}

	protected unsafe string GetVideoSetEditFormUrl(SPContentTypeId videoSetCTId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
		stringBuilder.Append("EditVideoSet.aspx");
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add(QueryStringParameterNames.RootFolder, SPResourcePath.ToDecodedUrl(CurrentVideoSet.ParentFolder.ServerRelativePath));
		nameValueCollection.Add(QueryStringParameterNames.ID, ((SPItem)CurrentVideoSet.Item).ID.ToString(CultureInfo.InvariantCulture));
		nameValueCollection.Add(QueryStringParameterNames.ContentTypeId, ((object)(*(SPContentTypeId*)(&videoSetCTId))/*cast due to .constrained prefix*/).ToString());
		nameValueCollection.Add(QueryStringParameterNames.List, ((SPList)CurrentList).ID.ToString("B"));
		if (string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["DefaultList"]))
		{
			nameValueCollection.Add("NewVS", "1");
		}
		if (!string.IsNullOrEmpty(SourceUrl))
		{
			nameValueCollection.Add(QueryStringParameterNames.Source, SourceUrl);
		}
		stringBuilder.Append(CommonUtilities.ToQueryString(nameValueCollection, false));
		return stringBuilder.ToString();
	}

	private string ListRelativeUrlFromServerRelativeUrl(string folderUrl)
	{
		string text = SPResourcePath.ToDecodedUrl(((SPList)CurrentList).RootFolder.ServerRelativePath);
		return folderUrl.Substring(text.Length);
	}
}
