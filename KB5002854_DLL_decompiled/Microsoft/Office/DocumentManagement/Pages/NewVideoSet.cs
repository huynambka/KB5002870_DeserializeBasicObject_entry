using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class NewVideoSet : UploadExPage
{
	private const string DisplayStyleNone = "none";

	protected HtmlGenericControl NewVideoOptionControl;

	protected RadioButton RadioButtonUploadVideo;

	protected RadioButton RadioButtonExternalLink;

	protected RadioButton RadioButtonEmbedCode;

	protected HtmlGenericControl UploadVideoSection;

	protected CustomValidator InputFileCustomValidator;

	protected HtmlGenericControl ExternalLinkSection;

	protected TextBox TextBoxExternalLink;

	protected CustomValidator ExternalLinkCustomValidator;

	protected HtmlGenericControl EmbedCodeSection;

	protected TextBox TextBoxEmbedCodeVideoSetName;

	protected CustomValidator EmbedCodeVideoSetNameValidator;

	protected TextBox TextBoxEmbedCode;

	protected CustomValidator EmbedCodeCustomValidator;

	protected PlaceHolder EmbedCodePreviewPlaceHolder;

	protected Button ButtonPreviewEmbed;

	private string currentEmbedVideoCode;

	private int currentEmbedVideoFrameWidth;

	private int currentEmbedVideoFrameHeight;

	private string currentVideoSetName;

	private VideoSetTemplate vsTemplate;

	private SPContentType ctype;

	private bool isContentTypeIdInit;

	private SPContentTypeId ctId;

	private string strCTId;

	protected string CurrentVideoSetName => currentVideoSetName;

	internal VideoSetTemplate CurrentVideoSetTemplate
	{
		get
		{
			if (vsTemplate == null)
			{
				vsTemplate = new VideoSetTemplate(CurrentContentType);
			}
			return vsTemplate;
		}
	}

	protected SPContentType CurrentContentType
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (ctype == null)
			{
				ctype = ((SPList)CurrentList).ContentTypes[CurrentContentTypeId];
			}
			return ctype;
		}
	}

	protected SPContentTypeId CurrentContentTypeId
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!isContentTypeIdInit)
			{
				ctId = new SPContentTypeId(StrCurrentContentTypeId);
				isContentTypeIdInit = true;
			}
			return ctId;
		}
	}

	protected string StrCurrentContentTypeId
	{
		get
		{
			if (string.IsNullOrEmpty(strCTId))
			{
				strCTId = ((Page)(object)this).Request.QueryString[QueryStringParameterNames.ContentTypeId];
			}
			return strCTId;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			RadioButtonUploadVideo.Checked = true;
		}
		PopulateNewVideoOptionSections();
	}

	private void PopulateNewVideoOptionSections()
	{
		if (!CurrentVideoSetTemplate.AllowExternalVideo)
		{
			NewVideoOptionControl.Visible = false;
		}
		if (!CurrentVideoSetTemplate.AllowExternalVideo || RadioButtonUploadVideo.Checked)
		{
			SetNewVideoOptionSectionsStyle(string.Empty, "none", "none");
		}
		else if (RadioButtonExternalLink.Checked)
		{
			SetNewVideoOptionSectionsStyle("none", string.Empty, "none");
		}
		else
		{
			SetNewVideoOptionSectionsStyle("none", "none", string.Empty);
		}
	}

	private void SetNewVideoOptionSectionsStyle(string uploadVideoStyle, string externalLinkStyle, string embedCodeStyle)
	{
		UploadVideoSection.Style.Add(HtmlTextWriterStyle.Display, uploadVideoStyle);
		ExternalLinkSection.Style.Add(HtmlTextWriterStyle.Display, externalLinkStyle);
		EmbedCodeSection.Style.Add(HtmlTextWriterStyle.Display, embedCodeStyle);
		ButtonPreviewEmbed.Style.Add(HtmlTextWriterStyle.Display, embedCodeStyle);
	}

	protected override void OnSubmit(object o, EventArgs e)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (!CurrentVideoSetTemplate.AllowExternalVideo || RadioButtonUploadVideo.Checked)
		{
			base.OnSubmit(o, e);
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			base.CurrentVideoSet = VideoSet.CreateVideoSet(base.CurrentFolder, CurrentVideoSetName, CurrentContentTypeId);
			if (RadioButtonExternalLink.Checked)
			{
				base.CurrentVideoSet.ExternalLink = HttpUtility.UrlDecode(TextBoxExternalLink.Text.Trim());
			}
			else
			{
				base.CurrentVideoSet.ExternalEmbedCode = currentEmbedVideoCode;
				base.CurrentVideoSet.FrameWidth = currentEmbedVideoFrameWidth;
				base.CurrentVideoSet.FrameHeight = currentEmbedVideoFrameHeight;
			}
			base.CurrentVideoSet.PreviewImageUrl = (string)SPUrlExpressionBuilder.EvaluateUrlExpression("~sitecollection/Style Library/Media Player/VideoPreview.png");
			base.CurrentVideoSet.DefaultOwnerToCreatedBy();
			base.CurrentVideoSet.Save();
			string videoSetEditFormUrl = GetVideoSetEditFormUrl(CurrentContentTypeId);
			val.End(videoSetEditFormUrl, (SPRedirectFlags)0, ((Control)(object)this).Context, ((UnsecuredLayoutsPageBase)this).IsDialogMode ? "window.frameElement.overrideDialogResult(1);" : null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void OnPreviewEmbedButtonClick(object o, EventArgs e)
	{
		EmbedCodeCustomValidator.Validate();
		if (EmbedCodeCustomValidator.IsValid && !string.IsNullOrEmpty(currentEmbedVideoCode))
		{
			EmbedCodePreviewPlaceHolder.Controls.Clear();
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.InnerHtml = currentEmbedVideoCode;
			EmbedCodePreviewPlaceHolder.Controls.Add(htmlGenericControl);
		}
	}

	protected void ValidateInputFile(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		args.IsValid = true;
		if (!CurrentVideoSetTemplate.AllowExternalVideo || RadioButtonUploadVideo.Checked)
		{
			if (InputFile != null && InputFile.PostedFile != null && InputFile.PostedFile.ContentLength > 0 && !string.IsNullOrEmpty(InputFile.PostedFile.FileName))
			{
				string fileName = VideoSetUtility.GetFileName(InputFile.PostedFile.FileName, "\\");
				ValidateFileName(fileName, InputFileCustomValidator, args);
			}
			else
			{
				args.IsValid = false;
				InputFileCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingFile, CultureInfo.CurrentUICulture)));
			}
		}
	}

	protected void ValidateExternalLink(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		args.IsValid = true;
		if (!CurrentVideoSetTemplate.AllowExternalVideo || !RadioButtonExternalLink.Checked)
		{
			return;
		}
		if (TextBoxExternalLink != null && !string.IsNullOrEmpty(TextBoxExternalLink.Text))
		{
			string text = HttpUtility.UrlDecode(TextBoxExternalLink.Text.Trim());
			if (!string.IsNullOrEmpty(text) && VideoSetUtility.IsLinkValidUrlString(text))
			{
				string empty = string.Empty;
				empty = ((!text.Contains("/")) ? VideoSetUtility.GetFileName(text, "\\") : VideoSetUtility.GetFileName(text, "/"));
				ValidateFileName(empty, ExternalLinkCustomValidator, args, text);
			}
			else
			{
				args.IsValid = false;
				ExternalLinkCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingLink, CultureInfo.CurrentUICulture)));
			}
		}
		else
		{
			args.IsValid = false;
			ExternalLinkCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingLink, CultureInfo.CurrentUICulture)));
		}
	}

	private void ValidateFileName(string fileName, CustomValidator validator, ServerValidateEventArgs args, string externalSource = null)
	{
		if (SPUrlUtility.IsLegalFileName(SPContext.Current.Web, fileName))
		{
			VideoSetUtility.GetVideoSetNameAndFileExtensionFromFileName(fileName, out var videoSetName, out var fileExtension);
			if (VideoSetUtility.IsVideoFileExtension(fileExtension))
			{
				ValidateVideoSetName(videoSetName, validator, args);
				if (!string.IsNullOrEmpty(externalSource))
				{
					ValidateUNCFileExtension(externalSource, fileExtension, validator, args);
				}
			}
			else
			{
				args.IsValid = false;
				validator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_NonVideoFile, CultureInfo.CurrentUICulture), new object[1] { fileName }));
			}
		}
		else
		{
			args.IsValid = false;
			validator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_InvalidFileName, CultureInfo.CurrentUICulture), new object[1] { fileName }));
		}
	}

	private static void ValidateUNCFileExtension(string externalSource, string fileExtension, CustomValidator validator, ServerValidateEventArgs args)
	{
		if (Uri.TryCreate(externalSource, UriKind.Absolute, out var result) && result.IsUnc && !string.IsNullOrEmpty(fileExtension) && fileExtension.Equals("wmv", StringComparison.OrdinalIgnoreCase))
		{
			args.IsValid = false;
			validator.ErrorMessage = SPHttpUtility.HtmlEncode(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_InvalidUNCFileExtension, CultureInfo.CurrentUICulture));
		}
	}

	private void ValidateVideoSetName(string videoSetName, CustomValidator validator, ServerValidateEventArgs args)
	{
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(base.CurrentFolder, videoSetName, fEnsure: false);
		if (subFolder == null)
		{
			currentVideoSetName = videoSetName;
			return;
		}
		args.IsValid = false;
		validator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewDocSet_ErrorMessage_SetAlreadyExists, CultureInfo.CurrentUICulture), new object[1] { videoSetName }));
	}

	protected void ValidateEmbedCodeVideoSetName(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		args.IsValid = true;
		if (!CurrentVideoSetTemplate.AllowExternalVideo || !RadioButtonEmbedCode.Checked)
		{
			return;
		}
		if (TextBoxEmbedCodeVideoSetName != null && !string.IsNullOrEmpty(TextBoxEmbedCodeVideoSetName.Text))
		{
			string text = TextBoxEmbedCodeVideoSetName.Text.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				ValidateVideoSetName(text, EmbedCodeVideoSetNameValidator, args);
				return;
			}
			args.IsValid = false;
			EmbedCodeVideoSetNameValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingName, CultureInfo.CurrentUICulture)));
		}
		else
		{
			args.IsValid = false;
			EmbedCodeVideoSetNameValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingName, CultureInfo.CurrentUICulture)));
		}
	}

	protected void ValidateEmbedCode(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		args.IsValid = true;
		if (!CurrentVideoSetTemplate.AllowExternalVideo || !RadioButtonEmbedCode.Checked)
		{
			return;
		}
		if (TextBoxEmbedCode != null && !string.IsNullOrEmpty(TextBoxEmbedCode.Text))
		{
			string text = TextBoxEmbedCode.Text.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					ExternalVideoEmbedValidator externalVideoEmbed = ExternalVideoEmbedValidator.GetExternalVideoEmbed(text);
					if (externalVideoEmbed.IsEmbedVideoSafe(((UnsecuredLayoutsPageBase)this).Web.Site))
					{
						currentEmbedVideoCode = externalVideoEmbed.GetEmbedCode();
						currentEmbedVideoFrameWidth = externalVideoEmbed.Width;
						currentEmbedVideoFrameHeight = externalVideoEmbed.Height;
					}
					else
					{
						args.IsValid = false;
						EmbedCodeCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_SourceNotAllowed, CultureInfo.CurrentUICulture)));
					}
					return;
				}
				catch (ArgumentException)
				{
					args.IsValid = false;
					EmbedCodeCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingCode, CultureInfo.CurrentUICulture)));
					return;
				}
			}
			args.IsValid = false;
			EmbedCodeCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingCode, CultureInfo.CurrentUICulture)));
		}
		else
		{
			args.IsValid = false;
			EmbedCodeCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewVideoSet_ErrorMessage_MissingCode, CultureInfo.CurrentUICulture)));
		}
	}
}
