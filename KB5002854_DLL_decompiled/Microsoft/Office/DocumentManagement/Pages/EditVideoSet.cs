using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.DocumentManagement.Pages;

public class EditVideoSet : LayoutsPageBase
{
	private const string ListFormWebPartId = "WebPartEditForm";

	private const string MediaWebPartId = "WebPartMedia";

	private const string DisplayStyleNone = "none";

	private const string ChangeDefaultRenditionLinkTemplate = "<a href='javascript:{0}'>{1}</a>";

	protected PlaceHolder ListFormWebPartPlaceHolder;

	protected ListFormWebPart listFormWebPart;

	protected System.Web.UI.WebControls.Image ImagePreview;

	protected RadioButton RadioButtonCaptureThumbnail;

	protected RadioButton RadioButtonUploadImage;

	protected RadioButton RadioButtonExternalImage;

	protected Panel SnapshotImageSection;

	protected HiddenField SnapshotImageData;

	protected bool RenderSnapshotControls;

	protected HtmlGenericControl CaptureThumbnailSection;

	protected HtmlGenericControl UploadImageSection;

	protected HtmlInputFile InputFile;

	protected CustomValidator InputFileCustomValidator;

	protected HtmlGenericControl ExternalImageSection;

	protected TextBox TextBoxExternalImage;

	protected CustomValidator ExternalImageCustomValidator;

	protected PlaceHolder MediaWebPartPlaceHolder;

	protected MediaWebPart mediaWebPart;

	protected PlaceHolder EmbedCodePlaceHolder;

	protected PlaceHolder DefaultRenditionPlaceHolder;

	protected HtmlAnchor ManageRenditionsLink;

	protected System.Web.UI.WebControls.Image ShowHideRenditionsIcon;

	private SPList currentList;

	private string SelectedImageSource
	{
		get
		{
			string result = ImagePreview.ImageUrl;
			if (RadioButtonCaptureThumbnail.Checked && RenderSnapshotControls && SnapshotImageData.Value.Length != 0)
			{
				string text = SaveSnapshotImage();
				if (!string.IsNullOrEmpty(text))
				{
					result = text;
				}
			}
			else
			{
				if (RadioButtonUploadImage.Checked)
				{
					return UploadImageFile();
				}
				if (RadioButtonExternalImage.Checked)
				{
					result = HttpUtility.UrlDecode(TextBoxExternalImage.Text.Trim());
				}
			}
			return result;
		}
	}

	protected SPList CurrentList
	{
		get
		{
			if (currentList == null)
			{
				currentList = SPContext.Current.List;
				if (currentList == null)
				{
					string guidString = ((Page)this).Request.QueryString[QueryStringParameterNames.List];
					Guid guid = CommonUtility.GuidFromString(guidString);
					if (Guid.Empty != guid)
					{
						currentList = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid];
					}
				}
			}
			return currentList;
		}
	}

	protected SPListItem CurrentItem => listFormWebPart.ItemContext.ListItem;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		AddListFormWebPart();
		AddMediaWebPart();
		SPFormContext formContext = SPContext.Current.FormContext;
		formContext.OnSaveHandler = (EventHandler)Delegate.Combine(formContext.OnSaveHandler, new EventHandler(HandleOnSave));
	}

	private void AddListFormWebPart()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		listFormWebPart = new ListFormWebPart();
		((Control)(object)listFormWebPart).ID = "WebPartEditForm";
		listFormWebPart.ListId = CurrentList.ID;
		((IListWebPart)listFormWebPart).PageType = (PAGETYPE)6;
		((Part)(object)listFormWebPart).ChromeType = PartChromeType.None;
		SPContext.Current.FormContext.SetListFormWebPart(listFormWebPart);
		ListFormWebPartPlaceHolder.Controls.Add((Control)(object)listFormWebPart);
		listFormWebPart.EnsureFormPostback();
	}

	private void AddMediaWebPart()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		mediaWebPart = new MediaWebPart();
		((Control)(object)mediaWebPart).ID = "WebPartMedia";
		mediaWebPart.ConfigureFromContext = true;
		mediaWebPart.AutoPlay = false;
		mediaWebPart.EmbedModePreview = !string.IsNullOrEmpty(((Page)this).Request.QueryString["IsDlg"]);
		MediaWebPartPlaceHolder.Controls.Add((Control)(object)mediaWebPart);
	}

	private void AddDefaultRenditionSection()
	{
		string defaultMediaSourceUrl = CommonUtilities.GetDefaultMediaSourceUrl(CurrentItem);
		if (!string.IsNullOrEmpty(defaultMediaSourceUrl))
		{
			string text = SPHttpUtility.UrlPathDecode(Path.GetFileName(defaultMediaSourceUrl), false);
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.InnerHtml = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.EditVideoSet_ChangeDefaultRendition_Link, CultureInfo.CurrentUICulture)), new object[1] { SPHttpUtility.HtmlEncode(text) });
			DefaultRenditionPlaceHolder.Controls.Add(htmlGenericControl);
			ManageRenditionsLink.Attributes["onclick"] = DocSetRibbonActions.GetManageRenditionsClientCodeNavigation(CurrentItem, Microsoft.Office.Server.Utilities.CommonUtility.CurrentUri.PathAndQuery);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		PopulateMediaWebPartForEmbed();
		PopulateImageOptionSections();
		PopulateDefaultImage();
	}

	private void PopulateImageOptionSections()
	{
		if (RadioButtonUploadImage.Checked)
		{
			SetImageOptionSectionsVisibility(uploadImageSectionVisible: true, externalImageSectionVisible: false);
		}
		else if (RadioButtonExternalImage.Checked)
		{
			SetImageOptionSectionsVisibility(uploadImageSectionVisible: false, externalImageSectionVisible: true);
		}
		else
		{
			SetImageOptionSectionsVisibility(uploadImageSectionVisible: false, externalImageSectionVisible: false);
		}
		SetControlVisibility(CaptureThumbnailSection, RenderSnapshotControls);
	}

	private void SetImageOptionSectionsVisibility(bool uploadImageSectionVisible, bool externalImageSectionVisible)
	{
		SetControlVisibility(UploadImageSection, uploadImageSectionVisible);
		SetControlVisibility(ExternalImageSection, externalImageSectionVisible);
	}

	private void PopulateDefaultImage()
	{
		if (string.IsNullOrEmpty(ImagePreview.ImageUrl))
		{
			string text = CommonUtilities.GetUrlFieldValue(CurrentItem, SPBuiltInFieldId.AlternateThumbnailUrl);
			if (string.IsNullOrEmpty(text))
			{
				text = (string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/Media Player/VideoPreview.png");
			}
			ImagePreview.ImageUrl = text;
		}
	}

	private void PopulateMediaWebPartForEmbed()
	{
		string value = CommonUtilities.GetFieldValueIfContains(CurrentItem, FieldId.VideoSetEmbedCode) as string;
		string value2 = CommonUtilities.GetFieldValueIfContains(CurrentItem, FieldId.VideoSetExternalLink) as string;
		RenderSnapshotControls = string.IsNullOrEmpty(value) && string.IsNullOrEmpty(value2);
		if (RenderSnapshotControls)
		{
			AddDefaultRenditionSection();
		}
	}

	protected void HandleOnSave(object sender, EventArgs e)
	{
		string selectedImageSource = SelectedImageSource;
		CleanPreviewImagesFolder(selectedImageSource);
		CommonUtilities.SetUrlFieldValue(CurrentItem, SPBuiltInFieldId.AlternateThumbnailUrl, selectedImageSource);
		((SPItem)CurrentItem).Update();
		if (string.IsNullOrEmpty(((Page)this).Request.QueryString["IsDlg"]) && !string.IsNullOrEmpty(((Page)this).Request.QueryString["NewVS"]) && !string.IsNullOrEmpty(((Page)this).Request.QueryString[QueryStringParameterNames.Source]))
		{
			SPUtility.Redirect(CurrentItem.Folder.ServerRelativeUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}

	private void CleanPreviewImagesFolder(string imageSource)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(CurrentItem.Folder, "Preview Images", fEnsure: false);
		if (subFolder != null && subFolder.Exists)
		{
			CommonUtilities.RunActionOnListItemFromUrl(imageSource, (object)subFolder, new SPListItemActionDelegate(CleanUpUnusedPreviewImages));
		}
	}

	private object CleanUpUnusedPreviewImages(SPListItem latestPreviewImage, object previewImagesFolderObj)
	{
		SPFolder val = (SPFolder)((previewImagesFolderObj is SPFolder) ? previewImagesFolderObj : null);
		bool isImageInPreviewImagesFolder = latestPreviewImage != null && val != null && val.Exists && latestPreviewImage.File != null && latestPreviewImage.File.ParentFolder != null && latestPreviewImage.File.ParentFolder.UniqueId == val.UniqueId;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessItemsInFolder(CurrentList, val, fRecursive: false, fIncludeFolderItems: false, delegate(SPListItem item)
		{
			if (!isImageInPreviewImagesFolder || ((SPItem)item).ID != ((SPItem)latestPreviewImage).ID)
			{
				((SPItem)item).Delete();
			}
		}, null);
		return null;
	}

	protected void OnUploadImageButtonClick(object o, EventArgs e)
	{
		InputFileCustomValidator.Validate();
		if (InputFileCustomValidator.IsValid)
		{
			string imageUrl = UploadImageFile();
			if (RenderSnapshotControls)
			{
				SnapshotImageData.Value = string.Empty;
			}
			ImagePreview.ImageUrl = imageUrl;
			RadioButtonUploadImage.Checked = false;
		}
	}

	protected void OnPreviewImageButtonClick(object o, EventArgs e)
	{
		ExternalImageCustomValidator.Validate();
		if (ExternalImageCustomValidator.IsValid)
		{
			string imageUrl = HttpUtility.UrlDecode(TextBoxExternalImage.Text.Trim());
			ImagePreview.ImageUrl = imageUrl;
			SnapshotImageData.Value = string.Empty;
		}
	}

	private static void SetControlVisibility(HtmlControl control, bool visible)
	{
		if (control != null)
		{
			control.Style[HtmlTextWriterStyle.Display] = (visible ? string.Empty : "none");
		}
	}

	private string UploadImageFile()
	{
		HttpPostedFile postedFile = InputFile.PostedFile;
		string fileName = VideoSetUtility.GetFileName(InputFile.PostedFile.FileName, "\\");
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(CurrentItem.Folder, "Preview Images", fEnsure: false);
		string text = string.Empty;
		if (subFolder != null && subFolder.Exists)
		{
			text = CommonUtilities.ConcatUrls(subFolder.ServerRelativeUrl, fileName);
			SPFile val = ((UnsecuredLayoutsPageBase)this).Web.GetFile(text);
			if (val != null && val.Exists)
			{
				val.SaveBinary(postedFile.InputStream);
			}
			else
			{
				val = subFolder.Files.Add(fileName, postedFile.InputStream);
			}
			CheckInThumbnail(val);
		}
		return text;
	}

	protected void ValidateInputFile(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		args.IsValid = true;
		if (RadioButtonUploadImage.Checked)
		{
			if (InputFile != null && InputFile.PostedFile != null && InputFile.PostedFile.ContentLength > 0 && !string.IsNullOrEmpty(InputFile.PostedFile.FileName))
			{
				string fileName = VideoSetUtility.GetFileName(InputFile.PostedFile.FileName, "\\");
				ValidateFileName(fileName, InputFileCustomValidator, args);
			}
			else
			{
				args.IsValid = false;
				InputFileCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.EditVideoSet_ErrorMessage_MissingFile, CultureInfo.CurrentUICulture)));
			}
		}
	}

	private static void ValidateFileName(string fileName, CustomValidator validator, ServerValidateEventArgs args)
	{
		if (SPUrlUtility.IsLegalFileName(fileName))
		{
			VideoSetUtility.GetVideoSetNameAndFileExtensionFromFileName(fileName, out var _, out var fileExtension);
			if (!VideoSetUtility.ImageFileExtensions.Contains(fileExtension))
			{
				args.IsValid = false;
				validator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.EditVideoSet_ErrorMessage_NonImageFile, CultureInfo.CurrentUICulture), new object[1] { fileName }));
			}
		}
		else
		{
			args.IsValid = false;
			validator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.EditVideoSet_ErrorMessage_InvalidFileName, CultureInfo.CurrentUICulture), new object[1] { fileName }));
		}
	}

	protected void ValidateExternalImage(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		args.IsValid = true;
		if (!RadioButtonExternalImage.Checked)
		{
			return;
		}
		if (TextBoxExternalImage != null && !string.IsNullOrEmpty(TextBoxExternalImage.Text))
		{
			string text = HttpUtility.UrlDecode(TextBoxExternalImage.Text.Trim());
			if (!string.IsNullOrEmpty(text) && VideoSetUtility.IsLinkValidUrlString(text))
			{
				string fileName = VideoSetUtility.GetFileName(text, "/");
				ValidateFileName(fileName, ExternalImageCustomValidator, args);
			}
			else
			{
				args.IsValid = false;
				ExternalImageCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.EditVideoSet_ErrorMessage_MissingLink, CultureInfo.CurrentUICulture)));
			}
		}
		else
		{
			args.IsValid = false;
			ExternalImageCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.EditVideoSet_ErrorMessage_MissingLink, CultureInfo.CurrentUICulture)));
		}
	}

	private string SaveSnapshotImage()
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Invalid comparison between Unknown and I4
		string text = "snapshot.png";
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(CurrentItem.Folder, "Preview Images", fEnsure: false);
		string empty = string.Empty;
		string value = SnapshotImageData.Value;
		if (subFolder != null && subFolder.Exists && !string.IsNullOrEmpty(value))
		{
			empty = CommonUtilities.ConcatUrls(subFolder.ServerRelativeUrl, text);
			SPFile file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(empty);
			byte[] array = null;
			try
			{
				int num = value.LastIndexOf(',') + 1;
				if (num >= value.Length)
				{
					return null;
				}
				value = value.Substring(num);
				array = Convert.FromBase64String(value);
				using MemoryStream stream = new MemoryStream(array);
				using System.Drawing.Image image = System.Drawing.Image.FromStream(stream);
				using MemoryStream memoryStream = new MemoryStream();
				image.Save(memoryStream, ImageFormat.Png);
				image.Dispose();
				array = new byte[memoryStream.Length];
				Array.Copy(memoryStream.GetBuffer(), array, memoryStream.Length);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(1095051u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Unable to parse selected frame image, leaving current thumbnail.");
				return null;
			}
			bool flag = file != null && file.Exists;
			if (flag && CurrentList.ForceCheckout && (int)file.CheckOutType == 2)
			{
				file.CheckOut();
			}
			file = subFolder.Files.Add(text, array, flag);
			CheckInThumbnail(file);
			return empty;
		}
		return null;
	}

	private void CheckInThumbnail(SPFile imageFile)
	{
		CommonUtility.SetItemNoCrawl(imageFile.Item, value: true, updateItem: true);
		CommonUtility.CheckInFile(imageFile);
	}
}
