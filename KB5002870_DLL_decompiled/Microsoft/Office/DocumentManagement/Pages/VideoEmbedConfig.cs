using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class VideoEmbedConfig : LayoutsPageBase
{
	private const string QueryStringKey_Source = "source";

	private const string QueryStringKey_PreviewImageUrl = "img";

	private const string QueryStringKey_CurrentFrameTime = "t";

	protected const string QueryStringKey_AutoPlay = "auto";

	protected const string QueryStringKey_Loop = "loop";

	protected const string QueryStringKey_StartAtTime = "t";

	protected const string QueryStringKey_DisplayTitle = "title";

	protected const string QueryStringKey_LinkToHomepage = "lHome";

	protected const string QueryStringKey_LinkToOwner = "lOwner";

	protected const string QueryStringKey_IsPreviewMode = "p";

	private const string startupScriptTemplate = "var baseSource=\"{0}\"; var isVideoSet={1}; var aspectRatio={2}; var currentFrameTime={3}; SetupForm();";

	protected TextBox codeTextBox;

	protected TextBox embedWidthTextBox;

	protected TextBox embedHeightTextBox;

	private bool isVideoSet;

	private double aspectRatio = 1.0;

	private string frameSrc;

	private Unit videoWidth;

	private Unit videoHeight;

	protected override bool AllowAnonymousAccess => true;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired & -4097);

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		string text = ((Control)(object)this).Page.Request.QueryString["source"];
		if (string.IsNullOrEmpty(text) || !TryGetEmbedDataBasedOnSource(text))
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "VideoEmbedPlayer_InvalidParameterError"));
		}
		SetupUIElements();
	}

	private bool TryGetEmbedDataBasedOnSource(string source)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		VideoSetEmbedCodeGenerator.EmbedCodeConfigurationData embedCodeConfigurationData = new VideoSetEmbedCodeGenerator.EmbedCodeConfigurationData();
		embedCodeConfigurationData.Source = source;
		embedCodeConfigurationData.PreviewImageSource = ((Control)(object)this).Page.Request.QueryString["img"];
		VideoSetEmbedCodeGenerator.EmbedCodeListItemData embedCodeListItemData = CommonUtilities.RunActionOnListItemFromUrl(source, (object)embedCodeConfigurationData, new SPListItemActionDelegate(VideoSetEmbedCodeGenerator.GetListItemDataForEmbedCode)) as VideoSetEmbedCodeGenerator.EmbedCodeListItemData;
		if (embedCodeListItemData != null)
		{
			frameSrc = embedCodeListItemData.BaseSource;
			isVideoSet = embedCodeListItemData.IsVideoSet;
			videoWidth = embedCodeListItemData.Width;
			videoHeight = embedCodeListItemData.Height;
		}
		return embedCodeListItemData != null;
	}

	private void SetupUIElements()
	{
		if (videoWidth.Value == 0.0 || videoHeight.Value == 0.0)
		{
			videoWidth = MediaConstants.DefaultMediaWebPartWidth;
			videoHeight = MediaConstants.DefaultMediaWebPartHeight;
		}
		aspectRatio = videoWidth.Value / videoHeight.Value;
		TextBox textBox = embedWidthTextBox;
		Unit defaultMediaWebPartWidth = MediaConstants.DefaultMediaWebPartWidth;
		textBox.Text = defaultMediaWebPartWidth.Value.ToString(CultureInfo.InvariantCulture);
		TextBox textBox2 = embedHeightTextBox;
		Unit defaultMediaWebPartWidth2 = MediaConstants.DefaultMediaWebPartWidth;
		textBox2.Text = new Unit(defaultMediaWebPartWidth2.Value / aspectRatio).Value.ToString(CultureInfo.InvariantCulture);
		if (!float.TryParse(((Control)(object)this).Page.Request.QueryString["t"], out var result))
		{
			result = 0f;
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(VideoEmbedConfig), "videoEmebedConfigInit", string.Format(CultureInfo.InvariantCulture, "var baseSource=\"{0}\"; var isVideoSet={1}; var aspectRatio={2}; var currentFrameTime={3}; SetupForm();", SPHttpUtility.EcmaScriptStringLiteralEncode(frameSrc), isVideoSet ? "1" : "0", aspectRatio.ToString(CultureInfo.InvariantCulture), result));
	}
}
