using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RichImageSelector : BaseRichSelector
{
	private ImageFieldValue mylclImageValue = new ImageFieldValue();

	private HtmlControl mylclDisplayControl = new HtmlGenericControl("SPAN");

	public override HtmlTagValue Value
	{
		get
		{
			if (mylclImageValue == null)
			{
				mylclImageValue = new ImageFieldValue();
			}
			EnsureForcedDisplayWidthAndHeight();
			EnsureRenditionUrl();
			return mylclImageValue;
		}
		set
		{
			mylclImageValue = value as ImageFieldValue;
			EnsureForcedDisplayWidthAndHeight();
		}
	}

	public override Control DisplayControl
	{
		get
		{
			mylclDisplayControl.ID = "ImageFieldDisplay";
			HtmlControl htmlControl = Value.getHtmlControl();
			mylclDisplayControl.Controls.Clear();
			mylclDisplayControl.Controls.Add(htmlControl);
			htmlControl.Attributes["rel"] = "sp_DialogLinkIgnore";
			RichImageField richImageField = (RichImageField)base.Field;
			bool flag = richImageField == null || (richImageField.DisplayWidth <= 0 && richImageField.DisplayHeight <= 0 && richImageField.RenditionId < 0);
			BaseRichSelector.UpdateHtmlControl(mylclDisplayControl, base.ClientIDEmptyPanel, base.ClientIDAssetSelectedPanel);
			mylclDisplayControl.Attributes["AllowImages"] = "True";
			mylclDisplayControl.Attributes["AllowImageFormatting"] = "True";
			mylclDisplayControl.Attributes["AllowImageResize"] = (flag ? "True" : "False");
			mylclDisplayControl.Attributes["AllowInsert"] = "True";
			mylclDisplayControl.Attributes["AllowOnlyInsertLink"] = "True";
			mylclDisplayControl.Attributes["UseInlineStyle"] = "True";
			mylclDisplayControl.Attributes["AssetID"] = ClientID;
			return mylclDisplayControl;
		}
	}

	protected override string SelectorTypeString => "Image";

	protected override string AssetInsertButtonImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/rteimg.gif", localized: true, relativeToCurrentWeb: false);

	protected override string AssetRemoveButtonImageUrl => SiteAdminUrls.GetLayoutsFileUrl("IMAGES/CMSRemoveImage.GIF", localized: false, relativeToCurrentWeb: false);

	protected override string EmptyPanelPromptString => Resources.GetString("FieldSelectorControlsImageAddPromptLinkText");

	protected override string InsertButtonText => Resources.GetString("FieldSelectorControlsImageInsertButtonText");

	protected override string InsertButtonTooltip => Resources.GetString("FieldSelectorControlsImageInsertButtonTooltip");

	private void EnsureRenditionUrl()
	{
		RichImageField richImageField = (RichImageField)base.Field;
		if (richImageField == null)
		{
			return;
		}
		ImageFieldValue imageFieldValue = mylclImageValue;
		if (imageFieldValue == null || string.IsNullOrEmpty(imageFieldValue.ImageUrl))
		{
			return;
		}
		ImageUrlWithRendition imageUrlWithRendition = ImageUrlWithRendition.ParseUrl(imageFieldValue.ImageUrl);
		if (imageUrlWithRendition != null)
		{
			if (richImageField.RenditionId >= 0)
			{
				imageUrlWithRendition.RenditionId = richImageField.RenditionId;
			}
			if (richImageField.DisplayWidth > 0)
			{
				imageUrlWithRendition.Width = richImageField.DisplayWidth;
			}
			if (richImageField.DisplayHeight > 0)
			{
				imageUrlWithRendition.Height = richImageField.DisplayHeight;
			}
			imageFieldValue.ImageUrl = imageUrlWithRendition.CompleteUrl;
		}
	}

	private void EnsureForcedDisplayWidthAndHeight()
	{
		RichImageField richImageField = (RichImageField)base.Field;
		if (richImageField != null && (richImageField.DisplayWidth > 0 || richImageField.DisplayHeight > 0) && mylclImageValue != null)
		{
			mylclImageValue.Width = richImageField.DisplayWidth;
			mylclImageValue.Height = richImageField.DisplayHeight;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		RichImageField richImageField = (RichImageField)base.Field;
		if (richImageField != null && (richImageField.DisplayWidth > 0 || richImageField.DisplayHeight > 0 || richImageField.RenditionId >= 0))
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(RichImageSelector), "LocalImageSelectorScriptCode" + ClientID, GetLocalImageSelectorScriptCode());
		}
		SPPageContentManager.RegisterStartupScript(Page, typeof(RichImageSelector), "RegisterImageField" + ClientID, string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilScriptLoaded(\r\nfunction() {{\r\n    if(RTE.PublishingCanvas.registerImageField)\r\n    {{\r\n        RTE.PublishingCanvas.registerImageField('{0}');\r\n    }}\r\n}}, 'sp.ui.rte.publishing.js');\r\n                        ", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) }));
	}

	private string GetLocalImageSelectorScriptCode()
	{
		RichImageField richImageField = (RichImageField)base.Field;
		if (richImageField == null)
		{
			return "";
		}
		string format = "\nwith( GetAssetSelector({0}) )\n";
		string text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { "\"" + SPEncode.ScriptEncode(ClientID) + "\"" });
		text += "{\n";
		text += BaseRichSelector.javascriptVariableString("Config.DisplayWidth", richImageField.DisplayWidth.ToString(CultureInfo.InvariantCulture), declareVar: false);
		text += BaseRichSelector.javascriptVariableString("Config.DisplayHeight", richImageField.DisplayHeight.ToString(CultureInfo.InvariantCulture), declareVar: false);
		text += BaseRichSelector.javascriptVariableString("Config.RenditionId", richImageField.RenditionId.ToString(CultureInfo.InvariantCulture), declareVar: false);
		return text + "\n}\n";
	}
}
